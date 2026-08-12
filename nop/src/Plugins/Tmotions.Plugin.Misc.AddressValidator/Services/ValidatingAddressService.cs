using Microsoft.AspNetCore.Http;
using Nop.Core.Domain.Common;
using Nop.Data;
using Nop.Services.Attributes;
using Nop.Services.Common;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Tmotions.Plugin.Misc.AddressValidator.Areas.Admin.Models;
using Tmotions.Plugin.Misc.AddressValidator.Settings;

namespace Tmotions.Plugin.Misc.AddressValidator.Services
{
    /// <summary>
    /// Extends the nopCommerce <see cref="AddressService"/> to add address validation
    /// before inserting or updating customer addresses.
    /// 
    /// This service overrides the core address save operations and validates addresses
    /// using the configured address validation provider before allowing them to be stored.
    /// It supports separate validation rules for admin and storefront areas and preserves
    /// the default nopCommerce address management behavior by calling the base service
    /// implementation after successful validation.
    /// </summary>

    public class ValidatingAddressService : AddressService
    {
        #region Fields

        private readonly IAddressValidationService _addressValidationService;
        private readonly AddressValidatorSettings _settings;
        private readonly ICountryService _countryService;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly ILocalizationService _localizationService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        #endregion

        #region Ctor
        public ValidatingAddressService(        
           AddressSettings addressSettings,
           IAttributeParser<AddressAttribute, AddressAttributeValue> addressAttributeParser,
           IAttributeService<AddressAttribute, AddressAttributeValue> addressAttributeService,
           ICountryService countryService,
           ILocalizationService localizationService,
            IHttpContextAccessor httpContextAccessor,
           IRepository<Address> addressRepository,
           IStateProvinceService stateProvinceService,           
           IAddressValidationService addressValidationService,
           AddressValidatorSettings settings)
           : base(addressSettings, addressAttributeParser, addressAttributeService, countryService,
                  localizationService, addressRepository, stateProvinceService)
        {
            _addressValidationService = addressValidationService;
            _settings = settings;
            _countryService = countryService;
            _stateProvinceService = stateProvinceService;
            _localizationService = localizationService;
            _httpContextAccessor = httpContextAccessor;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Validates the address before inserting it into the database.
        /// If validation fails, an <see cref="AddressValidationException"/> is thrown and
        /// the address is not saved.
        /// </summary>
        /// <param name="address">The address entity to insert.</param>
        public override async Task InsertAddressAsync(Address address)
        {
            await EnsureAddressIsValidAsync(address);
            await base.InsertAddressAsync(address);
        }

        /// <summary>
        /// Validates the address before updating it in the database.
        /// If validation fails, an <see cref="AddressValidationException"/> is thrown and
        /// the address update operation is cancelled.
        /// </summary>
        /// <param name="address">The address entity to update.</param>
        public override async Task UpdateAddressAsync(Address address)
        {
            await EnsureAddressIsValidAsync(address);
            await base.UpdateAddressAsync(address);
        }

        /// <summary>
        /// Performs address validation based on plugin configuration settings.
        /// Resolves country and state information, creates an address validation request,
        /// invokes the validation service, and throws an exception when the address is not
        /// considered deliverable.
        /// </summary>
        /// <param name="address">The address entity that requires validation.</param>
        private async Task EnsureAddressIsValidAsync(Address address)
        {
            if (!_settings.Enabled)
                return;

            var isAdminArea = string.Equals(
                              _httpContextAccessor.HttpContext?.Request?.RouteValues["area"]?.ToString(),
                              "Admin", StringComparison.OrdinalIgnoreCase);

            if (isAdminArea && !_settings.EnableAdminValidation)
                return;

            if (!isAdminArea && !_settings.EnableFrontendValidation)
                return;

            string stateProvinceName = null;
            if (address.StateProvinceId.HasValue && address.StateProvinceId.Value > 0)
            {
                var stateProvince = await _stateProvinceService.GetStateProvinceByIdAsync(address.StateProvinceId.Value);
                stateProvinceName = stateProvince?.Name;
            }

            string countryName = null;
            string countryCode = null;
            if (address.CountryId.HasValue && address.CountryId.Value > 0)
            {
                var country = await _countryService.GetCountryByIdAsync(address.CountryId.Value);
                countryName = country?.Name;
                countryCode = country?.TwoLetterIsoCode;
            }

            var request = new AddressValidationRequest
            {
                Address1 = address.Address1,
                City = address.City,
                ZipPostalCode = address.ZipPostalCode,
                StateProvince = stateProvinceName,
                Country = countryName,
                CountryCode = countryCode
            };

            var result = await _addressValidationService.ValidateAsync(request);

            var errormessage = await _localizationService.GetResourceAsync(
                                "Plugins.Misc.AddressValidator.Validation.AddressNotDeliverable");

            if (!result.IsValid)
                throw new AddressValidationException(result.Message ?? errormessage);
        }
        #endregion
    }
}