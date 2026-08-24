using Nop.Web.Framework.Models;

namespace Nop.Web.CustomCode.Models
{
    /// <summary>
    /// Page-level model for the custom Shopping Cart view.
    /// The branch/delivery metadata is sourced from the current store
    /// (IStoreContext) and a warehouse lookup (IShippingService /
    /// IWarehouseService), NOT hard-coded.
    /// </summary>
    public partial record CustomCartModel : BaseNopModel
    {
        public CustomCartModel()
        {
            Items = new List<CustomCartItemModel>();
        }
        public bool IsEditable { get; set; } = true;
        
        public string PrimaryBranchName { get; set; }

        public string DeliveryEstimate { get; set; }

        public IList<CustomCartItemModel> Items { get; set; }

        public bool ShowSku { get; set; } = true;

        public string DownloadPdfUrl { get; set; }

        public string ContinueShoppingUrl { get; set; }

        public CustomShippingEstimateModel ShippingEstimate { get; set; }

        public CustomOrderSummaryModel OrderSummary { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public string OrderStatusText { get; set; }

        public string CustomerFullName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }

        public IList<string> CustomerAddressLines { get; set; } = new List<string>();

        public string PaymentMethodText { get; set; }

        public string CompanyPhone { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyWebsite { get; set; }
    }
}
