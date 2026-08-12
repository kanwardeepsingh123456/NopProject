using Nop.Core;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Tmotions.Plugin.Misc.AddressValidator.Settings;

namespace Tmotions.Plugin.Misc.AddressValidator
{
    public class AddressValidatorPlugin : BasePlugin, IMiscPlugin
    {
        private readonly ISettingService _settingService;
        private readonly ILocalizationService _localizationService;
        private readonly IWebHelper _webHelper;

        public AddressValidatorPlugin(
            ISettingService settingService,
            ILocalizationService localizationService,
            IWebHelper webHelper)
        {
            _settingService = settingService;
            _localizationService = localizationService;
            _webHelper = webHelper;
        }

        public override string GetConfigurationPageUrl()
        {
            return $"{_webHelper.GetStoreLocation()}Admin/AddressValidator/Configure";
        }

        public override async Task InstallAsync()
        {
            await _settingService.SaveSettingAsync(new AddressValidatorSettings
            {
                Enabled = false,
                EnableFrontendValidation = true,
                EnableAdminValidation = true,
                RequestTimeoutMs = 4000,
                CacheDurationHours = 24 * 30,
                AllowSaveIfApiFails = true,
                LogRequests = false,
                LogResponses = false,
                StrictValidation = true,
                MinimumConfidence = 0.5,
                IgnoreCountries = string.Empty
            });

            await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
            {
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.Enabled"] = "Enable plugin",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.Enabled.Hint"] = "Master on/off switch for address validation.",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.EnableFrontendValidation"] = "Enable frontend validation",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.EnableFrontendValidation.Hint"] = "Validate addresses entered on the storefront (registration, address book, checkout).",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.EnableAdminValidation"] = "Enable admin validation",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.EnableAdminValidation.Hint"] = "Validate addresses created or edited in Admin > Customers > Addresses.",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.GeoapifyApiKey"] = "Geoapify API key",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.GeoapifyApiKey.Hint"] = "Your Geoapify Geocoding API key (see geoapify.com).",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.RequestTimeoutMs"] = "Request timeout (ms)",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.RequestTimeoutMs.Hint"] = "How long to wait for a Geoapify response before treating the call as failed.",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.CacheDurationHours"] = "Cache duration (hours)",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.CacheDurationHours.Hint"] = "How long a validated address result is cached before being re-checked.",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.AllowSaveIfApiFails"] = "Allow save if API fails",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.AllowSaveIfApiFails.Hint"] = "If enabled, addresses are saved (fail-open) when Geoapify is unreachable. If disabled, the save is blocked (fail-closed) until verification succeeds.",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.LogRequests"] = "Log requests",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.LogRequests.Hint"] = "Persist outbound request payloads to the validation log.",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.LogResponses"] = "Log responses",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.LogResponses.Hint"] = "Persist raw Geoapify response payloads to the validation log.",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.IgnoreCountries"] = "Ignore countries",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.IgnoreCountries.Hint"] = "Comma-separated two-letter ISO country codes to skip validation for.",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.StrictValidation"] = "Strict validation",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.StrictValidation.Hint"] = "When enabled, anything short of a Geoapify full-match at building level is treated as invalid.",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.MinimumConfidence"] = "Minimum confidence (non-strict mode)",
                ["Plugins.Misc.Tmotions.AddressValidator.Fields.MinimumConfidence.Hint"] = "0.0-1.0. Used only when Strict validation is off: Geoapify matches below this confidence score are rejected, matches at or above it are accepted with a warning.",
                ["Plugins.Misc.Tmotions.AddressValidator.Validation.Invalid"] = "We couldn't verify this address. Please check the street, city, state/province and zip/postal code and try again.",
                ["Plugins.Misc.Tmotions.AddressValidator.Validation.ServiceUnavailable"] = "Address verification is temporarily unavailable. Please try again shortly.",
                ["Plugins.Misc.AddressValidator.Geoapify.AddressRejected"] = "Geoapify address validation: address rejected (hash {0}). {1}",
                ["Plugins.Misc.AddressValidator.Geoapify.ApiError"] = "Geoapify address validation: API returned HTTP {0} ('{1}') for address hash {2} - check API key/quota. {3}",
                ["Plugins.Misc.AddressValidator.Geoapify.RequestFailed"] = "Geoapify address validation: request failed for address hash {0}.",
                ["Plugins.Misc.AddressValidator.Geoapify.ApiUnavailable.SaveAllowed"] = "Geoapify address verification was unreachable; save was allowed.",
                ["Plugins.Misc.AddressValidator.Geoapify.ApiUnavailable.TryAgain"] = "Address verification is temporarily unavailable. Please try again shortly.",
                ["Plugins.Misc.AddressValidator.Validation.AddressNotFound"] = "We couldn't find this address. Please check the street, city, state/province and zip/postal code.",
                ["Plugins.Misc.AddressValidator.Validation.PartialMatch"] = "We couldn't verify this address precisely. Please double-check the street number, city, state/province and zip/postal code.",
                ["Plugins.Misc.AddressValidator.Validation.PartialMatchAccepted"] = "Address accepted with a partial match (confidence {0:0.00}, strict validation is off).",
                ["Plugins.Misc.AddressValidator.Validation.InsufficientConfidence"] = "We couldn't verify this address with sufficient confidence (confidence {0:0.00}).",
                ["Plugins.Misc.AddressValidator.Validation.AddressNotDeliverable"] = "This address could not be verified as deliverable.",
                ["Plugins.Misc.AddressValidator.Validation.Configure.Saved"] = "Settings saved successfully."
,            });

            await base.InstallAsync();
        }

        public override async Task UninstallAsync()
        {
            await _settingService.DeleteSettingAsync<AddressValidatorSettings>();
            await _localizationService.DeleteLocaleResourcesAsync("Plugins.Misc.Tmotions.AddressValidator");
            await base.UninstallAsync();
        }
    }
}
