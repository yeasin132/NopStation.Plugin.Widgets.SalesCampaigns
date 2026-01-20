using System;
using Nop.Core;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Domain;

/// <summary>
/// Represents a campaign product mapping for tracking which products have campaign prices applied
/// </summary>
public partial class CampaignProductMapping : BaseEntity
{
    /// <summary>
    /// Gets or sets the campaign identifier
    /// </summary>
    public int CampaignId { get; set; }

    /// <summary>
    /// Gets or sets the product identifier
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Gets or sets the original price before campaign
    /// </summary>
    public decimal OriginalPrice { get; set; }

    /// <summary>
    /// Gets or sets the campaign discounted price
    /// </summary>
    public decimal CampaignPrice { get; set; }

    /// <summary>
    /// Gets or sets the date and time when price was applied
    /// </summary>
    public DateTime AppliedOnUtc { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the price is currently active
    /// </summary>
    public bool IsActive { get; set; }
}
