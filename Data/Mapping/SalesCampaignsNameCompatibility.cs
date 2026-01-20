using Nop.Data.Mapping;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Data.Mapping;

/// <summary>
/// Plugin table naming compatibility
/// </summary>
public class SalesCampaignsNameCompatibility : INameCompatibility
{
    public Dictionary<Type, string> TableNames => new()
    {
        // Avoid collision with core Campaign table used by email campaigns.
        [typeof(Campaign)] = "NopStationSalesCampaign"
    };

    public Dictionary<(Type, string), string> ColumnName => new();
}
