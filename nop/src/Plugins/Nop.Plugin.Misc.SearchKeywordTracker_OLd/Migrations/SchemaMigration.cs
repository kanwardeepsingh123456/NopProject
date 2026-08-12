using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentMigrator;
using Microsoft.AspNetCore.Http.HttpResults;
using Nop.Data.Extensions;
using Nop.Data.Migrations;
using Nop.Plugin.Misc.SearchKeywordTracker.Domain;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Migrations;

/// <summary>
/// Creates the SearchKeywordLog table on plugin installation.
/// nopCommerce discovers and runs this automatically (via the [NopMigration] attribute)
/// when the plugin is installed - no manual SQL scripts required.
/// </summary>

[NopMigration("2026/07/07 17:28:01", "Misc.SearchKeywordTracker base schema", MigrationProcessType.Installation)]
public class SchemaMigration : AutoReversingMigration
{
    public override void Up()
    {
        Create.TableFor<SearchKeywordLog>();
    }
}
 