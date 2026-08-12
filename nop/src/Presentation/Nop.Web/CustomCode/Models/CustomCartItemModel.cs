using System.Collections.Generic;
using Nop.Web.Framework.Models;

namespace Nop.Web.CustomCode.Models
{
    /// <summary>
    /// Strongly typed row model for the custom cart table.
    /// Populated FROM the core ShoppingCartModel.ShoppingCartItemModel
    /// (produced by IShoppingCartModelFactory) - no price/stock/discount
    /// logic is recalculated here, only reshaped for display.
    /// </summary>
    public partial record CustomCartItemModel : BaseNopModel
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        /// <summary>Product SKU - shown in its own column per the design.</summary>
        public string Sku { get; set; }

        public string ProductName { get; set; }

        public string ProductSeName { get; set; }

        /// <summary>Unit of measure, e.g. "EA" - shown under the product name.</summary>
        public string UnitOfMeasure { get; set; }

        public string PictureUrl { get; set; }

        public string PictureAlt { get; set; }

        /// <summary>Already-formatted unit price excl. GST/tax, via IPriceFormatter.</summary>
        public string UnitPriceExclTax { get; set; }

        /// <summary>Already-formatted line total excl. GST/tax, via IPriceFormatter.</summary>
        public string SubTotalExclTax { get; set; }

        public int Quantity { get; set; }

        public int MinOrderQuantity { get; set; } = 1;

        public int MaxOrderQuantity { get; set; } = 10000;

        public string EditUrl { get; set; }

        public bool AllowItemEditing { get; set; }

        public IList<string> Warnings { get; set; } = new List<string>();
    }
}
