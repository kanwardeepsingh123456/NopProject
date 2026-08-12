using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentMigrator;
using Microsoft.AspNetCore.Http.HttpResults;
using Nop.Data.Extensions;
using Nop.Data.Migrations;
using Nop.Plugin.Misc.SearchKeywordsTracker.Domain;

namespace Nop.Plugin.Misc.SearchKeywordsTracker.Migrations.UpgradeTo490;

/// <summary>
/// Creates the SearchKeywordLog table on plugin installation.
/// nopCommerce discovers and runs this automatically (via the [NopMigration] attribute)
/// when the plugin is installed - no manual SQL scripts required.
/// </summary>
[NopMigration("2026/08/08 15:13:02", "Misc.SearchKeywordTracker base schema", MigrationProcessType.Installation)]
public class SchemaMigration : AutoReversingMigration
{
    /// <summary>
    /// Builds the SearchKeywordLog table
    /// </summary>
    public override void Up()
    {
        Create.TableFor<SearchKeywordLog>();

        // helpful indexes for the report query (group by keyword) and log grid (filter by date/customer)
        Create.Index("IX_SearchKeywordLog_Keyword")
            .OnTable(nameof(SearchKeywordLog)).OnColumn(nameof(SearchKeywordLog.Keyword)).Ascending()
            .WithOptions().NonClustered();

        Create.Index("IX_SearchKeywordLog_CreatedOnUtc")
            .OnTable(nameof(SearchKeywordLog)).OnColumn(nameof(SearchKeywordLog.CreatedOnUtc)).Ascending()
            .WithOptions().NonClustered();

        Create.Index("IX_SearchKeywordLog_CustomerId")
            .OnTable(nameof(SearchKeywordLog)).OnColumn(nameof(SearchKeywordLog.CustomerId)).Ascending()
            .WithOptions().NonClustered();
    }
}
