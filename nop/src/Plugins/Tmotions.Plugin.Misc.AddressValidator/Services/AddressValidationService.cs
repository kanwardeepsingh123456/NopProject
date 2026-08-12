using Nop.Services.Localization;
using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models;
using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models.Geoapify;
using Tmotions.Plugin.Misc.AddressValidator.Settings;

namespace Tmotions.Plugin.Misc.AddressValidator.Services
{
    /// <summary>
    /// Provides address validation functionality by integrating with the Geoapify geocoding
    /// service. Handles validation flow including configuration checks, ignored countries,
    /// cache lookup, external API communication, response interpretation, result caching,
    /// and validation logging.
    /// </summary>
    public class AddressValidationService : IAddressValidationService
    {
        #region Fields

        private readonly IGeoapifyGeocodingClient _geocodingClient;
        private readonly IAddressValidationCacheService _cacheService;
        private readonly IAddressValidationLogger _logger;
        private readonly AddressValidatorSettings _settings;
        protected readonly ILocalizationService _localizationService;
        #endregion

        #region Ctor
        public AddressValidationService(
         IGeoapifyGeocodingClient geocodingClient,
         IAddressValidationCacheService cacheService,
         IAddressValidationLogger logger,
         AddressValidatorSettings settings,
         ILocalizationService localizationService)
        {
            _geocodingClient = geocodingClient;
            _cacheService = cacheService;
            _logger = logger;
            _settings = settings;
            _localizationService = localizationService;
        }
        #endregion

        #region Fields

        /// <summary>
        /// Validates an address using the configured address validation provider (Geoapify).
        /// Performs validation checks based on plugin settings, ignored countries, and required
        /// address fields before attempting external API validation.
        /// 
        /// Uses cached validation results when available to avoid unnecessary API calls.
        /// Handles API failures according to the configured fail-open behavior, interprets the
        /// Geoapify response into an <see cref="AddressValidationResult"/>, caches the result,
        /// and logs the validation request, response, and outcome.
        /// </summary>
        public async Task<AddressValidationResult> ValidateAsync(AddressValidationRequest request)
        {
            if (!_settings.Enabled)
                return AddressValidationResult.Valid();

            if (IsIgnoredCountry(request.CountryCode))
                return AddressValidationResult.Valid();

            if (string.IsNullOrWhiteSpace(request.Address1) || string.IsNullOrWhiteSpace(request.City))
                return AddressValidationResult.Valid();
                                         
            var cacheKey = _cacheService.BuildCacheKey(request);

            var cached = await _cacheService.GetAsync(cacheKey);
            if (cached != null)
            {
                cached.FromCache = true;
                return cached;
            }

            GeoapifyGeocodingResponse response;
            var apiCallFailed = false;
            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(Math.Max(1000, _settings.RequestTimeoutMs) + 500));
                response = await _geocodingClient.GeocodeAsync(request, cts.Token);
            }
            catch (Exception ex)
            {
                await _logger.LogFailureAsync(request.CustomerId, cacheKey, ex);
                apiCallFailed = true;
                response = null;
            }

            if (apiCallFailed)
            {                 
                var saveAllowedMessage = await _localizationService.GetResourceAsync(
                    "Plugins.Misc.AddressValidator.Geoapify.ApiUnavailable.SaveAllowed");

                var unavailableMessage = await _localizationService.GetResourceAsync(
                    "Plugins.Misc.AddressValidator.Geoapify.ApiUnavailable.TryAgain");

                return _settings.AllowSaveIfApiFails
                    ? AddressValidationResult.FailOpen(saveAllowedMessage)
                    : AddressValidationResult.Invalid(unavailableMessage);
            }

            var inValidAddressValidation = await _localizationService.GetResourceAsync(
                            "Plugins.Misc.AddressValidator.Validation.AddressNotFound");

            var streetValidation = await _localizationService.GetResourceAsync(
                            "Plugins.Misc.AddressValidator.Validation.PartialMatch");

            var minimumConfidence = await _localizationService.GetResourceAsync(
                            "Plugins.Misc.AddressValidator.Validation.PartialMatchAccepted");

            var addressNotVerified = await _localizationService.GetResourceAsync(
                            "Plugins.Misc.AddressValidator.Validation.InsufficientConfidence");

            var result = Interpret(response, inValidAddressValidation, streetValidation, minimumConfidence, addressNotVerified);

            await _cacheService.SetAsync(cacheKey, result);

            await _logger.LogAsync(request.CustomerId, cacheKey, request, response, result);

            return result;
        }

        private AddressValidationResult Interpret
            (GeoapifyGeocodingResponse response,string inValidAddressValidation,string streetValidation,string minimumConfidence,string addressNotVerified)
        {
            var best = response.Results?.FirstOrDefault();
            
            if (best == null)
            {
                return AddressValidationResult.Invalid(inValidAddressValidation);
            }

            var rank = best.Rank;
            var confidence = rank?.Confidence ?? 0d;
            var isFullMatch = string.Equals(rank?.MatchType, GeoapifyMatchType.FullMatch, StringComparison.OrdinalIgnoreCase);
            var isBuildingLevel = string.Equals(best.ResultType, GeoapifyResultType.Building, StringComparison.OrdinalIgnoreCase);

            // High confidence: Geoapify matched a specific building/address, not just a street,
            // suburb, or city centroid, and reports its own top confidence tier for it.
            if (isFullMatch && confidence >= 0.99)
                return AddressValidationResult.Valid(confidence: AddressValidationConfidenceLevel.High);

            // Anything else is a genuinely ambiguous or coarse match (wrong house number, matched
            // only to street/suburb/city level, or Geoapify itself is unsure).
            // if (_settings.StrictValidation)
            // {
                return AddressValidationResult.Invalid(
                      streetValidation,
                      AddressValidationConfidenceLevel.Partial);
            //  }

            //if (confidence >= _settings.MinimumConfidence)
            //{
            //    return new AddressValidationResult
            //    {
            //        IsValid = true,
            //        Confidence = AddressValidationConfidenceLevel.Partial,
            //        Message = string.Format(minimumConfidence, confidence)
            //    };
            //}

            //return AddressValidationResult.Invalid(
            //    string.Format(addressNotVerified, confidence),
            //    AddressValidationConfidenceLevel.Partial);
        }
         
        private bool IsIgnoredCountry(string countryCode)
        {
            if (string.IsNullOrWhiteSpace(_settings.IgnoreCountries) || string.IsNullOrWhiteSpace(countryCode))
                return false;

            return _settings.IgnoreCountries
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Any(c => string.Equals(c, countryCode, StringComparison.OrdinalIgnoreCase));
        }
        #endregion
    }
}
