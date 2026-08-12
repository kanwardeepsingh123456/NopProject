using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Misc.SearchKeywordsTracker.Domain;

namespace Nop.Plugin.Misc.SearchKeywordsTracker.Mapping.Builders;


/// <summary>
/// Configures the DB table mapping for <see cref="SearchKeywordLog"/>.
/// Picked up automatically by nopCommerce's migration/mapping infrastructure
/// (any class implementing NopEntityBuilder&lt;T&gt; found via the type finder).
/// </summary>
public class SearchKeywordLogBuilder : NopEntityBuilder<SearchKeywordLog>
{
    /// <summary>
    /// Applies additional constraints/column configuration on top of convention-based mapping
    /// </summary>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(SearchKeywordLog.CustomerId)).AsInt32().NotNullable()
            .WithColumn(nameof(SearchKeywordLog.Keyword)).AsString(400).NotNullable()
            .WithColumn(nameof(SearchKeywordLog.CreatedOnUtc)).AsDateTime2().NotNullable();
    }
}
