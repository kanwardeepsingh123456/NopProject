using DocumentFormat.OpenXml.Office2010.Excel;
using LinqToDB.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Nop.Core;
using Nop.Core.CustomCode.Domain.Customers;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Media;
using Nop.Services.Attributes;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.CustomCode.Customers;
using Nop.Services.Customers;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Areas.Admin.Controllers;
using Nop.Web.Areas.Admin.CustomCode.Factories;
using Nop.Web.Areas.Admin.CustomCode.Models.ContactPerson;
using Nop.Web.Areas.Admin.CustomCode.Models.Customers;
using Nop.Web.Areas.Admin.Infrastructure.Mapper.Extensions;
using Nop.Web.Areas.Admin.Models.Customers;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Models.Extensions;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Web.Areas.Admin.CustomCode.Controllers;

public partial class ContactPersonController : BaseAdminController
{
    #region Fields
    private readonly IContactPersonModelFactory _contactPersonModelfactory;
    private readonly IContactPersonService _contactPersonService;
    private readonly IContactPersonAddressService _contactPersonAddressService;
    protected readonly INotificationService _notificationService;
    protected readonly IAttributeParser<AddressAttribute, AddressAttributeValue> _addressAttributeParser;
    protected readonly IPictureService _pictureService;
    protected readonly ILocalizationService _localizationService;
    protected readonly MediaSettings _mediaSettings;
    private readonly ISettingService _settingService;
    #endregion

    #region Ctor
    public ContactPersonController(IContactPersonModelFactory contactPersonModelfactory,
       IContactPersonService contactPersonService,
       IContactPersonAddressService contactPersonAddressService,
       IPictureService pictureService,
       INotificationService notificationService,
       IAttributeParser<AddressAttribute, AddressAttributeValue> addressAttributeParser,
       ILocalizationService localizationService,
       MediaSettings mediaSettings,
       ISettingService  settingService)
    {
        _contactPersonModelfactory = contactPersonModelfactory;
        _contactPersonService = contactPersonService;
        _contactPersonAddressService = contactPersonAddressService;
        _pictureService = pictureService;
        _notificationService = notificationService;
        _addressAttributeParser = addressAttributeParser;
        _localizationService = localizationService;
        _mediaSettings = mediaSettings;
        _settingService= settingService;
    }
    #endregion

    #region ContactPerson
    public IActionResult List()
    {
        return View(new ContactPersonSearchModel());
    }

    [HttpPost]
    public async Task<IActionResult> List(ContactPersonSearchModel searchModel)
    {
        var model = await _contactPersonModelfactory.PrepareListModelAsync(searchModel);
        return Json(model);
    }

    public virtual async Task<IActionResult> Create()
    {
        var model = await _contactPersonModelfactory.PrepareContactPersonModelAsync(
            new ContactPersonModel(),
            null);

        return View(model);
    }

