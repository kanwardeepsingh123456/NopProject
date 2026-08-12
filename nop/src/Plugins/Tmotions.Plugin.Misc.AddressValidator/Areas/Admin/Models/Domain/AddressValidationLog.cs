using Nop.Core;

namespace Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models.Domain
{
    /// <summary>
    /// Confidence bucket derived from Geoapify's rank.confidence/match_type for a given address.
    /// Stored as an int on the entity (nopCommerce convention - avoid enum columns).
    /// </summary>
    public enum AddressValidationConfidence
    {
        None = 0,
        Partial = 1,
        High = 2
    }

    /// <summary>
    /// One row per validation attempt. Used for support/ops visibility (e.g. "how many
    /// addresses failed validation this month") and for debugging false negatives/positives.
    /// Not used as the runtime cache - see IAddressValidationCacheService for that.
    /// Provider-neutral by design (no Geoapify-specific columns) so a future provider swap
    /// doesn't require a schema change.
    /// </summary>
    public class AddressValidationLog : BaseEntity
    {
        public int CustomerId { get; set; }

        /// <summary>Normalized hash of the address fields that were validated (see cache key rules).</summary>
        public string AddressHash { get; set; }

        /// <summary>Raw outbound request payload, only populated when LogRequests is enabled.</summary>
        public string RequestPayload { get; set; }

        /// <summary>Raw Geoapify response payload, only populated when LogResponses is enabled.</summary>
        public string ResponsePayload { get; set; }

        public bool IsValid { get; set; }

        /// <summary>Maps to <see cref="AddressValidationConfidence"/>.</summary>
        public int ConfidenceId { get; set; }

        public bool FromCache { get; set; }

        public DateTime CreatedOnUtc { get; set; }
    }
}
