using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models;
using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models.Geoapify;

namespace Tmotions.Plugin.Misc.AddressValidator.Services
{
    /// <summary>
    /// Defines the contract for communicating with the Geoapify geocoding service.
    /// Provides functionality to send address information to the Geoapify API and
    /// retrieve geocoding responses used for address validation.
    /// </summary>
    public interface IGeoapifyGeocodingClient
    {
        /// <summary>
        /// Sends a geocoding request to the Geoapify Geocoding API using the provided address details.
        /// Returns a <see cref="GeoapifyGeocodingResponse"/> for successful 2xx responses, which may
        /// contain an empty results collection when no matching address is found.
        /// Throws <see cref="GeoapifyApiException"/> when the API returns a non-success HTTP response,
        /// such as invalid credentials, exceeded quota, or invalid request data. The caller is
        /// responsible for applying the configured API failure handling policy.
        /// </summary>
        /// <param name="request">The address information to send for geocoding.</param>
        /// <param name="cancellationToken">Token used to cancel the API request.</param>
        /// <returns>
        /// A task representing the asynchronous operation containing the Geoapify geocoding response.
        /// </returns>
        /// <exception cref="GeoapifyApiException">
        /// Thrown when the Geoapify API request fails with a non-success HTTP status code.
        /// </exception>
        Task<GeoapifyGeocodingResponse> GeocodeAsync(AddressValidationRequest request, CancellationToken cancellationToken);
    }
}
