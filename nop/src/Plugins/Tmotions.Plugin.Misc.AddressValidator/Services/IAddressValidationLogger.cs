using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models;
using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models.Geoapify;

namespace Tmotions.Plugin.Misc.AddressValidator.Services;

/// Defines logging operations for address validation activities.
/// Provides methods to record successful validation attempts, including request and
/// response details, and to log validation failures or external API exceptions for
/// troubleshooting and auditing purposes.
/// </summary>
public interface IAddressValidationLogger
{
    /// <summary>
    /// Logs an address validation attempt including the request payload, provider response,
    /// validation result, and related metadata.
    /// </summary>
    Task LogAsync(int customerId, string addressHash, AddressValidationRequest request,
        GeoapifyGeocodingResponse rawResponse, AddressValidationResult result);

    /// <summary>
    /// Logs a failed address validation attempt and captures exception details for diagnostics.
    /// </summary>
    Task LogFailureAsync(int customerId, string addressHash, Exception exception);
}
