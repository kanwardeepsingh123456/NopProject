using System.Collections.Generic;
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

        /// <summary>Primary branch / warehouse name for the current customer's store.</summary>
        public string PrimaryBranchName { get; set; }

        /// <summary>Human readable delivery estimate, e.g. "next day".</summary>
        public string DeliveryEstimate { get; set; }

        public IList<CustomCartItemModel> Items { get; set; }

        public bool ShowSku { get; set; } = true;

        public string DownloadPdfUrl { get; set; }

        public string ContinueShoppingUrl { get; set; }

        /// <summary>Populated only when the cart has items - mirrors the screenshot's two-column checkout panel.</summary>
        public CustomShippingEstimateModel ShippingEstimate { get; set; }

        public CustomOrderSummaryModel OrderSummary { get; set; }
    }
}
