using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Data;
using Nop.Services.Catalog;
using Nop.Web.Framework.Components;
using Nop.Web.Models.Catalog;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;
using NopStation.Plugin.Widgets.SalesCampaigns.Models;
using NopStation.Plugin.Widgets.SalesCampaigns.Services;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Components;

/// <summary>
/// Countdown timer view component
/// </summary>
[ViewComponent(Name = "NopStation.SalesCampaigns.CountdownTimer")]
public class CountdownTimerViewComponent : NopViewComponent
{
    private readonly ICampaignScheduleService _campaignScheduleService;
    private readonly IConditionEvaluationService _conditionEvaluationService;
    private readonly IProductService _productService;
    private readonly IRepository<CampaignProductMapping> _campaignProductMappingRepository;
    private readonly IRepository<Campaign> _campaignRepository;
    private readonly IStoreContext _storeContext;
    private readonly IWorkContext _workContext;
    private readonly SalesCampaignsSettings _settings;

    public CountdownTimerViewComponent(
        ICampaignScheduleService campaignScheduleService,
        IConditionEvaluationService conditionEvaluationService,
        IProductService productService,
        IRepository<CampaignProductMapping> campaignProductMappingRepository,
        IRepository<Campaign> campaignRepository,
        IStoreContext storeContext,
        IWorkContext workContext,
        SalesCampaignsSettings settings)
    {
        _campaignScheduleService = campaignScheduleService;
        _conditionEvaluationService = conditionEvaluationService;
        _productService = productService;
        _campaignProductMappingRepository = campaignProductMappingRepository;
        _campaignRepository = campaignRepository;
        _storeContext = storeContext;
        _workContext = workContext;
        _settings = settings;
    }

    /// <summary>
    /// Invoke the view component
    /// </summary>
    /// <param name="widgetZone">Widget zone name</param>
    /// <param name="additionalData">Additional data (should contain productId)</param>
    /// <returns>View component result</returns>
    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
    {
        // Check if countdown timer is enabled
        if (!_settings.ShowCountdownTimer)
            return Content(string.Empty);

        // Try to get product ID from additional data
        var productId = 0;

        if (additionalData is int id)
        {
            productId = id;
        }
        else if (additionalData is ProductDetailsModel product)
        {
            productId = product.Id;
        }
        else if (additionalData is ProductOverviewModel productOverview)
        {
            productId = productOverview.Id;
        }
        else if (additionalData != null)
        {
            // Try to get productId from dynamic object
            var type = additionalData.GetType();
            var productIdProperty = type.GetProperty("productId") ?? type.GetProperty("ProductId");
            if (productIdProperty != null)
            {
                var value = productIdProperty.GetValue(additionalData);
                if (value != null)
                    productId = Convert.ToInt32(value);
            }
        }

        if (productId == 0)
        {
            var zoneCampaign = await GetActiveCampaignForZoneAsync(widgetZone, additionalData);
            if (zoneCampaign == null)
                return Content(string.Empty);

            return BuildCountdownView(zoneCampaign, widgetZone);
        }

        // Get active/upcoming campaign for this product
        var activeCampaign = await GetActiveCampaignForProductAsync(productId, widgetZone);

        if (activeCampaign == null)
            return Content(string.Empty);

        return BuildCountdownView(activeCampaign, widgetZone);
    }

    private IViewComponentResult BuildCountdownView(Campaign campaign, string widgetZone)
    {
        if (!campaign.EndDateUtc.HasValue)
            return Content(string.Empty);

        var endTime = campaign.EndDateUtc.Value;

        // If campaign has a specific deactivation time, use it
        var deactivationTime = _campaignScheduleService.GetNextDeactivationTime(campaign);
        if (deactivationTime.HasValue && deactivationTime.Value < endTime)
            endTime = deactivationTime.Value;

        // Don't show timer if campaign already ended
        if (endTime <= DateTime.UtcNow)
            return Content(string.Empty);

        var model = new CountdownTimerModel
        {
            CampaignId = campaign.Id,
            CampaignName = campaign.Name,
            EndTimeUtc = endTime,
            BackgroundColor = _settings.CountdownTimerBackgroundColor,
            TextColor = _settings.CountdownTimerTextColor,
            Format = _settings.CountdownTimerFormat,
            WidgetZone = widgetZone
        };

        return View("~/Plugins/NopStation.Widgets.SalesCampaigns/Views/Components/CountdownTimer/Default.cshtml", model);
    }

