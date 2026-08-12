using System.Security.Cryptography;
using System.Text;
using Nop.Core.Caching;
using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models;
using Tmotions.Plugin.Misc.AddressValidator.Settings;

namespace Tmotions.Plugin.Misc.AddressValidator.Services
{ 

    /// <summary>
    /// Cache key is content-based (address fields only), never tied to CustomerId - the same
    /// real-world address validated once is valid for every customer who later enters it, so
    /// sharing the cache entry across customers is intentional and maximizes the hit rate.
    /// </summary>
    public class AddressValidationCacheService : IAddressValidationCacheService
    {
        #region Fields

        private const string CachePrefix = "Tmotions.Plugin.Misc.AddressValidator.Result.";
        private readonly IStaticCacheManager _cacheManager;
        private readonly AddressValidatorSettings _settings;
        #endregion

        #region Ctor
        public AddressValidationCacheService(IStaticCacheManager cacheManager, AddressValidatorSettings settings)
        {
            _cacheManager = cacheManager;
            _settings = settings;
        }
        #endregion

        #region Methods
        public string BuildCacheKey(AddressValidationRequest request)
        {
            var normalized = string.Join("|",
                Normalize(request.Address1),
                Normalize(request.City),
                Normalize(request.StateProvince),
                Normalize(request.ZipPostalCode),
                Normalize(request.CountryCode ?? request.Country));

            using var sha = SHA256.Create();
            var hash = Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(normalized)));

            return CachePrefix + hash;
        }

        public async Task<AddressValidationResult> GetAsync(string cacheKey)
        {
            var key = new CacheKey(cacheKey);
            var cached = await _cacheManager.GetAsync<AddressValidationResult>(key, () => Task.FromResult<AddressValidationResult>(null));
            return cached;
        }

        public async Task SetAsync(string cacheKey, AddressValidationResult result)
        {
            if (_settings.CacheDurationHours <= 0)
                return;
            var key = new CacheKey(cacheKey) { CacheTime = Math.Max(1, _settings.CacheDurationHours) * 60 };
            await _cacheManager.SetAsync(key, result);
        }

        private static string Normalize(string value) =>
            (value ?? string.Empty).Trim().ToUpperInvariant();

        public async Task ClearAllAsync()
        {
            await _cacheManager.RemoveByPrefixAsync(CachePrefix);
        }
        #endregion

    }
}
