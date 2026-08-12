using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Misc.SearchKeywordTracker.Domain;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Data;


/// <summary>
/// Configures the DB table mapping for <see cref="SearchKeywordLog"/>.
/// Picked up automatically by infrastructure
/// (any class implementing NopEntityBuilder&lt;T&gt; found via the type finder).
/// </summary>
public class SearchKeywordLogBuilder : NopEntityBuilder<SearchKeywordLog>
{
    /// <summary>
    /// Configures the database table schema for the SearchKeywordLog entity.
    /// Adds the entity-specific columns required for storing customer information,
    /// searched keywords, and creation timestamps.
    /// </summary>
    /// <param name="table">The table builder used to define the database columns.</param>

    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(SearchKeywordLog.CustomerId)).AsInt32().NotNullable()
            .WithColumn(nameof(SearchKeywordLog.Keyword)).AsString(400).NotNullable()
            .WithColumn(nameof(SearchKeywordLog.CreatedOnUtc)).AsDateTime2().NotNullable();
    }
}
