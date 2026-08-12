using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.CustomCode.Domain.Customers;

namespace Nop.Services.CustomCode.Customers;
/// <summary>
/// Provides services for managing contact persons.
/// Handles CRUD operations and retrieval of contact person data.
/// </summary>
public partial interface IContactPersonService
{
    #region ContactPerson
  
    /// <summary>
    /// Gets a paged list of all contact persons.
    /// </summary>
    /// <param name="pageIndex">Page index (0-based).</param>
    /// <param name="pageSize">Number of records per page.</param>
    /// <returns>A paged list of contact persons.</returns>
    Task<IPagedList<ContactPerson>> GetAllAsync(int pageIndex = 0, int pageSize = int.MaxValue);

    /// <summary>
    /// Gets a contact person by identifier.
    /// </summary>
    /// <param name="id">Contact person identifier.</param>
    /// <returns>The contact person entity if found; otherwise null.</returns>
    Task<ContactPerson> GetByIdAsync(int id);

    /// <summary>
    /// Inserts a new contact person into the database.
    /// </summary>
    /// <param name="contactPerson">The contact person entity to insert.</param>
    Task InsertAsync(ContactPerson contactPerson);

    /// <summary>
    /// Updates an existing contact person in the database.
    /// </summary>
    /// <param name="contactPerson">The contact person entity to update.</param>
    Task UpdateAsync(ContactPerson contactPerson);

    /// <summary>
    /// Deletes a contact person from the database.
    /// </summary>
    /// <param name="contactPerson">The contact person entity to delete.</param>
    Task DeleteAsync(ContactPerson contactPerson);

    #endregion

}