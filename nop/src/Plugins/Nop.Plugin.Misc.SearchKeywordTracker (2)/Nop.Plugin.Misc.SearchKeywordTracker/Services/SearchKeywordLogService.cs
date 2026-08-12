using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Data;
using Nop.Plugin.Misc.SearchKeywordTracker.Domain;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Services;

/// <summary>
/// Default implementation of <see cref="ISearchKeywordLogService"/>.
/// Uses the generic nopCommerce repository (IRepository&lt;T&gt;) rather than a bespoke
/// ADO/EF repository, per standard nopCommerce plugin architecture - a dedicated
/// repository class is unnecessary since IRepository&lt;T&gt; already provides it.
/// </summary>
public class SearchKeywordLogService : ISearchKeywordLogService
{
    private readonly IRepository<SearchKeywordLog> _searchKeywordLogRepository;

    public SearchKeywordLogService(IRepository<SearchKeywordLog> searchKeywordLogRepository)
    {
        _searchKeywordLogRepository = searchKeywordLogRepository;
    }

    /// <inheritdoc/>
    public async Task InsertLogAsync(int customerId, string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return;

        var log = new SearchKeywordLog
        {
            CustomerId = customerId,
            Keyword = keyword.Trim(),
            CreatedOnUtc = DateTime.UtcNow
        };

        // straightforward single-row insert; kept intentionally lightweight since
        // this executes on (almost) every storefront search request
        await _searchKeywordLogRepository.InsertAsync(log, publishEvent: false);
    }

    /// <inheritdoc/>
    public async Task<IPagedList<SearchKeywordLog>> SearchLogsAsync(string keyword = null, int? customerId = null,
        DateTime? createdFromUtc = null, DateTime? createdToUtc = null,
        int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var query = _searchKeywordLogRepository.Table;

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(l => l.Keyword.Contains(keyword));

        if (customerId.HasValue && customerId.Value > 0)
            query = query.Where(l => l.CustomerId == customerId.Value);

        if (createdFromUtc.HasValue)
            query = query.Where(l => l.CreatedOnUtc >= createdFromUtc.Value);

        if (createdToUtc.HasValue)
            query = query.Where(l => l.CreatedOnUtc <= createdToUtc.Value);

        query = query.OrderByDescending(l => l.CreatedOnUtc);

        return await query.ToPagedListAsync(pageIndex, pageSize);
    }

    /// <inheritdoc/>
    public async Task<IList<SearchKeywordLog>> GetLogsByDateRangeAsync(DateTime fromUtc, DateTime toUtc)
    {
        return await _searchKeywordLogRepository.GetAllAsync(query =>
            query.Where(l => l.CreatedOnUtc >= fromUtc && l.CreatedOnUtc < toUtc));
    }

    /// <inheritdoc/>
    public async Task<int> DeleteLogsOlderThanAsync(DateTime olderThanUtc)
    {
        var oldLogs = await _searchKeywordLogRepository.GetAllAsync(query =>
            query.Where(l => l.CreatedOnUtc < olderThanUtc));

        if (oldLogs.Count == 0)
            return 0;

        await _searchKeywordLogRepository.DeleteAsync(oldLogs, publishEvent: false);
        return oldLogs.Count;
    }
}
