using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models;

namespace Tmotions.Plugin.Misc.AddressValidator.Services;

/// <summary>
/// Defines caching operations for address validation results.
/// Provides methods to generate a unique cache key based on an address request
/// and to retrieve or store validation results to reduce unnecessary external
/// address validation API calls.
/// </summary>
public interface IAddressValidationCacheService
{
    /// <summary>
    /// Creates a unique cache key from the address validation request.
    /// </summary>
    string BuildCacheKey(AddressValidationRequest request);

    /// <summary>
    /// Retrieves a previously cached address validation result.
    /// </summary>
    Task<AddressValidationResult> GetAsync(string cacheKey);

    /// <summary>
    /// Stores an address validation result in the cache for future requests.
    /// </summary>
    Task SetAsync(string cacheKey, AddressValidationResult result);

    /// <summary>
    /// Wipes every cached validation result. Call this whenever plugin settings that affect
    /// how an address is judged change (CacheDurationHours, StrictValidation,
    /// MinimumConfidence, IgnoreCountries) - otherwise entries written under the old settings
    /// keep being served until their original TTL naturally expires, regardless of what the
    /// settings say now. See AddressValidatorAdminController.Configure(POST).
    /// </summary>
    Task ClearAllAsync();

}
