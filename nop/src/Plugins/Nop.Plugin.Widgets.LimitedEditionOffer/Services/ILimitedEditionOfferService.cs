using Nop.Core.Domain.Catalog;

namespace Nop.Plugin.Widgets.LimitedEditionOffer.Services
{
    /// <summary>
    /// Encapsulates all product-eligibility logic for the "Limited Edition Offer"
    /// carousel so the view component stays thin. Wraps existing core services
    /// (IProductService, IDiscountService, IPriceCalculationService, IAclService,
    /// IStoreMappingService) rather than duplicating any of their logic.
    /// </summary>
    public partial interface ILimitedEditionOfferService
    {
        /// <summary>
        /// Returns published, individually-visible products that currently have
        /// at least one valid, active discount applied, filtered for the given
        /// store and the current customer's ACL restrictions. Result is cached.
        /// </summary>
        /// <param name="storeId">Current store id.</param>
        /// <param name="count">Max number of products to return.</param>
        Task<IList<Product>> GetDiscountedProductsAsync(int storeId, int count);

        /// <summary>
        /// Clears the cached discounted-product list for every store.
        /// Called from event consumers when a product/discount/inventory changes.
        /// </summary>
        Task ClearCacheAsync();
    }
}
