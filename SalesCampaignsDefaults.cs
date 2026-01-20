namespace NopStation.Plugin.Widgets.SalesCampaigns;

/// <summary>
/// Represents plugin constants
/// </summary>
public static class SalesCampaignsDefaults
{
    /// <summary>
    /// Gets the plugin system name
    /// </summary>
    public static string SystemName => "NopStation.Widgets.SalesCampaigns";

    /// <summary>
    /// Gets the configuration route name
    /// </summary>
    public static string ConfigurationRouteName => "Plugin.NopStation.Widgets.SalesCampaigns.Configure";

    /// <summary>
    /// Gets the campaign list route name
    /// </summary>
    public static string CampaignListRouteName => "Plugin.NopStation.Widgets.SalesCampaigns.CampaignList";

    /// <summary>
    /// Gets the campaign create route name
    /// </summary>
    public static string CampaignCreateRouteName => "Plugin.NopStation.Widgets.SalesCampaigns.CampaignCreate";

    /// <summary>
    /// Gets the campaign edit route name
    /// </summary>
    public static string CampaignEditRouteName => "Plugin.NopStation.Widgets.SalesCampaigns.CampaignEdit";

    /// <summary>
    /// Gets the scheduled task type name for price application
    /// </summary>
    public static string PriceApplicationTaskType => "NopStation.Plugin.Widgets.SalesCampaigns.Services.CampaignPriceApplicationTask, NopStation.Plugin.Widgets.SalesCampaigns";

    /// <summary>
    /// Gets the scheduled task name for price application
    /// </summary>
    public static string PriceApplicationTaskName => "Sales Campaigns - Apply/Rollback Prices";

    /// <summary>
    /// Gets the cache key for active campaigns
    /// </summary>
    public static string ActiveCampaignsCacheKey => "NopStation.SalesCampaigns.Active";

    /// <summary>
    /// Gets the cache key pattern for campaign
    /// </summary>
    public static string CampaignCacheKeyPattern => "NopStation.SalesCampaigns.{0}";

    /// <summary>
    /// Gets the cache time in minutes
    /// </summary>
    public static int CacheTime => 60;
}
