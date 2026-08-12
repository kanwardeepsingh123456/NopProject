using System;
using System.Collections.Generic;
using Nop.Core.CustomCode.Domain.Customers;
using Nop.Data.Mapping;

namespace Nop.Data.CustomCode.Mapping
{
    /// <summary>
    /// Base instance of backward compatibility of table naming for custom code
    /// </summary>
    public partial class BaseNameCompatibilityPP : INameCompatibility
    {
        private const string Prefix = "PP_";

        public Dictionary<Type, string> TableNames => new()
        {
            { typeof(ContactPerson), $"{Prefix}ContactPerson" },
            { typeof(ContactPersonAddress), $"{Prefix}ContactPersonAddress" }
        };

        public Dictionary<(Type, string), string> ColumnName => new()
        {
            // add custom column name mappings here if needed
        };
    }
}
