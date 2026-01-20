using FluentMigrator.Builders.Create.Table;
using Nop.Core.Domain.Catalog;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Data.Mapping;

/// <summary>
/// Represents a campaign condition entity builder
/// </summary>
public partial class CampaignConditionBuilder : NopEntityBuilder<CampaignCondition>
{
    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CampaignCondition.CampaignId)).AsInt32().ForeignKey<Campaign>()
            .WithColumn(nameof(CampaignCondition.CategoryId)).AsInt32().Nullable().ForeignKey<Category>()
            .WithColumn(nameof(CampaignCondition.ManufacturerId)).AsInt32().Nullable().ForeignKey<Manufacturer>()
            .WithColumn(nameof(CampaignCondition.ProductAttributeId)).AsInt32().Nullable().ForeignKey<ProductAttribute>()
            .WithColumn(nameof(CampaignCondition.ProductAttributeValue)).AsString(400).Nullable();
    }
}