    [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
    [FormValueRequired("save", "save-continue")]
    [ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Create(ContactPersonModel model, bool continueEditing, IFormFile imageFile)
    {
        if (model == null)
            return RedirectToAction("List");

        // validate uploaded image (if any)
        if (imageFile != null && imageFile.Length > 0)
        {
            var maxFileSize = await _settingService.GetSettingByKeyAsync<int>(
                               "ContactPersonSettings.MaxImageSize",
                               defaultValue: 2 * 1024 * 1024); 

            if (imageFile.Length > maxFileSize)
            {               
                ModelState.AddModelError("ImageFile", await _localizationService.GetResourceAsync("admin.customers.contactpersons.imagesize.validation"));
            }

            var contentType = imageFile.ContentType?.ToLowerInvariant() ?? string.Empty;
            var isImage = contentType.StartsWith("image/");
            var isSvg = contentType == "image/svg+xml";
            if (!isImage && !(_mediaSettings?.AllowSvgUploads == true && isSvg))
            {                
                ModelState.AddModelError("ImageFile", await _localizationService.GetResourceAsync("admin.customers.contactpersons.image.validation"));
            }
        }

        if (!ModelState.IsValid)
        {
            // reload model for the view
            model = await _contactPersonModelfactory.PrepareContactPersonModelAsync(model, null);
            return View(model);
        }

        // MAP model → entity
        var entity = new ContactPerson
        {
            Name = model.Name,
            ZipPostalCode = model.ZipPostalCode,
            Active = model.Active,
            CreatedOnUtc = DateTime.UtcNow,
            UpdatedOnUtc = DateTime.UtcNow
        };

        // SAVE to DB
        await _contactPersonService.InsertAsync(entity);

        // handle image upload
        if (imageFile != null && imageFile.Length > 0)
        {
            var picture = await _pictureService.InsertPictureAsync(imageFile, imageFile.FileName);
            if (picture != null)
            {
                entity.PictureId = picture.Id;
                await _contactPersonService.UpdateAsync(entity);

                // update SEO filename
                await _pictureService.SetSeoFilenameAsync(picture.Id, await _pictureService.GetPictureSeNameAsync(entity.Name));
            }
        }

        // _notificationService.SuccessNotification("Contact person created successfully");
        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync
            ("admin.customers.contactpersons.created"));

        // SAVE & CONTINUE logic
        if (continueEditing)
            return RedirectToAction("Edit", new { id = entity.Id });

        return RedirectToAction("List");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var entity = await _contactPersonService.GetByIdAsync(id);

        var model = await _contactPersonModelfactory.PrepareContactPersonModelAsync(null, entity);

        model.ContactPersonAddressSearchModel = new ContactPersonAddressSearchModel
        {
            ContactPersonId = entity.Id
        };

        return View(model);
    }

    [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
    [FormValueRequired("save", "save-continue")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ContactPersonModel model, bool continueEditing, IFormFile imageFile)
    {
        if (model == null)
            return RedirectToAction("List");

        var entity = await _contactPersonService.GetByIdAsync(model.Id);
        if (entity == null)
            return RedirectToAction("List");

        var prevPictureId = entity.PictureId;

        // validate uploaded image (if any)
        if (imageFile != null && imageFile.Length > 0)
        {            
            var maxFileSize = await _settingService.GetSettingByKeyAsync<int>(
                             "ContactPersonSettings.MaxImageSize",
                             defaultValue: 2 * 1024 * 1024);

            if (imageFile.Length > maxFileSize)
            {
                ModelState.AddModelError("ImageFile", await _localizationService.GetResourceAsync("admin.customers.contactpersons.imagesize.validation"));
            }
            if (imageFile.Length > maxFileSize)
            {
                //ModelState.AddModelError("ImageFile", "The file is too large. Maximum allowed size is 2 MB.");
                ModelState.AddModelError("ImageFile", await _localizationService.GetResourceAsync("admin.customers.contactpersons.imagesize.validation"));
            }

            var contentType = imageFile.ContentType?.ToLowerInvariant() ?? string.Empty;
            var isImage = contentType.StartsWith("image/");
            var isSvg = contentType == "image/svg+xml";
            if (!isImage && !(_mediaSettings?.AllowSvgUploads == true && isSvg))
            {
                ModelState.AddModelError("ImageFile", await _localizationService.GetResourceAsync("admin.customers.contactpersons.image.validation"));
            }
        }

        if (!ModelState.IsValid)
        {
            model = await _contactPersonModelfactory.PrepareContactPersonModelAsync(model, entity);
            return View(model);
        }

        entity.Name = model.Name;
        entity.ZipPostalCode = model.ZipPostalCode;
        entity.Active = model.Active;

        await _contactPersonService.UpdateAsync(entity);

        // handle image upload
        if (imageFile != null && imageFile.Length > 0)
        {
            var picture = await _pictureService.InsertPictureAsync(imageFile, imageFile.FileName);
            if (picture != null)
            {
                entity.PictureId = picture.Id;
                await _contactPersonService.UpdateAsync(entity);

                // delete old picture if replaced
                if (prevPictureId > 0 && prevPictureId != entity.PictureId)
                {
                    var prevPicture = await _pictureService.GetPictureByIdAsync(prevPictureId);
                    if (prevPicture != null)
                        await _pictureService.DeletePictureAsync(prevPicture);
                }

                // update SEO filename
                await _pictureService.SetSeoFilenameAsync(picture.Id, await _pictureService.GetPictureSeNameAsync(entity.Name));
            }
        }

        //_notificationService.SuccessNotification("Contact person updated successfully");
        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("admin.customers.contactpersons.updated"));

        if (continueEditing)
            return RedirectToAction("Edit", new { id = entity.Id });

        return RedirectToAction("List");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
            return RedirectToAction("List");

        var entity = await _contactPersonService.GetByIdAsync(id);
        if (entity == null)
            return RedirectToAction("List");

        await _contactPersonService.DeleteAsync(entity);

        // _notificationService.SuccessNotification("Contact person deleted successfully");
        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("admin.customers.contactperson.deleted"));

        return RedirectToAction("List");
    }


