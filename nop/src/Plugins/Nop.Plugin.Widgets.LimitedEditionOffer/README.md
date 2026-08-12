# Widgets.LimitedEditionOffer

A homepage "Limited Edition Offer" product carousel for nopCommerce 4.90.4,
implemented as a **widget plugin** (no core file changes required to install
it — see the one caveat under "Widget zone" below).

## File structure

```
Nop.Plugin.Widgets.LimitedEditionOffer/
 ├── LimitedEditionOfferPlugin.cs            IWidgetPlugin implementation
 ├── LimitedEditionOfferSettings.cs          ISettings (admin-configurable)
 ├── plugin.json
 ├── Nop.Plugin.Widgets.LimitedEditionOffer.csproj
 ├── Controllers/
 │    └── LimitedEditionOfferController.cs   Admin > Configuration > Widgets page
 ├── Components/
 │    └── LimitedEditionOfferViewComponent.cs
 ├── Services/
 │    ├── ILimitedEditionOfferService.cs
 │    ├── LimitedEditionOfferService.cs      discount eligibility + caching
 │    └── LimitedEditionOfferCacheEventConsumer.cs  cache invalidation
 ├── Models/
 │    ├── LimitedEditionOfferModel.cs        carousel + item view models
 │    ├── ConfigurationModel.cs              admin settings model
 │    └── StockStatusInfo.cs                 reusable stock-status helper (not Razor)
 ├── Infrastructure/
 │    ├── LimitedEditionOfferStartup.cs      DI registration (INopStartup)
 │    └── RouteProvider.cs                   admin route
 ├── Views/
 │    ├── _ViewImports.cshtml
 │    ├── Configure/Configure.cshtml         admin settings page
 │    └── Shared/Components/LimitedEditionOffer/Default.cshtml
 └── wwwroot/
      ├── css/limitededitionoffer.css
      └── js/limitededitionoffer.js
```

## How product eligibility works

`LimitedEditionOfferService.GetDiscountedProductsAsync`:

1. Narrows the catalog cheaply using the `Product.HasDiscountsApplied` flag
   (a column the core discount service already maintains) plus the standard
   `Published`, `VisibleIndividually`, and `Deleted` filters.
2. Loads candidates through `IProductService.GetProductsByIdsAsync` (core
   product loading, same as everywhere else).
3. For each candidate, checks `IStoreMappingService.AuthorizeAsync` (current
   store) and `IAclService.AuthorizeAsync` (current customer's role
   restrictions) — nothing here re-implements those rules.
4. Confirms the discount is **currently active** (dates, customer-role rules,
   usage limits, coupon-code exclusions, etc.) and computes the real discount
   amount via `IPriceCalculationService.GetFinalPriceAsync(... includeDiscounts: true)`
   — this is the single source of truth nopCommerce already uses for price
   display everywhere, so discount validity is never duplicated.
5. Result is cached per store/customer-role combination via
   `IStaticCacheManager`, TTL = the admin-configured `CacheDurationMinutes`.

**Cache invalidation**: `LimitedEditionOfferCacheEventConsumer` listens for
`Product` insert/update/delete and `Discount` insert/update/delete events
(nopCommerce's standard `IConsumer<T>` event bus) and clears the cache, so
stock/price/discount changes are picked up on their next request rather than
waiting out the full TTL.

## Product card / carousel UI

Per the requirement to **not** create a new card design, the view component
calls the exact same `IProductModelFactory.PrepareProductOverviewModelsAsync`
used by every other listing page, and the view renders `_ProductBox.cshtml`
unmodified for each item (image, name, star rating, old/new price, add to
cart, wishlist, compare — all inherited from the current theme). Two things
this feature adds are layered around that partial without touching it:

- a **discount badge** (`-25%`), computed from the price model's existing
  `OldPriceValue`/`PriceValue` (no separate discount-% calculation is
  duplicated), and
- a **stock-status badge**, built once in `StockStatusInfo.FromQuantity()` so
  the Out of Stock / Low Stock / Limited Stock / In Stock thresholds and CSS
  classes live in one C# helper instead of in Razor `@if` chains.

The carousel JS reuses the theme's existing Owl Carousel build (the same
library the default theme's homepage "Featured products" / "Recently viewed"
carousels already use) — no new JS dependency is introduced.

## Widget zone — please verify one thing before installing

The plugin renders into a **configurable** public widget zone (admin setting
`WidgetZone`, default `home_page_top`), with a `WidgetZoneDisplayOrder`
setting to push it below other widgets in that zone. `home_page_top` is the
zone the picture/banner slider (Widgets.NivoSlider) itself renders into in
the default nopCommerce theme, which is why it's the default here — but:

- Widget-zone naming and the exact rendering order of multiple widgets
  within one zone can differ slightly by theme/nopCommerce minor version.
- **Before going live**, open `Views/Home/Index.cshtml` in your theme and
  confirm which zone the slider actually renders in (`@await
  Html.WidgetZoneAsync("...")`), then set that same string in
  `Admin > Configuration > Widgets > Limited Edition Offer > Widget zone`.
- If your theme's `Index.cshtml` has no zone at all between the slider and
  the product grids, the **minimum core change** needed is adding one line
  to that view:
  ```cshtml
  @await Html.WidgetZoneAsync("home_page_before_products")
  ```
  placed right after the slider markup. That's the only scenario requiring
  a core file edit, and it's a single additive line, not a modification of
  existing logic.

## Admin configuration

`Admin > Configuration > Widgets > Limited Edition Offer` exposes (all
overridable per store, following the standard nopCommerce multi-store
settings pattern):

- Enabled
- Title / Description
- Number of products
- Carousel autoplay + autoplay interval
- Items per slide (desktop; responsive breakpoints scale down for
  tablet/mobile in `limitededitionoffer.js`)
- Cache duration (minutes)
- Widget zone + display order in zone

## Installation steps

1. Copy `Nop.Plugin.Widgets.LimitedEditionOffer/` into `src/Plugins/`.
2. Add the project to the solution and reference it from
   `Nop.Web.csproj` (same as any other plugin) so it's built/copied to
   `Nop.Web/Plugins/Widgets.LimitedEditionOffer` on build.
3. Build the solution; confirm the plugin's DLL + `plugin.json` land under
   `Presentation/Nop.Web/Plugins/Widgets.LimitedEditionOffer/`.
4. Run the site, go to `Admin > Configuration > Plugins`, find
   **"Limited Edition Offer Carousel"**, click **Install**.
5. Go to `Admin > Configuration > Widgets > Limited Edition Offer`, confirm
   `Widget zone` matches your theme's slider zone (see note above), adjust
   title/count/autoplay as desired, Save.
6. Visit the homepage — the carousel appears once at least one published,
   store-visible product has an active discount.

## Database changes

None. The plugin only adds its own `LimitedEditionOfferSettings` rows to the
existing `Setting` table (via the standard `ISettingService`/`ISettings`
mechanism) and adds locale resource strings via `ILocalizationService`. No
new tables or migrations are required.

## One implementation note for your review

`IPriceCalculationService.GetFinalPriceAsync` and `IWidgetPlugin`'s exact
member signatures have shifted slightly across nopCommerce 4.x minor
versions (e.g. whether `GetWidgetViewComponentName(string)` is still part of
the interface). This code targets the 4.60+/4.90 shape (`Type`-based widget
resolution, tuple-returning `GetFinalPriceAsync`). If your checked-out
4.90.4 source differs, the compiler will flag the exact mismatch immediately
— it'll be a one-line signature fix, not a design change.
