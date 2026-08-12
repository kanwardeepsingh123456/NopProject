using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Migrations;
using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models.Domain;

namespace Tmotions.Plugin.Misc.AddressValidator.Migrations
{
    [NopMigration("2026/07/10 01:00:00", "Misc.Tmotions.AddressValidator base schema", MigrationProcessType.Installation)]
    public class SchemaMigration : AutoReversingMigration
    {
        public override void Up()
        {
            Create.TableFor<AddressValidationLog>();
        }
    }
}
