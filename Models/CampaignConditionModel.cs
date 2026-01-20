using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Models;

public record CampaignConditionModel : BaseNopEntityModel
{
    public CampaignConditionModel()
    {
        AvailableConditionTypes = new List<SelectListItem>();
        AvailableCategories = new List<SelectListItem>();
        AvailableManufacturers = new List<SelectListItem>();
        AvailableProductAttributes = new List<SelectListItem>();
        AvailableStockComparisonOperators = new List<SelectListItem>();
        AvailableProductTypes = new List<SelectListItem>();
    }

    public int CampaignId { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionGroup")]
    public int GroupId { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionType")]
    public int ConditionTypeId { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionCategory")]
    public int? CategoryId { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionManufacturer")]
    public int? ManufacturerId { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionProductAttribute")]
    public int? ProductAttributeId { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionProductAttributeValue")]
    public string ProductAttributeValue { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionStockOperator")]
    public int? StockComparisonOperator { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionStockQuantity")]
    public int? StockQuantityValue { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionProductType")]
    public int? ProductTypeId { get; set; }

    [NopResourceDisplayName("Plugins.NopStation.Widgets.SalesCampaigns.Campaigns.Fields.ConditionActive")]
    public bool Active { get; set; }

    public string ConditionTypeName { get; set; }
    public string CategoryName { get; set; }
    public string ManufacturerName { get; set; }
    public string ProductAttributeName { get; set; }
    public string ComparisonOperatorName { get; set; }
    public string ProductTypeName { get; set; }

    public IList<SelectListItem> AvailableConditionTypes { get; set; }
    public IList<SelectListItem> AvailableCategories { get; set; }
    public IList<SelectListItem> AvailableManufacturers { get; set; }
    public IList<SelectListItem> AvailableProductAttributes { get; set; }
    public IList<SelectListItem> AvailableStockComparisonOperators { get; set; }
    public IList<SelectListItem> AvailableProductTypes { get; set; }
}

public record CampaignConditionsModel : BaseNopModel
{
    public CampaignConditionsModel()
    {
        Conditions = new List<CampaignConditionModel>();
        Condition = new CampaignConditionModel();
    }

    public int CampaignId { get; set; }
    public string CampaignName { get; set; }
    public IList<CampaignConditionModel> Conditions { get; set; }
    public CampaignConditionModel Condition { get; set; }
}
