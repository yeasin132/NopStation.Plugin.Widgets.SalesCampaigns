namespace NopStation.Plugin.Widgets.SalesCampaigns;

/// <summary>
/// Represents default values related to caching for Sales Campaigns
/// </summary>
public static partial class SalesCampaignsCachingDefaults
{
    /// <summary>
    /// Gets the key for caching campaign by id
    /// </summary>
    /// <remarks>
    /// {0} : campaign id
    /// </remarks>
    public static string CampaignByIdCacheKey => "NopStation.salescampaigns.campaign.byid-{0}";

    /// <summary>
    /// Gets the key for caching all campaigns
    /// </summary>
    public static string AllCampaignsCacheKey => "NopStation.salescampaigns.campaign.all";

    /// <summary>
    /// Gets the key for caching active campaigns
    /// </summary>
    public static string ActiveCampaignsCacheKey => "NopStation.salescampaigns.campaign.active";

    /// <summary>
    /// Gets the key for caching campaign conditions
    /// </summary>
    /// <remarks>
    /// {0} : campaign id
    /// </remarks>
    public static string CampaignConditionsByCampaignIdCacheKey => "NopStation.salescampaigns.campaignconditions.bycampaignid-{0}";

    /// <summary>
    /// Gets the key for caching campaign product overrides
    /// </summary>
    /// <remarks>
    /// {0} : campaign id
    /// </remarks>
    public static string CampaignProductOverridesByCampaignIdCacheKey => "NopStation.salescampaigns.campaignproductoverrides.bycampaignid-{0}";

    /// <summary>
    /// Gets the key for caching eligible products
    /// </summary>
    /// <remarks>
    /// {0} : campaign id
    /// </remarks>
    public static string EligibleProductsByCampaignIdCacheKey => "NopStation.salescampaigns.eligibleproducts.bycampaignid-{0}";

    /// <summary>
    /// Gets the key for caching campaign statistics
    /// </summary>
    /// <remarks>
    /// {0} : campaign id
    /// </remarks>
    public static string CampaignStatisticsCacheKey => "NopStation.salescampaigns.statistics-{0}";

    /// <summary>
    /// Gets the key pattern to clear cache
    /// </summary>
    public static string CampaignsPrefixCacheKey => "NopStation.salescampaigns.";
}
