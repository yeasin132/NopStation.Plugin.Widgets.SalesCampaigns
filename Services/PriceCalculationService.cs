using System;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Services;

/// <summary>
/// Price calculation service implementation
/// </summary>
public class PriceCalculationService : IPriceCalculationService
{
    public virtual decimal CalculateDiscountedPrice(decimal originalPrice, Campaign campaign)
    {
        ArgumentNullException.ThrowIfNull(campaign);

        if (originalPrice <= 0)
            return originalPrice;

        decimal discountedPrice;

        switch (campaign.DiscountType)
        {
            case DiscountType.Percentage:
                if (campaign.DiscountValue < 0 || campaign.DiscountValue > 100)
                    throw new ArgumentException("Percentage discount must be between 0 and 100", nameof(campaign.DiscountValue));

                discountedPrice = originalPrice * (1 - campaign.DiscountValue / 100m);
                break;

            case DiscountType.FixedAmount:
                if (campaign.DiscountValue < 0)
                    throw new ArgumentException("Fixed discount amount cannot be negative", nameof(campaign.DiscountValue));

                discountedPrice = originalPrice - campaign.DiscountValue;

                if (discountedPrice < 0)
                    discountedPrice = 0;
                break;

            default:
                throw new ArgumentException($"Unknown discount type: {campaign.DiscountType}", nameof(campaign.DiscountType));
        }

        if (campaign.CentsOverride.HasValue)
        {
            discountedPrice = ApplyCentsOverride(discountedPrice, campaign.CentsOverride.Value);
        }

        return Math.Round(discountedPrice, 2, MidpointRounding.AwayFromZero);
    }

    public virtual decimal ApplyCentsOverride(decimal price, int centsOverride)
    {
        if (centsOverride < 0 || centsOverride > 99)
            throw new ArgumentException("Cents override must be between 0 and 99", nameof(centsOverride));

        var wholePart = Math.Floor(price);
        var centsPart = centsOverride / 100m;

        return wholePart + centsPart;
    }

    public virtual decimal GetDiscountAmount(decimal originalPrice, decimal discountedPrice)
    {
        if (originalPrice < discountedPrice)
            return 0;

        return Math.Round(originalPrice - discountedPrice, 2, MidpointRounding.AwayFromZero);
    }

    public virtual decimal GetDiscountPercentage(decimal originalPrice, decimal discountedPrice)
    {
        if (originalPrice <= 0)
            return 0;

        if (originalPrice < discountedPrice)
            return 0;

        var discountAmount = originalPrice - discountedPrice;
        var percentage = (discountAmount / originalPrice) * 100m;

        return Math.Round(percentage, 2, MidpointRounding.AwayFromZero);
    }
}