    private async Task<Campaign> GetActiveCampaignForZoneAsync(string widgetZone, object additionalData)
    {
        if (string.IsNullOrWhiteSpace(widgetZone))
            return null;

        var categoryId = GetCategoryIdFromAdditionalData(additionalData);

        var campaigns = await _campaignRepository.Table
            .Where(c => c.Enabled && c.ShowCountdownTimer)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();

        foreach (var campaign in campaigns)
        {
            if (!IsCampaignEligible(campaign, widgetZone))
                continue;

            if (!IsCampaignVisible(campaign))
                continue;

            if (categoryId.HasValue && campaign.SalesCategoryId != categoryId.Value)
                continue;

            if (!campaign.EndDateUtc.HasValue || campaign.EndDateUtc.Value <= DateTime.UtcNow)
                continue;

            return campaign;
        }

        return null;
    }

    private static int? GetCategoryIdFromAdditionalData(object additionalData)
    {
        if (additionalData is CategoryModel categoryModel)
            return categoryModel.Id;

        if (additionalData == null)
            return null;

        var type = additionalData.GetType();
        var categoryIdProperty = type.GetProperty("CategoryId") ?? type.GetProperty("Id");
        if (categoryIdProperty == null)
            return null;

        var value = categoryIdProperty.GetValue(additionalData);
        if (value == null)
            return null;

        return Convert.ToInt32(value);
    }

    /// <summary>
    /// Gets the active campaign for a product
    /// </summary>
    private async Task<Campaign> GetActiveCampaignForProductAsync(int productId, string widgetZone)
    {
        // Check if product has an active campaign mapping
        var activeMapping = _campaignProductMappingRepository.Table
            .Where(m => m.ProductId == productId && m.IsActive)
            .OrderByDescending(m => m.AppliedOnUtc)
            .FirstOrDefault();

        if (activeMapping != null)
        {
            var campaign = await _campaignRepository.GetByIdAsync(activeMapping.CampaignId);
            if (IsCampaignEligible(campaign, widgetZone) && IsCampaignVisible(campaign))
            {
                var mappedProduct = await _productService.GetProductByIdAsync(productId);
                if (mappedProduct != null && await _conditionEvaluationService.IsProductEligibleAsync(mappedProduct, campaign))
                    return campaign;
            }
        }

        var product = await _productService.GetProductByIdAsync(productId);
        if (product == null)
            return null;

        var campaigns = await _campaignRepository.Table
            .Where(c => c.Enabled)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();

        foreach (var campaign in campaigns)
        {
            if (!IsCampaignEligible(campaign, widgetZone))
                continue;

            if (!IsCampaignVisible(campaign))
                continue;

            if (await _conditionEvaluationService.IsProductEligibleAsync(product, campaign))
                return campaign;
        }

        return null;
    }

    private static bool IsCampaignEligible(Campaign campaign, string widgetZone)
    {
        if (campaign == null || !campaign.Enabled || !campaign.ShowCountdownTimer)
            return false;

        if (string.IsNullOrWhiteSpace(widgetZone))
            return false;

        if (string.IsNullOrWhiteSpace(campaign.WidgetZones))
            return false;

        var zones = campaign.WidgetZones
            .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(zone => zone.Trim());

        return zones.Any(zone => zone.Equals(widgetZone, StringComparison.OrdinalIgnoreCase));
    }

    private bool IsCampaignVisible(Campaign campaign)
    {
        if (campaign == null)
            return false;

        var nowUtc = DateTime.UtcNow;

        if (_campaignScheduleService.IsCampaignActive(campaign, nowUtc))
            return true;

        if (!campaign.EndDateUtc.HasValue || campaign.EndDateUtc.Value <= nowUtc)
            return false;

        if (!campaign.StartDateUtc.HasValue)
            return true;

        return campaign.StartDateUtc.Value > nowUtc;
    }
}
