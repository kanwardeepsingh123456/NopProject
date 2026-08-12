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
/// Contact Person service
/// </summary>
public partial class ContactPersonService : IContactPersonService
{
    #region Fields

    private readonly IRepository<ContactPerson> _contactPersonRepository;
    private readonly IRepository<ContactPersonAddress> _addressRepository;

    #endregion

    #region Ctor
    public ContactPersonService(
       IRepository<ContactPerson> contactPersonRepository,
       IRepository<ContactPersonAddress> addressRepository)
    {
        _contactPersonRepository = contactPersonRepository;
        _addressRepository = addressRepository;
    }
    #endregion

    #region Methods

    #region ContactPerson

    /// <summary>
    /// Gets all contact persons with paging support, excluding deleted records.
    /// </summary>
    /// <param name="pageIndex">The page index (0-based).</param>
    /// <param name="pageSize">The number of records per page.</param>
    /// <returns>A paged list of contact persons.</returns>
    public async Task<IPagedList<ContactPerson>> GetAllAsync(int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var query = _contactPersonRepository.Table.Where(x => !x.Deleted);

        return await query.ToPagedListAsync(pageIndex, pageSize);
    }

    /// <summary>
    /// Gets a contact person by its unique identifier.
    /// </summary>
    /// <param name="id">The contact person identifier.</param>
    /// <returns>The contact person if found; otherwise null.</returns>
    public async Task<ContactPerson> GetByIdAsync(int id)
    {
        return await _contactPersonRepository.GetByIdAsync(id);
    }

    /// <summary>
    /// Inserts a new contact person into the database and sets creation/update timestamps.
    /// </summary>
    /// <param name="contactPerson">The contact person entity to insert.</param>
    /// <exception cref="ArgumentNullException">Thrown if contactPerson is null.</exception>
    public async Task InsertAsync(ContactPerson contactPerson)
    {
        if (contactPerson == null)
            throw new ArgumentNullException(nameof(contactPerson));

        contactPerson.CreatedOnUtc = DateTime.UtcNow;
        contactPerson.UpdatedOnUtc = DateTime.UtcNow;

        await _contactPersonRepository.InsertAsync(contactPerson);
    }

    /// <summary>
    /// Updates an existing contact person and refreshes the update timestamp.
    /// Also retrieves related address data for further processing (if required).
    /// </summary>
    /// <param name="contactPerson">The contact person entity to update.</param>
    /// <exception cref="ArgumentNullException">Thrown if contactPerson is null.</exception>
    public async Task UpdateAsync(ContactPerson contactPerson)
    {
        if (contactPerson == null)
            throw new ArgumentNullException(nameof(contactPerson));

        contactPerson.UpdatedOnUtc = DateTime.UtcNow;

        await _contactPersonRepository.UpdateAsync(contactPerson);

        var existingAddress = await _addressRepository.Table
            .FirstOrDefaultAsync(x => x.ContactPersonId == contactPerson.Id);       
    }

    /// <summary>
    /// Soft deletes a contact person by marking it as deleted instead of removing it from database.
    /// </summary>
    /// <param name="contactPerson">The contact person entity to delete.</param>
    /// <exception cref="ArgumentNullException">Thrown if contactPerson is null.</exception>
    public async Task DeleteAsync(ContactPerson contactPerson)
    {
        if (contactPerson == null)
            throw new ArgumentNullException(nameof(contactPerson));

        contactPerson.Deleted = true;
        contactPerson.UpdatedOnUtc = DateTime.UtcNow;

        await _contactPersonRepository.UpdateAsync(contactPerson);       
    }

    #endregion

    #endregion
}
