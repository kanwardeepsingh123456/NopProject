using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Plugin.Misc.SearchKeywordTracker.Domain;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Services;

/// <summary>
/// Service to insert and query <see cref="SearchKeywordLog"/> records.
/// </summary>
public interface ISearchKeywordLogService
{
    /// <summary>
    /// Records a single search event. Never deduplicates - every call inserts a new row.
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <param name="keyword">Raw search keyword</param>
    Task InsertLogAsync(int customerId, string keyword);

    /// <summary>
    /// Gets a paged list of search logs for the admin grid, optionally filtered.
    /// </summary>
    Task<IPagedList<SearchKeywordLog>> SearchLogsAsync(string keyword = null, int? customerId = null,
        DateTime? createdFromUtc = null, DateTime? createdToUtc = null,
        int pageIndex = 0, int pageSize = int.MaxValue);

    /// <summary>
    /// Gets all logs whose CreatedOnUtc falls within the given UTC range (inclusive from, exclusive to).
    /// Used by the monthly report generator. Not paged - callers should bound the date range.
    /// </summary>
    Task<System.Collections.Generic.IList<SearchKeywordLog>> GetLogsByDateRangeAsync(DateTime fromUtc, DateTime toUtc);

    /// <summary>
    /// Deletes logs older than the given UTC date. Used for optional data retention/cleanup.
    /// </summary>
    Task<int> DeleteLogsOlderThanAsync(DateTime olderThanUtc);
}
