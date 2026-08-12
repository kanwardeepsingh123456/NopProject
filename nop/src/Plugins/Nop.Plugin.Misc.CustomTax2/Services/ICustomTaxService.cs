using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Plugin.Misc.CustomTax.Models;

namespace Nop.Plugin.Misc.CustomTax.Services;

public interface ICustomTaxService
{
    Task<CustomTaxResultModel> CalculateCustomTaxAsync(
        Customer customer,
        IList<ShoppingCartItem> cart);


    Task<decimal> GetCustomTaxAsync();
    Task<string> GetFormattedCustomTaxAsync();
}
