using System.Threading.Tasks;
using Nop.Core.Domain.Catalog;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Services;

/// <summary>
/// Price calculation service interface
/// </summary>
public interface IPriceCalculationService
{
    /// <summary>
    /// Calculates the discounted price for a product based on campaign settings
    /// </summary>
    /// <param name="originalPrice">Original product price</param>
    /// <param name="campaign">Campaign with discount configuration</param>
    /// <returns>Calculated discounted price</returns>
    decimal CalculateDiscountedPrice(decimal originalPrice, Campaign campaign);

    /// <summary>
    /// Applies cents override for psychological pricing
    /// </summary>
    /// <param name="price">Price to apply cents override to</param>
    /// <param name="centsOverride">Cents value (0-99) to override</param>
    /// <returns>Price with cents override applied</returns>
    decimal ApplyCentsOverride(decimal price, int centsOverride);

    /// <summary>
    /// Gets the discount amount for display purposes
    /// </summary>
    /// <param name="originalPrice">Original product price</param>
    /// <param name="discountedPrice">Discounted price</param>
    /// <returns>Discount amount</returns>
    decimal GetDiscountAmount(decimal originalPrice, decimal discountedPrice);

    /// <summary>
    /// Gets the discount percentage for display purposes
    /// </summary>
    /// <param name="originalPrice">Original product price</param>
    /// <param name="discountedPrice">Discounted price</param>
    /// <returns>Discount percentage</returns>
    decimal GetDiscountPercentage(decimal originalPrice, decimal discountedPrice);
}
