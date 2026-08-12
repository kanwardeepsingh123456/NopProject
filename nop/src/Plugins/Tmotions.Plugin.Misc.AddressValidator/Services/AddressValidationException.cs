namespace Tmotions.Plugin.Misc.AddressValidator.Services
{
    /// <summary>
    /// Thrown by ValidatingAddressService when an address reaches the persistence layer
    /// without having passed validation (normally Layer 1 already caught it; this is the
    /// backstop for paths that bypass MVC model validation entirely - imports, other
    /// plugins calling IAddressService directly, admin bulk operations, etc.).
    /// Caught and translated into a user-facing notification by AddressValidationExceptionFilter.
    /// Provider-neutral (no Geoapify reference needed here).
    /// </summary>
    public class AddressValidationException : Exception
    {
        public AddressValidationException(string message) : base(message)
        {
        }
    }
}
