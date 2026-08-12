using System.Text.Json.Serialization;

namespace Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models.Geoapify
{
    // Mirrors the actual response shape of GET https://api.geoapify.com/v1/geocode/search?format=json
    // Reference: https://www.geoapify.com/geocoding-api (Geocoding API docs).
    
    public class GeoapifyGeocodingResponse
    {
        [JsonPropertyName("results")]
        public List<GeoapifyGeocodingResult> Results { get; set; } = new();

        [JsonPropertyName("query")]
        public GeoapifyQuery Query { get; set; }
    }

    public class GeoapifyQuery
    {
        [JsonPropertyName("text")]
        public string Text { get; set; }
    }

    public class GeoapifyGeocodingResult
    {
        [JsonPropertyName("housenumber")]
        public string HouseNumber { get; set; }

        [JsonPropertyName("street")]
        public string Street { get; set; }

        [JsonPropertyName("suburb")]
        public string Suburb { get; set; }

        [JsonPropertyName("city")]
        public string City { get; set; }

        [JsonPropertyName("county")]
        public string County { get; set; }

        [JsonPropertyName("state")]
        public string State { get; set; }

        [JsonPropertyName("state_code")]
        public string StateCode { get; set; }

        [JsonPropertyName("postcode")]
        public string Postcode { get; set; }

        [JsonPropertyName("country")]
        public string Country { get; set; }

        [JsonPropertyName("country_code")]
        public string CountryCode { get; set; }

        [JsonPropertyName("lon")]
        public double Longitude { get; set; }

        [JsonPropertyName("lat")]
        public double Latitude { get; set; }

        [JsonPropertyName("formatted")]
        public string Formatted { get; set; }

        [JsonPropertyName("address_line1")]
        public string AddressLine1 { get; set; }

        [JsonPropertyName("address_line2")]
        public string AddressLine2 { get; set; }

        /// <summary>e.g. "building", "street", "suburb", "city", "postcode", "amenity". Coarser than "building" means the match isn't down to a specific address.</summary>
        [JsonPropertyName("result_type")]
        public string ResultType { get; set; }

        [JsonPropertyName("place_id")]
        public string PlaceId { get; set; }

        [JsonPropertyName("rank")]
        public GeoapifyRank Rank { get; set; }
    }

    public class GeoapifyRank
    {
        [JsonPropertyName("importance")]
        public double Importance { get; set; }

        [JsonPropertyName("popularity")]
        public double? Popularity { get; set; }

        /// <summary>Overall confidence, 0.0-1.0. 1 = highest certainty. This is Geoapify's primary "is this address real" signal.</summary>
        [JsonPropertyName("confidence")]
        public double Confidence { get; set; }

        [JsonPropertyName("confidence_city_level")]
        public double? ConfidenceCityLevel { get; set; }

        [JsonPropertyName("confidence_street_level")]
        public double? ConfidenceStreetLevel { get; set; }

        [JsonPropertyName("confidence_building_level")]
        public double? ConfidenceBuildingLevel { get; set; }

        /// <summary>"full_match", "inner_part", "match_by_building", etc. "full_match" is the strongest signal that the input matched a specific real address.</summary>
        [JsonPropertyName("match_type")]
        public string MatchType { get; set; }
    }

    /// <summary>Geoapify known match_type values relevant to interpretation.</summary>
    public static class GeoapifyMatchType
    {
        public const string FullMatch = "full_match";
    }

    /// <summary>Geoapify known result_type values relevant to interpretation.</summary>
    public static class GeoapifyResultType
    {
        public const string Building = "building";
    }

    /// <summary>
    /// Shape of Geoapify's error response body on non-2xx HTTP status codes
    /// (e.g. 401 invalid/missing apiKey, 403 forbidden, 429 quota/rate limit exceeded).
    /// </summary>
    public class GeoapifyErrorResponse
    {
        [JsonPropertyName("statusCode")]
        public int StatusCode { get; set; }

        [JsonPropertyName("error")]
        public string Error { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }
    }
}
