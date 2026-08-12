using Nop.Web.Framework.Models;

namespace Nop.Web.Areas.Admin.CustomCode.Models.Customers;

public partial record ContactPersonAddressSearchModel : BaseSearchModel
{
    public int ContactPersonId { get; set; }
}
