using Nop.Web.Framework.Models;
using Nop.Web.Models.Checkout;

namespace Nop.Web.CustomCode.Models
{
    /// <summary>
    /// Step 4 (Confirm Order) wrapper model.
    /// </summary>
    
    public partial record CustomConfirmOrderModel : BaseNopModel
    {
        public CustomConfirmOrderModel()
        {
            ConfirmModel = new CheckoutConfirmModel();
            Items = new List<CustomCartItemModel>();
        }
         
        public CheckoutConfirmModel ConfirmModel { get; set; }
         
        public string BillingAddressName { get; set; }
        public string BillingAddressFormatted { get; set; }

        public bool ShipToSameAddress { get; set; }
        public string ShippingAddressFormatted { get; set; }
         
        public bool ShippingRequired { get; set; }
        public string ShippingMethodName { get; set; }
         
        public bool ShowPickupDetails { get; set; }
        public string PrimaryBranchName { get; set; }
        public string PrimaryBranchPickupAddress { get; set; }
         
        public string PaymentMethodName { get; set; }
         
        public IList<CustomCartItemModel> Items { get; set; }
         
        public CustomOrderSummaryModel OrderSummary { get; set; }
    }
}
