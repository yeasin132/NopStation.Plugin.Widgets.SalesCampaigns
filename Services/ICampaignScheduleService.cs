using System;
using System.Threading.Tasks;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Services;

/// <summary>
/// Campaign schedule service interface
/// </summary>
public interface ICampaignScheduleService
{
    /// <summary>
    /// Checks if a campaign is currently active based on its schedule
    /// </summary>
    /// <param name="campaign">Campaign to check</param>
    /// <param name="currentTimeUtc">Current UTC time (optional, defaults to DateTime.UtcNow)</param>
    /// <returns>True if campaign is active; otherwise false</returns>
    bool IsCampaignActive(Campaign campaign, DateTime? currentTimeUtc = null);

    /// <summary>
    /// Checks if the current date/time falls within the campaign schedule pattern
    /// </summary>
    /// <param name="campaign">Campaign to check</param>
    /// <param name="currentTimeUtc">Current UTC time</param>
    /// <returns>True if current time matches schedule pattern; otherwise false</returns>
    bool IsWithinSchedulePattern(Campaign campaign, DateTime currentTimeUtc);

    /// <summary>
    /// Checks if the current time of day is within the campaign's time window
    /// </summary>
    /// <param name="campaign">Campaign to check</param>
    /// <param name="currentTimeUtc">Current UTC time</param>
    /// <returns>True if current time is within time window; otherwise false</returns>
    bool IsWithinTimeWindow(Campaign campaign, DateTime currentTimeUtc);

    /// <summary>
    /// Gets the next activation time for a campaign
    /// </summary>
    /// <param name="campaign">Campaign</param>
    /// <param name="fromTimeUtc">Starting point (optional, defaults to DateTime.UtcNow)</param>
    /// <returns>Next activation time or null if no future activation</returns>
    DateTime? GetNextActivationTime(Campaign campaign, DateTime? fromTimeUtc = null);

    /// <summary>
    /// Gets the next deactivation time for a campaign
    /// </summary>
    /// <param name="campaign">Campaign</param>
    /// <param name="fromTimeUtc">Starting point (optional, defaults to DateTime.UtcNow)</param>
    /// <returns>Next deactivation time or null if no future deactivation</returns>
    DateTime? GetNextDeactivationTime(Campaign campaign, DateTime? fromTimeUtc = null);
}
