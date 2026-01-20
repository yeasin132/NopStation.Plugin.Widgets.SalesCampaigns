namespace NopStation.Plugin.Widgets.SalesCampaigns.Domain;

/// <summary>
/// Represents a comparison operator for stock quantity conditions
/// </summary>
public enum ComparisonOperator
{
    /// <summary>
    /// Equal to
    /// </summary>
    Equal = 0,

    /// <summary>
    /// Greater than
    /// </summary>
    GreaterThan = 1,

    /// <summary>
    /// Less than
    /// </summary>
    LessThan = 2,

    /// <summary>
    /// Greater than or equal to
    /// </summary>
    GreaterThanOrEqual = 3,

    /// <summary>
    /// Less than or equal to
    /// </summary>
    LessThanOrEqual = 4
}
