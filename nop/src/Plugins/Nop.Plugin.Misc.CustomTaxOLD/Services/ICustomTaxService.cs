using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Plugin.Misc.CustomTax.Models;

namespace Nop.Plugin.Misc.CustomTax.Services;

/// <summary>
/// Provides methods for calculating and retrieving custom tax information
/// for a customer's shopping cart.
/// </summary>
public interface ICustomTaxService
{
    /// <summary>
    /// Calculates the custom tax for the specified customer's shopping cart
    /// according to the configured business rules.
    /// </summary>
    /// <param name="customer">The customer whose shopping cart is being evaluated.</param>
    /// <param name="cart">The shopping cart items for which the custom tax is calculated.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains
    /// a <see cref="CustomTaxResultModel"/> with the calculated custom tax details.
    /// </returns>
    Task<CustomTaxResultModel> CalculateCustomTaxAsync(
        Customer customer,
        IList<ShoppingCartItem> cart);

    /// <summary>
    /// Retrieves the custom tax breakdown for the current customer's shopping cart.
    /// </summary>
    /// <param name="customer">The customer whose shopping cart tax breakdown is to be retrieved.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains
    /// a <see cref="CustomTaxBreakdownModel"/> with the custom tax lines to display
    /// in the order summary or checkout.
    /// </returns>
    Task<CustomTaxBreakdownModel> GetCurrentCartTaxBreakdownAsync(Customer customer);

}
