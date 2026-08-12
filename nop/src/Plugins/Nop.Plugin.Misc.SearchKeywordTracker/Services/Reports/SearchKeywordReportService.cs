using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Plugin.Misc.SearchKeywordTracker.Domain;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Plugins;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Services.Reports;

/// <summary>
/// Default implementation of <see cref="ISearchKeywordReportService"/>.
/// </summary>
public class SearchKeywordReportService : ISearchKeywordReportService
{
    #region Fields

    private readonly IRepository<SearchKeywordLog> _searchKeywordLogRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<CustomerCustomerRoleMapping> _customerRoleMappingRepository;
    private readonly ICustomerService _customerService;
    private readonly INopFileProvider _fileProvider;
    private readonly ILogger _logger;
    protected readonly ILocalizationService _localizationService;

    #endregion

    #region Ctor

    public SearchKeywordReportService(
        IRepository<SearchKeywordLog> searchKeywordLogRepository,
        IRepository<Customer> customerRepository,
        IRepository<CustomerCustomerRoleMapping> customerRoleMappingRepository,
        ICustomerService customerService,
        INopFileProvider fileProvider,
        ILogger logger,
        ILocalizationService localizationService)
    {
        _searchKeywordLogRepository = searchKeywordLogRepository;
        _customerRepository = customerRepository;
        _customerRoleMappingRepository = customerRoleMappingRepository;
        _customerService = customerService;
        _fileProvider = fileProvider;
        _logger = logger;
        _localizationService = localizationService;
    }
    #endregion

    #region Methods

    /// <summary>
    /// Retrieves and aggregates search keyword log data for the specified date range.
    /// Groups searches by keyword, calculates the search count, collects unique customer
    /// email addresses, and optionally excludes guest customer searches.
    /// </summary>
    /// <param name="fromUtc">The start date and time in UTC for the report range.</param>
    /// <param name="toUtc">The end date and time in UTC for the report range.</param>
    /// <param name="ignoreGuestCustomers">
    /// A value indicating whether searches performed by guest customers should be excluded.
    /// </param>
    /// <returns>
    /// A list of aggregated search keyword report items containing keyword statistics
    /// and customer information.
    /// </returns>

    public async Task<IList<SearchKeywordReportItem>> GetAggregatedReportAsync(DateTime? fromUtc, DateTime toUtc, bool ignoreGuestCustomers)
    {

        var logsQuery = _searchKeywordLogRepository.Table
            .Where(l => l.CreatedOnUtc < toUtc);

        // Only apply the lower bound if we have a previous successful run;
        // otherwise include all historical data
        if (fromUtc.HasValue)
            logsQuery = logsQuery.Where(l => l.CreatedOnUtc >= fromUtc.Value);

        var joined =
            from log in logsQuery
            join customer in _customerRepository.Table on log.CustomerId equals customer.Id
            where !customer.Deleted
            select new { log.Keyword, customer.Id, customer.Email,log.CreatedOnUtc };

        if (ignoreGuestCustomers)
        {
            var guestRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.GuestsRoleName);
            if (guestRole != null)
            {
                var guestCustomerIds = _customerRoleMappingRepository.Table
                    .Where(m => m.CustomerRoleId == guestRole.Id)
                    .Select(m => m.CustomerId);

                joined = joined.Where(x => !guestCustomerIds.Contains(x.Id));
            }
        }

        var rows = await joined.ToListAsync();

        var report = rows
                  .GroupBy(x => x.Keyword.ToLowerInvariant())
                  .Select(g =>
                  {
                      var latest = g
                          .OrderByDescending(x => x.CreatedOnUtc) 
                          .First();
                  
                      return new SearchKeywordReportItem
                      {
                           Keyword = latest.Keyword,
                  
                          SearchCount = g.Count(),
                  
                          CustomerEmails = string.Join(";",
                              g.Select(x => x.Email)
                               .Where(email => !string.IsNullOrWhiteSpace(email))
                               .Distinct(StringComparer.OrdinalIgnoreCase))
                      };
                  })
                  .OrderByDescending(x => x.SearchCount)
                  .ThenBy(x => x.Keyword)
                  .ToList();

