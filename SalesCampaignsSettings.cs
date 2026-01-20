using Nop.Core.Configuration;

namespace NopStation.Plugin.Widgets.SalesCampaigns;

/// <summary>
/// Represents settings for the Sales Campaigns plugin
/// </summary>
public class SalesCampaignsSettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether the plugin is enabled
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets the scheduled task frequency in minutes
    /// </summary>
    public int ScheduledTaskFrequencyMinutes { get; set; } = 5;

    /// <summary>
    /// Gets or sets a value indicating whether to show countdown timer
    /// </summary>
    public bool ShowCountdownTimer { get; set; } = true;

    /// <summary>
    /// Gets or sets the countdown timer background color
    /// </summary>
    public string CountdownTimerBackgroundColor { get; set; } = "#ff4444";

    /// <summary>
    /// Gets or sets the countdown timer text color
    /// </summary>
    public string CountdownTimerTextColor { get; set; } = "#ffffff";

    /// <summary>
    /// Gets or sets the countdown timer format
    /// </summary>
    public string CountdownTimerFormat { get; set; } = "{days}d {hours}h {minutes}m {seconds}s";

    /// <summary>
    /// Gets or sets a value indicating whether to enable logging
    /// </summary>
    public bool EnableLogging { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether to automatically add sale category to Mega Menu
    /// </summary>
    public bool AutoAddToMegaMenu { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether to show sale badge on product ribbons
    /// </summary>
    public bool ShowSaleBadge { get; set; } = true;
}
