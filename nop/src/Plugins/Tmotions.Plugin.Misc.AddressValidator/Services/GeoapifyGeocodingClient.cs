using System.Text.Json;
using System.Web;
using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models;
using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models.Geoapify;
using Tmotions.Plugin.Misc.AddressValidator.Settings;

namespace Tmotions.Plugin.Misc.AddressValidator.Services
{
    /// <summary>
    /// Calls the Geoapify Geocoding API: GET https://api.geoapify.com/v1/geocode/search
    /// Docs: https://www.geoapify.com/geocoding-api
    ///
    /// Request shape used here (free-form "text" search rather than the structured
    /// housenumber/street/city/postcode/country parameters Geoapify also supports): the full
    /// address is concatenated into a single "text" value, exactly as documented at
    /// https://apidocs.geoapify.com/docs/geocoding/forward-geocoding/. Free-form was chosen
    /// over structured parameters because Geoapify's structured-parameter docs do not list a
    /// dedicated "state" parameter, and folding state/province into free text avoids losing
    /// that field; if you have clean, pre-split address data you may prefer to switch to the
    /// structured housenumber/street/postcode/city/country parameters instead for more precise
    /// matching - see the docs for the full parameter list before doing so.
    /// </summary>
    public class GeoapifyGeocodingClient : IGeoapifyGeocodingClient
    {
        #region Fields

        private readonly HttpClient _httpClient;
        private readonly AddressValidatorSettings _settings;
        #endregion

        #region Ctor
        public GeoapifyGeocodingClient(HttpClient httpClient, AddressValidatorSettings settings)
        {
            _httpClient = httpClient;
            _settings = settings;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Sends an address geocoding request to the Geoapify API and returns the geocoding response.
        /// Builds the request URL using address components, applies country filtering when available,
        /// handles request cancellation and timeout scenarios, processes API errors, and converts
        /// the response JSON into a <see cref="GeoapifyGeocodingResponse"/> object.
        /// Throws <see cref="GeoapifyApiException"/> when the Geoapify API returns an unsuccessful
        /// HTTP response.
        /// </summary>
        public async Task<GeoapifyGeocodingResponse> GeocodeAsync(AddressValidationRequest request, CancellationToken cancellationToken)
        {
            var addressLine = string.Join(", ", new[]
            {
               // request.Address1,
                request.City,
                request.StateProvince,
               // request.ZipPostalCode,
                request.Country
            });

            var url = $"v1/geocode/search" +
                      $"?text={HttpUtility.UrlEncode(addressLine)}" +
                      $"&format=json" +
                      $"&limit=1" +
                      $"&apiKey={_settings.GeoapifyApiKey}";

            if (!string.IsNullOrWhiteSpace(request.CountryCode))
                url += $"&filter=countrycode:{HttpUtility.UrlEncode(request.CountryCode.ToLowerInvariant())}";

            using var timeoutCts = new CancellationTokenSource(TimeSpan.FromMilliseconds(Math.Max(1000, _settings.RequestTimeoutMs)));
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

            using var response = await _httpClient.GetAsync(url, linkedCts.Token);

            if (!response.IsSuccessStatusCode)
            {
                string geoapifyError = null;
                string message = $"Geoapify returned HTTP {(int)response.StatusCode}";
                try
                {
                    await using var errorStream = await response.Content.ReadAsStreamAsync(linkedCts.Token);
                    var errorBody = await JsonSerializer.DeserializeAsync<GeoapifyErrorResponse>(errorStream,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, linkedCts.Token);
                    if (errorBody != null)
                    {
                        geoapifyError = errorBody.Error;
                        message = errorBody.Message ?? message;
                    }
                }
                catch (JsonException)
                {
                    // Error body wasn't JSON (or was empty) - fall back to the generic message above.
                }

                throw new GeoapifyApiException(response.StatusCode, geoapifyError, message);
            }

            await using var stream = await response.Content.ReadAsStreamAsync(linkedCts.Token);
            var result = await JsonSerializer.DeserializeAsync<GeoapifyGeocodingResponse>(stream,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, linkedCts.Token);

            return result ?? new GeoapifyGeocodingResponse();
        }
        #endregion

    }
}
