using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Web.CustomCode.Infrastructure
{
    /// <summary>
    /// nopCommerce discovers all IRouteProvider implementations in the
    /// assembly and registers their endpoints ordered by Priority
    /// (higher first, first match wins). The core cart route
    /// ("Nop.Web.ShoppingCart" -> ShoppingCartController.Cart) is
    /// registered at the default/low priority, so this route - registered
    /// at a higher priority for the SAME "/cart" path - wins the match
    /// without a single line of the core RouteProvider being edited.
    /// </summary>
    public class RouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.MapControllerRoute(
                name: "CustomCode.ShoppingCart.Cart",
                pattern: "cart",
                defaults: new { controller = "CustomShoppingCart", action = "Cart" });

            endpointRouteBuilder.MapControllerRoute(
                name: "CustomCode.ShoppingCart.UpdateQuantity",
                pattern: "cart/update-quantity",
                defaults: new { controller = "CustomShoppingCart", action = "UpdateQuantity" });

            endpointRouteBuilder.MapControllerRoute(
                name: "CustomCode.ShoppingCart.RemoveItem",
                pattern: "cart/remove-item",
                defaults: new { controller = "CustomShoppingCart", action = "RemoveItem" });

            endpointRouteBuilder.MapControllerRoute(
                name: "CustomCode.ShoppingCart.SaveForLater",
                pattern: "cart/save-for-later",
                defaults: new { controller = "CustomShoppingCart", action = "SaveForLater" });

            endpointRouteBuilder.MapControllerRoute(
                name: "CustomCode.ShoppingCart.RemoveAllItems",
                pattern: "cart/remove-all",
                defaults: new { controller = "CustomShoppingCart", action = "RemoveAllItems" });

            endpointRouteBuilder.MapControllerRoute(
                name: "CustomCode.ShoppingCart.DownloadPdf",
                pattern: "cart/download-pdf",
                defaults: new { controller = "CustomShoppingCart", action = "DownloadPdf" });

            endpointRouteBuilder.MapControllerRoute(
                name: "CustomCode.ShoppingCart.EstimateShipping",
                pattern: "cart/estimate-shipping",
                defaults: new { controller = "CustomShoppingCart", action = "EstimateShipping" });

            endpointRouteBuilder.MapControllerRoute(
                name: "CustomCode.ShoppingCart.SelectShippingMethod",
                pattern: "cart/select-shipping-method",
                defaults: new { controller = "CustomShoppingCart", action = "SelectShippingMethod" });

            endpointRouteBuilder.MapControllerRoute(
                name: "CustomCode.ShoppingCart.OrderSummary",
                pattern: "cart/order-summary",
                defaults: new { controller = "CustomShoppingCart", action = "OrderSummary" });

            endpointRouteBuilder.MapControllerRoute(
                name: "CustomCode.ShoppingCart.ApplyCoupon",
                pattern: "cart/apply-coupon",
                defaults: new { controller = "CustomShoppingCart", action = "ApplyCoupon" });
        }

        // Core storefront routes typically register at priority 0.
        // A higher number here means this route is matched first.
        public int Priority => 1000;
    }
}
