using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentMigrator.Builders.Create.Table;
using Nop.Core.CustomCode.Domain.Customers;
using Nop.Data.Mapping.Builders;

namespace Nop.Data.CustomCode.Mapping.Builders.Customers;

public partial  class ContactPersonAddressBuilder : NopEntityBuilder<ContactPersonAddress>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ContactPersonAddress.ContactPersonId)).AsInt32().NotNullable()

            .WithColumn(nameof(ContactPersonAddress.Email)).AsString(255).Nullable()
            .WithColumn(nameof(ContactPersonAddress.Company)).AsString(255).Nullable()

            .WithColumn(nameof(ContactPersonAddress.CountryId)).AsInt32().Nullable()
            .WithColumn(nameof(ContactPersonAddress.StateProvinceId)).AsInt32().Nullable()

            .WithColumn(nameof(ContactPersonAddress.County)).AsString(255).Nullable()
            .WithColumn(nameof(ContactPersonAddress.City)).AsString(255).Nullable()

            .WithColumn(nameof(ContactPersonAddress.Address1)).AsString(400).Nullable()
            .WithColumn(nameof(ContactPersonAddress.Address2)).AsString(400).Nullable()

            .WithColumn(nameof(ContactPersonAddress.PhoneNumber)).AsString(100).Nullable()
            .WithColumn(nameof(ContactPersonAddress.FaxNumber)).AsString(100).Nullable()

            .WithColumn(nameof(ContactPersonAddress.Deleted)).AsBoolean().NotNullable()

            .WithColumn(nameof(ContactPersonAddress.CreatedOnUtc)).AsDateTime2().NotNullable()
            .WithColumn(nameof(ContactPersonAddress.UpdatedOnUtc)).AsDateTime2().NotNullable();
    }
}
