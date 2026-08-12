using System.ComponentModel.DataAnnotations;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Web.Areas.Admin.CustomCode.Models.Customers;

public partial record ContactPersonModel : BaseNopEntityModel
{

    [NopResourceDisplayName("Admin.ContactPerson.Fields.Name")]
    //[System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Name is required")]
    public string Name { get; set; }

    [NopResourceDisplayName("Admin.ContactPerson.Fields.ZipPostalCode")]
    public string ZipPostalCode { get; set; }

    [NopResourceDisplayName("Admin.ContactPerson.Fields.Active")]
    public bool Active { get; set; }

    [UIHint("Picture")]
    [NopResourceDisplayName("Admin.ContactPerson.Fields.Picture")]
    public int PictureId { get; set; }

    public string PictureUrl { get; set; }

    public ContactPersonAddressSearchModel ContactPersonAddressSearchModel { get; set; }

    [NopResourceDisplayName("Admin.ContactPerson.Fields.ImageFile")]
    public IFormFile ImageFile { get; set; }
}


 