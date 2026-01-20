using System;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core.Domain.Catalog;
using Nop.Data;
using Nop.Services.Catalog;
using Nop.Services.Logging;
using Nop.Services.ScheduleTasks;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Services;

/// <summary>
/// Scheduled task for applying and rolling back campaign prices
/// </summary>
public class CampaignPriceApplicationTask : IScheduleTask
{
    private readonly ICampaignService _campaignService;
    private readonly ICampaignScheduleService _campaignScheduleService;
    private readonly IConditionEvaluationService _conditionEvaluationService;
    private readonly IPriceCalculationService _priceCalculationService;
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IRepository<CampaignProductMapping> _campaignProductMappingRepository;
    private readonly ILogger _logger;
    private readonly SalesCampaignsSettings _settings;

    public CampaignPriceApplicationTask(
        ICampaignService campaignService,
        ICampaignScheduleService campaignScheduleService,
        IConditionEvaluationService conditionEvaluationService,
        IPriceCalculationService priceCalculationService,
        IProductService productService,
        ICategoryService categoryService,
        IRepository<CampaignProductMapping> campaignProductMappingRepository,
        ILogger logger,
        SalesCampaignsSettings settings)
    {
        _campaignService = campaignService;
        _campaignScheduleService = campaignScheduleService;
        _conditionEvaluationService = conditionEvaluationService;
        _priceCalculationService = priceCalculationService;
        _productService = productService;
        _categoryService = categoryService;
        _campaignProductMappingRepository = campaignProductMappingRepository;
        _logger = logger;
        _settings = settings;
    }

    public async Task ExecuteAsync()
    {
        if (!_settings.Enabled)
        {
            await LogAsync("Sales Campaigns plugin is disabled. Skipping price application.");
            return;
        }

        await LogAsync("Starting campaign price application task...");

        try
        {
            var allCampaigns = await _campaignService.GetAllCampaignsAsync(enabled: true);
            var currentTime = DateTime.UtcNow;

            await LogAsync($"Found {allCampaigns.Count} enabled campaigns to process.");

            foreach (var campaign in allCampaigns)
            {
                try
                {
                    var isActive = _campaignScheduleService.IsCampaignActive(campaign, currentTime);

                    if (isActive)
                    {
                        await ApplyCampaignPricesAsync(campaign);
                    }
                    else
                    {
                        await RollbackCampaignPricesAsync(campaign);
                    }
                }
                catch (Exception ex)
                {
                    await LogErrorAsync($"Error processing campaign '{campaign.Name}' (ID: {campaign.Id})", ex);
                }
            }

            await LogAsync("Campaign price application task completed successfully.");
        }
        catch (Exception ex)
        {
            await LogErrorAsync("Fatal error in campaign price application task", ex);
            throw;
        }
    }

    private async Task ApplyCampaignPricesAsync(Campaign campaign)
    {
        await LogAsync($"Applying prices for active campaign: {campaign.Name} (ID: {campaign.Id})");

        var eligibleProductIds = await _conditionEvaluationService.GetEligibleProductIdsAsync(campaign);

        var existingMappings = _campaignProductMappingRepository.Table
            .Where(m => m.CampaignId == campaign.Id && m.IsActive)
            .ToList();

        var alreadyAppliedProductIds = existingMappings.Select(m => m.ProductId).ToHashSet();

        if (!eligibleProductIds.Any())
        {
            await LogAsync($"No eligible products found for campaign: {campaign.Name}");
        }
        else
        {
            await LogAsync($"Found {eligibleProductIds.Count} eligible products for campaign: {campaign.Name}");
        }

        foreach (var productId in eligibleProductIds)
        {
            if (alreadyAppliedProductIds.Contains(productId))
                continue;

            try
            {
                var product = await _productService.GetProductByIdAsync(productId);
                if (product == null)
                    continue;

                var originalPrice = product.Price;
                var discountedPrice = _priceCalculationService.CalculateDiscountedPrice(originalPrice, campaign);

                if (discountedPrice >= originalPrice)
                    continue;

                product.OldPrice = originalPrice;
                product.Price = discountedPrice;
                await _productService.UpdateProductAsync(product);

                if (campaign.SalesCategoryId > 0)
                {
                    var productCategories = await _categoryService.GetProductCategoriesByProductIdAsync(productId, showHidden: true);
                    if (productCategories.All(pc => pc.CategoryId != campaign.SalesCategoryId))
                    {
                        await _categoryService.InsertProductCategoryAsync(new ProductCategory
                        {
                            ProductId = productId,
                            CategoryId = campaign.SalesCategoryId,
                            IsFeaturedProduct = false,
                            DisplayOrder = 0
                        });
                    }
                }

                var mapping = new CampaignProductMapping
                {
                    CampaignId = campaign.Id,
                    ProductId = productId,
                    OriginalPrice = originalPrice,
                    CampaignPrice = discountedPrice,
                    AppliedOnUtc = DateTime.UtcNow,
                    IsActive = true
                };

                await _campaignProductMappingRepository.InsertAsync(mapping);

                await LogAsync($"Applied campaign price to product {productId}: {originalPrice:C} → {discountedPrice:C}");
            }
            catch (Exception ex)
            {
                await LogErrorAsync($"Error applying price to product {productId}", ex);
            }
        }

        var productIdsToRemove = alreadyAppliedProductIds.Except(eligibleProductIds).ToList();
        if (productIdsToRemove.Any())
        {
            await LogAsync($"Removing {productIdsToRemove.Count} products no longer eligible for campaign: {campaign.Name}");

            foreach (var productId in productIdsToRemove)
            {
                var mapping = existingMappings.FirstOrDefault(m => m.ProductId == productId);
                if (mapping != null)
                {
                    await RestoreProductPriceAsync(productId, mapping);
                }
            }
        }
    }

    private async Task RollbackCampaignPricesAsync(Campaign campaign)
    {
        var activeMappings = _campaignProductMappingRepository.Table
            .Where(m => m.CampaignId == campaign.Id && m.IsActive)
            .ToList();

        if (!activeMappings.Any())
            return;

        await LogAsync($"Rolling back prices for inactive campaign: {campaign.Name} (ID: {campaign.Id}). Restoring {activeMappings.Count} products.");

        foreach (var mapping in activeMappings)
        {
            try
            {
                await RestoreProductPriceAsync(mapping.ProductId, mapping);
            }
            catch (Exception ex)
            {
                await LogErrorAsync($"Error rolling back price for product {mapping.ProductId}", ex);
            }
        }
    }

    private async Task RestoreProductPriceAsync(int productId, CampaignProductMapping mapping)
    {
        var product = await _productService.GetProductByIdAsync(productId);
        if (product == null)
        {
            mapping.IsActive = false;
            await _campaignProductMappingRepository.UpdateAsync(mapping);
            return;
        }

        product.Price = mapping.OriginalPrice;
        product.OldPrice = 0;
        await _productService.UpdateProductAsync(product);

        mapping.IsActive = false;
        await _campaignProductMappingRepository.UpdateAsync(mapping);

        await LogAsync($"Restored original price for product {productId}: {mapping.CampaignPrice:C} → {mapping.OriginalPrice:C}");
    }

    private async Task LogAsync(string message)
    {
        if (_settings.EnableLogging)
        {
            await _logger.InformationAsync($"[Sales Campaigns] {message}");
        }
    }

    private async Task LogErrorAsync(string message, Exception exception)
    {
        if (_settings.EnableLogging)
        {
            await _logger.ErrorAsync($"[Sales Campaigns] {message}", exception);
        }
    }
}
