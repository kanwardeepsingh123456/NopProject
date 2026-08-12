using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Web.Areas.Admin.CustomCode.Models.ContactPerson;

public partial record ContactPersonSearchModel : BaseSearchModel
{
    [NopResourceDisplayName("Admin.ContactPerson.List.SearchName")]
    public string SearchName { get; set; }

    [NopResourceDisplayName("Admin.ContactPerson.List.SearchZipPostalCode")]
    public string SearchZipPostalCode { get; set; }

    [NopResourceDisplayName("Admin.ContactPerson.List.SearchActive")]
    public bool? SearchActive { get; set; }
}



