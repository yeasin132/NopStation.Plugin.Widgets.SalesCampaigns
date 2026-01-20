using System.Threading.Tasks;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Services;

/// <summary>
/// Represents a plugin integration service for external plugin integrations
/// </summary>
public interface IPluginIntegrationService
{
    /// <summary>
    /// Integrates with Mega Menu plugin to add sale category
    /// </summary>
    /// <param name="salesCategoryId">Sales category identifier</param>
    /// <returns>A task that represents the asynchronous operation. The task result indicates success</returns>
    Task<bool> IntegrateWithMegaMenuAsync(int salesCategoryId);

    /// <summary>
    /// Removes integration with Mega Menu plugin
    /// </summary>
    /// <param name="salesCategoryId">Sales category identifier</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task RemoveMegaMenuIntegrationAsync(int salesCategoryId);

    /// <summary>
    /// Checks if Mega Menu plugin is installed
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result indicates if installed</returns>
    Task<bool> IsMegaMenuInstalledAsync();

    /// <summary>
    /// Checks if Ajax Filters plugin is installed
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result indicates if installed</returns>
    Task<bool> IsAjaxFiltersInstalledAsync();

    /// <summary>
    /// Checks if Product Ribbons plugin is installed
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result indicates if installed</returns>
    Task<bool> IsProductRibbonsInstalledAsync();

    /// <summary>
    /// Integrates with Ajax Filters plugin to add "On Sale" filter
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result indicates success</returns>
    Task<bool> IntegrateWithAjaxFiltersAsync();

    /// <summary>
    /// Integrates with Product Ribbons plugin to show sale badge
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result indicates success</returns>
    Task<bool> IntegrateWithProductRibbonsAsync();

    /// <summary>
    /// Gets the system names of NopStation plugins for integration
    /// </summary>
    string MegaMenuSystemName { get; }
    string AjaxFiltersSystemName { get; }
    string ProductRibbonsSystemName { get; }
}
