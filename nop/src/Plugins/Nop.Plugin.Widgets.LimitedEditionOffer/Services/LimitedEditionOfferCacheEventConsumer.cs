using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Discounts;
using Nop.Core.Events;
using Nop.Services.Events;

namespace Nop.Plugin.Widgets.LimitedEditionOffer.Services
{
    /// <summary>
    /// Invalidates the cached discounted-product list whenever something that
    /// could change carousel eligibility happens: a product is updated
    /// (price/stock/publish flag), or a discount is created/updated/deleted.
    /// Registered automatically - nopCommerce discovers IConsumer&lt;T&gt;
    /// implementations via assembly scanning, no manual wiring required.
    /// </summary>
    public class LimitedEditionOfferCacheEventConsumer :
        IConsumer<EntityUpdatedEvent<Product>>,
        IConsumer<EntityInsertedEvent<Product>>,
        IConsumer<EntityDeletedEvent<Product>>,
        IConsumer<EntityUpdatedEvent<Discount>>,
        IConsumer<EntityInsertedEvent<Discount>>,
        IConsumer<EntityDeletedEvent<Discount>>
    {
        private readonly ILimitedEditionOfferService _limitedEditionOfferService;

        public LimitedEditionOfferCacheEventConsumer(ILimitedEditionOfferService limitedEditionOfferService)
        {
            _limitedEditionOfferService = limitedEditionOfferService;
        }

        public async Task HandleEventAsync(EntityUpdatedEvent<Product> eventMessage) =>
            await _limitedEditionOfferService.ClearCacheAsync();

        public async Task HandleEventAsync(EntityInsertedEvent<Product> eventMessage) =>
            await _limitedEditionOfferService.ClearCacheAsync();

        public async Task HandleEventAsync(EntityDeletedEvent<Product> eventMessage) =>
            await _limitedEditionOfferService.ClearCacheAsync();

        public async Task HandleEventAsync(EntityUpdatedEvent<Discount> eventMessage) =>
            await _limitedEditionOfferService.ClearCacheAsync();

        public async Task HandleEventAsync(EntityInsertedEvent<Discount> eventMessage) =>
            await _limitedEditionOfferService.ClearCacheAsync();

        public async Task HandleEventAsync(EntityDeletedEvent<Discount> eventMessage) =>
            await _limitedEditionOfferService.ClearCacheAsync();
    }
}
