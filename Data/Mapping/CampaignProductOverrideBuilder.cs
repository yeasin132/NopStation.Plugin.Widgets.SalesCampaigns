using FluentMigrator.Builders.Create.Table;
using Nop.Core.Domain.Catalog;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Data.Mapping;

/// <summary>
/// Represents a campaign product override entity builder
/// </summary>
public partial class CampaignProductOverrideBuilder : NopEntityBuilder<CampaignProductOverride>
{
    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(CampaignProductOverride.CampaignId)).AsInt32().ForeignKey<Campaign>()
            .WithColumn(nameof(CampaignProductOverride.ProductId)).AsInt32().ForeignKey<Product>();
    }
}
