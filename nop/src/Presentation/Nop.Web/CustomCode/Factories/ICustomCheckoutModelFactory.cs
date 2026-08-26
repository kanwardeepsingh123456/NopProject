using System.Threading.Tasks;
using Nop.Web.CustomCode.Models;

namespace Nop.Web.CustomCode.Factories
{
    public partial interface ICustomCheckoutModelFactory
    {
        /// <summary>
        /// Builds the combined "Contact Details" model by calling core's
        /// OWN ICheckoutModelFactory.PrepareBillingAddressModelAsync /
        /// PrepareShippingAddressModelAsync - the exact methods
        /// CheckoutController.Index and OpcSaveBilling/OpcSaveShipping call
        /// internally. No address-loading or validation logic is
        /// reimplemented here.
        /// </summary>
        Task<CustomCheckoutModel> PrepareCustomCheckoutModelAsync();
    }
}
