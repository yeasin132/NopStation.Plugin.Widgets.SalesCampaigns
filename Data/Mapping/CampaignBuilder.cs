using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Data.Mapping;

/// <summary>
/// Represents a campaign entity builder
/// </summary>
public partial class CampaignBuilder : NopEntityBuilder<Campaign>
{
    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Campaign.Name)).AsString(200).NotNullable()
            .WithColumn(nameof(Campaign.WidgetZones)).AsString(500).Nullable()
            .WithColumn(nameof(Campaign.ScheduleDays)).AsString(50).Nullable();
    }
}
