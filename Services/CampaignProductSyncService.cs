using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core.Domain.Catalog;
using Nop.Data;
using Nop.Services.Catalog;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;
using PluginPriceCalculationService = NopStation.Plugin.Widgets.SalesCampaigns.Services.IPriceCalculationService;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Services;

/// <summary>
/// Synchronizes campaign product mappings and prices.
/// </summary>
public class CampaignProductSyncService : ICampaignProductSyncService
{
    private static readonly ConcurrentDictionary<int, byte> SyncInProgress = new();

    private readonly ICampaignService _campaignService;
    private readonly ICampaignScheduleService _campaignScheduleService;
    private readonly IConditionEvaluationService _conditionEvaluationService;
    private readonly PluginPriceCalculationService _priceCalculationService;
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IRepository<ProductCategory> _productCategoryRepository;
    private readonly IRepository<CampaignProductMapping> _campaignProductMappingRepository;

    public CampaignProductSyncService(
        ICampaignService campaignService,
        ICampaignScheduleService campaignScheduleService,
        IConditionEvaluationService conditionEvaluationService,
        PluginPriceCalculationService priceCalculationService,
        IProductService productService,
        ICategoryService categoryService,
        IRepository<ProductCategory> productCategoryRepository,
        IRepository<CampaignProductMapping> campaignProductMappingRepository)
    {
        _campaignService = campaignService;
        _campaignScheduleService = campaignScheduleService;
        _conditionEvaluationService = conditionEvaluationService;
        _priceCalculationService = priceCalculationService;
        _productService = productService;
        _categoryService = categoryService;
        _productCategoryRepository = productCategoryRepository;
        _campaignProductMappingRepository = campaignProductMappingRepository;
    }

    public static bool IsSyncing(int productId) => SyncInProgress.ContainsKey(productId);

    public async Task SyncCampaignAsync(Campaign campaign)
    {
        if (campaign == null)
            return;

        var isActive = _campaignScheduleService.IsCampaignActive(campaign, DateTime.UtcNow);
        var activeMappings = _campaignProductMappingRepository.Table
            .Where(m => m.CampaignId == campaign.Id && m.IsActive)
            .ToList();

        if (!isActive)
        {
            foreach (var mapping in activeMappings)
            {
                await RestoreProductPriceAsync(mapping);
            }

            return;
        }

        var eligibleProductIds = await _conditionEvaluationService.GetEligibleProductIdsAsync(campaign);
        var appliedProductIds = activeMappings.Select(m => m.ProductId).ToHashSet();

        foreach (var productId in eligibleProductIds)
        {
            if (appliedProductIds.Contains(productId))
                continue;

            await ApplyCampaignPriceAsync(campaign, productId);
        }

        var productIdsToRemove = appliedProductIds.Except(eligibleProductIds).ToList();
        foreach (var productId in productIdsToRemove)
        {
            var mapping = activeMappings.FirstOrDefault(m => m.ProductId == productId);
            if (mapping != null)
                await RestoreProductPriceAsync(mapping);
        }
    }

    public async Task RollbackCampaignAsync(Campaign campaign)
    {
        if (campaign == null)
            return;

        var activeMappings = _campaignProductMappingRepository.Table
            .Where(m => m.CampaignId == campaign.Id && m.IsActive)
            .ToList();

        foreach (var mapping in activeMappings)
        {
            await RestoreProductPriceAsync(mapping);
        }
    }

    public async Task SyncProductAsync(Product product)
    {
        if (product == null)
            return;

        if (!SyncInProgress.TryAdd(product.Id, 0))
            return;

        try
        {
            var campaigns = await _campaignService.GetAllCampaignsAsync(enabled: true);
            var now = DateTime.UtcNow;

            foreach (var campaign in campaigns)
            {
                var mapping = _campaignProductMappingRepository.Table
                    .FirstOrDefault(m => m.CampaignId == campaign.Id && m.ProductId == product.Id && m.IsActive);

                var isActive = _campaignScheduleService.IsCampaignActive(campaign, now);
                if (!isActive)
                {
                    if (mapping != null)
                        await RestoreProductPriceAsync(mapping);

                    continue;
                }

                var eligible = await IsEligibleForCampaignAsync(product, campaign, mapping != null);

                if (eligible)
                {
                    if (mapping == null)
                        await ApplyCampaignPriceAsync(campaign, product.Id, product, markSync: false);
                }
                else if (mapping != null)
                {
                    await RestoreProductPriceAsync(mapping, markSync: false);
                }
            }
        }
        finally
        {
            SyncInProgress.TryRemove(product.Id, out _);
        }
    }

    private async Task<bool> IsEligibleForCampaignAsync(Product product, Campaign campaign, bool hasActiveMapping)
    {
        if (!IsValidProduct(product, hasActiveMapping))
            return false;

        if (campaign.SalesCategoryId > 0)
        {
            var inSalesCategory = await _productCategoryRepository.Table
                .AnyAsync(pc => pc.ProductId == product.Id && pc.CategoryId == campaign.SalesCategoryId);
            if (!inSalesCategory)
                return false;
        }

        var productOverride = await _campaignService.GetCampaignProductOverrideAsync(campaign.Id, product.Id);
        if (productOverride != null)
            return productOverride.IsIncluded;

        var conditions = await _campaignService.GetCampaignConditionsByCampaignIdAsync(campaign.Id, active: true);
        if (conditions.Any())
            return await _conditionEvaluationService.EvaluateConditionsAsync(product, conditions);

        return campaign.SalesCategoryId > 0;
    }

    private static bool IsValidProduct(Product product, bool hasActiveMapping)
    {
        return product.Published &&
               !product.Deleted &&
               product.ProductTypeId == (int)ProductType.SimpleProduct &&
               (product.OldPrice == 0 || hasActiveMapping);
    }

    private async Task ApplyCampaignPriceAsync(Campaign campaign, int productId, Product product = null, bool markSync = true)
    {
        product ??= await _productService.GetProductByIdAsync(productId);
        if (product == null)
            return;

        if (markSync && !SyncInProgress.TryAdd(productId, 0))
            return;

        try
        {
            var originalPrice = product.Price;
            var discountedPrice = _priceCalculationService.CalculateDiscountedPrice(originalPrice, campaign);

            if (discountedPrice >= originalPrice)
                return;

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
        }
        finally
        {
            if (markSync)
                SyncInProgress.TryRemove(productId, out _);
        }
    }

    private async Task RestoreProductPriceAsync(CampaignProductMapping mapping, bool markSync = true)
    {
        if (mapping == null)
            return;

        if (markSync && !SyncInProgress.TryAdd(mapping.ProductId, 0))
            return;

        try
        {
            var product = await _productService.GetProductByIdAsync(mapping.ProductId);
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
        }
        finally
        {
            if (markSync)
                SyncInProgress.TryRemove(mapping.ProductId, out _);
        }
    }
}
