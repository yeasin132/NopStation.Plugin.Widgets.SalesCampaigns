using System.Threading.Tasks;
using Nop.Core.Domain.Catalog;
using Nop.Core.Events;
using Nop.Services.Events;
using NopStation.Plugin.Widgets.SalesCampaigns.Services;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Infrastructure;

public class CampaignProductEventConsumer : IConsumer<EntityUpdatedEvent<Product>>
{
    private readonly ICampaignProductSyncService _campaignProductSyncService;
    private readonly SalesCampaignsSettings _settings;

    public CampaignProductEventConsumer(
        ICampaignProductSyncService campaignProductSyncService,
        SalesCampaignsSettings settings)
    {
        _campaignProductSyncService = campaignProductSyncService;
        _settings = settings;
    }

    public async Task HandleEventAsync(EntityUpdatedEvent<Product> eventMessage)
    {
        if (eventMessage?.Entity == null)
            return;

        if (!_settings.Enabled)
            return;

        if (CampaignProductSyncService.IsSyncing(eventMessage.Entity.Id))
            return;

        await _campaignProductSyncService.SyncProductAsync(eventMessage.Entity);
    }
}
