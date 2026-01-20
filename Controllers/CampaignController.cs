using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core.Domain.Catalog;
using Nop.Data;
using Nop.Services.Catalog;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Areas.Admin.Infrastructure.Mapper.Extensions;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Models.Extensions;
using Nop.Web.Framework.Mvc.Filters;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;
using NopStation.Plugin.Widgets.SalesCampaigns.Infrastructure;
using NopStation.Plugin.Widgets.SalesCampaigns.Models;
using NopStation.Plugin.Widgets.SalesCampaigns.Services;
using CampaignService = NopStation.Plugin.Widgets.SalesCampaigns.Services.ICampaignService;
using PluginPriceCalculationService = NopStation.Plugin.Widgets.SalesCampaigns.Services.IPriceCalculationService;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Controllers;

[Area(AreaNames.ADMIN)]
[AuthorizeAdmin]
[AutoValidateAntiforgeryToken]
// Unique controller name to avoid collisions with the core admin CampaignController routes.
public class SalesCampaignsCampaignController : BasePluginController
{
    private readonly CampaignService _campaignService;
    private readonly ICampaignPreviewService _campaignPreviewService;
    private readonly ICampaignScheduleService _campaignScheduleService;
    private readonly ICampaignProductSyncService _campaignProductSyncService;
    private readonly ICategoryService _categoryService;
    private readonly IConditionEvaluationService _conditionEvaluationService;
    private readonly IDateTimeHelper _dateTimeHelper;
    private readonly ILocalizationService _localizationService;
    private readonly IManufacturerService _manufacturerService;
    private readonly INotificationService _notificationService;
    private readonly IPermissionService _permissionService;
    private readonly IPluginIntegrationService _pluginIntegrationService;
    private readonly PluginPriceCalculationService _priceCalculationService;
    private readonly IProductAttributeService _productAttributeService;
    private readonly IProductService _productService;
    private readonly IRepository<CampaignProductMapping> _campaignProductMappingRepository;

    public SalesCampaignsCampaignController(
        CampaignService campaignService,
        ICampaignPreviewService campaignPreviewService,
        ICampaignScheduleService campaignScheduleService,
        ICampaignProductSyncService campaignProductSyncService,
        ICategoryService categoryService,
        IConditionEvaluationService conditionEvaluationService,
        IDateTimeHelper dateTimeHelper,
        ILocalizationService localizationService,
        IManufacturerService manufacturerService,
        INotificationService notificationService,
        IPermissionService permissionService,
        IPluginIntegrationService pluginIntegrationService,
        PluginPriceCalculationService priceCalculationService,
        IProductAttributeService productAttributeService,
        IProductService productService,
        IRepository<CampaignProductMapping> campaignProductMappingRepository)
    {
        _campaignService = campaignService;
        _campaignPreviewService = campaignPreviewService;
        _campaignScheduleService = campaignScheduleService;
        _campaignProductSyncService = campaignProductSyncService;
        _categoryService = categoryService;
        _conditionEvaluationService = conditionEvaluationService;
        _dateTimeHelper = dateTimeHelper;
        _localizationService = localizationService;
        _manufacturerService = manufacturerService;
        _notificationService = notificationService;
        _permissionService = permissionService;
        _pluginIntegrationService = pluginIntegrationService;
        _priceCalculationService = priceCalculationService;
        _productAttributeService = productAttributeService;
        _productService = productService;
        _campaignProductMappingRepository = campaignProductMappingRepository;
    }

    [AuthorizeAdmin]
    public IActionResult Index()
    {
        return RedirectToAction("List");
    }

    [AuthorizeAdmin]
    public IActionResult List()
    {
        var model = new CampaignSearchModel();
        model.SetGridPageSize();

        return View("~/Plugins/NopStation.Widgets.SalesCampaigns/Views/Campaign/List.cshtml", model);
    }

    [HttpPost]
    [AuthorizeAdmin]
    public async Task<IActionResult> List(CampaignSearchModel searchModel)
    {
        var campaigns = await _campaignService.GetAllCampaignsAsync(
            pageIndex: searchModel.Page - 1,
            pageSize: searchModel.PageSize);

        var model = await new CampaignListModel().PrepareToGridAsync(searchModel, campaigns, () =>
        {
            return campaigns.SelectAwait(async campaign =>
            {
                var campaignModel = campaign.ToModel<CampaignModel>();
                return await Task.FromResult(campaignModel);
            });
        });

        return Json(model);
    }

    [AuthorizeAdmin]
    public async Task<IActionResult> Create()
    {
        await EnsureCampaignResourcesAsync();

        var model = new CampaignModel
        {
            Enabled = true,
            DisplayOrder = 1,
            ShowCountdownTimer = true
        };

        await PrepareCampaignModelAsync(model);

        return View("~/Plugins/NopStation.Widgets.SalesCampaigns/Views/Campaign/Create.cshtml", model);
    }

