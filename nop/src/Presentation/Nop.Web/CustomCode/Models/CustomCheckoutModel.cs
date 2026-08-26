using Nop.Web.Framework.Models;
using Nop.Web.Models.Checkout;

namespace Nop.Web.CustomCode.Models
{
    public partial record CustomCheckoutModel : BaseNopModel
    {
        public CustomCheckoutModel()
        {
            BillingAddress = new CheckoutBillingAddressModel();
            ShippingAddress = new CheckoutShippingAddressModel();
            ShippingMethod = new CheckoutShippingMethodModel();
        }


        public CheckoutBillingAddressModel BillingAddress { get; set; }

        public CheckoutShippingAddressModel ShippingAddress { get; set; }

        public bool ShippingRequired { get; set; }

        public CheckoutShippingMethodModel ShippingMethod { get; set; }

        public CustomShippingEstimateModel ShippingEstimate { get; set; }
    }
}
