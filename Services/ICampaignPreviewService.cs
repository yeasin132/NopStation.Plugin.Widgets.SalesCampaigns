using System.Collections.Generic;
using System.Threading.Tasks;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Services;

/// <summary>
/// Represents a campaign preview service
/// </summary>
public interface ICampaignPreviewService
{
    /// <summary>
    /// Gets eligible products for a campaign
    /// </summary>
    /// <param name="campaign">Campaign</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the list of product IDs</returns>
    Task<IList<int>> GetEligibleProductIdsAsync(Campaign campaign);

    /// <summary>
    /// Gets campaign statistics
    /// </summary>
    /// <param name="campaignId">Campaign identifier</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the statistics</returns>
    Task<CampaignStatistics> GetCampaignStatisticsAsync(int campaignId);

    /// <summary>
    /// Previews campaign prices
    /// </summary>
    /// <param name="campaignId">Campaign identifier</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the preview data</returns>
    Task<IList<CampaignPricePreview>> PreviewCampaignPricesAsync(int campaignId, int pageIndex = 0, int pageSize = 10);
}

/// <summary>
/// Campaign statistics
/// </summary>
public class CampaignStatistics
{
    /// <summary>
    /// Gets or sets the total eligible products count
    /// </summary>
    public int TotalEligibleProducts { get; set; }

    /// <summary>
    /// Gets or sets the currently active products count
    /// </summary>
    public int CurrentlyActiveProducts { get; set; }

    /// <summary>
    /// Gets or sets the total discount amount
    /// </summary>
    public decimal TotalDiscountAmount { get; set; }

    /// <summary>
    /// Gets or sets the average discount percentage
    /// </summary>
    public decimal AverageDiscountPercentage { get; set; }
}

/// <summary>
/// Campaign price preview
/// </summary>
public class CampaignPricePreview
{
    /// <summary>
    /// Gets or sets the product identifier
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Gets or sets the product name
    /// </summary>
    public string ProductName { get; set; }

    /// <summary>
    /// Gets or sets the SKU
    /// </summary>
    public string Sku { get; set; }

    /// <summary>
    /// Gets or sets the original price
    /// </summary>
    public decimal OriginalPrice { get; set; }

    /// <summary>
    /// Gets or sets the campaign price
    /// </summary>
    public decimal CampaignPrice { get; set; }

    /// <summary>
    /// Gets or sets the discount amount
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// Gets or sets the discount percentage
    /// </summary>
    public decimal DiscountPercentage { get; set; }

    /// <summary>
    /// Gets or sets whether the product is currently active in the campaign
    /// </summary>
    public bool IsActive { get; set; }
}
