using FluentMigrator;
using Nop.Data;
using Nop.Data.Extensions;
using Nop.Data.Migrations;
using NopStation.Plugin.Widgets.SalesCampaigns.Domain;

namespace NopStation.Plugin.Widgets.SalesCampaigns.Data;

[NopMigration("2024-01-15 00:00:00", "NopStation.Plugin.Widgets.SalesCampaigns base schema", MigrationProcessType.Installation)]
public class SalesCampaignsSchemaMigration : AutoReversingMigration
{
        /// <summary>
        /// Collect the UP migration expressions
        /// </summary>
        public override void Up()
        {
            if (!DataSettingsManager.IsDatabaseInstalled())
                return;

            Create.TableFor<Campaign>();
            Create.TableFor<CampaignCondition>();
            Create.TableFor<CampaignProductOverride>();
            Create.TableFor<CampaignProductMapping>();
        }
    }
