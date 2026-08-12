using System.Text.Json;
using Nop.Data;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models;
using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models.Domain;
using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models.Geoapify;
using Tmotions.Plugin.Misc.AddressValidator.Settings;

namespace Tmotions.Plugin.Misc.AddressValidator.Services
{
    /// <summary>
    /// Provides logging functionality for address validation operations.
    /// Stores address validation requests, responses, validation results, cache information,
    /// and failure details using the custom address validation log repository and nopCommerce
    /// logging infrastructure.
    /// </summary>
    public class AddressValidationLogger : IAddressValidationLogger
    {
        #region Fields

        private readonly IRepository<AddressValidationLog> _logRepository;
        private readonly ILogger _nopLogger;
        private readonly AddressValidatorSettings _settings;
        protected readonly ILocalizationService _localizationService;
        #endregion

        #region Ctor
        public AddressValidationLogger(IRepository<AddressValidationLog> logRepository,
            ILogger nopLogger,
            AddressValidatorSettings settings,
            ILocalizationService localizationService)
        {
            _logRepository = logRepository;
            _nopLogger = nopLogger;
            _settings = settings;
            _localizationService = localizationService;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Logs the address validation request and response details into the custom
        /// <see cref="AddressValidationLog"/> table. Stores validation status, confidence level,
        /// cache usage information, and optionally the serialized request and response payloads
        /// based on plugin logging settings.
        /// If the address validation fails, writes a warning entry to the nopCommerce logger
        /// using the localized rejection message.
        /// </summary>
        public async Task LogAsync(int customerId, string addressHash, AddressValidationRequest request,
            GeoapifyGeocodingResponse rawResponse, AddressValidationResult result)
        {
            var entry = new AddressValidationLog
            {
                CustomerId = customerId,
                AddressHash = addressHash,
                IsValid = result.IsValid,
                ConfidenceId = (int)result.Confidence,
                FromCache = result.FromCache,
                CreatedOnUtc = DateTime.UtcNow,
                RequestPayload = _settings.LogRequests ? JsonSerializer.Serialize(request) : null,
                ResponsePayload = _settings.LogResponses && rawResponse != null ? JsonSerializer.Serialize(rawResponse) : null
            };

            await _logRepository.InsertAsync(entry);

            if (!result.IsValid)
            {
                var message = await _localizationService.GetResourceAsync(
                                    "Plugins.Misc.AddressValidator.Geoapify.AddressRejected");
                if (message != null)
                {
                    await _nopLogger.WarningAsync(
                        string.Format(message, addressHash, result.Message));
                }
            }
        }

        /// <summary>
        /// Logs address validation failures caused by external Geoapify API errors or unexpected
        /// exceptions. For Geoapify API failures, logs a formatted error message containing the
        /// API status code, Geoapify error details, address hash, and exception message.
        /// For other exceptions, logs a generic request failure message along with the exception
        /// details using the nopCommerce logger.
        /// </summary>
        public async Task LogFailureAsync(int customerId, string addressHash, Exception exception)
        {
            if (exception is GeoapifyApiException apiEx)
            {
                var errorMessage = await _localizationService.GetResourceAsync(
                                         "Plugins.Misc.AddressValidator.Geoapify.ApiError");

                await _nopLogger.ErrorAsync(
                    string.Format(
                        errorMessage,
                        (int)apiEx.StatusCode,
                        apiEx.GeoapifyError,
                        addressHash,
                        apiEx.Message));
                return;
            }

            var message = await _localizationService.GetResourceAsync(
                                    "Plugins.Misc.AddressValidator.Geoapify.RequestFailed");

            await _nopLogger.ErrorAsync(
                string.Format(message, addressHash),
                exception);
        }
        #endregion

    }
}
