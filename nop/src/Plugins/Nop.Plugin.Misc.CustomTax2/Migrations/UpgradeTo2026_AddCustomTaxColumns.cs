using FluentMigrator;
using Nop.Core.Infrastructure;
using Nop.Data.Migrations;
using Nop.Data.Extensions;
using Nop.Core.Domain.Orders;

namespace Nop.Plugin.Misc.CustomTax.Migrations;

[NopSchemaMigration("2025-01-02 13:01:01", "SchemaMigration for 4.90.0")]
//[NopMigration("2026-06-25 12:01:00", "CustomTax plugin: add CustomTaxAmount and CustomTaxRate columns to Order table", MigrationProcessType.Update)]
public class UpgradeTo2026_AddCustomTaxColumns : ForwardOnlyMigration
{
    public override void Up()
    {
        var orderTableName = nameof(Order);

        if (!Schema.Table(orderTableName).Column("CustomTaxAmount").Exists())
        {
            Alter.Table(orderTableName)
                .AddColumn("CustomTaxAmount").AsDecimal(18, 4).NotNullable().SetExistingRowsTo(0);
        }

        if (!Schema.Table(orderTableName).Column("CustomTaxRate").Exists())
        {
            Alter.Table(orderTableName)
                .AddColumn("CustomTaxRate").AsDecimal(18, 4).NotNullable().SetExistingRowsTo(0);
        }
    }
     
}
