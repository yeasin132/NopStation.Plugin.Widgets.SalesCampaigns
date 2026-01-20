using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Data;
using Nop.Services.Catalog;
using Nop.Services.Logging;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Services;

/// <summary>
/// Represents a campaign preview service
/// </summary>
public class CampaignPreviewService : ICampaignPreviewService
{
    private readonly ICampaignService _campaignService;
    private readonly IConditionEvaluationService _conditionEvaluationService;
    private readonly ILogger _logger;
    private readonly IPriceCalculationService _priceCalculationService;
    private readonly IProductService _productService;
    private readonly IRepository<CampaignProductMapping> _campaignProductMappingRepository;
    private readonly SalesCampaignsSettings _settings;

    public CampaignPreviewService(
        ICampaignService campaignService,
        IConditionEvaluationService conditionEvaluationService,
        ILogger logger,
        IPriceCalculationService priceCalculationService,
        IProductService productService,
        IRepository<CampaignProductMapping> campaignProductMappingRepository,
        SalesCampaignsSettings settings)
    {
        _campaignService = campaignService;
        _conditionEvaluationService = conditionEvaluationService;
        _logger = logger;
        _priceCalculationService = priceCalculationService;
        _productService = productService;
        _campaignProductMappingRepository = campaignProductMappingRepository;
        _settings = settings;
    }

    /// <summary>
    /// Gets eligible products for a campaign
    /// </summary>
    /// <param name="campaign">Campaign</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the list of product IDs</returns>
    public virtual async Task<IList<int>> GetEligibleProductIdsAsync(Campaign campaign)
    {
        if (campaign == null)
            throw new ArgumentNullException(nameof(campaign));

        try
        {
            return await _conditionEvaluationService.GetEligibleProductIdsAsync(campaign);
        }
        catch (Exception ex)
        {
            if (_settings.EnableLogging)
                await _logger.ErrorAsync($"Error getting eligible products for campaign {campaign.Id}: {ex.Message}", ex);

            return new List<int>();
        }
    }

    /// <summary>
    /// Gets campaign statistics
    /// </summary>
    /// <param name="campaignId">Campaign identifier</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the statistics</returns>
    public virtual async Task<CampaignStatistics> GetCampaignStatisticsAsync(int campaignId)
    {
        var campaign = await _campaignService.GetCampaignByIdAsync(campaignId);
        if (campaign == null)
            return new CampaignStatistics();

        var statistics = new CampaignStatistics();

        try
        {
            // Get eligible products
            var eligibleProductIds = await GetEligibleProductIdsAsync(campaign);
            statistics.TotalEligibleProducts = eligibleProductIds.Count;

            // Get currently active products
            var activeMappings = _campaignProductMappingRepository.Table
                .Where(m => m.CampaignId == campaignId && m.IsActive)
                .ToList();

            statistics.CurrentlyActiveProducts = activeMappings.Count;

            // Calculate total discount and average percentage
            decimal totalDiscount = 0;
            decimal totalPercentage = 0;
            int countWithDiscount = 0;

            foreach (var mapping in activeMappings)
            {
                var discount = mapping.OriginalPrice - mapping.CampaignPrice;
                totalDiscount += discount;

                if (mapping.OriginalPrice > 0)
                {
                    var percentage = (discount / mapping.OriginalPrice) * 100;
                    totalPercentage += percentage;
                    countWithDiscount++;
                }
            }

            statistics.TotalDiscountAmount = totalDiscount;
            statistics.AverageDiscountPercentage = countWithDiscount > 0 ? totalPercentage / countWithDiscount : 0;
        }
        catch (Exception ex)
        {
            if (_settings.EnableLogging)
                await _logger.ErrorAsync($"Error getting campaign statistics for campaign {campaignId}: {ex.Message}", ex);
        }

        return statistics;
    }

    /// <summary>
    /// Previews campaign prices
    /// </summary>
    /// <param name="campaignId">Campaign identifier</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the preview data</returns>
    public virtual async Task<IList<CampaignPricePreview>> PreviewCampaignPricesAsync(int campaignId, int pageIndex = 0, int pageSize = 10)
    {
        var campaign = await _campaignService.GetCampaignByIdAsync(campaignId);
        if (campaign == null)
            return new List<CampaignPricePreview>();

        var previews = new List<CampaignPricePreview>();

        try
        {
            // Get eligible products
            var eligibleProductIds = await GetEligibleProductIdsAsync(campaign);

            // Get active mappings for this campaign
            var activeMappings = _campaignProductMappingRepository.Table
                .Where(m => m.CampaignId == campaignId && m.IsActive)
                .ToDictionary(m => m.ProductId, m => m);

            // Apply pagination
            var pagedProductIds = eligibleProductIds
                .Skip(pageIndex * pageSize)
                .Take(pageSize)
                .ToList();

            // Get product details
            foreach (var productId in pagedProductIds)
            {
                var product = await _productService.GetProductByIdAsync(productId);
                if (product == null)
                    continue;

                var originalPrice = product.Price;
                var campaignPrice = _priceCalculationService.CalculateDiscountedPrice(
                    originalPrice,
                    campaign);

                if (campaign.CentsOverride.HasValue)
                {
                    campaignPrice = _priceCalculationService.ApplyCentsOverride(
                        campaignPrice,
                        campaign.CentsOverride.Value);
                }

                var discountAmount = _priceCalculationService.GetDiscountAmount(
                    originalPrice,
                    campaignPrice);

                var discountPercentage = _priceCalculationService.GetDiscountPercentage(
                    originalPrice,
                    campaignPrice);

                var isActive = activeMappings.ContainsKey(productId);

                previews.Add(new CampaignPricePreview
                {
                    ProductId = productId,
                    ProductName = product.Name,
                    Sku = product.Sku,
                    OriginalPrice = originalPrice,
                    CampaignPrice = campaignPrice,
                    DiscountAmount = discountAmount,
                    DiscountPercentage = discountPercentage,
                    IsActive = isActive
                });
            }
        }
        catch (Exception ex)
        {
            if (_settings.EnableLogging)
                await _logger.ErrorAsync($"Error previewing campaign prices for campaign {campaignId}: {ex.Message}", ex);
        }

        return previews;
    }
}
