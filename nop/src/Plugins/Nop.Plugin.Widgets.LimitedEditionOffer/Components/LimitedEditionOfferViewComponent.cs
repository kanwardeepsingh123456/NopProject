using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.Widgets.LimitedEditionOffer.Models;
using Nop.Plugin.Widgets.LimitedEditionOffer.Services;
using Nop.Web.Factories;
using Nop.Web.Framework.Components;
using Nop.Web.Models.Catalog;

namespace Nop.Plugin.Widgets.LimitedEditionOffer.Components
{
    /// <summary>
    /// Renders "Views/Shared/Components/LimitedEditionOffer/Default.cshtml" into
    /// whichever widget zone it is invoked from (see LimitedEditionOfferPlugin).
    /// </summary>
    public class LimitedEditionOfferViewComponent : NopViewComponent
    {
        #region Fields

        private readonly ILimitedEditionOfferService _limitedEditionOfferService;
        private readonly IProductModelFactory _productModelFactory;
        private readonly IStoreContext _storeContext;
        private readonly LimitedEditionOfferSettings _settings;
        #endregion

        #region Ctor
        public LimitedEditionOfferViewComponent(
            ILimitedEditionOfferService limitedEditionOfferService,
            IProductModelFactory productModelFactory,
            IStoreContext storeContext,
            LimitedEditionOfferSettings settings)
        {
            _limitedEditionOfferService = limitedEditionOfferService;
            _productModelFactory = productModelFactory;
            _storeContext = storeContext;
            _settings = settings;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Invokes the Limited Edition Offer view component and prepares the model
        /// containing discounted products to be displayed in the carousel.
        /// </summary>
        /// <param name="widgetZone">
        /// The widget zone where the component is being rendered.
        /// </param>
        /// <param name="additionalData">
        /// Additional data passed from the widget rendering pipeline.
        /// </param>
        /// <returns>
        /// A view containing the configured limited edition offer products if the
        /// feature is enabled and discounted products are available; otherwise,
        /// an empty content result.
        /// </returns>

        public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
        {
            if (!_settings.Enabled)
                return Content(string.Empty);

            var store = await _storeContext.GetCurrentStoreAsync();

            var discountedProducts = await _limitedEditionOfferService
                .GetDiscountedProductsAsync(store.Id, _settings.NumberOfProducts);

            if (!discountedProducts.Any())
                return Content(string.Empty);

            var overviewModels = (await _productModelFactory.PrepareProductOverviewModelsAsync(
                discountedProducts,
                preparePriceModel: true,
                preparePictureModel: true,
                productThumbPictureSize: null,
                prepareSpecificationAttributes: false,
                forceRedirectionAfterAddingToCart: false)).ToList();

            var model = new LimitedEditionOfferModel
            {
                Title = _settings.Title,
                Description = _settings.Description,
                CarouselAutoplay = _settings.CarouselAutoplay,
                CarouselAutoplayTimeoutMs = _settings.CarouselAutoplayTimeoutMs,
                ItemsPerSlideDesktop = _settings.ItemsPerSlideDesktop
            };

            foreach (var product in discountedProducts)
            {
                var overviewModel = overviewModels.FirstOrDefault(p => p.Id == product.Id);
                if (overviewModel == null)
                    continue;

                model.Products.Add(new LimitedEditionOfferProductModel
                {
                    Product = overviewModel,
                    DiscountPercentage = CalculateDiscountPercentage(overviewModel),
                    StockStatus = StockStatusInfo.FromQuantity(product.StockQuantity),
                    //StockQuantity =  product.StockQuantity
                });
            }

            return View("~/Plugins/Widgets.LimitedEditionOffer/Views/Shared/Components/LimitedEditionOffer/Default.cshtml", model);
        }

        /// <summary>
        /// Derives the display percentage from the price model the core price
        /// factory already computed (OldPriceValue vs PriceValue), rather than
        /// recomputing discount math independently.
        /// </summary>
        private static int? CalculateDiscountPercentage(ProductOverviewModel overviewModel)
        {
            var priceModel = overviewModel.ProductPrice;
            if (priceModel?.OldPriceValue is decimal oldPrice && priceModel.PriceValue is decimal price && oldPrice > price && oldPrice > 0)
            {
                var pct = (oldPrice - price) / oldPrice * 100m;
                return (int)System.Math.Round(pct, System.MidpointRounding.AwayFromZero);
            }

            return null;
        }
        #endregion
    }
}