        return report;
    }


    /// <summary>
    /// Generates an Excel report containing aggregated search keyword data
    /// for the specified date range. Creates the report folder if required,
    /// exports keyword statistics to an Excel file, saves the file, and logs
    /// the report generation result.
    /// </summary>
    /// <param name="fromUtc">The start date and time in UTC for the report period.</param>
    /// <param name="toUtc">The end date and time in UTC for the report period.</param>
    /// <param name="ignoreGuestCustomers">
    /// A value indicating whether searches from guest customers should be excluded.
    /// </param>
    /// <param name="reportFolder">The folder path where the generated report should be stored.</param>
    /// <returns>
    /// The full path of the generated Excel report file.
    /// </returns>
    public async Task<string> GenerateScheduledSearchKeywordReportAsync(DateTime? fromUtc, DateTime? toUtc, bool ignoreGuestCustomers, string reportFolder)
    {
        var effectiveToUtc = toUtc ?? DateTime.UtcNow;

        var report = await GetAggregatedReportAsync(fromUtc, effectiveToUtc, ignoreGuestCustomers);

        var folder = ResolveReportFolder(reportFolder);
        var fileName = $"{await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.SearchKeywordReport")}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xlsx";
        var filePath = _fileProvider.Combine(folder, fileName);

        using (var workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add(await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.SearchKeywords"));

            worksheet.Cell(1, 1).Value = await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.Keyword");
            worksheet.Cell(1, 2).Value = await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.SearchCount");
            worksheet.Cell(1, 3).Value = await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.CustomerEmails");
            worksheet.Range(1, 1, 1, 3).Style.Font.Bold = true;

            var row = 2;
            foreach (var item in report)
            {
                worksheet.Cell(row, 1).Value = item.Keyword;
                worksheet.Cell(row, 2).Value = item.SearchCount;
                worksheet.Cell(row, 3).Value = item.CustomerEmails;
                row++;
            }

            worksheet.Columns().AdjustToContents();

            await using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            await _fileProvider.WriteAllBytesAsync(filePath, stream.ToArray());
        }
        var message = string.Format(
                      await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.Log.GeneratedMonthlyReport"),
                      fileName,
                      report.Count);

        await _logger.InformationAsync(message);

        return filePath;
    }

    /// <summary>
    /// Resolves the physical folder path used for storing search keyword reports.
    /// Supports default, absolute, and relative folder paths, creates the directory
    /// if it does not exist, and returns the resolved folder location.
    /// </summary>
    /// <param name="reportFolder">
    /// The configured report folder path. Can be an absolute path or a path relative
    /// to the application's files directory.
    /// </param>
    /// <returns>
    /// The resolved physical folder path where report files are stored.
    /// </returns>
    public string ResolveReportFolder(string reportFolder)
    {
        string folder;
        if (string.IsNullOrWhiteSpace(reportFolder))
            folder = _fileProvider.GetAbsolutePath("files", SearchKeywordTrackerDefaults.DefaultReportFolder);
        else if (Path.IsPathRooted(reportFolder))
            folder = reportFolder; // admin configured an absolute path
        else
            folder = _fileProvider.GetAbsolutePath("files", reportFolder); // relative to ~/App_Data

        if (!_fileProvider.DirectoryExists(folder))
            _fileProvider.CreateDirectory(folder);

        return folder;
    }

    /// <summary>
    /// Removes old search keyword report files that exceed the configured retention period.
    /// Finds report files in the configured folder, checks their last modified date,
    /// deletes expired files, and returns the number of deleted reports.
    /// </summary>
    /// <param name="reportFolder">
    /// The configured folder path containing generated report files.
    /// </param>
    /// <param name="retentionDays">
    /// The number of days reports should be retained before deletion.
    /// </param>
    /// <returns>
    /// The number of report files deleted during cleanup.
    /// </returns>
    public int CleanupOldReports(string reportFolder, int retentionDays)
    {
        if (retentionDays <= 0)
            return 0;

        var folder = ResolveReportFolder(reportFolder);
        if (!_fileProvider.DirectoryExists(folder))
            return 0;

        var cutoff = DateTime.UtcNow.AddDays(-retentionDays);
        var deleted = 0;

        var reportPrefix = _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.SearchKeywordReport");

        foreach (var file in _fileProvider.GetFiles(folder, $"{reportPrefix}_*.xlsx"))
        {
            var lastWriteUtc = _fileProvider.GetLastWriteTimeUtc(file);
            if (lastWriteUtc >= cutoff)
                continue;

            _fileProvider.DeleteFile(file);
            deleted++;
        }

        return deleted;
    }

    /// <summary>
    /// Retrieves the path of the most recently generated search keyword report
    /// from the configured report folder.
    /// </summary>
    /// <param name="reportFolder">
    /// The configured folder path containing generated report files.
    /// </param>
    /// <returns>
    /// The full path of the latest report file if one exists; otherwise, <c>null</c>.
    /// </returns>
    public string GetLatestReportFilePath(string reportFolder)
    {
        var folder = ResolveReportFolder(reportFolder);
        if (!_fileProvider.DirectoryExists(folder))
            return null;

        var reportPrefix = _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.SearchKeywordReport");

        return _fileProvider.GetFiles(folder, $"{reportPrefix}_*.xlsx")
            .OrderByDescending(file => _fileProvider.GetLastWriteTimeUtc(file))
            .FirstOrDefault();
    }

    /// <summary>
    /// Generates an Excel report containing search keyword statistics for the specified
    /// date range. Aggregates search counts, retrieves customer email addresses,
    /// creates the report file, and saves it to the specified destination folder.
    /// </summary>
    /// <param name="fromUtc">The start date and time in UTC for the report period.</param>
    /// <param name="toUtc">The end date and time in UTC for the report period.</param>
    /// <param name="destinationFolder">The folder where the generated report will be saved.</param>
    /// <returns>
    /// The full path of the generated Excel report file if search data exists;
    /// otherwise, <c>null</c>.
    /// </returns>

    public async Task<string> GenerateExcelReportAsync(DateTime fromUtc, DateTime toUtc, string destinationFolder)
    {
       var rawLogs = await (from log in _searchKeywordLogRepository.Table
                             join customer in _customerRepository.Table
                             on log.CustomerId equals customer.Id into customerJoin
                             from customer in customerJoin.DefaultIfEmpty()
                             where log.CreatedOnUtc >= fromUtc
                                && log.CreatedOnUtc <= toUtc
                             select new
                             {
                                 log.Keyword,
                                 log.CreatedOnUtc,
                                 CustomerEmail = customer != null ? customer.Email : null
                             })
                     .ToListAsync();

        if (!rawLogs.Any())
            return null;

        var report = rawLogs
            .GroupBy(x => x.Keyword.ToLowerInvariant())
            .Select(g =>
            {
                var latest = g
                    .OrderByDescending(x => x.CreatedOnUtc)
                    .First();

                return new SearchKeywordReportItem
                {
                    Keyword = latest.Keyword,

                    SearchCount = g.Count(),

                    CustomerEmails = string.Join(";",
                        g.Select(x => x.CustomerEmail)
                         .Where(email => !string.IsNullOrWhiteSpace(email))
                         .Distinct(StringComparer.OrdinalIgnoreCase))
                };
            })
            .OrderByDescending(x => x.SearchCount)
            .ThenBy(x => x.Keyword)
            .ToList();

        var message = await _localizationService.GetResourceAsync(
            "Plugins.Misc.SearchKeywordTracker.DownloadPathNotConfigure");

        var resolvedFolder = ResolveFolderPath(destinationFolder, message);
        if (!Directory.Exists(resolvedFolder))
            Directory.CreateDirectory(resolvedFolder);

        var reportPrefix = await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.SearchKeywords");
        var fileName = $"{reportPrefix}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xlsx";
        var filePath = Path.Combine(resolvedFolder, fileName);

        using (var workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add(
                await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.SearchKeywords"));

            worksheet.Cell(1, 1).Value = await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.Keyword");
            worksheet.Cell(1, 2).Value = await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.SearchCount");
            worksheet.Cell(1, 3).Value = await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.CustomerEmails");

            var row = 2;
            foreach (var item in report)
            {
                worksheet.Cell(row, 1).Value = item.Keyword;
                worksheet.Cell(row, 2).Value = item.SearchCount;
                worksheet.Cell(row, 3).Value = item.CustomerEmails;
                row++;
            }

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(filePath);
        }

        return filePath;
    }

    //public async Task<string> GenerateExcelReportAsync(DateTime fromUtc, DateTime toUtc, string destinationFolder)
    //{
    //    var rawLogs = await _searchKeywordLogRepository.Table
    //        .Where(l => l.CreatedOnUtc >= fromUtc && l.CreatedOnUtc <= toUtc)
    //        .ToListAsync();

    //    if (!rawLogs.Any())
    //        return null;

    //    var records = rawLogs
    //        .GroupBy(l => l.Keyword.ToLowerInvariant())
    //        .Select(g => new
    //        {
    //            Keyword = g.First().Keyword,
    //            SearchCount = g.Count(),
    //            CustomerIds = g.Select(x => x.CustomerId).Distinct().ToList()
    //        })
    //        .ToList();

    //    var message = await _localizationService.GetResourceAsync(
    //        "Plugins.Misc.SearchKeywordTracker.DownloadPathNotConfigure");

    //    var resolvedFolder = ResolveFolderPath(destinationFolder, message);
    //    if (!Directory.Exists(resolvedFolder))
    //        Directory.CreateDirectory(resolvedFolder);

    //    var reportPrefix = await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.SearchKeywords");
    //    var fileName = $"{reportPrefix}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xlsx";
    //    var filePath = Path.Combine(resolvedFolder, fileName);

    //    var report = new List<(string Keyword, int SearchCount, string CustomerEmails)>();

    //    foreach (var record in records)
    //    {
    //        var emails = new List<string>();
    //        foreach (var customerId in record.CustomerIds)
    //        {
    //            var customer = await _customerService.GetCustomerByIdAsync(customerId);
    //            if (customer != null && !string.IsNullOrWhiteSpace(customer.Email))
    //                emails.Add(customer.Email);
    //        }
    //        report.Add((record.Keyword, record.SearchCount, string.Join(", ", emails)));
    //    }

    //    using (var workbook = new XLWorkbook())
    //    {
    //        var worksheet = workbook.Worksheets.Add(
    //            await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.SearchKeywords"));

    //        worksheet.Cell(1, 1).Value = await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.Keyword");
    //        worksheet.Cell(1, 2).Value = await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.SearchCount");
    //        worksheet.Cell(1, 3).Value = await _localizationService.GetResourceAsync("Plugins.Misc.SearchKeywordTracker.CustomerEmails");

    //        var row = 2;
    //        foreach (var item in report)
    //        {
    //            worksheet.Cell(row, 1).Value = item.Keyword;
    //            worksheet.Cell(row, 2).Value = item.SearchCount;
    //            worksheet.Cell(row, 3).Value = item.CustomerEmails;
    //            row++;
    //        }

    //        worksheet.Columns().AdjustToContents();
    //        workbook.SaveAs(filePath);
    //    }

    //    return filePath;
    //}

    /// <summary>
    /// Resolves a folder path that may be absolute (e.g. C:\Exports\...) or relative
    /// to ~/App_Data, into an absolute physical path.
    /// </summary>
    private static string ResolveFolderPath(string folderPath, string errormessage)
    {

        if (string.IsNullOrWhiteSpace(folderPath))
            throw new ArgumentException(errormessage);

        if (Path.IsPathRooted(folderPath))
            return folderPath;

        return Path.Combine(CommonHelper.DefaultFileProvider.MapPath("~/wwwroot/files"), folderPath);
    }

    /// <summary>
    /// Inserts a search keyword log entry for the specified customer.
    /// Ignores empty or whitespace-only keywords and records the search
    /// keyword along with the customer identifier and the current UTC timestamp.
    /// </summary>
    /// <param name="customerId">The identifier of the customer who performed the search.</param>
    /// <param name="keyword">The search keyword to be logged.</param>
    /// <returns>A task that represents the asynchronous insert operation.</returns>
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

        await _searchKeywordLogRepository.InsertAsync(log, publishEvent: false);
    }

    /// <summary>
    /// Searches search keyword log entries using the specified filtering criteria
    /// and returns the results as a paged list ordered by creation date in descending order.
    /// </summary>
    /// <param name="keyword">The keyword used to filter search log entries.</param>
    /// <param name="customerId">The identifier of the customer whose search logs should be returned.</param>
    /// <param name="createdFromUtc">The start date and time in UTC for filtering search logs.</param>
    /// <param name="createdToUtc">The end date and time in UTC for filtering search logs.</param>
    /// <param name="pageIndex">The zero-based index of the page to retrieve.</param>
    /// <param name="pageSize">The number of records to include in each page.</param>
    /// <returns>
    /// A paged list of <see cref="SearchKeywordLog"/> entities matching the specified criteria.
    /// </returns>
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

    /// <summary>
    /// Retrieves all search keyword log entries within the specified date range.
    /// </summary>
    /// <param name="fromUtc">The start date and time in UTC for the search range.</param>
    /// <param name="toUtc">The end date and time in UTC for the search range.</param>
    /// <returns>
    /// A list of <see cref="SearchKeywordLog"/> entries whose creation date falls
    /// within the specified date range.
    /// </returns>
    public async Task<IList<SearchKeywordLog>> GetLogsByDateRangeAsync(DateTime fromUtc, DateTime toUtc)
    {
        return await _searchKeywordLogRepository.GetAllAsync(query =>
            query.Where(l => l.CreatedOnUtc >= fromUtc && l.CreatedOnUtc < toUtc));
    }

    /// <summary>
    /// Deletes search keyword log entries older than the specified UTC date.
    /// Retrieves matching records, removes them from the database, and returns
    /// the number of deleted log entries.
    /// </summary>
    /// <param name="olderThanUtc">
    /// The UTC date and time before which search keyword logs should be deleted.
    /// </param>
    /// <returns>
    /// The number of search keyword log entries deleted.
    /// </returns>
    public async Task<int> DeleteLogsOlderThanAsync(DateTime olderThanUtc)
    {
        var oldLogs = await _searchKeywordLogRepository.GetAllAsync(query =>
            query.Where(l => l.CreatedOnUtc < olderThanUtc));

        if (oldLogs.Count == 0)
            return 0;

        await _searchKeywordLogRepository.DeleteAsync(oldLogs, publishEvent: false);
        return oldLogs.Count;
    }

    #endregion
}