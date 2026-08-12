using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Nop.Core;
using Nop.Core.Infrastructure;
using Nop.Plugin.Misc.SearchKeywordTracker.Areas.Admin.Models;
using Nop.Plugin.Misc.SearchKeywordTracker.Domain;
using Nop.Plugin.Misc.SearchKeywordTracker.Services;
using Nop.Plugin.Misc.SearchKeywordTracker.Services.Reports;
using Nop.Plugin.Misc.SearchKeywordTracker.Settings;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Models.Extensions;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Areas.Admin.Controllers
{
    /// <summary>
    /// Admin controller: plugin settings, the search-logs grid, and the reports page.
    /// </summary>
    [Area(AreaNames.ADMIN)]
    [AuthorizeAdmin]
    [AutoValidateAntiforgeryToken]
    public class SearchKeywordTrackerController : BasePluginController
    {
        private readonly ISettingService _settingService;
        private readonly ISearchKeywordLogService _searchKeywordLogService;
        private readonly ISearchKeywordReportService _searchKeywordReportService;
        private readonly IPermissionService _permissionService;
        private readonly INotificationService _notificationService;
        private readonly ILocalizationService _localizationService;
        private readonly SearchKeywordTrackerSettings _settings;
        private readonly INopFileProvider _fileProvider;
        public SearchKeywordTrackerController(
            ISettingService settingService,
            ISearchKeywordLogService searchKeywordLogService,
            ISearchKeywordReportService searchKeywordReportService,
            IPermissionService permissionService,
            INotificationService notificationService,
            ILocalizationService localizationService,
            SearchKeywordTrackerSettings settings,
            INopFileProvider fileProvider)
        {
            _settingService = settingService;
            _searchKeywordLogService = searchKeywordLogService;
            _searchKeywordReportService = searchKeywordReportService;
            _permissionService = permissionService;
            _notificationService = notificationService;
            _localizationService = localizationService;
            _settings = settings;
            _fileProvider = fileProvider;
        }

        #region Settings

        public async Task<IActionResult> Configure()
        {
            var settings = await _settingService.LoadSettingAsync<SearchKeywordTrackerSettings>();

            var model = new ConfigurationModel
            {
                Enabled = settings.Enabled,
                EnableLogging = settings.EnableLogging,
                IgnoreGuestCustomers = settings.IgnoreGuestCustomers,
                ReportFolder = settings.ReportFolder,
               // RetentionDays = settings.RetentionDays,
               // EnableMonthlyScheduledReport = settings.EnableMonthlyScheduledReport
            };

            return View("~/Plugins/Misc.SearchKeywordTracker/Areas/Admin/Views/SearchKeywordTracker/Configure.cshtml", model);
        }

        [HttpPost]
        public async Task<IActionResult> Configure(ConfigurationModel model)
        {
            if (!ModelState.IsValid)
                return await Configure();

            var settings = await _settingService.LoadSettingAsync<SearchKeywordTrackerSettings>();
            settings.Enabled = model.Enabled;
            settings.EnableLogging = model.EnableLogging;
            settings.IgnoreGuestCustomers = model.IgnoreGuestCustomers;
            settings.ReportFolder = model.ReportFolder;
            //settings.RetentionDays = model.RetentionDays;
            // settings.EnableMonthlyScheduledReport = model.EnableMonthlyScheduledReport;

            await _settingService.SaveSettingAsync(settings);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

            return await Configure();
        }

        #endregion

        #region Search logs

        public async Task<IActionResult> SearchLogs()
        {
            var searchModel = new SearchLogSearchModel();
            searchModel.SetGridPageSize();

            return View("~/Plugins/Misc.SearchKeywordTracker/Areas/Admin/Views/SearchKeywordTracker/SearchLogs.cshtml", searchModel);
        }

        [HttpPost]
        public async Task<IActionResult> SearchLogsList(SearchLogSearchModel searchModel)
        {
            var logs = await _searchKeywordLogService.SearchLogsAsync(
                keyword: searchModel.SearchKeyword,
                customerId: searchModel.SearchCustomerId > 0 ? searchModel.SearchCustomerId : (int?)null,
                pageIndex: searchModel.Page - 1,
                pageSize: searchModel.PageSize);

            var model = await new SearchLogListModel().PrepareToGridAsync(
                     searchModel,
                     logs,
                     () => logs.SelectAwait(async log => new SearchLogModel
                     {
                         Id = log.Id,
                         Keyword = log.Keyword,
                         CustomerId = log.CustomerId,
                         CreatedOnUtc = log.CreatedOnUtc
                     }));

            return Json(model);
            
        }

        #endregion

        #region Reports

        public async Task<IActionResult> Reports()
        { 
            return View("~/Plugins/Misc.SearchKeywordTracker/Areas/Admin/Views/SearchKeywordTracker/Reports.cshtml", new ReportSearchModel());
        }

        /// <summary>
        /// Returns a live, in-browser preview of the current month's aggregated keyword data
        /// (same grouping logic used by the Excel export) - grid data endpoint.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ReportsList(ReportSearchModel searchModel)
        {
            var settings = await _settingService.LoadSettingAsync<SearchKeywordTrackerSettings>();

            var now = DateTime.UtcNow;
            var fromUtc = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var toUtc = fromUtc.AddMonths(1);

            var report = await _searchKeywordReportService.GetAggregatedReportAsync(fromUtc, toUtc, settings.IgnoreGuestCustomers);

            // aggregation already happened in a single DB round trip inside the report service;
            // wrap the already-materialized in-memory list in a standard IPagedList<T> so this
            // grid uses the exact same PrepareToGridAsync convention as SearchLogsList
            var pagedReport = new Nop.Core.PagedList<SearchKeywordReportItem>(report, searchModel.Page - 1, searchModel.PageSize);

            var model = await new ReportListModel().PrepareToGridAsync(
                     searchModel,
                     pagedReport,
                     () => pagedReport.SelectAwait(async log => new ReportItemModel
                     {
                         Keyword = log.Keyword,
                         SearchCount = log.SearchCount,
                         CustomerEmails = log.CustomerEmails
                     }));

            return Json(model);
        }
                                                                                                                                                                                                                                                
        /// <summary>
        /// Manually triggers generation of the previous month's Excel report on demand,
        /// independent of the monthly scheduled task.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GenerateReportNow()
        {
            var settings = await _settingService.LoadSettingAsync<SearchKeywordTrackerSettings>();

            var now = DateTime.UtcNow;
            var firstOfCurrentMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var fromUtc = firstOfCurrentMonth.AddMonths(-1);
            var toUtc = firstOfCurrentMonth;

            var filePath = await _searchKeywordReportService.GenerateMonthlyExcelReportAsync(
                fromUtc, toUtc, settings.IgnoreGuestCustomers, settings.ReportFolder);

            _notificationService.SuccessNotification($"Report generated: {filePath}");

            return RedirectToAction("Reports");
        }

        /// <summary>
        /// Downloads the most recently generated Excel report file.
        /// This is the "downloadable" half of the scheduled-task requirement: the task itself
        /// runs in the background with no HTTP context and can only write to disk, so serving
        /// the file to a browser is handled here, in a normal controller action, by reading the
        /// same file back from the configured report folder on demand.
        /// </summary>
        public async Task<IActionResult> DownloadLatestReport()
        {
            var settings = await _settingService.LoadSettingAsync<SearchKeywordTrackerSettings>();

            var filePath = _searchKeywordReportService.GetLatestReportFilePath(settings.ReportFolder);
            if (string.IsNullOrEmpty(filePath) || !System.IO.File.Exists(filePath))
            {
                _notificationService.ErrorNotification("No report has been generated yet.");
                return RedirectToAction("Reports");
            }

            var fileName = System.IO.Path.GetFileName(filePath);
            var bytes = await System.IO.File.ReadAllBytesAsync(filePath);

            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        public async Task<IActionResult> DownloadReportNow()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermission.Configuration.MANAGE_PLUGINS))
                return AccessDeniedView();

            var now = DateTime.UtcNow;
            var fromUtc = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var toUtc = now;

            var filePath = await _searchKeywordReportService.GenerateMonthlyExcelReportAsync(
                fromUtc, toUtc, _settings.IgnoreGuestCustomers, _settings.ReportFolder);

            var bytes = await _fileProvider.ReadAllBytesAsync(filePath);
            var fileName = _fileProvider.GetFileName(filePath);

            return File(bytes, MimeTypes.TextXlsx, fileName);
        }
        #endregion
    }
}