using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Core.CustomCode.Domain.Customers;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Forums;
using Nop.Core.Domain.Gdpr;
using Nop.Core.Domain.Tax;
using Nop.Services.CustomCode.Customers;
using Nop.Services.Media;
using Nop.Services.Helpers;
using Nop.Web.Areas.Admin.CustomCode.Models.ContactPerson;
using Nop.Web.Areas.Admin.CustomCode.Models.Customers;
using Nop.Web.Areas.Admin.Infrastructure.Mapper.Extensions;
using Nop.Web.Areas.Admin.Models.Customers;
using Nop.Web.Framework.Models.Extensions;

namespace Nop.Web.Areas.Admin.CustomCode.Factories;

public partial class ContactPersonModelFactory : IContactPersonModelFactory
{
    #region Fields

    private readonly IContactPersonService _contactPersonService;
    private readonly Nop.Web.Areas.Admin.Factories.IAddressModelFactory _addressModelFactory;
    private readonly Nop.Core.Domain.Common.AddressSettings _addressSettings;
    private readonly IPictureService _pictureService;
    #endregion

    #region Ctor
    public ContactPersonModelFactory(IContactPersonService contactPersonService,
    Nop.Web.Areas.Admin.Factories.IAddressModelFactory addressModelFactory,
    AddressSettings addressSettings,
    IPictureService pictureService)
    {
        _contactPersonService = contactPersonService;
        _addressModelFactory = addressModelFactory;
        _addressSettings = addressSettings;
        _pictureService = pictureService;
    }
    #endregion

    #region Methods

    #region ContactPerson

    /// <summary>
    /// Prepares a paged list model of contact persons for grid display based on search criteria.
    /// Applies filtering, paging, and mapping to presentation models.
    /// </summary>
    /// <param name="searchModel">The search and paging parameters used to filter the list.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the prepared contact person list model for grid display.
    /// </returns>
    public async Task<ContactPersonListModel> PrepareListModelAsync(ContactPersonSearchModel searchModel)
    {
        var contacts = await _contactPersonService.GetAllAsync();

        var query = contacts.AsQueryable();

        if (!string.IsNullOrEmpty(searchModel.SearchName))
            query = query.Where(x => x.Name != null &&
                                     x.Name.Contains(searchModel.SearchName));

        if (!string.IsNullOrEmpty(searchModel.SearchZipPostalCode))
            query = query.Where(x => x.ZipPostalCode != null &&
                                     x.ZipPostalCode.Contains(searchModel.SearchZipPostalCode));

        if (searchModel.SearchActive.HasValue)
            query = query.Where(x => x.Active == searchModel.SearchActive.Value);

        var pagedList = new PagedList<ContactPerson>(
            query.ToList(),
            searchModel.Page - 1,
            searchModel.PageSize
        );

        return await new ContactPersonListModel().PrepareToGridAsync(
           searchModel,
           pagedList,
           () => pagedList.Select(cp => new ContactPersonModel
           {
               Id = cp.Id,
               Name = cp.Name,
               ZipPostalCode = cp.ZipPostalCode,
               Active = cp.Active
           }).ToAsyncEnumerable()
        );

    }

    /// <summary>
    /// Prepares a contact person model based on the provided entity.
    /// Maps domain entity data to the presentation model and loads related picture information if available.
    /// </summary>
    /// <param name="model">The contact person model to populate. If null, a new instance is created.</param>
    /// <param name="entity">The contact person entity from the database.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the prepared contact person model.
    /// </returns>
    public async Task<ContactPersonModel> PrepareContactPersonModelAsync(ContactPersonModel model, ContactPerson entity)
    {
        model ??= new ContactPersonModel();

        if (entity != null)
        {
            model.Id = entity.Id;
            model.Name = entity.Name;
            model.ZipPostalCode = entity.ZipPostalCode;
            model.Active = entity.Active;
            // prepare picture url for preview
            if (entity.PictureId > 0)
            {
                // use picture service to get picture url
                model.PictureUrl = await _pictureService.GetPictureUrlAsync(entity.PictureId, 200);
            }
        }

        return model;
    }

    #endregion

    #region ContactPerson Addresses
    /// <summary>
    /// Prepares a contact person address model for create or edit operations.
    /// Populates address fields, dropdown lists (countries/states), and required field rules
    /// using the admin address model factory.
    /// </summary>
    /// <param name="model">The contact person address model to populate. If null, a new instance is created.</param>
    /// <param name="contactPerson">The parent contact person entity.</param>
    /// <param name="address">The contact person address entity.</param>
    /// <param name="excludeProperties">
    /// If true, skips mapping of entity properties into the model (useful for POST back scenarios).
    /// </param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the prepared contact person address model.
    /// </returns>
    public virtual async Task<ContactPersonAddressModel> PrepareContactPersonAddressModelAsync(
                ContactPersonAddressModel model,
                ContactPerson contactPerson,
                ContactPersonAddress address,
                bool excludeProperties = false)
    {
        ArgumentNullException.ThrowIfNull(contactPerson);

        model ??= new ContactPersonAddressModel();

        model.Address ??= new Nop.Web.Areas.Admin.Models.Common.AddressModel();

        model.Address.AvailableCountries ??= new List<SelectListItem>();
        model.Address.AvailableStates ??= new List<SelectListItem>();
        model.Address.CustomAddressAttributes ??= new List<Nop.Web.Areas.Admin.Models.Common.AddressModel.AddressAttributeModel>();

        if (address != null && !excludeProperties)
        {
            // populate fields first so PrepareAddressModelAsync can build state list for the correct country
            model.Address.Email = address.Email;
            model.Address.Company = address.Company;
            model.Address.CountryId = address.CountryId;
            model.Address.StateProvinceId = address.StateProvinceId;
            model.Address.County = address.County;
            model.Address.City = address.City;
            model.Address.Address1 = address.Address1;
            model.Address.Address2 = address.Address2;
            model.Address.PhoneNumber = address.PhoneNumber;
            model.Address.FaxNumber = address.FaxNumber;
            // ContactPersonAddress entity does not have ZipPostalCode, leave empty
            model.Address.ZipPostalCode = string.Empty;
        }

        // populate countries and states using admin address model factory (works for both create and edit)
        await _addressModelFactory.PrepareAddressModelAsync(model.Address);

        if (address != null && !excludeProperties)
        {
            // ensure top-level model id and nested address id are set so POST binding receives the address id
            model.Id = address.Id;
            model.Address.Id = address.Id;
        }

        model.ContactPersonId = contactPerson.Id;

        model.Address.FirstNameRequired = true;
        model.Address.LastNameRequired = false;
        model.Address.EmailRequired = true;
        model.Address.CompanyRequired = false;

        return model;
    }
    #endregion
    #endregion


}

