using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Domain.ScheduleTasks;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Services.ScheduleTasks;
using Nop.Web.Framework.Infrastructure;
using Nop.Web.Framework.Mvc.Routing;
using NopStation.Plugin.Widgets.SalesCampaigns.Services;

namespace NopStation.Plugin.Widgets.SalesCampaigns;

/// <summary>
/// Represents the Sales Campaigns plugin
/// </summary>
public class SalesCampaignsPlugin : BasePlugin, IWidgetPlugin
{
    private readonly ICampaignProductSyncService _campaignProductSyncService;
    private readonly ICampaignService _campaignService;
    private readonly ILocalizationService _localizationService;
    private readonly IScheduleTaskService _scheduleTaskService;
    private readonly ISettingService _settingService;
    private readonly IWebHelper _webHelper;

    public SalesCampaignsPlugin(
        ICampaignProductSyncService campaignProductSyncService,
        ICampaignService campaignService,
        ILocalizationService localizationService,
        IScheduleTaskService scheduleTaskService,
        ISettingService settingService,
        IWebHelper webHelper)
    {
        _campaignProductSyncService = campaignProductSyncService;
        _campaignService = campaignService;
        _localizationService = localizationService;
        _scheduleTaskService = scheduleTaskService;
        _settingService = settingService;
        _webHelper = webHelper;
    }

    /// <summary>
    /// Gets a configuration page URL
    /// </summary>
    public override string GetConfigurationPageUrl()
    {
        return $"{_webHelper.GetStoreLocation()}Admin/SalesCampaigns/Configure";
    }

    /// <summary>
    /// Gets widget zones where this widget should be rendered
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the widget zones
    /// </returns>
    public Task<IList<string>> GetWidgetZonesAsync()
    {
        return Task.FromResult<IList<string>>(new List<string>
        {
            PublicWidgetZones.ProductDetailsTop,
            PublicWidgetZones.ProductDetailsBeforePictures,
            PublicWidgetZones.ProductBoxAddinfoMiddle,
            PublicWidgetZones.CategoryDetailsTop,
            PublicWidgetZones.HomepageTop
        });
    }

    /// <summary>
    /// Gets a type of a view component for displaying widget
    /// </summary>
    /// <param name="widgetZone">Name of the widget zone</param>
    /// <returns>View component type</returns>
    public Type GetWidgetViewComponent(string widgetZone)
    {
        return typeof(Components.CountdownTimerViewComponent);
    }

