using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.CustomCode.Domain.Customers;

namespace Nop.Services.CustomCode.Customers;

/// <summary>
/// Provides services for managing contact person addresses.
/// Handles retrieval and CRUD operations for contact person address data.
/// </summary>
public partial  interface IContactPersonAddressService
{
    /// <summary>
    /// Gets the primary or first address associated with a contact person.
    /// </summary>
    /// <param name="contactPersonId">The contact person identifier.</param>
    /// <returns>The contact person address if found; otherwise null.</returns>
    Task<ContactPersonAddress> GetByContactPersonIdAsync(int contactPersonId);

    /// <summary>
    /// Gets a contact person address by its unique identifier.
    /// </summary>
    /// <param name="id">The address identifier.</param>
    /// <returns>The contact person address if found; otherwise null.</returns>    
    Task<ContactPersonAddress> GetByIdAsync(int id);

    /// <summary>
    /// Gets all addresses associated with a specific contact person.
    /// </summary>
    /// <param name="contactPersonId">The contact person identifier.</param>
    /// <returns>A list of contact person addresses.</returns>
    Task<IList<ContactPersonAddress>> GetAllByContactPersonIdAsync(int contactPersonId);

    /// <summary>
    /// Inserts a new contact person address into the database.
    /// </summary>
    /// <param name="entity">The contact person address entity to insert.</param>
    Task InsertAsync(ContactPersonAddress entity);

    /// <summary>
    /// Updates an existing contact person address in the database.
    /// </summary>
    /// <param name="entity">The contact person address entity to update.</param>
    Task UpdateAsync(ContactPersonAddress entity);

    /// <summary>
    /// Deletes a contact person address from the database.
    /// </summary>
    /// <param name="entity">The contact person address entity to delete.</param>
    Task DeleteAsync(ContactPersonAddress entity);
}
