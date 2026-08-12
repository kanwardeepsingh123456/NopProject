using Nop.Web.Framework.Models;

namespace Nop.Web.CustomCode.Models
{
    public partial record CustomOrderSummaryModel : BaseNopModel
    {
        public string PurchaseOrderNumber { get; set; }

        public string DiscountCouponCode { get; set; }
        public bool DiscountApplied { get; set; }
        public string DiscountMessage { get; set; }

        public string SubTotalFormatted { get; set; }

        /// <summary>True when the shipping fee itself carries tax (the "T" badge in the screenshot).</summary>
        public bool ShippingFeeIsTaxable { get; set; }
        public bool ShippingFeeKnown { get; set; }
        public string ShippingFeeFormatted { get; set; }

        public bool TotalShippingKnown { get; set; }
        public string TotalShippingFormatted { get; set; }

        public string GstTaxFormatted { get; set; }

        public string TotalFormatted { get; set; }

        public string CheckoutUrl { get; set; } = "/onepagecheckout";
    }
}
