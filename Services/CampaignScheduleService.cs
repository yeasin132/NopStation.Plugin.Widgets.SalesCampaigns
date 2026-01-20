using System;
using System.Linq;
using Nop.Services.Helpers;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Services;

/// <summary>
/// Campaign schedule service implementation
/// </summary>
public class CampaignScheduleService : ICampaignScheduleService
{
    private readonly IDateTimeHelper _dateTimeHelper;

    public CampaignScheduleService(IDateTimeHelper dateTimeHelper)
    {
        _dateTimeHelper = dateTimeHelper;
    }

    public virtual bool IsCampaignActive(Campaign campaign, DateTime? currentTimeUtc = null)
    {
        ArgumentNullException.ThrowIfNull(campaign);

        if (!campaign.Enabled)
            return false;

        var currentTime = currentTimeUtc ?? DateTime.UtcNow;
        var storeTime = ConvertToStoreTime(currentTime);

        if (campaign.StartDateUtc.HasValue && currentTime < campaign.StartDateUtc.Value)
            return false;

        if (campaign.EndDateUtc.HasValue && currentTime > campaign.EndDateUtc.Value)
            return false;

        if (!IsWithinSchedulePattern(campaign, storeTime))
            return false;

        if (!IsWithinTimeWindow(campaign, storeTime))
            return false;

        return true;
    }

    public virtual bool IsWithinSchedulePattern(Campaign campaign, DateTime currentStoreTime)
    {
        ArgumentNullException.ThrowIfNull(campaign);

        switch (campaign.SchedulePattern)
        {
            case SchedulePattern.None:
                return true;

            case SchedulePattern.Daily:
                return true;

            case SchedulePattern.Weekly:
                var weeklyDays = ParseScheduleDays(campaign.ScheduleDays);
                if (!weeklyDays.Any())
                {
                    if (campaign.StartDateUtc.HasValue)
                    {
                        var startDay = (int)ConvertToStoreTime(campaign.StartDateUtc.Value).DayOfWeek;
                        weeklyDays = new[] { startDay };
                    }
                    else
                    {
                        return true;
                    }
                }

                return weeklyDays.Contains((int)currentStoreTime.DayOfWeek);

            case SchedulePattern.SpecificDays:
                var allowedDays = ParseScheduleDays(campaign.ScheduleDays);
                if (!allowedDays.Any())
                    return false;

                return allowedDays.Contains((int)currentStoreTime.DayOfWeek);

            default:
                return true;
        }
    }

    public virtual bool IsWithinTimeWindow(Campaign campaign, DateTime currentStoreTime)
    {
        ArgumentNullException.ThrowIfNull(campaign);

        if (!campaign.FromTimeMinutes.HasValue && !campaign.ToTimeMinutes.HasValue)
            return true;

        var currentMinutes = currentStoreTime.Hour * 60 + currentStoreTime.Minute;

        if (campaign.FromTimeMinutes.HasValue && campaign.ToTimeMinutes.HasValue)
        {
            var fromMinutes = campaign.FromTimeMinutes.Value;
            var toMinutes = campaign.ToTimeMinutes.Value;

            if (fromMinutes <= toMinutes)
            {
                return currentMinutes >= fromMinutes && currentMinutes <= toMinutes;
            }
            else
            {
                return currentMinutes >= fromMinutes || currentMinutes <= toMinutes;
            }
        }

        if (campaign.FromTimeMinutes.HasValue)
        {
            return currentMinutes >= campaign.FromTimeMinutes.Value;
        }

        if (campaign.ToTimeMinutes.HasValue)
        {
            return currentMinutes <= campaign.ToTimeMinutes.Value;
        }

        return true;
    }

