using System.Threading.Tasks;
using Nop.Core.Domain.Catalog;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Services;

/// <summary>
/// Synchronizes campaign product mappings and prices.
/// </summary>
public interface ICampaignProductSyncService
{
    /// <summary>
    /// Sync all products for a campaign.
    /// </summary>
    Task SyncCampaignAsync(Campaign campaign);

    /// <summary>
    /// Sync a single product against all campaigns.
    /// </summary>
    Task SyncProductAsync(Product product);

    /// <summary>
    /// Roll back prices for all products in a campaign.
    /// </summary>
    Task RollbackCampaignAsync(Campaign campaign);
}
