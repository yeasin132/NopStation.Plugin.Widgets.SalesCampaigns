using Nop.Web.Framework.Models;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Models;

/// <summary>
/// Represents a campaign search model
/// </summary>
public partial record CampaignSearchModel : BaseSearchModel
{
    public string SearchCampaignName { get; set; }
}
