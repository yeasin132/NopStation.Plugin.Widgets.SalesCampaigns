using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Models;

/// <summary>
/// Represents a configuration model
/// </summary>
public partial record ConfigurationModel : BaseNopModel
{
    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.Enabled")]
    public bool Enabled { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.ScheduledTaskFrequencyMinutes")]
    public int ScheduledTaskFrequencyMinutes { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.ShowCountdownTimer")]
    public bool ShowCountdownTimer { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.CountdownTimerBackgroundColor")]
    public string CountdownTimerBackgroundColor { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.CountdownTimerTextColor")]
    public string CountdownTimerTextColor { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.CountdownTimerFormat")]
    public string CountdownTimerFormat { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.EnableLogging")]
    public bool EnableLogging { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.AutoAddToMegaMenu")]
    public bool AutoAddToMegaMenu { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Configuration.Fields.ShowSaleBadge")]
    public bool ShowSaleBadge { get; set; }
}
