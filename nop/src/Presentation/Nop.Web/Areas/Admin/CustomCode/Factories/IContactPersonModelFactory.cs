using Nop.Core.CustomCode.Domain.Customers;
using Nop.Core.Domain.Customers;
using Nop.Web.Areas.Admin.CustomCode.Models.ContactPerson;
using Nop.Web.Areas.Admin.CustomCode.Models.Customers;
using Nop.Web.Areas.Admin.Models.Customers;

namespace Nop.Web.Areas.Admin.CustomCode.Factories;

/// <summary>
/// Provides factory methods for preparing Contact Person models for the presentation layer.
/// Responsible for mapping domain entities to UI models.
/// </summary>
public interface IContactPersonModelFactory
{
    /// <summary>
    /// Prepares a paged list model of contact persons for grid display.
    /// </summary>
    /// <param name="searchModel">Search and paging parameters.</param>
    /// <returns>A task that represents the asynchronous operation.
    /// The task result contains the prepared contact person list model.</returns>
    Task<ContactPersonListModel> PrepareListModelAsync(ContactPersonSearchModel searchModel);

    /// <summary>
    /// Prepares a contact person model from the domain entity.
    /// </summary>
    /// <param name="model">The contact person model to populate.</param>
    /// <param name="entity">The contact person entity.</param>
    /// <returns>A task that represents the asynchronous operation.
    /// The task result contains the prepared contact person model.</returns>
    Task<ContactPersonModel> PrepareContactPersonModelAsync(ContactPersonModel model, ContactPerson entity);

    /// <summary>
    /// Prepare Contact Person address model
    /// </summary>
    /// <param name="model">Contact Person address model</param>
    /// <param name="ContactPerson">Contact Person</param>
    /// <param name="address">Address</param>
    /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the Contact Person address model
    /// </returns>
    Task<ContactPersonAddressModel> PrepareContactPersonAddressModelAsync(
    ContactPersonAddressModel model,
    ContactPerson contactPerson,
    ContactPersonAddress address,
    bool excludeProperties = false);
}
