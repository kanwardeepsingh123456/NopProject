using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Domain.Orders;

namespace Nop.Plugin.Misc.CustomTax.Services;

 
public class CustomTaxValidator
{
    public bool IsValid(IList<ShoppingCartItem> cart)
    {
        return cart.Count > 1;
    }
}