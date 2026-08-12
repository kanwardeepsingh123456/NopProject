using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;

namespace Nop.Web.CustomCode.Models
{
    /// <summary>
    /// The three fulfillment choices shown in the screenshot's
    /// "Shipping Method" panel. Only HaveOrderDelivered goes through the
    /// real rate calculation (IShippingService); the other two are
    /// no-shipping-cost fulfillment paths.
    /// </summary>
    public enum CustomFulfillmentMethod
    {
        HaveOrderDelivered = 0,
        UseOwnTransport = 1,
        ClickAndCollect = 2
    }

    public partial record CustomWarehouseAddressModel : BaseNopModel
    {
        /// <summary>Short badge shown in the screenshot, e.g. "T" (This/primary) or "B" (Branch/secondary).</summary>
        public string Code { get; set; }

        public string Label { get; set; }

        public string FormattedAddress { get; set; }
    }

    public partial record CustomShippingEstimateModel : BaseNopModel
    {
        public CustomShippingEstimateModel()
        {
            Warehouses = new List<CustomWarehouseAddressModel>();
            AvailableCountries = new List<SelectListItem>();
            AvailableStates = new List<SelectListItem>();
        }

        public CustomFulfillmentMethod SelectedMethod { get; set; } = CustomFulfillmentMethod.HaveOrderDelivered;

        // --- "Have Order Delivered" address summary + inline edit ---
        public string City { get; set; }
        public string StateProvinceName { get; set; }
        public int? StateProvinceId { get; set; }
        public string ZipPostalCode { get; set; }
        public int CountryId { get; set; }

        /// <summary>Pre-formatted "City, State, Zip" line, matches screenshot exactly.</summary>
        public string DisplayAddressLine { get; set; }

        // --- Dropdown data for the "Have Order Delivered" address form,
        //     reusing the exact same markup/behavior as core nopCommerce's
        //     own Estimate Shipping popup (country-select AJAX trigger,
        //     Shipping.EstimateShippingPopUp.* resources). ---
        public IList<SelectListItem> AvailableCountries { get; set; }
        public IList<SelectListItem> AvailableStates { get; set; }

        /// <summary>Mirrors AddressSettings.CityEnabled - reused as-is, not reconfigured here.</summary>
        public bool UseCity { get; set; }

        // --- Rate calculation result (from IShippingService, not recomputed) ---
        public bool RateAvailable { get; set; }
        public string EstimatedShippingRateFormatted { get; set; }
        public bool HasRateError { get; set; }
        public string RateErrorMessage { get; set; }

        /// <summary>
        /// The actual decimal rate behind EstimatedShippingRateFormatted.
        /// Carried alongside the display model so OrderSummaryViewComponent
        /// can total it WITHOUT re-invoking IShippingService itself -
        /// there is exactly one place (CustomCartModelFactory) that ever
        /// calls the shipping-rate pipeline.
        /// </summary>
        public decimal? RawShippingRate { get; set; }

        /// <summary>Estimated delivery text shown in the options table, e.g. "next day".</summary>
        public string EstimatedDeliveryText { get; set; }

        /// <summary>The carrier/option name returned by IShippingService (e.g. "Ground", "Next Day Air") - not the fulfillment method.</summary>
        public string ShippingOptionName { get; set; }

        // --- Free-shipping progress bar ---
        public bool ShowFreeShippingProgress { get; set; } = true;
        public bool QualifiesForFreeShipping { get; set; }
        public string FreeShippingThresholdFormatted { get; set; }
        public string AmountRemainingForFreeShippingFormatted { get; set; }
        public int ProgressPercent { get; set; }

        // --- "Use Own Transport" / "Click and Collect" shared data ---
        public IList<CustomWarehouseAddressModel> Warehouses { get; set; }
    }
}