    [HttpPost]
    public async Task<IActionResult> DeleteSelected(ICollection<int> selectedIds)
    {
        if (selectedIds == null || !selectedIds.Any())
            return NoContent();

        foreach (var itemId in selectedIds)
        {
            var entity = await _contactPersonService.GetByIdAsync(itemId);
            if (entity != null)
            {
                await _contactPersonService.DeleteAsync(entity);
            }
        }

        //_notificationService.SuccessNotification("Contact person(s) deleted successfully");
        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("admin.customers.contactpersons.deleted"));

        return Json(new { success = true });
    }
    #endregion

    #region Addresses

    [HttpPost]
    public async Task<IActionResult> ContactPersonAddressList(ContactPersonAddressSearchModel searchModel)
    {
        var addresses = await _contactPersonAddressService
    .GetAllByContactPersonIdAsync(searchModel.ContactPersonId);

        var pagedList = new PagedList<ContactPersonAddress>(addresses, searchModel.Page - 1, searchModel.PageSize);

        var model = new ContactPersonAddressListModel().PrepareToGrid(searchModel, pagedList, () =>
        {
            return addresses.Select(x => new ContactPersonAddressModel
            {
                Id = x.Id,
                ContactPersonId = x.ContactPersonId,
                FirstName = string.Empty,
                LastName = string.Empty,
                Email = x.Email,
                PhoneNumber = x.PhoneNumber,
                FaxNumber = x.FaxNumber,
                AddressLine = x.Address1,
                AddressHtml = $"{x.Address1}, {x.City}"
            });
        });

        return Json(model);
    }


    public virtual async Task<IActionResult> AddressCreate(int contactPersonId)
    {
        if (contactPersonId <= 0)
            return RedirectToAction("List");

        var contactPerson = await _contactPersonService.GetByIdAsync(contactPersonId);
        if (contactPerson == null)
            return RedirectToAction("List");

        var model = await _contactPersonModelfactory.PrepareContactPersonAddressModelAsync(
            new ContactPersonAddressModel(),
            contactPerson,
            null);

        return View(model);
    }


    [HttpPost]
    public virtual async Task<IActionResult> AddressCreate(ContactPersonAddressModel model, IFormCollection form)
    {
        if (model == null)
            return RedirectToAction("List");

        var contactPerson = await _contactPersonService.GetByIdAsync(model.ContactPersonId);
        if (contactPerson == null)
            return RedirectToAction("List");

        var customAttributes = await _addressAttributeParser
            .ParseCustomAttributesAsync(form, NopCommonDefaults.AddressAttributeControlName);

        var warnings = await _addressAttributeParser.GetAttributeWarningsAsync(customAttributes);
        if (warnings != null)
        {
            foreach (var warning in warnings)
                ModelState.AddModelError(string.Empty, warning);
        }

        if (model.Address == null || string.IsNullOrWhiteSpace(model.Address.FirstName))
            ModelState.AddModelError("Address.FirstName", await _localizationService.GetResourceAsync("admin.customers.contactpersons.confirmfirstname.required"));
        if (model.Address == null || string.IsNullOrWhiteSpace(model.Address.Email))
            ModelState.AddModelError("Address.Email", await _localizationService.GetResourceAsync("admin.customers.contactpersons.confirmemail.required"));

        if (model.Address == null || string.IsNullOrWhiteSpace(model.Address.FirstName))
            // ModelState.AddModelError("Address.FirstName", "First name is required");
            ModelState.AddModelError("Address.FirstName", await _localizationService.GetResourceAsync("admin.customers.contactpersons.confirmfirstname.required"));
        if (model.Address == null || string.IsNullOrWhiteSpace(model.Address.Email))
            // ModelState.AddModelError("Address.Email", "Email is required");
            ModelState.AddModelError("Address.Email", await _localizationService.GetResourceAsync("admin.customers.contactpersons.confirmemail.required"));

        if (!ModelState.IsValid)
        {
            model = await _contactPersonModelfactory.PrepareContactPersonAddressModelAsync(
                model,
                contactPerson,
                null,
                true);

            return View(model);
        }

        // MAP and save address
        var address = new ContactPersonAddress
        {
            ContactPersonId = contactPerson.Id,
            Email = model.Address?.Email,
            Company = model.Address?.Company,
            CountryId = model.Address?.CountryId,
            StateProvinceId = model.Address?.StateProvinceId,
            County = model.Address?.County,
            City = model.Address?.City,
            Address1 = model.Address?.Address1,
            Address2 = model.Address?.Address2,
            PhoneNumber = model.Address?.PhoneNumber,
            FaxNumber = model.Address?.FaxNumber,
            CreatedOnUtc = DateTime.UtcNow,
            UpdatedOnUtc = DateTime.UtcNow
        };

        if (address.CountryId == 0)
            address.CountryId = null;

        if (address.StateProvinceId == 0)
            address.StateProvinceId = null;

        await _contactPersonAddressService.InsertAsync(address);

        // _notificationService.SuccessNotification("Address added successfully");

        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("admin.customers.contactpersons.address.added"));

        return RedirectToAction("Edit", "ContactPerson", new { id = model.ContactPersonId });
    }
   

    public async Task<IActionResult> AddressEdit(int contactPersonId, int addressId)
    {
        if (contactPersonId <= 0 || addressId <= 0)
            return RedirectToAction("List");

        var contactPerson = await _contactPersonService.GetByIdAsync(contactPersonId);
        if (contactPerson == null)
            return RedirectToAction("List");

        var address = await _contactPersonAddressService.GetByIdAsync(addressId);
        if (address == null || address.ContactPersonId != contactPersonId)
            return RedirectToAction("Edit", new { id = contactPersonId });

        var model = await _contactPersonModelfactory.PrepareContactPersonAddressModelAsync(
            new ContactPersonAddressModel(),
            contactPerson,
            address);

        return View("~/Areas/Admin/CustomCode/Views/Customers/AddressEdit.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> AddressEdit(ContactPersonAddressModel model, IFormCollection form)
    {
        if (model == null)
            return RedirectToAction("List");

        var contactPerson = await _contactPersonService.GetByIdAsync(model.ContactPersonId);
        if (contactPerson == null)
            return RedirectToAction("List");

        var address = await _contactPersonAddressService.GetByIdAsync(model.Id);
        if (address == null || address.ContactPersonId != model.ContactPersonId)
            return RedirectToAction("Edit", new { id = model.ContactPersonId });

        // parse custom attributes
        var customAttributes = await _addressAttributeParser
            .ParseCustomAttributesAsync(form, NopCommonDefaults.AddressAttributeControlName);

        var warnings = await _addressAttributeParser.GetAttributeWarningsAsync(customAttributes);
        foreach (var warning in warnings)
            ModelState.AddModelError(string.Empty, warning);

        if (ModelState.IsValid)
        {
            address.Email = model.Address?.Email;
            address.Company = model.Address?.Company;
            address.CountryId = model.Address?.CountryId;
            address.StateProvinceId = model.Address?.StateProvinceId;
            address.County = model.Address?.County;
            address.City = model.Address?.City;
            address.Address1 = model.Address?.Address1;
            address.Address2 = model.Address?.Address2;
            address.PhoneNumber = model.Address?.PhoneNumber;
            address.FaxNumber = model.Address?.FaxNumber;
            address.UpdatedOnUtc = DateTime.UtcNow;

            if (address.CountryId == 0)
                address.CountryId = null;

            if (address.StateProvinceId == 0)
                address.StateProvinceId = null;

            await _contactPersonAddressService.UpdateAsync(address);

            //_notificationService.SuccessNotification("Address updated successfully");
            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("admin.customers.contactperson.address.updated"));


            return RedirectToAction("Edit", new { id = model.ContactPersonId });
        }

        // reload model on error
        model = await _contactPersonModelfactory.PrepareContactPersonAddressModelAsync(
            model,
            contactPerson,
            address,
            true);

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> AddressDelete(int contactPersonId, int addressId)
    {
        if (contactPersonId <= 0 || addressId <= 0)
            return BadRequest();

        var address = await _contactPersonAddressService.GetByIdAsync(addressId);
        if (address == null || address.ContactPersonId != contactPersonId)
            return NotFound();

        await _contactPersonAddressService.DeleteAsync(address);

        //_notificationService.SuccessNotification("Address deleted successfully");
        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("admin.customers.contactperson.address.deleted"));

        return Json(new { success = true });
    }

    #endregion

}

