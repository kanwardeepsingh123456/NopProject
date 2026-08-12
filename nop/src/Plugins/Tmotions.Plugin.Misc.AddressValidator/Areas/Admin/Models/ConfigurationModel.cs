using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models
{
    public record ConfigurationModel : BaseNopModel
    {
        [NopResourceDisplayName("Plugins.Misc.Tmotions.AddressValidator.Fields.Enabled")]
        public bool Enabled { get; set; }

        [NopResourceDisplayName("Plugins.Misc.Tmotions.AddressValidator.Fields.EnableFrontendValidation")]
        public bool EnableFrontendValidation { get; set; }

        [NopResourceDisplayName("Plugins.Misc.Tmotions.AddressValidator.Fields.EnableAdminValidation")]
        public bool EnableAdminValidation { get; set; }

        [NopResourceDisplayName("Plugins.Misc.Tmotions.AddressValidator.Fields.GeoapifyApiKey")]
        //[DataType(DataType.Password)]
        public string GeoapifyApiKey { get; set; }

        [NopResourceDisplayName("Plugins.Misc.Tmotions.AddressValidator.Fields.RequestTimeoutMs")]
        public int RequestTimeoutMs { get; set; }

        [NopResourceDisplayName("Plugins.Misc.Tmotions.AddressValidator.Fields.CacheDurationHours")]
        public int CacheDurationHours { get; set; }

        [NopResourceDisplayName("Plugins.Misc.Tmotions.AddressValidator.Fields.AllowSaveIfApiFails")]
        public bool AllowSaveIfApiFails { get; set; }

        [NopResourceDisplayName("Plugins.Misc.Tmotions.AddressValidator.Fields.LogRequests")]
        public bool LogRequests { get; set; }

        [NopResourceDisplayName("Plugins.Misc.Tmotions.AddressValidator.Fields.LogResponses")]
        public bool LogResponses { get; set; }

        [NopResourceDisplayName("Plugins.Misc.Tmotions.AddressValidator.Fields.IgnoreCountries")]
        public string IgnoreCountries { get; set; }

        [NopResourceDisplayName("Plugins.Misc.Tmotions.AddressValidator.Fields.StrictValidation")]
        public bool StrictValidation { get; set; }

        [NopResourceDisplayName("Plugins.Misc.Tmotions.AddressValidator.Fields.MinimumConfidence")]
        public double MinimumConfidence { get; set; }
    }
}
