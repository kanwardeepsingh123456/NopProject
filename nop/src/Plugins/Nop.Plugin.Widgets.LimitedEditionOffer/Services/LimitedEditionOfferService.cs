using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Catalog;
using Nop.Services.Catalog;
using Nop.Services.Security;
using Nop.Services.Stores;

namespace Nop.Plugin.Widgets.LimitedEditionOffer.Services
{
    /// <summary>
    /// Default implementation. Nothing here re-implements core discount math or
    /// ACL/store-mapping rules - it composes the existing services that already
    /// own that logic (IProductService, IPriceCalculationService, IAclService,
    /// IStoreMappingService).
    ///
    /// NOTE: this intentionally avoids querying Nop.Core.Domain.Catalog.Product
    /// directly via IRepository<Product> and avoids relying on the
    /// Product.HasDiscountsApplied "performance flag" property, since exact
    /// entity shape can differ slightly across nopCommerce forks/minor
    /// versions. IProductService.SearchProductsAsync is a long-stable public
    /// API and already applies Published / VisibleIndividually / Deleted /
    /// store-mapping / ACL filtering when showHidden = false, so eligibility
    /// filtering here composes that instead of duplicating it.
    /// </summary>
    public partial class LimitedEditionOfferService : ILimitedEditionOfferService
    {
        #region Fields

        private readonly IProductService _productService;
        private readonly IPriceCalculationService _priceCalculationService;
        private readonly IAclService _aclService;
        private readonly IStoreMappingService _storeMappingService;
        private readonly IStoreContext _storeContext;
        private readonly IWorkContext _workContext;
        private readonly IStaticCacheManager _staticCacheManager;
        private readonly LimitedEditionOfferSettings _settings;

        #endregion

        #region Ctor

        public LimitedEditionOfferService(
            IProductService productService,
            IPriceCalculationService priceCalculationService,
            IAclService aclService,
            IStoreMappingService storeMappingService,
            IStoreContext storeContext,
            IWorkContext workContext,
            IStaticCacheManager staticCacheManager,
            LimitedEditionOfferSettings settings)
        {
            _productService = productService;
            _priceCalculationService = priceCalculationService;
            _aclService = aclService;
            _storeMappingService = storeMappingService;
            _storeContext = storeContext;
            _workContext = workContext;
            _staticCacheManager = staticCacheManager;
            _settings = settings;
        }

        #endregion

        #region Utilities

        public static class CacheKeys
        {
            // Nop.item.widgets.limitededitionoffer.products-{0}-{1}  ->  {0}=storeId {1}=count
            public const string ProductsPattern = "Nop.item.widgets.limitededitionoffer.products-{0}-{1}";
            public const string Prefix = "Nop.item.widgets.limitededitionoffer.";
        }

        #endregion

        #region Methods

        public virtual async Task<IList<Product>> GetDiscountedProductsAsync(int storeId, int count)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            var cacheKey = new CacheKey(string.Format(CacheKeys.ProductsPattern, storeId, count))
            {
                CacheTime = _settings.CacheDurationMinutes
            };
            // Vary the cache by customer role combination so ACL-restricted
            // products never leak into a cached response for the wrong role.
            cacheKey = _staticCacheManager.PrepareKeyForDefaultCache(cacheKey, customer);

            return await _staticCacheManager.GetAsync(cacheKey, async () =>
            {
                // Pull a wider candidate pool than "count" since some candidates
                // will not currently have a valid discount and get filtered out
                // below. showHidden:false already applies Published,
                // VisibleIndividually-friendly, ACL and store-mapping rules for us.
                var candidatePoolSize = Math.Max(count * 8, 200);

                var candidates = await _productService.SearchProductsAsync(
                    pageIndex: 0,
                    pageSize: candidatePoolSize,
                    storeId: storeId,
                    visibleIndividuallyOnly: true,
                    orderBy: ProductSortingEnum.CreatedOn,
                    showHidden: false);

                var result = new List<Product>();

                foreach (var product in candidates)
                {
                    if (result.Count >= count)
                        break;

                    // Defensive extra check on top of SearchProductsAsync's own
                    // filtering - cheap, and keeps this correct even if a given
                    // core build's SearchProductsAsync ACL/store behavior differs.
                    if (!await _storeMappingService.AuthorizeAsync(product, storeId))
                        continue;

                    if (!await _aclService.AuthorizeAsync(product, customer))
                        continue;

                    // Live discount validity check (dates, customer-role rules,
                    // usage limits, "requires coupon code" exclusion, etc.) is
                    // delegated entirely to the core price calculation service -
                    // we do not re-implement discount rules here.
                    var (_, _, appliedDiscountAmount, appliedDiscounts) = await _priceCalculationService
                        .GetFinalPriceAsync(product, customer, store, includeDiscounts: true);

                    if (appliedDiscountAmount <= 0 || appliedDiscounts == null || appliedDiscounts.Count == 0)
                        continue;

                    result.Add(product);
                }

                return result;
            });
        }

        public virtual async Task ClearCacheAsync()
        {
            await _staticCacheManager.RemoveByPrefixAsync(CacheKeys.Prefix);
        }

        #endregion
    }
}
