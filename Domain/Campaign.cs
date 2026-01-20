using System;
using Nop.Core;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Domain;

/// <summary>
/// Represents a sales campaign
/// </summary>
public partial class Campaign : BaseEntity
{
    /// <summary>
    /// Gets or sets the campaign name
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the campaign is enabled
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets the sales category identifier for discounted products aggregation
    /// </summary>
    public int SalesCategoryId { get; set; }

    /// <summary>
    /// Gets or sets the widget zones for countdown timer display (comma-separated)
    /// </summary>
    public string WidgetZones { get; set; }

    /// <summary>
    /// Gets or sets the discount type identifier
    /// </summary>
    public int DiscountTypeId { get; set; }

    /// <summary>
    /// Gets or sets the discount value (percentage or fixed amount)
    /// </summary>
    public decimal DiscountValue { get; set; }

    /// <summary>
    /// Gets or sets the cents override for psychological pricing (e.g., .99)
    /// </summary>
    public int? CentsOverride { get; set; }

    /// <summary>
    /// Gets or sets the campaign start date and time (UTC)
    /// </summary>
    public DateTime? StartDateUtc { get; set; }

    /// <summary>
    /// Gets or sets the campaign end date and time (UTC)
    /// </summary>
    public DateTime? EndDateUtc { get; set; }

    /// <summary>
    /// Gets or sets the schedule pattern identifier
    /// </summary>
    public int SchedulePatternId { get; set; }

    /// <summary>
    /// Gets or sets the specific days for schedule (comma-separated, e.g., "0,6" for Sunday and Saturday)
    /// </summary>
    public string ScheduleDays { get; set; }

    /// <summary>
    /// Gets or sets the start time for daily schedule (minutes from midnight)
    /// </summary>
    public int? FromTimeMinutes { get; set; }

    /// <summary>
    /// Gets or sets the end time for daily schedule (minutes from midnight)
    /// </summary>
    public int? ToTimeMinutes { get; set; }

    /// <summary>
    /// Gets or sets the display order
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to show countdown timer
    /// </summary>
    public bool ShowCountdownTimer { get; set; }

    /// <summary>
    /// Gets or sets the date and time of instance creation
    /// </summary>
    public DateTime CreatedOnUtc { get; set; }

    /// <summary>
    /// Gets or sets the date and time of instance update
    /// </summary>
    public DateTime UpdatedOnUtc { get; set; }

    /// <summary>
    /// Gets or sets the discount type
    /// </summary>
    public DiscountType DiscountType
    {
        get => (DiscountType)DiscountTypeId;
        set => DiscountTypeId = (int)value;
    }

    /// <summary>
    /// Gets or sets the schedule pattern
    /// </summary>
    // Keep accessors together to avoid invalid member declarations.
    public SchedulePattern SchedulePattern
    {
        get => (SchedulePattern)SchedulePatternId;
        set => SchedulePatternId = (int)value;
    }
}
