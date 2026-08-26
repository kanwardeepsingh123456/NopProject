using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;

namespace Nop.Web.CustomCode.Models
{
    /// <summary>
    /// The three fulfillment choices shown in the Shipping Method panel.
    /// Only HaveOrderDelivered goes through the real shipping-rate
    /// calculation. The other two are no-shipping-cost fulfillment paths.
    /// </summary>
    
    public enum CustomFulfillmentMethod
    {
        HaveOrderDelivered = 0,
        UseOwnTransport = 1,
        ClickAndCollect = 2
    }
     
    public partial record CustomWarehouseAddressModel : BaseNopModel
    {
        public string Code { get; set; }

        public string Label { get; set; }

        public string FormattedAddress { get; set; }
    }
     
    public partial record CustomShippingOptionModel : BaseNopModel
    {
        public string Name { get; set; }

        public string SystemName { get; set; }

        public string Description { get; set; }

        public string RateFormatted { get; set; }

        public decimal Rate { get; set; }

        public bool Selected { get; set; }
         
        public int? TransitDays { get; set; }
         
        public string EstimatedDelivery { get; set; }
         
        public string CombinedValue =>
            $"{Name}___{SystemName}";

        public string ShippingRateComputationMethodSystemName { get; set; }
    }


    /// <summary>
    /// Model used by the custom Shipping Method panel and
    /// Estimate Shipping component.
    /// </summary>
    public partial record CustomShippingEstimateModel : BaseNopModel
    {
        public CustomShippingEstimateModel()
        {
            Warehouses = new List<CustomWarehouseAddressModel>();

            AvailableCountries = new List<SelectListItem>();

            AvailableStates = new List<SelectListItem>();

            ShippingOptions = new List<CustomShippingOptionModel>();

            ShippingErrors = new List<string>();
        }
         
        public CustomFulfillmentMethod SelectedMethod { get; set; }
            = CustomFulfillmentMethod.HaveOrderDelivered;
         
        public string City { get; set; }

        public string StateProvinceName { get; set; }

        public int? StateProvinceId { get; set; }

        public string ZipPostalCode { get; set; }

        public int CountryId { get; set; }

        public string DisplayAddressLine { get; set; }
         
        public IList<SelectListItem> AvailableCountries { get; set; }

        public IList<SelectListItem> AvailableStates { get; set; }

        public bool UseCity { get; set; }

        public bool RateAvailable { get; set; }

        public string EstimatedShippingRateFormatted { get; set; }

        public bool HasRateError { get; set; }

        public string RateErrorMessage { get; set; }

        // ALL AVAILABLE NOPCOMMERCE SHIPPING OPTIONS
       
        public IList<CustomShippingOptionModel> ShippingOptions { get; set; }


        /// <summary>
        /// Errors returned by IShippingService when shipping options
        /// cannot be calculated.
        /// </summary>
        public IList<string> ShippingErrors { get; set; }

        /// <summary>
        /// Actual decimal rate of the currently selected shipping option.
        /// </summary>
        public decimal? RawShippingRate { get; set; }


        /// <summary>
        /// Estimated delivery text shown in the shipping options table.
        /// </summary>
        public string EstimatedDeliveryText { get; set; }


        /// <summary>
        /// Carrier/shipping option name returned by IShippingService.       
        /// </summary>
        public string ShippingOptionName { get; set; }

        // FREE SHIPPING PROGRESS

        public bool ShowFreeShippingProgress { get; set; } = true;

        public bool QualifiesForFreeShipping { get; set; }

        public string FreeShippingThresholdFormatted { get; set; }

        public string AmountRemainingForFreeShippingFormatted { get; set; }

        public int ProgressPercent { get; set; }

        // OWN TRANSPORT / CLICK & COLLECT

        public IList<CustomWarehouseAddressModel> Warehouses { get; set; }
    }
}
