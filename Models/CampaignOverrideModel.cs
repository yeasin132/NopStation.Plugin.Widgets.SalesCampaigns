using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Models;

public record CampaignProductOverrideModel : BaseNopEntityModel
{
    public int CampaignId { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.OverrideProduct")]
    public int ProductId { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.OverrideProductName")]
    public string ProductName { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.OverrideState")]
    public bool IsIncluded { get; set; }
}

public record CampaignOverrideProductModel : BaseNopEntityModel
{
    public string Name { get; set; }
    public string Sku { get; set; }
}

public record CampaignOverridesModel : BaseNopModel
{
    public CampaignOverridesModel()
    {
        Overrides = new List<CampaignProductOverrideModel>();
        AvailableCategories = new List<SelectListItem>();
        AvailableProducts = new List<CampaignOverrideProductModel>();
        SelectedProductIds = new List<int>();
        AddAsIncluded = true;
    }

    public int CampaignId { get; set; }
    public string CampaignName { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.OverrideCategory")]
    public int SearchCategoryId { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.OverrideSearchTerm")]
    public string SearchTerm { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.OverrideState")]
    public bool AddAsIncluded { get; set; }

    public IList<int> SelectedProductIds { get; set; }
    public IList<SelectListItem> AvailableCategories { get; set; }
    public IList<CampaignOverrideProductModel> AvailableProducts { get; set; }
    public IList<CampaignProductOverrideModel> Overrides { get; set; }
}
