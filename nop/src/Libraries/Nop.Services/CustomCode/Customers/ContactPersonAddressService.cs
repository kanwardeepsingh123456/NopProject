using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.CustomCode.Domain.Customers;
using Nop.Data;

namespace Nop.Services.CustomCode.Customers;

/// <summary>
/// Contact Person Address service
/// </summary>
public partial  class ContactPersonAddressService: IContactPersonAddressService
{
    #region Fields

    private readonly IRepository<ContactPersonAddress> _repo;

    #endregion

    #region Ctor
    public ContactPersonAddressService(IRepository<ContactPersonAddress> repo)
    {
        _repo = repo;
    }
    #endregion

    #region Methods

    #region Addresses

    /// <summary>
    /// Gets the first active (non-deleted) address for a specific contact person.
    /// </summary>
    /// <param name="contactPersonId">The contact person identifier.</param>
    /// <returns>The contact person address if found; otherwise null.</returns>
    public async Task<ContactPersonAddress> GetByContactPersonIdAsync(int contactPersonId)
    {
        return await _repo.Table
            .FirstOrDefaultAsync(x => x.ContactPersonId == contactPersonId && !x.Deleted);
    }

    /// <summary>
    /// Gets a contact person address by its unique identifier.
    /// </summary>
    /// <param name="id">The address identifier.</param>
    /// <returns>The contact person address if found; otherwise null.</returns>
    public async Task<ContactPersonAddress> GetByIdAsync(int id)
    {
        return await _repo.GetByIdAsync(id);
    }

    /// <summary>
    /// Gets all active (non-deleted) addresses for a specific contact person.
    /// </summary>
    /// <param name="contactPersonId">The contact person identifier.</param>
    /// <returns>A list of contact person addresses.</returns>
    public async Task<IList<ContactPersonAddress>> GetAllByContactPersonIdAsync(int contactPersonId)
    {
        return await _repo.Table
            .Where(x => x.ContactPersonId == contactPersonId && !x.Deleted)
            .ToListAsync();
    }

    /// <summary>
    /// Inserts a new contact person address into the database.
    /// Ensures that only one address per contact person is allowed.
    /// </summary>
    /// <param name="entity">The contact person address entity to insert.</param>
    /// <exception cref="Exception">Thrown when an address already exists for the contact person.</exception>
    public async Task InsertAsync(ContactPersonAddress entity)
    {
        var exists = await GetByContactPersonIdAsync(entity.ContactPersonId);
        if (exists != null)
            throw new Exception("Only one address allowed");

        await _repo.InsertAsync(entity);
    }

    /// <summary>
    /// Updates an existing contact person address in the database.
    /// </summary>
    /// <param name="entity">The contact person address entity to update.</param>
    public async Task UpdateAsync(ContactPersonAddress entity)
    {
        await _repo.UpdateAsync(entity);
    }

    /// <summary>
    /// Deletes a contact person address from the database.
    /// </summary>
    /// <param name="entity">The contact person address entity to delete.</param>
    public async Task DeleteAsync(ContactPersonAddress entity)
    {
        await _repo.DeleteAsync(entity);
    }
    #endregion

    #endregion

}
