using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Routing;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Infrastructure;

/// <summary>
/// Represents plugin route provider
/// </summary>
public class RouteProvider : IRouteProvider
{
    /// <summary>
    /// Register routes
    /// </summary>
    /// <param name="endpointRouteBuilder">Route builder</param>
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var pattern = string.Empty;

        endpointRouteBuilder.MapControllerRoute(
            name: SalesCampaignsDefaults.ConfigurationRouteName,
            pattern: $"{pattern}Admin/SalesCampaigns/Configure",
            defaults: new { controller = "SalesCampaigns", action = "Configure", area = AreaNames.ADMIN });

        // Use a plugin-specific prefix to avoid admin Campaign route collisions.
        endpointRouteBuilder.MapControllerRoute(
            name: SalesCampaignsDefaults.CampaignListRouteName,
            pattern: $"{pattern}Admin/SalesCampaigns/Campaign/List",
            defaults: new { controller = "SalesCampaignsCampaign", action = "List", area = AreaNames.ADMIN });

        endpointRouteBuilder.MapControllerRoute(
            name: SalesCampaignsDefaults.CampaignCreateRouteName,
            pattern: $"{pattern}Admin/SalesCampaigns/Campaign/Create",
            defaults: new { controller = "SalesCampaignsCampaign", action = "Create", area = AreaNames.ADMIN });

        endpointRouteBuilder.MapControllerRoute(
            name: SalesCampaignsDefaults.CampaignEditRouteName,
            pattern: $"{pattern}Admin/SalesCampaigns/Campaign/Edit/{{id:min(0)}}",
            defaults: new { controller = "SalesCampaignsCampaign", action = "Edit", area = AreaNames.ADMIN });
    }

    /// <summary>
    /// Gets a priority of route provider
    /// </summary>
    public int Priority => 0;
}
