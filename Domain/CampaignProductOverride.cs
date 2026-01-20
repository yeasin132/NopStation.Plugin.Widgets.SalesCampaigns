using System;
using Nop.Core;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Domain;

/// <summary>
/// Represents a campaign product override for explicit inclusion or exclusion
/// </summary>
public partial class CampaignProductOverride : BaseEntity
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
    /// Gets or sets a value indicating whether the product is explicitly included
    /// If false, the product is explicitly excluded
    /// </summary>
    public bool IsIncluded { get; set; }

    /// <summary>
    /// Gets or sets the date and time of instance creation
    /// </summary>
    public DateTime CreatedOnUtc { get; set; }
}
