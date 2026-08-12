namespace Nop.Plugin.Widgets.LimitedEditionOffer.Models
{
    /// <summary>
    /// Discrete stock levels used to drive both the badge label and its CSS class.
    /// Kept out of Razor entirely, per requirement.
    /// </summary>
    public enum StockStatus
    {
        OutOfStock = 0,
        LowStock = 1,
        LimitedStock = 2,
        InStock = 3
    }

    /// <summary>
    /// Small immutable value object describing how to render a product's
    /// stock badge. Built once in the service layer from StockQuantity so the
    /// same rules can be reused anywhere (carousel, product box, API, etc.).
    /// </summary>
    public class StockStatusInfo
    {
        public StockStatus Status { get; init; }

        /// <summary>Human readable label, e.g. "Low Stock (8 left)".</summary>
        public string Text { get; init; }

        /// <summary>CSS class suffix, e.g. "low-stock" -> "stock-status low-stock".</summary>
        public string CssClass { get; init; }

        /// <summary>
        /// Applies the thresholds requested:
        /// 0 = Out of Stock (red); 1-9 = Low Stock (yellow);
        /// 10-99 = Limited Stock (orange); 100+ = In Stock (green).
        /// </summary>
        public static StockStatusInfo FromQuantity(int stockQuantity)
        {
            if (stockQuantity <= 0)
            {
                return new StockStatusInfo
                {
                    Status = StockStatus.OutOfStock,
                    Text = "Out of Stock",
                    CssClass = "out-of-stock"
                };
            }

            if (stockQuantity < 10)
            {
                return new StockStatusInfo
                {
                    Status = StockStatus.LowStock,
                    Text = $"Low Stock ({stockQuantity} left)",
                    CssClass = "low-stock"
                };
            }

            if (stockQuantity < 100)
            {
                return new StockStatusInfo
                {
                    Status = StockStatus.LimitedStock,
                    Text = $"Limited Stock ({stockQuantity} left)",
                    CssClass = "limited-stock"
                };
            }

            return new StockStatusInfo
            {
                Status = StockStatus.InStock,
                Text = "In Stock (100+)",
                CssClass = "in-stock"
            };
        }
    }
}
