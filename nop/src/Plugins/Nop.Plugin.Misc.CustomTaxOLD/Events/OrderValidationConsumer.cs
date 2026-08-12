using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Services.Events;

namespace Nop.Plugin.Misc.CustomTax.Events;

public class OrderValidationConsumer
{ }

//    : IConsumer<ConfirmOrderEvent>
//{
//    public async Task HandleEventAsync(ConfirmOrderEvent eventMessage)
//    {
//        if (!IsValid)
//            throw new Exception("Please select more than 1 product for tax exemption or continue with tax.");
//    }
//}