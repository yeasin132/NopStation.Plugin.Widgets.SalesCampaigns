using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Models;

/// <summary>
/// Represents a campaign model
/// </summary>
public partial record CampaignModel : BaseNopEntityModel
{
    public CampaignModel()
    {
        AvailableCategories = new List<SelectListItem>();
        AvailableDiscountTypes = new List<SelectListItem>();
        AvailableSchedulePatterns = new List<SelectListItem>();
        SelectedScheduleDays = new List<int>();
        AvailableScheduleDays = new List<SelectListItem>();
        SelectedWidgetZones = new List<string>();
        AvailableWidgetZones = new List<SelectListItem>();
    }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.Name")]
    public string Name { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.Enabled")]
    public bool Enabled { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.SalesCategoryId")]
    public int SalesCategoryId { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.WidgetZones")]
    public IList<string> SelectedWidgetZones { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.DiscountType")]
    public int DiscountTypeId { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.DiscountValue")]
    public decimal DiscountValue { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.CentsOverride")]
    public int? CentsOverride { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.StartDateUtc")]
    public DateTime? StartDateUtc { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.EndDateUtc")]
    public DateTime? EndDateUtc { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.SchedulePattern")]
    public int SchedulePatternId { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ScheduleDays")]
    public string ScheduleDays { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.FromTimeMinutes")]
    public int? FromTimeMinutes { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ToTimeMinutes")]
    public int? ToTimeMinutes { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ShowCountdownTimer")]
    public bool ShowCountdownTimer { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime UpdatedOnUtc { get; set; }

    public IList<SelectListItem> AvailableCategories { get; set; }

    public IList<SelectListItem> AvailableDiscountTypes { get; set; }

    public IList<SelectListItem> AvailableSchedulePatterns { get; set; }

    public IList<int> SelectedScheduleDays { get; set; }

    public IList<SelectListItem> AvailableScheduleDays { get; set; }

    public IList<SelectListItem> AvailableWidgetZones { get; set; }
}
