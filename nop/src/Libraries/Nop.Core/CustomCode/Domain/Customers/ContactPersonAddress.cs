using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Core.CustomCode.Domain.Customers;

/// <summary>
/// Represents an address associated with a contact person.
/// This entity stores full contact and location details for a contact person.
/// </summary>
public partial class ContactPersonAddress : BaseEntity
{
    /// <summary>
    /// Gets or sets the identifier of the contact person this address belongs to.
    /// </summary>
    public int ContactPersonId { get; set; }

    /// <summary>
    /// Gets or sets the email address associated with this contact address.
    /// </summary>
    public string Email { get; set; }

    /// <summary>
    /// Gets or sets the company name for this address.
    /// </summary>
    public string Company { get; set; }

    /// <summary>
    /// Gets or sets the country identifier (if any).
    /// </summary>
    public int? CountryId { get; set; }

    /// <summary>
    /// Gets or sets the state or province identifier (if any).
    /// </summary>
    public int? StateProvinceId { get; set; }

    /// <summary>
    /// Gets or sets the county name.
    /// </summary>
    public string County { get; set; }

    /// <summary>
    /// Gets or sets the city name.
    /// </summary>
    public string City { get; set; }

    /// <summary>
    /// Gets or sets the first line of the street address.
    /// </summary>
    public string Address1 { get; set; }

    /// <summary>
    /// Gets or sets the second line of the street address.
    /// </summary>
    public string Address2 { get; set; }

    /// <summary>
    /// Gets or sets the phone number associated with this address.
    /// </summary>
    public string PhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the fax number associated with this address.
    /// </summary>
    public string FaxNumber { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this address is deleted (soft delete).
    /// </summary>
    public bool Deleted { get; set; }

    /// <summary>
    /// Gets or sets the UTC date and time when this record was created.
    /// </summary>
    public DateTime CreatedOnUtc { get; set; }

    /// <summary>
    /// Gets or sets the UTC date and time when this record was last updated.
    /// </summary>
    public DateTime UpdatedOnUtc { get; set; }
}


