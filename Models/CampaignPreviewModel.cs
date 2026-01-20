using System.Collections.Generic;
using Nop.Web.Framework.Models;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Models;

/// <summary>
/// Represents a campaign preview model
/// </summary>
public record CampaignPreviewModel : BaseNopModel
{
    public CampaignPreviewModel()
    {
        Products = new List<ProductPreview>();
    }

    /// <summary>
    /// Gets or sets the campaign identifier
    /// </summary>
    public int CampaignId { get; set; }

    /// <summary>
    /// Gets or sets the campaign name
    /// </summary>
    public string CampaignName { get; set; }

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

    /// <summary>
    /// Gets or sets the products
    /// </summary>
    public IList<ProductPreview> Products { get; set; }

    /// <summary>
    /// Product preview
    /// </summary>
    public record ProductPreview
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
}
