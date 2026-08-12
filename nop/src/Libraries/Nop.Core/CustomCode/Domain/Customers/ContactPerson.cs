using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.NetworkInformation;
using System.Numerics;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using Autofac.Core;
using AutoMapper.Features;
using Humanizer;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.FileSystemGlobbing;
using Microsoft.Extensions.Logging;
using Nop.Core.Domain.Discounts;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Nop.Core.CustomCode.Domain.Customers;

/// <summary>
/// Represents a contact person.
/// </summary>
public partial  class ContactPerson : BaseEntity
{
    /// <summary>
    /// Gets or sets the full name
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the zip/postal code
    /// </summary>
    public string ZipPostalCode { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether active
    /// </summary>
    public bool Active { get; set; }

    /// <summary>
    /// Gets or sets the picture identifier
    /// </summary>
    public int PictureId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether deleted
    /// </summary>
    public bool Deleted { get; set; }

    /// <summary>
    /// Gets or sets the date and time of creation
    /// </summary>
    public DateTime CreatedOnUtc { get; set; }

    /// <summary>
    /// Gets or sets the date and time of update
    /// </summary>
    public DateTime UpdatedOnUtc { get; set; }
}
