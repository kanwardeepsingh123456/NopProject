using Nop.Core.Configuration;

namespace Tmotions.Plugin.Misc.AddressValidator.Settings
{  
    /// <summary>
    /// Represents the configuration settings for the address validation plugin.
    /// 
    /// Defines plugin behavior including enabling validation, controlling frontend and admin
    /// validation, Geoapify API communication settings, cache duration, API failure handling,
    /// logging options, ignored countries, and validation strictness rules.
    /// 
    /// These settings are stored and managed through nopCommerce's settings infrastructure
    /// by implementing <see cref="ISettings"/>.
    /// </summary>
    public class AddressValidatorSettings : ISettings
    {
        /// <summary>Master on/off switch for the whole plugin.</summary>
        public bool Enabled { get; set; }

        /// <summary>Validate addresses entered on the storefront (registration, address book, checkout).</summary>
        public bool EnableFrontendValidation { get; set; }

        /// <summary>Validate addresses created/edited in Admin > Customers > Addresses.</summary>
        public bool EnableAdminValidation { get; set; }

        /// <summary>Geoapify API key (see https://www.geoapify.com/geocoding-api - "apiKey" query parameter). Treated as a secret - never logged.</summary>
        public string GeoapifyApiKey { get; set; }

        /// <summary>HttpClient timeout, in milliseconds, for a single Geoapify API call.</summary>
        public int RequestTimeoutMs { get; set; } = 4000;

        /// <summary>How long a validated address result is cached, in hours.</summary>
        public int CacheDurationHours { get; set; } = 24 * 30;

        /// <summary>
        /// Fail-open (true) vs fail-closed (false) when Geoapify is unreachable, times out,
        /// returns a quota/auth error, or otherwise fails for reasons unrelated to the
        /// address itself. See README for the trade-off.
        /// </summary>
        public bool AllowSaveIfApiFails { get; set; } = true;

        /// <summary>Persist outbound request payloads to the AddressValidationLog table.</summary>
        public bool LogRequests { get; set; }

        /// <summary>Persist raw API response payloads to the AddressValidationLog table.</summary>
        public bool LogResponses { get; set; }

        /// <summary>
        /// Comma-separated two-letter ISO country codes to skip validation for entirely
        /// (e.g. countries you don't ship to, or where Geoapify/OpenStreetMap coverage is weak).
        /// </summary>
        public string IgnoreCountries { get; set; }

        /// <summary>
        /// When true, anything short of a Geoapify "full_match" at building level is treated as
        /// invalid. When false, lower-confidence matches are accepted (logged as a warning)
        /// rather than blocking the save. See MinimumConfidence for the numeric threshold used
        /// in non-strict mode.
        /// </summary>
        public bool StrictValidation { get; set; } = true;

        /// <summary>
        /// Geoapify-specific addition: Geoapify returns a continuous rank.confidence score
        /// (0.0-1.0) rather than Google's discrete location_type enum, so a numeric threshold
        /// is needed to decide pass/fail when StrictValidation is false. Ignored entirely when
        /// StrictValidation is true (strict mode requires match_type == "full_match" outright).
        /// </summary>
        public double MinimumConfidence { get; set; } = 0.5;
    }
}
