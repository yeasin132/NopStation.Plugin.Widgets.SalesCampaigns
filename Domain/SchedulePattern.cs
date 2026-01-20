namespace NopStation.Plugin.Widgets.SalesCampaigns.Domain;

/// <summary>
/// Represents a schedule pattern for sales campaigns
/// </summary>
public enum SchedulePattern
{
    /// <summary>
    /// No schedule (always active within start/end dates)
    /// </summary>
    None = 0,

    /// <summary>
    /// Daily schedule
    /// </summary>
    Daily = 1,

    /// <summary>
    /// Weekly schedule
    /// </summary>
    Weekly = 2,

    /// <summary>
    /// Specific days (e.g., weekends)
    /// </summary>
    SpecificDays = 3
}
