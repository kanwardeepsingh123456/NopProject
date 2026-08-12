using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Plugin.Misc.SearchKeywordTracker.Domain;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Areas.Admin.Models
{
    /// <summary>
    /// Settings page model, bound to <see cref="Settings.SearchKeywordTrackerSettings"/>
    /// </summary>
    public record ConfigurationModel : BaseNopModel
    {
        public ConfigurationModel()
        {
            DownloadRangeTypes = new List<SelectListItem>();
        }

        [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Fields.Enabled")]
        public bool Enabled { get; set; }

        [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Fields.EnableLogging")]
        public bool EnableLogging { get; set; }

        [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Fields.IgnoreGuestCustomers")]
        public bool IgnoreGuestCustomers { get; set; }

        [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Fields.ReportFolder")]
        public string ReportFolder { get; set; }

        [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Fields.RetentionDays")]
        public int RetentionDays { get; set; }

        [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Fields.EnableMonthlyScheduledReport")]
        public bool EnableMonthlyScheduledReport { get; set; }

        [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Fields.EnableManualFileDownload")]
        public bool EnableManualFileDownload { get; set; }

        [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Fields.DownloadRangeType")]
        public int DownloadRangeTypeId { get; set; }

        public IList<SelectListItem> DownloadRangeTypes { get; set; }

        [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Fields.ManualFromDate")]
        [UIHint("DateNullable")]
        public DateTime? ManualFromDate { get; set; }

        [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Fields.ManualToDate")]
        [UIHint("DateNullable")]
        public DateTime? ManualToDate { get; set; }

        [NopResourceDisplayName("Plugins.Misc.SearchKeywordTracker.Fields.DownloadFolderPath")]
        public string DownloadFolderPath { get; set; }
    }
}