    [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
    [AuthorizeAdmin]
    public async Task<IActionResult> Create(CampaignModel model, bool continueEditing)
    {
        var existingCampaign = await _campaignService.GetCampaignByNameAsync(model.Name);
        if (existingCampaign != null)
        {
            ModelState.AddModelError(nameof(model.Name),
                await _localizationService.GetResourceAsync("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.Name.Unique"));
        }

        NormalizeTimeMinutes(model);

        if (ModelState.IsValid)
        {
            var campaign = model.ToEntity<Campaign>();
            campaign.WidgetZones = NormalizeWidgetZones(model.SelectedWidgetZones);
            campaign.ScheduleDays = SerializeScheduleDays(model.SelectedScheduleDays, campaign.SchedulePattern);
            campaign.StartDateUtc = ConvertToUtcTime(model.StartDateUtc);
            campaign.EndDateUtc = ConvertToUtcTime(model.EndDateUtc);
            campaign.CreatedOnUtc = DateTime.UtcNow;
            campaign.UpdatedOnUtc = DateTime.UtcNow;

            await _campaignService.InsertCampaignAsync(campaign);

            if (campaign.SalesCategoryId > 0)
                await _pluginIntegrationService.IntegrateWithMegaMenuAsync(campaign.SalesCategoryId);

            await _pluginIntegrationService.IntegrateWithAjaxFiltersAsync();
            await _pluginIntegrationService.IntegrateWithProductRibbonsAsync();

            _notificationService.SuccessNotification(
                await _localizationService.GetResourceAsync("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Added"));

            if (!continueEditing)
                return RedirectToAction("List");

            return RedirectToAction("Edit", new { id = campaign.Id });
        }

        await PrepareCampaignModelAsync(model);

        return View("~/Plugins/NopStation.Widgets.SalesCampaigns/Views/Campaign/Create.cshtml", model);
    }

    [AuthorizeAdmin]
    public async Task<IActionResult> Edit(int id)
    {
        await EnsureCampaignResourcesAsync();

        var campaign = await _campaignService.GetCampaignByIdAsync(id);
        if (campaign == null)
            return RedirectToAction("List");

        var model = campaign.ToModel<CampaignModel>();
        model.StartDateUtc = ConvertToStoreTime(campaign.StartDateUtc);
        model.EndDateUtc = ConvertToStoreTime(campaign.EndDateUtc);
        if (!string.IsNullOrEmpty(campaign.WidgetZones))
            model.SelectedWidgetZones = campaign.WidgetZones
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(zone => zone.Trim())
                .Where(zone => !string.IsNullOrWhiteSpace(zone))
                .ToList();
        model.SelectedScheduleDays = ParseScheduleDays(campaign.ScheduleDays);

        await EnsureCampaignResourcesAsync();
        await EnsureCampaignResourcesAsync();
        await PrepareCampaignModelAsync(model);

        return View("~/Plugins/NopStation.Widgets.SalesCampaigns/Views/Campaign/Edit.cshtml", model);
    }

    [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
    [AuthorizeAdmin]
    public async Task<IActionResult> Edit(CampaignModel model, bool continueEditing)
    {
        var campaign = await _campaignService.GetCampaignByIdAsync(model.Id);
        if (campaign == null)
            return RedirectToAction("List");

        var existingCampaign = await _campaignService.GetCampaignByNameAsync(model.Name);
        if (existingCampaign != null && existingCampaign.Id != campaign.Id)
        {
            ModelState.AddModelError(nameof(model.Name),
                await _localizationService.GetResourceAsync("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.Name.Unique"));
        }

        NormalizeTimeMinutes(model);

        if (ModelState.IsValid)
        {
            campaign = model.ToEntity(campaign);
            campaign.WidgetZones = NormalizeWidgetZones(model.SelectedWidgetZones);
            campaign.ScheduleDays = SerializeScheduleDays(model.SelectedScheduleDays, campaign.SchedulePattern);
            campaign.StartDateUtc = ConvertToUtcTime(model.StartDateUtc);
            campaign.EndDateUtc = ConvertToUtcTime(model.EndDateUtc);
            campaign.UpdatedOnUtc = DateTime.UtcNow;

            await _campaignService.UpdateCampaignAsync(campaign);

            if (campaign.SalesCategoryId > 0)
                await _pluginIntegrationService.IntegrateWithMegaMenuAsync(campaign.SalesCategoryId);

            await _pluginIntegrationService.IntegrateWithAjaxFiltersAsync();
            await _pluginIntegrationService.IntegrateWithProductRibbonsAsync();

            await _campaignProductSyncService.SyncCampaignAsync(campaign);

            _notificationService.SuccessNotification(
                await _localizationService.GetResourceAsync("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Updated"));

            if (!continueEditing)
                return RedirectToAction("List");

            return RedirectToAction("Edit", new { id = campaign.Id });
        }

        await PrepareCampaignModelAsync(model);

        return View("~/Plugins/NopStation.Widgets.SalesCampaigns/Views/Campaign/Edit.cshtml", model);
    }

    [HttpPost]
    [AuthorizeAdmin]
    public async Task<IActionResult> Sync(int id, string returnUrl = null)
    {
        var campaign = await _campaignService.GetCampaignByIdAsync(id);
        if (campaign == null)
            return RedirectToAction("List");

        await _campaignProductSyncService.SyncCampaignAsync(campaign);

        _notificationService.SuccessNotification(
            await _localizationService.GetResourceAsync("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Updated"));

        if (!string.IsNullOrWhiteSpace(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction("Edit", new { id });
    }

    [HttpPost]
    [AuthorizeAdmin]
    public async Task<IActionResult> Delete(int id)
    {
        var campaign = await _campaignService.GetCampaignByIdAsync(id);
        if (campaign == null)
            return RedirectToAction("List");

        await _campaignProductSyncService.RollbackCampaignAsync(campaign);

        await _campaignService.DeleteCampaignAsync(campaign);

        if (campaign.SalesCategoryId > 0)
            await _pluginIntegrationService.RemoveMegaMenuIntegrationAsync(campaign.SalesCategoryId);

        _notificationService.SuccessNotification(
            await _localizationService.GetResourceAsync("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Deleted"));

            return RedirectToAction("List");
        }

        #region Bulk Operations

        [HttpPost]
        [AuthorizeAdmin]
        public async Task<IActionResult> BulkEnable(ICollection<int> selectedIds)
        {
            if (selectedIds == null || !selectedIds.Any())
            {
                _notificationService.ErrorNotification(
                    await _localizationService.GetResourceAsync("Admin.Common.NoRecordsSelected"));
                return RedirectToAction("List");
            }

            foreach (var id in selectedIds)
            {
                var campaign = await _campaignService.GetCampaignByIdAsync(id);
                if (campaign != null)
                {
                    campaign.Enabled = true;
                    campaign.UpdatedOnUtc = DateTime.UtcNow;
                    await _campaignService.UpdateCampaignAsync(campaign);
                }
            }

            _notificationService.SuccessNotification(
                await _localizationService.GetResourceAsync("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.BulkEnabled"));

            return RedirectToAction("List");
        }

        [HttpPost]
        [AuthorizeAdmin]
        public async Task<IActionResult> BulkDisable(ICollection<int> selectedIds)
        {
            if (selectedIds == null || !selectedIds.Any())
            {
                _notificationService.ErrorNotification(
                    await _localizationService.GetResourceAsync("Admin.Common.NoRecordsSelected"));
                return RedirectToAction("List");
            }

            foreach (var id in selectedIds)
            {
                var campaign = await _campaignService.GetCampaignByIdAsync(id);
                if (campaign != null)
                {
                    campaign.Enabled = false;
                    campaign.UpdatedOnUtc = DateTime.UtcNow;
                    await _campaignService.UpdateCampaignAsync(campaign);
                }
            }

            _notificationService.SuccessNotification(
                await _localizationService.GetResourceAsync("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.BulkDisabled"));

            return RedirectToAction("List");
        }

        [HttpPost]
        [AuthorizeAdmin]
        public async Task<IActionResult> BulkDelete(ICollection<int> selectedIds)
        {
            if (selectedIds == null || !selectedIds.Any())
            {
                _notificationService.ErrorNotification(
                    await _localizationService.GetResourceAsync("Admin.Common.NoRecordsSelected"));
                return RedirectToAction("List");
            }

            foreach (var id in selectedIds)
            {
                var campaign = await _campaignService.GetCampaignByIdAsync(id);
                if (campaign != null)
                {
                    await _campaignService.DeleteCampaignAsync(campaign);
                }
            }

            _notificationService.SuccessNotification(
                await _localizationService.GetResourceAsync("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.BulkDeleted"));

            return RedirectToAction("List");
        }

        #endregion

        #region Preview & Statistics

        [AuthorizeAdmin]
        public async Task<IActionResult> Preview(int id)
        {
            var campaign = await _campaignService.GetCampaignByIdAsync(id);
            if (campaign == null)
                return RedirectToAction("List");

            var statistics = await _campaignPreviewService.GetCampaignStatisticsAsync(id);
            var previews = await _campaignPreviewService.PreviewCampaignPricesAsync(id, 0, 20);

            var model = new CampaignPreviewModel
            {
                CampaignId = id,
                CampaignName = campaign.Name,
                TotalEligibleProducts = statistics.TotalEligibleProducts,
                CurrentlyActiveProducts = statistics.CurrentlyActiveProducts,
                TotalDiscountAmount = statistics.TotalDiscountAmount,
                AverageDiscountPercentage = statistics.AverageDiscountPercentage,
                Products = previews.Select(p => new CampaignPreviewModel.ProductPreview
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Sku = p.Sku,
                    OriginalPrice = p.OriginalPrice,
                    CampaignPrice = p.CampaignPrice,
                    DiscountAmount = p.DiscountAmount,
                    DiscountPercentage = p.DiscountPercentage,
                    IsActive = p.IsActive
                }).ToList()
            };

            return View("~/Plugins/NopStation.Widgets.SalesCampaigns/Views/Campaign/Preview.cshtml", model);
        }

        [HttpPost]
        [AuthorizeAdmin]
        public async Task<IActionResult> GetStatistics(int id)
        {
            var statistics = await _campaignPreviewService.GetCampaignStatisticsAsync(id);

            return Json(new
            {
                success = true,
                totalEligibleProducts = statistics.TotalEligibleProducts,
                currentlyActiveProducts = statistics.CurrentlyActiveProducts,
                totalDiscountAmount = statistics.TotalDiscountAmount,
                averageDiscountPercentage = statistics.AverageDiscountPercentage
            });
        }

        #endregion

        #region Export

        [HttpPost]
        [AuthorizeAdmin]
        public async Task<IActionResult> ExportCampaignReport(int id)
        {
            var campaign = await _campaignService.GetCampaignByIdAsync(id);
            if (campaign == null)
                return RedirectToAction("List");

            var statistics = await _campaignPreviewService.GetCampaignStatisticsAsync(id);
            var previews = await _campaignPreviewService.PreviewCampaignPricesAsync(id, 0, int.MaxValue);

            var csv = new StringBuilder();
            csv.AppendLine("Campaign Report");
            csv.AppendLine($"Campaign Name,{campaign.Name}");
            csv.AppendLine($"Campaign ID,{campaign.Id}");
            csv.AppendLine($"Enabled,{campaign.Enabled}");
            csv.AppendLine($"Start Date,{campaign.StartDateUtc:yyyy-MM-dd HH:mm:ss} UTC");
            csv.AppendLine($"End Date,{(campaign.EndDateUtc.HasValue ? campaign.EndDateUtc.Value.ToString("yyyy-MM-dd HH:mm:ss") + " UTC" : "No end date")}");
            csv.AppendLine($"Discount Type,{campaign.DiscountType}");
            csv.AppendLine($"Discount Value,{campaign.DiscountValue}");
            csv.AppendLine();
            csv.AppendLine("Statistics");
            csv.AppendLine($"Total Eligible Products,{statistics.TotalEligibleProducts}");
            csv.AppendLine($"Currently Active Products,{statistics.CurrentlyActiveProducts}");
            csv.AppendLine($"Total Discount Amount,{statistics.TotalDiscountAmount:C}");
            csv.AppendLine($"Average Discount Percentage,{statistics.AverageDiscountPercentage:F2}%");
            csv.AppendLine();
            csv.AppendLine("Product Details");
            csv.AppendLine("Product ID,Product Name,SKU,Original Price,Campaign Price,Discount Amount,Discount %,Is Active");

            foreach (var preview in previews)
            {
                csv.AppendLine($"{preview.ProductId},\"{preview.ProductName}\",{preview.Sku},{preview.OriginalPrice:F2},{preview.CampaignPrice:F2},{preview.DiscountAmount:F2},{preview.DiscountPercentage:F2},{preview.IsActive}");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            var fileName = $"campaign_{campaign.Id}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv";

            return File(bytes, "text/csv", fileName);
        }

        #endregion

        #region Conditions & Overrides

        [AuthorizeAdmin]
    public async Task<IActionResult> Conditions(int campaignId, int? conditionId = null, int? groupId = null)
    {
        await EnsureCampaignResourcesAsync();

        var campaign = await _campaignService.GetCampaignByIdAsync(campaignId);
        if (campaign == null)
            return RedirectToAction("List");

            var model = await BuildConditionsModelAsync(campaign);
            if (conditionId.HasValue)
            {
                var condition = await _campaignService.GetCampaignConditionByIdAsync(conditionId.Value);
                if (condition != null && condition.CampaignId == campaignId)
                {
                    model.Condition = new CampaignConditionModel
                    {
                        Id = condition.Id,
                        CampaignId = campaignId,
                        GroupId = condition.GroupId,
                        ConditionTypeId = condition.ConditionTypeId,
                        CategoryId = condition.CategoryId,
                        ManufacturerId = condition.ManufacturerId,
                        ProductAttributeId = condition.ProductAttributeId,
                        ProductAttributeValue = condition.ProductAttributeValue,
                        StockComparisonOperator = condition.StockComparisonOperator,
                        StockQuantityValue = condition.StockQuantityValue,
                        ProductTypeId = condition.ProductTypeId,
                        Active = condition.Active
                    };

                    await PrepareConditionModelAsync(model.Condition);
                }
            }
            else if (groupId.HasValue && groupId.Value > 0)
            {
                model.Condition.GroupId = groupId.Value;
            }
            return View("~/Plugins/NopStation.Widgets.SalesCampaigns/Views/Campaign/Conditions.cshtml", model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        [AuthorizeAdmin]
        public async Task<IActionResult> SaveCondition([Bind(Prefix = "Condition")] CampaignConditionModel model, bool continueEditing)
        {
            var campaign = await _campaignService.GetCampaignByIdAsync(model.CampaignId);
            if (campaign == null)
                return RedirectToAction("List");

            if (model.GroupId <= 0)
                ModelState.AddModelError(nameof(model.GroupId), await _localizationService.GetResourceAsync("Admin.Common.Required"));

            if (model.ConditionTypeId <= 0)
                ModelState.AddModelError(nameof(model.ConditionTypeId), await _localizationService.GetResourceAsync("Admin.Common.Required"));

            var requiredMessage = await _localizationService.GetResourceAsync("Admin.Common.Required");
            var conditionType = (ConditionType)model.ConditionTypeId;
            switch (conditionType)
            {
                case ConditionType.Category:
                    if (!model.CategoryId.HasValue || model.CategoryId.Value <= 0)
                        ModelState.AddModelError(nameof(model.CategoryId), requiredMessage);
                    break;
                case ConditionType.Manufacturer:
                    if (!model.ManufacturerId.HasValue || model.ManufacturerId.Value <= 0)
                        ModelState.AddModelError(nameof(model.ManufacturerId), requiredMessage);
                    break;
                case ConditionType.ProductAttribute:
                    if (!model.ProductAttributeId.HasValue || model.ProductAttributeId.Value <= 0)
                        ModelState.AddModelError(nameof(model.ProductAttributeId), requiredMessage);
                    break;
                case ConditionType.StockQuantity:
                    if (!model.StockComparisonOperator.HasValue)
                        ModelState.AddModelError(nameof(model.StockComparisonOperator), requiredMessage);
                    if (!model.StockQuantityValue.HasValue)
                        ModelState.AddModelError(nameof(model.StockQuantityValue), requiredMessage);
                    break;
                case ConditionType.ProductType:
                    if (!model.ProductTypeId.HasValue || model.ProductTypeId.Value <= 0)
                        ModelState.AddModelError(nameof(model.ProductTypeId), requiredMessage);
                    break;
            }

            if (ModelState.IsValid)
            {
                CampaignCondition condition;
                if (model.Id > 0)
                {
                    condition = await _campaignService.GetCampaignConditionByIdAsync(model.Id);
                    if (condition == null)
                        return RedirectToAction("Conditions", new { campaignId = model.CampaignId });
                }
                else
                {
                    condition = new CampaignCondition();
                }

                condition.CampaignId = model.CampaignId;
                condition.GroupId = model.GroupId;
                condition.ConditionTypeId = model.ConditionTypeId;
                condition.Active = model.Active;

                switch (conditionType)
                {
                    case ConditionType.Category:
                        condition.CategoryId = model.CategoryId;
                        condition.ManufacturerId = null;
                        condition.ProductAttributeId = null;
                        condition.ProductAttributeValue = null;
                        condition.StockComparisonOperator = null;
                        condition.StockQuantityValue = null;
                        condition.ProductTypeId = null;
                        break;
                    case ConditionType.Manufacturer:
                        condition.CategoryId = null;
                        condition.ManufacturerId = model.ManufacturerId;
                        condition.ProductAttributeId = null;
                        condition.ProductAttributeValue = null;
                        condition.StockComparisonOperator = null;
                        condition.StockQuantityValue = null;
                        condition.ProductTypeId = null;
                        break;
                    case ConditionType.ProductAttribute:
                        condition.CategoryId = null;
                        condition.ManufacturerId = null;
                        condition.ProductAttributeId = model.ProductAttributeId;
                        condition.ProductAttributeValue = model.ProductAttributeValue;
                        condition.StockComparisonOperator = null;
                        condition.StockQuantityValue = null;
                        condition.ProductTypeId = null;
                        break;
                    case ConditionType.StockQuantity:
                        condition.CategoryId = null;
                        condition.ManufacturerId = null;
                        condition.ProductAttributeId = null;
                        condition.ProductAttributeValue = null;
                        condition.StockComparisonOperator = model.StockComparisonOperator;
                        condition.StockQuantityValue = model.StockQuantityValue;
                        condition.ProductTypeId = null;
                        break;
                    case ConditionType.ProductType:
                        condition.CategoryId = null;
                        condition.ManufacturerId = null;
                        condition.ProductAttributeId = null;
                        condition.ProductAttributeValue = null;
                        condition.StockComparisonOperator = null;
                        condition.StockQuantityValue = null;
                        condition.ProductTypeId = model.ProductTypeId;
                        break;
                }

                if (model.Id > 0)
                {
                    await _campaignService.UpdateCampaignConditionAsync(condition);
                    _notificationService.SuccessNotification(
                        await _localizationService.GetResourceAsync("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Conditions.Updated"));
                }
                else
                {
                    await _campaignService.InsertCampaignConditionAsync(condition);
                    _notificationService.SuccessNotification(
                        await _localizationService.GetResourceAsync("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Conditions.Added"));
                }

                await _campaignProductSyncService.SyncCampaignAsync(campaign);

                if (continueEditing)
                    return RedirectToAction("Conditions", new { campaignId = model.CampaignId, groupId = model.GroupId });

                return RedirectToAction("Conditions", new { campaignId = model.CampaignId });
            }

            var conditionsModel = await BuildConditionsModelAsync(campaign);
            conditionsModel.Condition = model;
            await PrepareConditionModelAsync(conditionsModel.Condition);

            return View("~/Plugins/NopStation.Widgets.SalesCampaigns/Views/Campaign/Conditions.cshtml", conditionsModel);
        }

        [HttpPost]
        [AuthorizeAdmin]
        public async Task<IActionResult> DeleteCondition(int id, int campaignId)
        {
            var condition = await _campaignService.GetCampaignConditionByIdAsync(id);
            if (condition != null)
            {
                await _campaignService.DeleteCampaignConditionAsync(condition);
                _notificationService.SuccessNotification(
                    await _localizationService.GetResourceAsync("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Conditions.Deleted"));
            }

            var campaign = await _campaignService.GetCampaignByIdAsync(campaignId);
            if (campaign != null)
                await _campaignProductSyncService.SyncCampaignAsync(campaign);

            return RedirectToAction("Conditions", new { campaignId });
        }

        [AuthorizeAdmin]
    public async Task<IActionResult> Overrides(int campaignId, int searchCategoryId = 0, string searchTerm = null)
    {
        await EnsureCampaignResourcesAsync();

        var campaign = await _campaignService.GetCampaignByIdAsync(campaignId);
        if (campaign == null)
            return RedirectToAction("List");

            var model = new CampaignOverridesModel
            {
                CampaignId = campaign.Id,
                CampaignName = campaign.Name,
                SearchCategoryId = searchCategoryId,
                SearchTerm = searchTerm
            };

            await PrepareOverrideModelAsync(model);
            model.Overrides = await BuildOverrideListAsync(campaign.Id);

            return View("~/Plugins/NopStation.Widgets.SalesCampaigns/Views/Campaign/Overrides.cshtml", model);
        }

        [HttpPost]
        [AuthorizeAdmin]
        public async Task<IActionResult> AddOverride(CampaignOverridesModel model)
        {
            var campaign = await _campaignService.GetCampaignByIdAsync(model.CampaignId);
            if (campaign == null)
                return RedirectToAction("List");

            if (model.SelectedProductIds == null || !model.SelectedProductIds.Any())
            {
                _notificationService.ErrorNotification(
                    await _localizationService.GetResourceAsync("Admin.Common.NoRecordsSelected"));
                return RedirectToAction("Overrides", new { campaignId = model.CampaignId, searchCategoryId = model.SearchCategoryId, searchTerm = model.SearchTerm });
            }

            foreach (var productId in model.SelectedProductIds.Distinct())
            {
                var existing = await _campaignService.GetCampaignProductOverrideAsync(model.CampaignId, productId);
                if (existing != null)
                {
                    existing.IsIncluded = model.AddAsIncluded;
                    await _campaignService.UpdateCampaignProductOverrideAsync(existing);
                }
                else
                {
                    await _campaignService.InsertCampaignProductOverrideAsync(new CampaignProductOverride
                    {
                        CampaignId = model.CampaignId,
                        ProductId = productId,
                        IsIncluded = model.AddAsIncluded
                    });
                }
            }

            _notificationService.SuccessNotification(
                await _localizationService.GetResourceAsync("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Overrides.Added"));

            await _campaignProductSyncService.SyncCampaignAsync(campaign);

            return RedirectToAction("Overrides", new { campaignId = model.CampaignId, searchCategoryId = model.SearchCategoryId, searchTerm = model.SearchTerm });
        }

        [HttpPost]
        [AuthorizeAdmin]
        public async Task<IActionResult> UpdateOverride(int id, int campaignId, bool isIncluded)
        {
            var overrideItem = await _campaignService.GetCampaignProductOverrideByIdAsync(id);
            if (overrideItem != null)
            {
                overrideItem.IsIncluded = isIncluded;
                await _campaignService.UpdateCampaignProductOverrideAsync(overrideItem);
                _notificationService.SuccessNotification(
                    await _localizationService.GetResourceAsync("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Overrides.Updated"));
            }

            var campaign = await _campaignService.GetCampaignByIdAsync(campaignId);
            if (campaign != null)
                await _campaignProductSyncService.SyncCampaignAsync(campaign);

            return RedirectToAction("Overrides", new { campaignId });
        }

        [HttpPost]
        [AuthorizeAdmin]
        public async Task<IActionResult> DeleteOverride(int id, int campaignId)
        {
            var overrideItem = await _campaignService.GetCampaignProductOverrideByIdAsync(id);
            if (overrideItem != null)
            {
                await _campaignService.DeleteCampaignProductOverrideAsync(overrideItem);
                _notificationService.SuccessNotification(
                    await _localizationService.GetResourceAsync("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Overrides.Deleted"));
            }

            var campaign = await _campaignService.GetCampaignByIdAsync(campaignId);
            if (campaign != null)
                await _campaignProductSyncService.SyncCampaignAsync(campaign);

            return RedirectToAction("Overrides", new { campaignId });
        }

        private async Task<CampaignConditionsModel> BuildConditionsModelAsync(Campaign campaign)
        {
            var conditions = await _campaignService.GetCampaignConditionsByCampaignIdAsync(campaign.Id);
            var model = new CampaignConditionsModel
            {
                CampaignId = campaign.Id,
                CampaignName = campaign.Name
            };

            foreach (var condition in conditions)
            {
                var conditionModel = new CampaignConditionModel
                {
                    Id = condition.Id,
                    CampaignId = campaign.Id,
                    GroupId = condition.GroupId,
                    ConditionTypeId = condition.ConditionTypeId,
                    CategoryId = condition.CategoryId,
                    ManufacturerId = condition.ManufacturerId,
                    ProductAttributeId = condition.ProductAttributeId,
                    ProductAttributeValue = condition.ProductAttributeValue,
                    StockComparisonOperator = condition.StockComparisonOperator,
                    StockQuantityValue = condition.StockQuantityValue,
                    ProductTypeId = condition.ProductTypeId,
                    Active = condition.Active,
                    ConditionTypeName = condition.ConditionType.ToString(),
                    ComparisonOperatorName = condition.ComparisonOperator.ToString(),
                    ProductTypeName = condition.ProductTypeId.HasValue
                        ? ((ProductType)condition.ProductTypeId.Value).ToString()
                        : string.Empty
                };

                if (condition.CategoryId.HasValue)
                {
                    var category = await _categoryService.GetCategoryByIdAsync(condition.CategoryId.Value);
                    conditionModel.CategoryName = category?.Name;
                }

                if (condition.ManufacturerId.HasValue)
                {
                    var manufacturer = await _manufacturerService.GetManufacturerByIdAsync(condition.ManufacturerId.Value);
                    conditionModel.ManufacturerName = manufacturer?.Name;
                }

                if (condition.ProductAttributeId.HasValue)
                {
                    var attribute = await _productAttributeService.GetProductAttributeByIdAsync(condition.ProductAttributeId.Value);
                    conditionModel.ProductAttributeName = attribute?.Name;
                }

                model.Conditions.Add(conditionModel);
            }

            await PrepareConditionModelAsync(model.Condition);
            model.Condition.CampaignId = campaign.Id;
            model.Condition.GroupId = 1;
            model.Condition.Active = true;

            return model;
        }

        private async Task PrepareConditionModelAsync(CampaignConditionModel model)
        {
            var noneText = await GetResourceWithFallbackAsync("Admin.Common.None", "None");

            model.AvailableConditionTypes = Enum.GetValues<ConditionType>()
                .Select(ct => new SelectListItem
                {
                    Text = ct.ToString(),
                    Value = ((int)ct).ToString()
                }).ToList();

            model.AvailableStockComparisonOperators = Enum.GetValues<ComparisonOperator>()
                .Select(op => new SelectListItem
                {
                    Text = op.ToString(),
                    Value = ((int)op).ToString()
                }).ToList();
            model.AvailableStockComparisonOperators.Insert(0, new SelectListItem
            {
                Text = noneText,
                Value = string.Empty
            });

            model.AvailableProductTypes = Enum.GetValues<ProductType>()
                .Select(pt => new SelectListItem
                {
                    Text = pt.ToString(),
                    Value = ((int)pt).ToString()
                }).ToList();
            model.AvailableProductTypes.Insert(0, new SelectListItem
            {
                Text = noneText,
                Value = string.Empty
            });

            var categories = await _categoryService.GetAllCategoriesAsync(showHidden: true);
            model.AvailableCategories = categories.Select(c => new SelectListItem
            {
                Text = c.Name,
                Value = c.Id.ToString()
            }).ToList();
            model.AvailableCategories.Insert(0, new SelectListItem
            {
                Text = noneText,
                Value = string.Empty
            });

            var manufacturers = await _manufacturerService.GetAllManufacturersAsync(showHidden: true);
            model.AvailableManufacturers = manufacturers.Select(m => new SelectListItem
            {
                Text = m.Name,
                Value = m.Id.ToString()
            }).ToList();
            model.AvailableManufacturers.Insert(0, new SelectListItem
            {
                Text = noneText,
                Value = string.Empty
            });

            var attributes = await _productAttributeService.GetAllProductAttributesAsync();
            model.AvailableProductAttributes = attributes.Select(a => new SelectListItem
            {
                Text = a.Name,
                Value = a.Id.ToString()
            }).ToList();
            model.AvailableProductAttributes.Insert(0, new SelectListItem
            {
                Text = noneText,
                Value = string.Empty
            });
        }

        private async Task<IList<CampaignProductOverrideModel>> BuildOverrideListAsync(int campaignId)
        {
            var overrides = await _campaignService.GetCampaignProductOverridesByCampaignIdAsync(campaignId);
            var productIds = overrides.Select(o => o.ProductId).Distinct().ToArray();
            var products = await _productService.GetProductsByIdsAsync(productIds);
            var productLookup = products.ToDictionary(p => p.Id, p => p);

            return overrides.Select(o =>
            {
                productLookup.TryGetValue(o.ProductId, out var product);
                return new CampaignProductOverrideModel
                {
                    Id = o.Id,
                    CampaignId = o.CampaignId,
                    ProductId = o.ProductId,
                    ProductName = product?.Name ?? $"#{o.ProductId}",
                    IsIncluded = o.IsIncluded
                };
            }).ToList();
        }

        private async Task PrepareOverrideModelAsync(CampaignOverridesModel model)
        {
            var allText = await GetResourceWithFallbackAsync("Admin.Common.All", "All");

            var categories = await _categoryService.GetAllCategoriesAsync(showHidden: true);
            model.AvailableCategories = categories.Select(c => new SelectListItem
            {
                Text = c.Name,
                Value = c.Id.ToString(),
                Selected = c.Id == model.SearchCategoryId
            }).ToList();
            model.AvailableCategories.Insert(0, new SelectListItem
            {
                Text = allText,
                Value = "0",
                Selected = model.SearchCategoryId == 0
            });

            IList<int> categoryIds = null;
            if (model.SearchCategoryId > 0)
                categoryIds = new List<int> { model.SearchCategoryId };

            var products = await _productService.SearchProductsAsync(
                pageIndex: 0,
                pageSize: 50,
                categoryIds: categoryIds,
                keywords: model.SearchTerm,
                showHidden: true);

            model.AvailableProducts = products.Select(p => new CampaignOverrideProductModel
            {
                Id = p.Id,
                Name = p.Name,
                Sku = p.Sku
            }).ToList();
        }

        private async Task SyncCampaignProductsAsync(Campaign campaign)
        {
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

        private async Task ApplyCampaignPriceAsync(Campaign campaign, int productId)
        {
            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null)
                return;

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

        private async Task RestoreProductPriceAsync(CampaignProductMapping mapping)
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

        #endregion

        private DateTime? ConvertToStoreTime(DateTime? utcDate)
        {
            if (!utcDate.HasValue)
                return null;

            return _dateTimeHelper.ConvertToUserTime(utcDate.Value, TimeZoneInfo.Utc, _dateTimeHelper.DefaultStoreTimeZone);
        }

        private DateTime? ConvertToUtcTime(DateTime? storeDate)
        {
            if (!storeDate.HasValue)
                return null;

            return _dateTimeHelper.ConvertToUtcTime(storeDate.Value, _dateTimeHelper.DefaultStoreTimeZone);
        }

        private static IList<int> ParseScheduleDays(string scheduleDays)
        {
            if (string.IsNullOrWhiteSpace(scheduleDays))
                return new List<int>();

            return scheduleDays
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(value => int.TryParse(value.Trim(), out var day) ? day : -1)
                .Where(day => day >= 0 && day <= 6)
                .Distinct()
                .OrderBy(day => day)
                .ToList();
        }

        private static string SerializeScheduleDays(IList<int> days, SchedulePattern pattern)
        {
            if (pattern != SchedulePattern.Weekly && pattern != SchedulePattern.SpecificDays)
                return null;

            if (days == null || days.Count == 0)
                return null;

            var normalized = days
                .Where(day => day >= 0 && day <= 6)
                .Distinct()
                .OrderBy(day => day)
                .ToList();

            return normalized.Count == 0 ? null : string.Join(",", normalized);
        }

        private static string NormalizeWidgetZones(IList<string> widgetZones)
        {
            if (widgetZones == null || widgetZones.Count == 0)
                return null;

            var normalized = widgetZones
                .Where(zone => !string.IsNullOrWhiteSpace(zone))
                .Select(zone => zone.Trim())
                .Where(zone => !string.IsNullOrWhiteSpace(zone))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            return normalized.Count == 0 ? null : string.Join(",", normalized);
        }

        private async Task<string> GetResourceWithFallbackAsync(string resourceKey, string fallback)
        {
            var value = await _localizationService.GetResourceAsync(resourceKey);
            if (string.IsNullOrWhiteSpace(value) || value.Equals(resourceKey, StringComparison.OrdinalIgnoreCase))
                return fallback;

            return value;
        }

        private void NormalizeTimeMinutes(CampaignModel model)
        {
            NormalizeTimeMinutesField(nameof(model.FromTimeMinutes), value => model.FromTimeMinutes = value);
            NormalizeTimeMinutesField(nameof(model.ToTimeMinutes), value => model.ToTimeMinutes = value);
        }

        private void NormalizeTimeMinutesField(string fieldName, Action<int?> setter)
        {
            if (!Request.HasFormContentType)
                return;

            var rawValue = Request.Form[fieldName].ToString();
            if (string.IsNullOrWhiteSpace(rawValue))
                return;

            if (TryParseTimeMinutes(rawValue, out var minutes))
            {
                setter(minutes);
                ModelState.Remove(fieldName);
            }
        }

        private static bool TryParseTimeMinutes(string rawValue, out int minutes)
        {
            minutes = 0;
            if (string.IsNullOrWhiteSpace(rawValue))
                return false;

            rawValue = rawValue.Trim();

            if (rawValue.Contains('.') || rawValue.Contains(','))
            {
                var separator = rawValue.Contains('.') ? '.' : ',';
                var parts = rawValue.Split(separator, 2);
                if (parts.Length == 2
                    && int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var hours)
                    && int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var mins))
                {
                    if (mins >= 0 && mins < 60)
                    {
                        minutes = hours * 60 + mins;
                        return minutes >= 0 && minutes < 1440;
                    }
                }
            }

            if (rawValue.IndexOf("AM", StringComparison.OrdinalIgnoreCase) >= 0 ||
                rawValue.IndexOf("PM", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                if (DateTime.TryParse(rawValue, CultureInfo.CurrentCulture, DateTimeStyles.NoCurrentDateDefault, out var dateTime) ||
                    DateTime.TryParse(rawValue, CultureInfo.InvariantCulture, DateTimeStyles.NoCurrentDateDefault, out dateTime))
                {
                    minutes = dateTime.Hour * 60 + dateTime.Minute;
                    return minutes >= 0 && minutes < 1440;
                }
            }

            if (TimeSpan.TryParse(rawValue, CultureInfo.CurrentCulture, out var timeSpan) ||
                TimeSpan.TryParse(rawValue, CultureInfo.InvariantCulture, out timeSpan))
            {
                minutes = (int)timeSpan.TotalMinutes;
                return minutes >= 0 && minutes < 1440;
            }

            if (decimal.TryParse(rawValue, NumberStyles.Number, CultureInfo.CurrentCulture, out var number) ||
                decimal.TryParse(rawValue, NumberStyles.Number, CultureInfo.InvariantCulture, out number))
            {
                if (number <= 24)
                    minutes = (int)Math.Round(number * 60m);
                else
                    minutes = (int)Math.Round(number);

                return minutes >= 0 && minutes < 1440;
            }

            return false;
        }

        private Task EnsureCampaignResourcesAsync()
        {
            var resources = new Dictionary<string, string>
            {
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Conditions"] = "Conditions",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Conditions.List"] = "Condition List",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Conditions.Edit"] = "Add or Update Condition",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionGroup"] = "Condition Group",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionType"] = "Condition Type",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionCategory"] = "Category",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionManufacturer"] = "Manufacturer",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionProductAttribute"] = "Product Attribute",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionProductAttributeValue"] = "Attribute Value",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionStockOperator"] = "Stock Comparison",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionStockQuantity"] = "Stock Quantity",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionProductType"] = "Product Type",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionActive"] = "Active",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionDetails"] = "Details",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ScheduleDays"] = "Days of Week",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.FromTimeMinutes"] = "From Time",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ToTimeMinutes"] = "To Time",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Overrides"] = "Product Overrides",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Overrides.Search"] = "Search Products",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Overrides.Add"] = "Add Overrides",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Overrides.List"] = "Override List",
                ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.BackToEdit"] = "back to campaign"
            };

            return _localizationService.AddOrUpdateLocaleResourceAsync(resources);
        }

                    private Task PrepareCampaignModelAsync(CampaignModel model)
                {
                    var categories = _categoryService.GetAllCategoriesAsync(showHidden: true).Result;
                    model.AvailableCategories = categories.Select(c => new SelectListItem
                    {
                        Text = c.Name,
                        Value = c.Id.ToString()
                    }).ToList();

                    model.AvailableDiscountTypes = Enum.GetValues<DiscountType>()
                        .Select(dt => new SelectListItem
                        {
                            Text = dt.ToString(),
                            Value = ((int)dt).ToString()
                        }).ToList();

                    model.AvailableSchedulePatterns = Enum.GetValues<SchedulePattern>()
                        .Select(sp => new SelectListItem
                        {
                            Text = sp.ToString(),
                            Value = ((int)sp).ToString()
                        }).ToList();

                    var selectedDays = model.SelectedScheduleDays ?? new List<int>();
                    model.AvailableScheduleDays = new List<SelectListItem>
                    {
                        new() { Text = "Sunday", Value = "0", Selected = selectedDays.Contains(0) },
                        new() { Text = "Monday", Value = "1", Selected = selectedDays.Contains(1) },
                        new() { Text = "Tuesday", Value = "2", Selected = selectedDays.Contains(2) },
                        new() { Text = "Wednesday", Value = "3", Selected = selectedDays.Contains(3) },
                        new() { Text = "Thursday", Value = "4", Selected = selectedDays.Contains(4) },
                        new() { Text = "Friday", Value = "5", Selected = selectedDays.Contains(5) },
                        new() { Text = "Saturday", Value = "6", Selected = selectedDays.Contains(6) }
                    };

                    model.AvailableWidgetZones = new[]
                    {
                        "productdetails_top",
                        "productdetails_before_pictures",
                        "productbox_addinfo_middle",
                        "categorydetails_top",
                        "home_page_top"
                    }.Select(wz => new SelectListItem { Text = wz, Value = wz }).ToList();

                    return Task.CompletedTask;
                }
            }
