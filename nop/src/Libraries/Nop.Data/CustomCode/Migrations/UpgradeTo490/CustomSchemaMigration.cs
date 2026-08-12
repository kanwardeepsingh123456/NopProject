using FluentMigrator;
using Nop.Core.Domain.Catalog;
using Nop.Core.CustomCode.Domain.Customers;
using Nop.Core.Domain.Menus;
using Nop.Core.Domain.Topics;
using Nop.Data.Extensions;
using Nop.Data.Migrations;

namespace Nop.Data.CustomCode.Migrations.UpgradeTo490;

[NopSchemaMigration("2025-01-02 11:01:01", "SchemaMigration for 4.90.0")]
public class CustomSchemaMigration : ForwardOnlyMigration
{
    /// <summary>
    /// Collect the UP migration expressions
    /// </summary>
    public override void Up()
    {
        
        #region ContactPerson
      
        if (!Schema.Table(nameof(ContactPerson)).Exists())
            Create.TableFor<ContactPerson>();

        if (!Schema.Table(nameof(ContactPersonAddress)).Exists())
            Create.TableFor<ContactPersonAddress>();

        // create foreign key ContactPersonAddress -> ContactPerson
        if (Schema.Table(nameof(ContactPersonAddress)).Exists() && Schema.Table(nameof(ContactPerson)).Exists())
        {
            try
            {
                Create.ForeignKey("FK_ContactPersonAddress_ContactPerson")
                    .FromTable(nameof(ContactPersonAddress))
                    .ForeignColumn(nameof(ContactPersonAddress.ContactPersonId))
                    .ToTable(nameof(ContactPerson))
                    .PrimaryColumn(nameof(ContactPerson.Id));
            }
            catch
            {
                // ignore if FK already exists or cannot be created
            }
        }

        //// Add PictureId column to ContactPerson if not exists
        //var contactPersonTableName = nameof(ContactPerson);
        //var pictureColumnName = nameof(ContactPerson.PictureId);
        //if (Schema.Table(contactPersonTableName).Exists() && !Schema.Table(contactPersonTableName).Column(pictureColumnName).Exists())
        //{
        //    Alter.Table(contactPersonTableName)
        //        .AddColumn(pictureColumnName)
        //        .AsInt32()
        //        .NotNullable()
        //        .WithDefaultValue(0);
        //}
        #endregion

    }
}
