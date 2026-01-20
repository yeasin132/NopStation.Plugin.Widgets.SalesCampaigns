using System;
using Nop.Core;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Domain;

/// <summary>
/// Represents a campaign condition for dynamic product selection
/// Supports logical AND behavior within condition groups
/// </summary>
public partial class CampaignCondition : BaseEntity
{
    /// <summary>
    /// Gets or sets the campaign identifier
    /// </summary>
    public int CampaignId { get; set; }

    /// <summary>
    /// Gets or sets the condition group identifier
    /// Multiple conditions with the same GroupId are evaluated with logical AND
    /// </summary>
    public int GroupId { get; set; }

    /// <summary>
    /// Gets or sets the condition type identifier
    /// </summary>
    public int ConditionTypeId { get; set; }

    /// <summary>
    /// Gets or sets the category identifier (for Category condition type)
    /// </summary>
    public int? CategoryId { get; set; }

    /// <summary>
    /// Gets or sets the manufacturer identifier (for Manufacturer condition type)
    /// </summary>
    public int? ManufacturerId { get; set; }

    /// <summary>
    /// Gets or sets the product attribute identifier (for ProductAttribute condition type)
    /// </summary>
    public int? ProductAttributeId { get; set; }

    /// <summary>
    /// Gets or sets the product attribute value (for ProductAttribute condition type)
    /// </summary>
    public string ProductAttributeValue { get; set; }

    /// <summary>
    /// Gets or sets the stock quantity comparison operator (for StockQuantity condition type)
    /// </summary>
    public int? StockComparisonOperator { get; set; }

    /// <summary>
    /// Gets or sets the stock quantity value (for StockQuantity condition type)
    /// </summary>
    public int? StockQuantityValue { get; set; }

    /// <summary>
    /// Gets or sets the product type identifier (for ProductType condition type)
    /// </summary>
    public int? ProductTypeId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the condition is active
    /// </summary>
    public bool Active { get; set; }

    /// <summary>
    /// Gets or sets the date and time of instance creation
    /// </summary>
    public DateTime CreatedOnUtc { get; set; }

    /// <summary>
    /// Gets or sets the condition type
    /// </summary>
    public ConditionType ConditionType
    {
        get => (ConditionType)ConditionTypeId;
        set => ConditionTypeId = (int)value;
    }

    /// <summary>
    /// Gets or sets the comparison operator
    /// </summary>
    public ComparisonOperator ComparisonOperator
    {
        get => (ComparisonOperator)(StockComparisonOperator ?? 0);
        set => StockComparisonOperator = (int)value;
    }
}
