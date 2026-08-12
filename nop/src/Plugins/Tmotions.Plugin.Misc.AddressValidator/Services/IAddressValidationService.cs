using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models;

namespace Tmotions.Plugin.Misc.AddressValidator.Services;

/// <summary>
/// Defines the contract for address validation operations.
/// Provides functionality to validate customer addresses using the configured
/// address validation provider and returns the validation result containing the
/// verification status and related details.
/// </summary>

public interface IAddressValidationService
{
    /// <summary>
    /// Validates the provided address information and returns the validation result.
    /// </summary>
    /// <param name="request">The address details to validate.</param>
    /// <returns>
    /// A task representing the asynchronous operation containing the
    /// <see cref="AddressValidationResult"/>.
    /// </returns>
    Task<AddressValidationResult> ValidateAsync(AddressValidationRequest request);
}