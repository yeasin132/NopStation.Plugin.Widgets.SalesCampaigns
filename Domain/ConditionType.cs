namespace NopStation.Plugin.Widgets.SalesCampaigns.Domain;

/// <summary>
/// Represents a condition type for campaign product filtering
/// </summary>
public enum ConditionType
{
    /// <summary>
    /// Filter by category
    /// </summary>
    Category = 1,

    /// <summary>
    /// Filter by manufacturer
    /// </summary>
    Manufacturer = 2,

    /// <summary>
    /// Filter by product attribute
    /// </summary>
    ProductAttribute = 3,

    /// <summary>
    /// Filter by stock quantity
    /// </summary>
    StockQuantity = 4,

    /// <summary>
    /// Filter by product type
    /// </summary>
    ProductType = 5
}
