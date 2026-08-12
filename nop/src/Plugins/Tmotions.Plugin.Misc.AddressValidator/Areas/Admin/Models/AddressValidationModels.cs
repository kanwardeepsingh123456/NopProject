namespace Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models
{
    /// <summary>Normalized input passed into IAddressValidationService.ValidateAsync. Provider-neutral.</summary>
    public class AddressValidationRequest
    {
        public int CustomerId { get; set; }
        public string Address1 { get; set; }
        public string City { get; set; }
        public string StateProvince { get; set; }
        public string Country { get; set; }
        public string ZipPostalCode { get; set; }

        /// <summary>
        /// Two-letter ISO country code. Used for the "Ignore Countries" setting and passed to
        /// Geoapify as "filter=countrycode:xx" to bias/restrict the search. Populate this from
        /// ICountryService when calling in, since AddressModel/Address entities generally only
        /// carry a CountryId.
        /// </summary>
        public string CountryCode { get; set; }
    }

    public enum AddressValidationConfidenceLevel
    {
        None = 0,
        Partial = 1,
        High = 2
    }

    /// <summary>Result returned by IAddressValidationService to both the validator and the service-layer safety net.</summary>
    public class AddressValidationResult
    {
        public bool IsValid { get; set; }
        public AddressValidationConfidenceLevel Confidence { get; set; }
        public string Message { get; set; }
        public bool FromCache { get; set; }

        /// <summary>True when the result reflects "API failed, fell back to AllowSaveIfApiFails" rather than a genuine address check.</summary>
        public bool IsFailOpenResult { get; set; }

        public static AddressValidationResult Valid(bool fromCache = false, AddressValidationConfidenceLevel confidence = AddressValidationConfidenceLevel.High) =>
            new() { IsValid = true, FromCache = fromCache, Confidence = confidence };

        public static AddressValidationResult Invalid(string message, AddressValidationConfidenceLevel confidence = AddressValidationConfidenceLevel.None, bool fromCache = false) =>
            new() { IsValid = false, Message = message, Confidence = confidence, FromCache = fromCache };

        public static AddressValidationResult FailOpen(string message = null) =>
            new() { IsValid = true, IsFailOpenResult = true, Message = message };
    }
}