    public virtual DateTime? GetNextActivationTime(Campaign campaign, DateTime? fromTimeUtc = null)
    {
        ArgumentNullException.ThrowIfNull(campaign);

        var startTimeUtc = fromTimeUtc ?? DateTime.UtcNow;
        var startTimeStore = ConvertToStoreTime(startTimeUtc);
        var startDateStore = campaign.StartDateUtc.HasValue
            ? ConvertToStoreTime(campaign.StartDateUtc.Value)
            : (DateTime?)null;
        var endDateStore = campaign.EndDateUtc.HasValue
            ? ConvertToStoreTime(campaign.EndDateUtc.Value)
            : (DateTime?)null;

        if (startDateStore.HasValue && startTimeStore < startDateStore.Value)
            startTimeStore = startDateStore.Value;

        if (endDateStore.HasValue && startTimeStore > endDateStore.Value)
            return null;

        if (campaign.SchedulePattern == SchedulePattern.None)
        {
            if (!campaign.FromTimeMinutes.HasValue)
                return ConvertToUtcTime(startTimeStore);

            var nextTime = GetNextTimeWindowStart(startTimeStore, campaign.FromTimeMinutes.Value);

            if (endDateStore.HasValue && nextTime > endDateStore.Value)
                return null;

            return ConvertToUtcTime(nextTime);
        }

        for (int i = 0; i < 365; i++)
        {
            var checkTime = startTimeStore.AddDays(i);

            if (endDateStore.HasValue && checkTime > endDateStore.Value)
                return null;

            if (IsWithinSchedulePattern(campaign, checkTime))
            {
                if (campaign.FromTimeMinutes.HasValue)
                {
                    var timeWithWindow = GetNextTimeWindowStart(checkTime, campaign.FromTimeMinutes.Value);
                    if (timeWithWindow >= startTimeStore)
                        return ConvertToUtcTime(timeWithWindow);
                }
                else
                {
                    return ConvertToUtcTime(checkTime.Date);
                }
            }
        }

        return null;
    }

    public virtual DateTime? GetNextDeactivationTime(Campaign campaign, DateTime? fromTimeUtc = null)
    {
        ArgumentNullException.ThrowIfNull(campaign);

        var startTimeUtc = fromTimeUtc ?? DateTime.UtcNow;
        var startTimeStore = ConvertToStoreTime(startTimeUtc);
        var endDateStore = campaign.EndDateUtc.HasValue
            ? ConvertToStoreTime(campaign.EndDateUtc.Value)
            : (DateTime?)null;

        if (endDateStore.HasValue)
        {
            if (campaign.ToTimeMinutes.HasValue)
            {
                var endTimeWithWindow = endDateStore.Value.Date
                    .AddMinutes(campaign.ToTimeMinutes.Value);

                return ConvertToUtcTime(endTimeWithWindow);
            }

            return campaign.EndDateUtc.Value;
        }

        if (campaign.ToTimeMinutes.HasValue)
        {
            return ConvertToUtcTime(GetNextTimeWindowEnd(startTimeStore, campaign.ToTimeMinutes.Value));
        }

        return null;
    }

    private DateTime GetNextTimeWindowStart(DateTime fromTime, int fromMinutes)
    {
        var todayStart = fromTime.Date.AddMinutes(fromMinutes);

        if (fromTime < todayStart)
            return todayStart;

        return fromTime.Date.AddDays(1).AddMinutes(fromMinutes);
    }

    private DateTime GetNextTimeWindowEnd(DateTime fromTime, int toMinutes)
    {
        var todayEnd = fromTime.Date.AddMinutes(toMinutes);

        if (fromTime < todayEnd)
            return todayEnd;

        return fromTime.Date.AddDays(1).AddMinutes(toMinutes);
    }

    private DateTime ConvertToStoreTime(DateTime utcDate)
    {
        return _dateTimeHelper.ConvertToUserTime(utcDate, TimeZoneInfo.Utc, _dateTimeHelper.DefaultStoreTimeZone);
    }

    private static int[] ParseScheduleDays(string scheduleDays)
    {
        if (string.IsNullOrWhiteSpace(scheduleDays))
            return Array.Empty<int>();

        return scheduleDays
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(value => int.TryParse(value.Trim(), out var day) ? day : -1)
            .Where(day => day >= 0 && day <= 6)
            .Distinct()
            .OrderBy(day => day)
            .ToArray();
    }

    private DateTime ConvertToUtcTime(DateTime storeDate)
    {
        return _dateTimeHelper.ConvertToUtcTime(storeDate, _dateTimeHelper.DefaultStoreTimeZone);
    }
}
