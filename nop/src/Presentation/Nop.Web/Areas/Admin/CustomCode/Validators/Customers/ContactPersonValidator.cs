using FluentValidation;
using Nop.Core.CustomCode.Domain.Customers;
using Nop.Services.Localization;
using Nop.Web.Areas.Admin.CustomCode.Models.Customers;
using Nop.Web.Framework.Validators;

namespace Nop.Web.Areas.Admin.CustomCode.Validators.Customers;

public partial class ContactPersonValidator : BaseNopValidator<ContactPersonModel>
{
    public ContactPersonValidator(ILocalizationService localizationService)
    {
        // Name is required for create/edit
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessageAwait(localizationService.GetResourceAsync("Admin.ContactPerson.Fields.Name.Required"));

        // apply any DB-based validation rules (lengths, required, etc.)
        SetDatabaseValidationRules<ContactPerson>();

        //RuleFor(x => x.ImageFile)
        //    .Must(file =>
        //    {
        //        if (file == null)
        //            return true;

        //        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        //        var extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();

        //        return allowedExtensions.Contains(extension);
        //    })
        //    .WithMessage("Only JPG, JPEG, PNG, GIF and WEBP images are allowed");

        //RuleFor(x => x.ImageFile)
        //    .Must(file =>
        //    {
        //        if (file == null)
        //            return true;

        //        return file.Length <= 2 * 1024 * 1024; // 2 MB
        //    })
        //    .WithMessage("Image size must not exceed 2 MB");
    }    
}
