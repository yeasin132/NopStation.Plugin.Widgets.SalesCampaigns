using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Services.Events;
using Nop.Services.Plugins;
using Nop.Web.Framework.Events;
using Nop.Web.Framework.Menu;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Infrastructure;

/// <summary>
/// Event consumer for admin menu
/// </summary>
public class AdminMenuEventConsumer : IConsumer<AdminMenuCreatedEvent>
{
    private readonly IPluginManager<IPlugin> _pluginManager;

    public AdminMenuEventConsumer(IPluginManager<IPlugin> pluginManager)
    {
        _pluginManager = pluginManager;
    }

    /// <summary>
    /// Handle the event
    /// </summary>
    /// <param name="eventMessage">Event message</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task HandleEventAsync(AdminMenuCreatedEvent eventMessage)
    {
        // The admin menu can be built before plugin installation completes.
        var plugin = await _pluginManager.LoadPluginBySystemNameAsync(SalesCampaignsDefaults.SystemName);
        // Pass active system-name list to IsPluginActive to match IPluginManager signature.
        if (plugin == null || !_pluginManager.IsPluginActive(plugin, new List<string> { SalesCampaignsDefaults.SystemName }))
            return;

        var rootMenuItem = eventMessage.RootMenuItem;

        // Add menu item under Configuration
        var configurationMenuItem = rootMenuItem.ChildNodes.FirstOrDefault(x => x.SystemName == "Configuration");
        if (configurationMenuItem != null)
        {
            configurationMenuItem.ChildNodes.Add(new AdminMenuItem
            {
                SystemName = "SalesCampaigns",
                Title = "Sales Campaigns",
                Url = "/Admin/SalesCampaigns/Campaign/List",
                IconClass = "fas fa-percentage"
            });
        }
    }
}



