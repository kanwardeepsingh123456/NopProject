using System.Net;

namespace Tmotions.Plugin.Misc.AddressValidator.Services
{
    /// <summary>
    /// Represents an exception that occurs when a Geoapify API request fails.
    /// Stores the HTTP status code and Geoapify-specific error details along with
    /// the standard exception message to help diagnose external API failures.
    /// </summary>
    public class GeoapifyApiException : Exception
    {
        public HttpStatusCode StatusCode { get; }
        public string GeoapifyError { get; }

        public GeoapifyApiException(HttpStatusCode statusCode, string geoapifyError, string message)
            : base(message)
        {
            StatusCode = statusCode;
            GeoapifyError = geoapifyError;
        }
    }
}
