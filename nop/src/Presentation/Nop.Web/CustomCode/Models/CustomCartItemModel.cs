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
         
        public string Sku { get; set; }

        public string ProductName { get; set; }

        public string ProductSeName { get; set; }
         
        public string UnitOfMeasure { get; set; }
         
        public string WarehouseName { get; set; }

        public string PictureUrl { get; set; }

        public string PictureAlt { get; set; }
         
        public string UnitPriceExclTax { get; set; }
         
        public string SubTotalExclTax { get; set; }

        public int Quantity { get; set; }

        public int MinOrderQuantity { get; set; } = 1;

        public int MaxOrderQuantity { get; set; } = 10000;

        public string EditUrl { get; set; }

        public bool AllowItemEditing { get; set; }

        public IList<string> Warnings { get; set; } = new List<string>();
    }
}
