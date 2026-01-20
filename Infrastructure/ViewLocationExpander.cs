using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Razor;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Infrastructure;

/// <summary>
/// View location expander for the plugin
/// </summary>
public class ViewLocationExpander : IViewLocationExpander
{
    /// <summary>
    /// Populate values
    /// </summary>
    /// <param name="context">View location expander context</param>
    public void PopulateValues(ViewLocationExpanderContext context)
    {
    }

    /// <summary>
    /// Expand view locations
    /// </summary>
    /// <param name="context">View location expander context</param>
    /// <param name="viewLocations">View locations</param>
    /// <returns>Expanded view locations</returns>
    public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
    {

        var isAdmin = context.AreaName == "Admin";
        var isSalesCampaignsAdminController = isAdmin &&
            (string.Equals(context.ControllerName, "SalesCampaignsCampaign", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(context.ControllerName, "SalesCampaigns", StringComparison.OrdinalIgnoreCase));

        if (isSalesCampaignsAdminController)
        {
            viewLocations = new[]
            {
                $"/Plugins/NopStation.Widgets.SalesCampaigns/Views/{{1}}/{{0}}.cshtml",
                // Legacy folder name for Campaign views after controller rename.
                $"/Plugins/NopStation.Widgets.SalesCampaigns/Views/Campaign/{{0}}.cshtml",
                $"/Plugins/NopStation.Widgets.SalesCampaigns/Views/Shared/{{0}}.cshtml"
            }.Concat(viewLocations);
        }
        else if (!isAdmin)
        {
            viewLocations = new[]
            {
                $"/Plugins/NopStation.Widgets.SalesCampaigns/Views/{{1}}/{{0}}.cshtml",
                // Legacy folder name for Campaign views after controller rename.
                $"/Plugins/NopStation.Widgets.SalesCampaigns/Views/Campaign/{{0}}.cshtml",
                $"/Plugins/NopStation.Widgets.SalesCampaigns/Views/Shared/{{0}}.cshtml",
                $"/Plugins/NopStation.Widgets.SalesCampaigns/Views/Components/{{1}}/{{0}}.cshtml"
            }.Concat(viewLocations);
        }

        return viewLocations;
    }
}


