using Nop.Core.Domain.Localization;
using Nop.Services.Localization;

namespace Nop.Web.CustomCode.Infrastructure
{
    public class LocalizationInstallerHostedService : IHostedService
    {
        #region Fields

        private readonly IServiceProvider _serviceProvider;
        private readonly ILocalizationService _localizationService;
        #endregion

        #region Ctor
        public LocalizationInstallerHostedService(
           IServiceProvider serviceProvider,
           ILocalizationService localizationService)
        {
            _serviceProvider = serviceProvider;
            _localizationService = localizationService;
        }

        #endregion

        #region Methods
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await Task.Delay(5000, cancellationToken);

            using var scope = _serviceProvider.CreateScope();

            var localizationService = scope.ServiceProvider.GetRequiredService<ILocalizationService>();

            var languageService = scope.ServiceProvider.GetRequiredService<ILanguageService>();

            var languages = await languageService.GetAllLanguagesAsync();

            var resources = new Dictionary<string, string>
            {
                ["CustomCart.PageTitle"] = "Shopping Cart",
                ["CustomCart.PrimaryBranch"] = "Primary branch",
                ["CustomCart.Delivery"] = "Delivery",
                ["CustomCart.PricesExcludeTax"] = "Prices exclude tax & shipping.",
                ["CustomCart.Branch.Default"] = "Main Warehouse",
                ["CustomCart.Delivery.NextDay"] = "next day",
                ["CustomCart.Column.Sku"] = "SKU",
                ["CustomCart.Column.Image"] = "Image",
                ["CustomCart.Column.Products"] = "Product(s)",
                ["CustomCart.Column.Price"] = "Price excl. GST",
                ["CustomCart.Column.Qty"] = "Qty",
                ["CustomCart.Column.Total"] = "Total excl. GST",
                ["CustomCart.Column.SaveForLater"] = "Save for later",
                ["CustomCart.Column.Remove"] = "Remove",
                ["CustomCart.Uom"] = "UOM",
                ["CustomCart.Edit"] = "Edit",
                ["CustomCart.SaveForLater"] = "Save for later",
                ["CustomCart.Remove"] = "Remove",
                ["CustomCart.DownloadPdf"] = "Download PDF",
                ["CustomCart.RemoveAllItems"] = "Remove All items",
                ["CustomCart.ContinueShopping"] = "Continue Shopping",
                ["CustomCart.Empty"] = "Your shopping cart is empty.",

                ["CustomCart.ShippingMethod.Title"] = "Shipping Method",
                ["CustomCart.ShippingMethod.Delivered.Title"] = "Have Order Delivered",
                ["CustomCart.ShippingMethod.Delivered.Description"] = "Have your order shipped or delivered directly to your organisation.",
                ["CustomCart.ShippingMethod.ChangePostalCode"] = "Change Postal Code",
                ["CustomCart.ShippingMethod.OwnTransport.Title"] = "Use Own Transport Company (No Fees)",
                ["CustomCart.ShippingMethod.OwnTransport.Description"] = "Provide your own delivery transport to collect from our warehouse",
                ["CustomCart.ShippingMethod.ClickCollect.Title"] = "Click and Collect (No Fees)",
                ["CustomCart.ShippingMethod.ClickCollect.Description"] = "Order online and pick up at our warehouse",
				["CustomCart.Pdf.NotYetPlaced"] = "Not Yet Placed",
                ["CustomCart.Shipping.EstimatedDelivery"] = "Estimated delivery",
                ["CustomCart.Shipping.NoOptions"] = "No shipping methods are available.",
                ["Shipping.EstimateShippingPopUp.Name"] = "Name",
                ["Shipping.EstimateShippingPopUp.EstimatedDelivery"] = "Estimated Delivery",
                ["Shipping.EstimateShippingPopUp.Price"] = "Price",
                																			
                ["CustomCart.Shipping.RateError"] = "Error while getting shipping rates, please check provided state, city and zip postal code combination is correct!",
                ["CustomCart.Shipping.FreeShippingPrefix"] = "Spend another",
                ["CustomCart.Shipping.FreeShippingSuffix"] = "to qualify for free shipping",

                ["CustomCart.OrderSummary.Title"] = "Order Summary",
                ["CustomCart.OrderSummary.PoNumber"] = "Purchase Order Number",
                ["CustomCart.OrderSummary.PoNumberPlaceholder"] = "Enter your PO number",
                ["CustomCart.OrderSummary.DiscountCode"] = "Discount Code",
                ["CustomCart.OrderSummary.DiscountCodePlaceholder"] = "Enter your coupon code",
                ["CustomCart.OrderSummary.ApplyCoupon"] = "Apply coupon",
                ["CustomCart.OrderSummary.Discount"] = "Discount",
                ["CustomCart.OrderSummary.RemoveCoupon"] = "Remove",
                ["CustomCart.OrderSummary.SubTotal"] = "Sub-Total",
                ["CustomCart.OrderSummary.ShippingFee"] = "Shipping fee",
                ["CustomCart.OrderSummary.TotalShipping"] = "Total Shipping",
                ["CustomCart.OrderSummary.GstTax"] = "GST Tax",
                ["CustomCart.OrderSummary.Total"] = "Total",
                ["CustomCart.OrderSummary.Checkout"] = "Checkout",
                ["CustomCart.Summary.CalculatedAtCheckout"] = "calculated in checkout",
                ["CustomCart.Discount.Applied"] = "Coupon applied.",
                ["CustomCart.Discount.Empty"] = "Please enter a coupon code.",
                ["CustomCart.Discount.NotApplicable"] = "This coupon code is invalid or does not apply to your cart.",

                ["CustomCart.Terms.Title"] = "Terms & Conditions",
                ["CustomCart.Terms.Close"] = "Close",
                ["CustomCart.Terms.AgreeLabel"] = "I agree to the Terms & Conditions",
                ["CustomCart.Terms.Unavailable"] = "Terms & Conditions content is not currently available.",

                ["CustomCheckout.PageTitle"] = "Checkout",
                ["CustomCheckout.Step.ContactDetails"] = "Contact Details",
                ["CustomCheckout.Step.ShippingMethod"] = "Shipping method",
                ["CustomCheckout.Step.PaymentMethod"] = "Payment method",
                ["CustomCheckout.Step.ConfirmOrder"] = "Confirm order",
                ["CustomCheckout.ContactDetails.Help"] = "Your contact details will be used for delivery labels and contacting you with order questions.",
                ["CustomCheckout.BillingAddress"] = "Billing Address",
                ["CustomCheckout.ShippingAddress"] = "Shipping address",
                ["CustomCheckout.Continue"] = "Continue",
                ["checkout.address.newaddress"] = "New Address",
                ["CustomCheckout.Back"] = "Back",
                ["CustomCheckout.PlaceOrder"] = "Place Order",
                ["CustomCheckout.ContactDetails"] = "Contact Details",
                ["CustomCheckout.SameAsBilling"] = "Same as billing address",
                ["CustomCheckout.SpecialInstructions"] = "Enter special instructions or requests",
                ["CustomCheckout.SpecialInstructions.Placeholder"] = "Maximum 350 characters",
                ["CustomCheckout.TermsRequired"] = "Please accept the terms of service before placing your order.",
                ["CustomCheckout.Payment"] = "Payment",
                ["CustomCheckout.OwnTransport.Description"] = "Provide your own delivery transport to collect from our primary warehouse.",
                ["CustomCheckout.PickupAddress"] = "Pickup address",
                ["CustomCart.ShippingMethod.OwnTransport.Title.Short"] = "Use Own Transport"
            };

            foreach (var language in languages)
            {
                foreach (var (name, value) in resources)
                {
                    var existing = await localizationService.GetLocaleStringResourceByNameAsync(name, language.Id);
                    if (existing == null)
                    {
                        await localizationService.InsertLocaleStringResourceAsync(new LocaleStringResource
                        {
                            ResourceName = name,
                            ResourceValue = value,
                            LanguageId = language.Id
                        });
                    }
                }
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
        #endregion
    }
}