    /// <summary>
    /// Install the plugin
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public override async Task InstallAsync()
    {
        var settings = new SalesCampaignsSettings
        {
            Enabled = true,
            ScheduledTaskFrequencyMinutes = 5,
            ShowCountdownTimer = true,
            CountdownTimerBackgroundColor = "#ff4444",
            CountdownTimerTextColor = "#ffffff",
            CountdownTimerFormat = "{days}d {hours}h {minutes}m {seconds}s",
            EnableLogging = true,
            AutoAddToMegaMenu = true,
            ShowSaleBadge = true
        };

        await _settingService.SaveSettingAsync(settings);

        await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
        {
            ["Plugins.NopStation.Widgets.SalesCampaigns.Menu.SalesCampaigns"] = "Sales Campaigns",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Menu.Configuration"] = "Configuration",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Menu.Campaigns"] = "Campaigns",

            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration"] = "Sales Campaigns Configuration",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.Enabled"] = "Enabled",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.Enabled.Hint"] = "Check to enable the Sales Campaigns plugin.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.ScheduledTaskFrequencyMinutes"] = "Scheduled Task Frequency (Minutes)",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.ScheduledTaskFrequencyMinutes.Hint"] = "The frequency in minutes for the scheduled task to apply/rollback campaign prices.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.ShowCountdownTimer"] = "Show Countdown Timer",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.ShowCountdownTimer.Hint"] = "Check to display countdown timers for active campaigns.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.CountdownTimerBackgroundColor"] = "Timer Background Color",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.CountdownTimerBackgroundColor.Hint"] = "The background color for the countdown timer (hex format).",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.CountdownTimerTextColor"] = "Timer Text Color",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.CountdownTimerTextColor.Hint"] = "The text color for the countdown timer (hex format).",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.CountdownTimerFormat"] = "Timer Format",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.CountdownTimerFormat.Hint"] = "The format for the countdown timer. Use {days}, {hours}, {minutes}, {seconds} as placeholders.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.EnableLogging"] = "Enable Logging",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.EnableLogging.Hint"] = "Check to enable logging for campaign activities.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.AutoAddToMegaMenu"] = "Auto Add to Mega Menu",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.AutoAddToMegaMenu.Hint"] = "Automatically add sale category to Mega Menu plugin.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.ShowSaleBadge"] = "Show Sale Badge",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.ShowSaleBadge.Hint"] = "Show sale badge on product ribbons plugin.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.CountdownPreview"] = "Countdown Timer Preview",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Updated"] = "Configuration updated successfully.",

            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.List"] = "Campaigns",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.List.SearchCampaignName"] = "Campaign name",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.List.SearchCampaignName.Hint"] = "Search by campaign name.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.AddNew"] = "Add new campaign",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.EditDetails"] = "Edit campaign details",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.BackToList"] = "back to campaign list",

            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.Name"] = "Name",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.Name.Hint"] = "The name of the campaign.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.Name.Required"] = "Campaign name is required.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.Enabled"] = "Enabled",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.Enabled.Hint"] = "Check to enable this campaign.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.SalesCategoryId"] = "Sales Category",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.SalesCategoryId.Hint"] = "Select the category where discounted products will be aggregated.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.DiscountType"] = "Discount Type",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.DiscountType.Hint"] = "Select the discount type (percentage or fixed amount).",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.DiscountValue"] = "Discount Value",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.DiscountValue.Hint"] = "The discount value (percentage or fixed amount).",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.CentsOverride"] = "Cents Override",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.CentsOverride.Hint"] = "Override the cents for psychological pricing (e.g., 99 for .99 pricing). Leave empty for no override.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.StartDateUtc"] = "Start Date (Store Time)",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.StartDateUtc.Hint"] = "The campaign start date and time in the default store time zone.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.EndDateUtc"] = "End Date (Store Time)",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.EndDateUtc.Hint"] = "The campaign end date and time in the default store time zone. Leave empty for no end date.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.Name.Unique"] = "A campaign with the same name already exists.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.SchedulePattern"] = "Schedule Pattern",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.SchedulePattern.Hint"] = "Select the schedule pattern for this campaign.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ScheduleDays"] = "Days of Week",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.FromTimeMinutes"] = "From Time (minutes after midnight)",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ToTimeMinutes"] = "To Time (minutes after midnight)",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.DisplayOrder"] = "Display Order",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.DisplayOrder.Hint"] = "The display order for this campaign.",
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
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.OverrideProduct"] = "Product",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.OverrideProductName"] = "Product",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.OverrideState"] = "Override State",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.OverrideCategory"] = "Category",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.OverrideSearchTerm"] = "Search",

            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Conditions"] = "Conditions",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Conditions.List"] = "Condition List",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Conditions.Edit"] = "Add or Update Condition",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Conditions.Added"] = "Condition added successfully.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Conditions.Updated"] = "Condition updated successfully.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Conditions.Deleted"] = "Condition deleted successfully.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Overrides"] = "Product Overrides",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Overrides.Search"] = "Search Products",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Overrides.Add"] = "Add Overrides",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Overrides.List"] = "Override List",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Overrides.Added"] = "Overrides added successfully.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Overrides.Updated"] = "Override updated successfully.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Overrides.Deleted"] = "Override deleted successfully.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.BackToEdit"] = "back to campaign",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Added"] = "Campaign added successfully.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Updated"] = "Campaign updated successfully.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Deleted"] = "Campaign deleted successfully.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.BulkEnabled"] = "Selected campaigns have been enabled successfully.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.BulkDisabled"] = "Selected campaigns have been disabled successfully.",
            ["Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.BulkDeleted"] = "Selected campaigns have been deleted successfully.",

            ["Enums.NopStation.Plugin.Widgets.SalesCampaigns.Domain.DiscountType.Percentage"] = "Percentage",
            ["Enums.NopStation.Plugin.Widgets.SalesCampaigns.Domain.DiscountType.FixedAmount"] = "Fixed Amount",
            ["Enums.NopStation.Plugin.Widgets.SalesCampaigns.Domain.SchedulePattern.None"] = "None (Always Active)",
            ["Enums.NopStation.Plugin.Widgets.SalesCampaigns.Domain.SchedulePattern.Daily"] = "Daily",
            ["Enums.NopStation.Plugin.Widgets.SalesCampaigns.Domain.SchedulePattern.Weekly"] = "Weekly",
            ["Enums.NopStation.Plugin.Widgets.SalesCampaigns.Domain.SchedulePattern.SpecificDays"] = "Specific Days"
        });

        // Create scheduled task
        var task = await _scheduleTaskService.GetTaskByTypeAsync(SalesCampaignsDefaults.PriceApplicationTaskType);
        if (task == null)
        {
            await _scheduleTaskService.InsertTaskAsync(new ScheduleTask
            {
                Enabled = true,
                Name = SalesCampaignsDefaults.PriceApplicationTaskName,
                Seconds = settings.ScheduledTaskFrequencyMinutes * 60,
                Type = SalesCampaignsDefaults.PriceApplicationTaskType,
                StopOnError = false
            });
        }

        await base.InstallAsync();
    }

    /// <summary>
    /// Uninstall the plugin
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public override async Task UninstallAsync()
    {
        var campaigns = await _campaignService.GetAllCampaignsAsync(pageIndex: 0, pageSize: int.MaxValue);
        foreach (var campaign in campaigns)
        {
            await _campaignProductSyncService.RollbackCampaignAsync(campaign);
        }

        // Delete scheduled task
        var task = await _scheduleTaskService.GetTaskByTypeAsync(SalesCampaignsDefaults.PriceApplicationTaskType);
        if (task != null)
        {
            await _scheduleTaskService.DeleteTaskAsync(task);
        }

        await _settingService.DeleteSettingAsync<SalesCampaignsSettings>();
        await _localizationService.DeleteLocaleResourcesAsync("Plugins.NopStation.Widgets.SalesCampaigns");
        await _localizationService.DeleteLocaleResourcesAsync("Enums.NopStation.Plugin.Widgets.SalesCampaigns");

        await base.UninstallAsync();
    }

    /// <summary>
    /// Gets a value indicating whether to hide this plugin on the widget list page in the admin area
    /// </summary>
    public bool HideInWidgetList => false;
}
