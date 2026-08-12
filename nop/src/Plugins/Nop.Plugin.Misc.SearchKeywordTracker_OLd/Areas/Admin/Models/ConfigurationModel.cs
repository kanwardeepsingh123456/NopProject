using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Misc.SearchKeywordTracker.Areas.Admin.Models
{
    /// <summary>
    /// Settings page model, bound to <see cref="Settings.SearchKeywordTrackerSettings"/>
    /// </summary>
    public record ConfigurationModel : BaseNopModel
    {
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
    }
}