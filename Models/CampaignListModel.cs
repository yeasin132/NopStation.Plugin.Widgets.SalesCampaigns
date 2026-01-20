using Nop.Web.Framework.Models;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Models;

/// <summary>
/// Represents a campaign list model
/// </summary>
public partial record CampaignListModel : BasePagedListModel<CampaignModel>
{
}
