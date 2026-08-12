using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models.Domain;

namespace Tmotions.Plugin.Misc.AddressValidator.Data
{
    /// <summary>
    /// Configures the database schema for the <see cref="AddressValidationLog"/> entity.
    /// Defines the custom columns used to store the address hash, validation request payload,
    /// and validation response payload when the migration creates the table.
    /// </summary>
    public class AddressValidationLogBuilder : NopEntityBuilder<AddressValidationLog>
    {
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(AddressValidationLog.AddressHash)).AsString(500).NotNullable()
                .WithColumn(nameof(AddressValidationLog.RequestPayload)).AsString(int.MaxValue).Nullable()
                .WithColumn(nameof(AddressValidationLog.ResponsePayload)).AsString(int.MaxValue).Nullable();
        }
    }
}

 