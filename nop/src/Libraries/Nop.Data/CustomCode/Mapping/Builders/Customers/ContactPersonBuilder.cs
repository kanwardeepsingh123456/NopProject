using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentMigrator.Builders.Create.Table;
using Nop.Core.CustomCode.Domain.Customers;
using Nop.Data.Mapping.Builders;

namespace Nop.Data.CustomCode.Mapping.Builders.Customers;

public partial  class ContactPersonBuilder : NopEntityBuilder<ContactPerson>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>

    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(ContactPerson.Name)).AsString(255).NotNullable()
            .WithColumn(nameof(ContactPerson.ZipPostalCode)).AsString(100).Nullable()

            .WithColumn(nameof(ContactPerson.Active)).AsBoolean().NotNullable()
            .WithColumn(nameof(ContactPerson.Deleted)).AsBoolean().NotNullable()

            .WithColumn(nameof(ContactPerson.CreatedOnUtc)).AsDateTime2().NotNullable()
            .WithColumn(nameof(ContactPerson.UpdatedOnUtc)).AsDateTime2().NotNullable();

    }


    #endregion
}

