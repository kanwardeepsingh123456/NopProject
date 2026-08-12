using Nop.Web.Framework.Models;

namespace Nop.Web.Areas.Admin.CustomCode.Models.Customers;

public partial record ContactPersonAddressModel : BaseNopEntityModel
{
    public int ContactPersonId { get; set; }
  
    // nested address used for create/edit forms (admin AddressModel so editor templates work)
    public Nop.Web.Areas.Admin.Models.Common.AddressModel Address { get; set; }

    // flattened properties for grid display
    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Email { get; set; }

    public string PhoneNumber { get; set; }

    public string FaxNumber { get; set; }

    // primary address line for quick display
    public string AddressLine { get; set; }

    // combined html-friendly address (used in grid)
    public string AddressHtml { get; set; }
}
