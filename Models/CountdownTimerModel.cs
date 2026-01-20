using System;
using Nop.Web.Framework.Models;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Models;

/// <summary>
/// Represents a countdown timer model
/// </summary>
public record CountdownTimerModel : BaseNopModel
{
    /// <summary>
    /// Gets or sets the campaign identifier
    /// </summary>
    public int CampaignId { get; set; }

    /// <summary>
    /// Gets or sets the campaign name
    /// </summary>
    public string CampaignName { get; set; }

    /// <summary>
    /// Gets or sets the end time in UTC
    /// </summary>
    public DateTime EndTimeUtc { get; set; }

    /// <summary>
    /// Gets or sets the background color (hex format)
    /// </summary>
    public string BackgroundColor { get; set; }

    /// <summary>
    /// Gets or sets the text color (hex format)
    /// </summary>
    public string TextColor { get; set; }

    /// <summary>
    /// Gets or sets the format string
    /// </summary>
    /// <remarks>
    /// Use {days}, {hours}, {minutes}, {seconds} as placeholders
    /// Example: "{days}d {hours}h {minutes}m {seconds}s"
    /// </remarks>
    public string Format { get; set; }

    /// <summary>
    /// Gets or sets the widget zone
    /// </summary>
    public string WidgetZone { get; set; }
}
