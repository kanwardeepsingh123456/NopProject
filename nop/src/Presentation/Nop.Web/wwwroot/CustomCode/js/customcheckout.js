(function () {

  'use strict';


  // ================================================================
  // DOM READY
  // ================================================================

  function ready(fn) {

    if (document.readyState !== 'loading') {

      fn();

    } else {

      document.addEventListener(
        'DOMContentLoaded',
        fn
      );

    }
  }


  ready(function () {

    console.log(
      'ccCheckout: ready() starting'
    );


    var cfg =
      window.ccCheckoutConfig;


    console.log(
      'ccCheckout: cfg = ',
      cfg
    );


    var contactStep =
      document.getElementById(
        'cc-step-contact-details'
      );


    console.log(
      'ccCheckout: contactStep = ',
      contactStep
    );


    if (!cfg || !contactStep) {

      console.log(
        'ccCheckout: missing config or contact step'
      );

      return;
    }


    // ============================================================
    // GENERIC HELPERS
    // ============================================================

    function showError(
      elId,
      message
    ) {

      var element =
        document.getElementById(
          elId
        );


      if (!element)
        return;


      element.textContent =
        message ||
        'Please correct the highlighted fields and try again.';


      element.style.display =
        'block';
    }


    function clearError(
      elId
    ) {

      var element =
        document.getElementById(
          elId
        );


      if (!element)
        return;


      element.textContent =
        '';


      element.style.display =
        'none';
    }


    function serializeForm(
      form
    ) {

      if (!form) {

        return new URLSearchParams();

      }


      return new URLSearchParams(
        new FormData(form)
      );
    }


    // Like serializeForm, but doesn't require a literal <form> element -
    // just walks every input/select/textarea inside the given container.
    //
    // Needed because nopCommerce payment-method plugin partials are NOT
    // guaranteed to include their own <form> tag - e.g. real
    // Payments.CheckMoneyOrder's PaymentInfo.cshtml is just a <table> of
    // descriptive text with zero form elements at all (verified against
    // actual nopCommerce 4.90 plugin source). The real OpcSavePaymentInfo
    // action only needs an IFormCollection - a literal <form> DOM element
    // was never a real requirement, and CheckMoneyOrder's own server-side
    // validation (ValidatePaymentFormAsync) accepts an empty submission.
    function serializeContainerFields(
      container
    ) {

      var params =
        new URLSearchParams();


      if (!container)
        return params;


      container
        .querySelectorAll(
          'input[name], select[name], textarea[name]'
        )
        .forEach(function (field) {

          if (
            (
              field.type === 'checkbox' ||
              field.type === 'radio'
            ) &&
            !field.checked
          ) {

            return;
          }


          params.append(
            field.name,
            field.value
          );

        });


      return params;
    }


    function postForm(
      url,
      params
    ) {

      console.log(
        'ccCheckout: POST',
        url,
        params.toString()
      );


      return fetch(
        url,
        {
          method: 'POST',

          headers: {

            'Content-Type':
              'application/x-www-form-urlencoded; charset=UTF-8',

            'X-Requested-With':
              'XMLHttpRequest'
          },

          body: params
        }
      )
        .then(function (response) {

          console.log(
            'ccCheckout: response status =',
            response.status
          );


          if (!response.ok) {

            throw new Error(
              'Request failed with status ' +
              response.status
            );
          }


          return response.json();

        });
    }


    function getHtml(
      url
    ) {

      console.log(
        'ccCheckout: GET HTML',
        url
      );


      return fetch(
        url,
        {
          method: 'GET',

          headers: {

            'X-Requested-With':
              'XMLHttpRequest'
          }
        }
      )
        .then(function (response) {

          if (!response.ok) {

            throw new Error(
              'Request failed with status ' +
              response.status
            );
          }


          return response.text();

        });
    }


    // ============================================================
    // STEP NAVIGATION
    // ============================================================

    function showStep(
      stepId
    ) {

      console.log(
        'ccCheckout: showStep ->',
        stepId
      );


      document
        .querySelectorAll('.cc-step')
        .forEach(function (step) {

          var header =
            step.querySelector(
              '.cc-step-header'
            );


          var body =
            step.querySelector(
              '.cc-step-body'
            );


          var active =
            step.id === stepId;


          if (header) {

            header.classList.toggle(
              'cc-step-header-active',
              active
            );
          }


          step.classList.toggle(
            'cc-step-active',
            active
          );


          if (body) {

            body.style.display =
              active
                ? 'block'
                : 'none';
          }

        });
    }


    function markCompleted(
      stepId
    ) {

      var step =
        document.getElementById(
          stepId
        );


      if (step) {

        step.classList.add(
          'cc-step-completed'
        );
      }
    }


    // ============================================================
    // COUNTRY / STATE CASCADE
    // ============================================================

    function wireCountryStateCascade(
      root
    ) {

      if (!root)
        return;


      root
        .querySelectorAll(
          'select[data-trigger="country-select"]'
        )
        .forEach(function (countrySelect) {

          if (
            countrySelect.dataset.ccBound
          ) {

            return;
          }


          countrySelect.dataset.ccBound =
            '1';


          countrySelect.addEventListener(
            'change',
            function () {

              var stateSelector =
                countrySelect.getAttribute(
                  'data-stateprovince'
                );


              var stateSelect =
                stateSelector
                  ? document.querySelector(
                    stateSelector
                  )
                  : null;


              var url =
                countrySelect.getAttribute(
                  'data-url'
                );


              if (!url || !stateSelect)
                return;


              fetch(
                url +
                '?countryId=' +
                encodeURIComponent(
                  countrySelect.value
                )
              )
                .then(function (response) {

                  return response.json();

                })
                .then(function (states) {

                  stateSelect.innerHTML =
                    '';


                  (states || [])
                    .forEach(
                      function (state) {

                        var option =
                          document.createElement(
                            'option'
                          );


                        option.value =
                          state.id ??
                          state.Id ??
                          state.value;


                        option.textContent =
                          state.name ??
                          state.Name ??
                          state.text;


                        stateSelect.appendChild(
                          option
                        );

                      }
                    );

                });

            }
          );

        });
    }


    wireCountryStateCascade(
      contactStep
    );


    // ============================================================
    // ADDRESS MODALS (Billing / Shipping)
    //
    // Contact Details now shows a read-only address "card" (Select new
    // address / Edit address), a Select-Address popup (radio list +
    // Choose Address/Cancel), and reuses the existing new-address modal
    // (same #cc-*-new-address-modal markup/CSS) for BOTH adding and
    // editing an address book entry. Add/Edit post to
    // CustomCheckoutController.SaveAddress (existing IAddressService /
    // ICustomerService), which returns the customer's full, current
    // address list so the card, both dropdowns (#billing_address_id /
    // #shipping_address_id, kept hidden for the real OpcSaveBilling /
    // OpcSaveShipping post) and both popups can be refreshed in place -
    // no page reload.
    // ============================================================

    function openAddressModal(
      modal
    ) {

      if (!modal)
        return;

      modal.style.display =
        'flex';

      modal.setAttribute(
        'aria-hidden',
        'false'
      );

      document.body.classList.add(
        'cc-modal-open'
      );

      var dialog =
        modal.querySelector(
          '.cc-modal'
        );

      if (dialog && dialog.focus) {
        dialog.focus();
      }
    }


    function closeAddressModal(
      modal
    ) {

      if (!modal)
        return;

      modal.style.display =
        'none';

      modal.setAttribute(
        'aria-hidden',
        'true'
      );

      document.body.classList.remove(
        'cc-modal-open'
      );
    }


    function escapeHtml(text) {

      var div = document.createElement('div');
      div.textContent = text == null ? '' : String(text);
      return div.innerHTML;
    }


    function toParams(obj) {

      var params = new URLSearchParams();

      Object.keys(obj).forEach(function (key) {
        params.append(key, obj[key] == null ? '' : obj[key]);
      });

      return params;
    }


    var addressPrefixes = ['billing', 'shipping'];

    var addressState = {};

    addressPrefixes.forEach(function (prefix) {

      var dataEl = document.getElementById('cc-' + prefix + '-addresses-data');
      var select = document.getElementById(prefix + '_address_id');

      var addresses = [];

      if (dataEl) {
        try {
          addresses = JSON.parse(dataEl.textContent || '[]');
        } catch (e) {
          addresses = [];
        }
      }

      addressState[prefix] = {
        addresses: addresses,
        selectedId: (select && select.options.length)
          ? parseInt(select.options[0].value, 10)
          : 0
      };
    });


    function findAddress(prefix, id) {

      id = parseInt(id, 10);

      var addresses = addressState[prefix]
        ? addressState[prefix].addresses
        : [];

      for (var i = 0; i < addresses.length; i++) {
        if (addresses[i].id === id) {
          return addresses[i];
        }
      }

      return null;
    }


    function addressLines(address) {

      if (!address)
        return [];

      var lines = [];

      lines.push((address.firstName + ' ' + address.lastName).trim());

      var streetParts = [address.address1, address.address2]
        .filter(function (p) { return !!p; });

      if (streetParts.length)
        lines.push(streetParts.join(', '));

      var cityLine = [address.city, address.zip]
        .filter(function (p) { return !!p; })
        .join(' ');

      if (cityLine)
        lines.push(cityLine);

      if (address.phone)
        lines.push(address.phone);

      if (address.email)
        lines.push(address.email);

      return lines;
    }


    // ---- Card (Contact Details) ----

    function renderAddressCard(prefix) {

      var card = document.getElementById('cc-' + prefix + '-address-card');
      if (!card)
        return;

      var state = addressState[prefix];
      var address = findAddress(prefix, state.selectedId);

      var select = document.getElementById(prefix + '_address_id');
      if (select && address) {
        select.value = String(address.id);
      }

      if (!address) {
        card.innerHTML = '';
        return;
      }

      var lines = addressLines(address);

      var html = '<div class="cc-address-card-name">' +
        escapeHtml(lines[0] || '') + '</div>';

      for (var i = 1; i < lines.length; i++) {
        html += '<div>' + escapeHtml(lines[i]) + '</div>';
      }

      html +=
        '<div class="cc-address-card-actions">' +
        '<a href="#" data-select-new="' + prefix + '">Select new address</a>' +
        '<a href="#" data-edit-current="' + prefix + '">Edit address</a>' +
        '</div>';

      card.innerHTML = html;
    }


    // ---- Select-Address popup ----

    function renderAddressRadioList(prefix) {

      var list = document.getElementById('cc-' + prefix + '-address-radio-list');
      if (!list)
        return;

      var state = addressState[prefix];
      var html = '';

      state.addresses.forEach(function (address) {

        var lines = addressLines(address);
        var isSelected = address.id === state.selectedId;

        html +=
          '<label class="cc-address-radio-item' +
          (isSelected ? ' cc-address-radio-item-selected' : '') + '">' +
          '<input type="radio" name="cc-' + prefix + '-address-radio" value="' +
          address.id + '"' + (isSelected ? ' checked' : '') + ' />' +
          '<span>' + lines.map(escapeHtml).join('<br/>') + '</span>' +
          '<span class="cc-address-radio-item-edit" data-edit-address="' +
          prefix + '" data-address-id="' + address.id + '">Edit address</span>' +
          '</label>';
      });

      list.innerHTML = html;
    }


    function openSelectAddressModal(prefix) {

      renderAddressRadioList(prefix);

      openAddressModal(
        document.getElementById('cc-' + prefix + '-select-address-modal')
      );
    }


    // ---- Add/Edit (reuses the existing new-address modal) ----

    var newAddressFieldPrefix = {
      billing: 'BillingNewAddress',
      shipping: 'ShippingNewAddress'
    };

    function newAddressFieldEl(prefix, field) {

      return document.getElementById(
        newAddressFieldPrefix[prefix] + '_' + field
      );
    }

    function setFieldValue(prefix, field, value) {

      var el = newAddressFieldEl(prefix, field);
      if (el) el.value = value == null ? '' : value;
    }

    function getFieldValue(prefix, field) {

      var el = newAddressFieldEl(prefix, field);
      return el ? el.value : '';
    }

    function clearModalError(prefix) {

      var el = document.getElementById('cc-' + prefix + '-new-address-error');
      if (el) {
        el.style.display = 'none';
        el.textContent = '';
      }
    }

    function showModalError(prefix, message) {

      var el = document.getElementById('cc-' + prefix + '-new-address-error');
      if (el) {
        el.textContent = message ||
          'Unable to save this address. Please try again.';
        el.style.display = 'block';
      }
    }

    var addressEditFields = [
      'Company', 'FirstName', 'LastName', 'Email', 'City',
      'Address1', 'Address2', 'ZipPostalCode', 'PhoneNumber', 'FaxNumber'
    ];

    function openAddNewAddressModal(prefix) {

      addressEditFields.forEach(function (field) {
        setFieldValue(prefix, field, '');
      });

      var editIdInput = document.getElementById('cc-' + prefix + '-address-edit-id');
      if (editIdInput) editIdInput.value = '0';

      var saveBtn = document.getElementById('cc-' + prefix + '-new-address-save');
      if (saveBtn) saveBtn.textContent = 'Save';

      clearModalError(prefix);

      closeAddressModal(
        document.getElementById('cc-' + prefix + '-select-address-modal')
      );

      openAddressModal(
        document.getElementById('cc-' + prefix + '-new-address-modal')
      );
    }

    function openEditAddressModal(prefix, addressId) {

      var address = findAddress(prefix, addressId);
      if (!address) return;

      setFieldValue(prefix, 'Company', address.company);
      setFieldValue(prefix, 'FirstName', address.firstName);
      setFieldValue(prefix, 'LastName', address.lastName);
      setFieldValue(prefix, 'Email', address.email);
      setFieldValue(prefix, 'City', address.city);
      setFieldValue(prefix, 'Address1', address.address1);
      setFieldValue(prefix, 'Address2', address.address2);
      setFieldValue(prefix, 'ZipPostalCode', address.zip);
      setFieldValue(prefix, 'PhoneNumber', address.phone);
      setFieldValue(prefix, 'FaxNumber', address.fax);

      var countrySelect = newAddressFieldEl(prefix, 'CountryId');
      if (countrySelect && address.countryId) {
        countrySelect.value = String(address.countryId);
        countrySelect.dispatchEvent(new Event('change'));
      }

      var stateSelect = newAddressFieldEl(prefix, 'StateProvinceId');
      if (stateSelect && address.stateProvinceId) {
        // give the country-change cascade (AJAX) a moment to repopulate
        // the state list before selecting the saved state.
        setTimeout(function () {
          stateSelect.value = String(address.stateProvinceId);
        }, 400);
      }

      var editIdInput = document.getElementById('cc-' + prefix + '-address-edit-id');
      if (editIdInput) editIdInput.value = String(address.id);

      var saveBtn = document.getElementById('cc-' + prefix + '-new-address-save');
      if (saveBtn) saveBtn.textContent = 'Update';

      clearModalError(prefix);

      closeAddressModal(
        document.getElementById('cc-' + prefix + '-select-address-modal')
      );

      openAddressModal(
        document.getElementById('cc-' + prefix + '-new-address-modal')
      );
    }

    function saveAddress(prefix) {

      var editIdInput = document.getElementById('cc-' + prefix + '-address-edit-id');
      var addressId = parseInt((editIdInput && editIdInput.value) || '0', 10);

      var payload = toParams({
        addressId: addressId,
        FirstName: getFieldValue(prefix, 'FirstName'),
        LastName: getFieldValue(prefix, 'LastName'),
        Email: getFieldValue(prefix, 'Email'),
        Company: getFieldValue(prefix, 'Company'),
        CountryId: getFieldValue(prefix, 'CountryId'),
        StateProvinceId: getFieldValue(prefix, 'StateProvinceId'),
        City: getFieldValue(prefix, 'City'),
        Address1: getFieldValue(prefix, 'Address1'),
        Address2: getFieldValue(prefix, 'Address2'),
        ZipPostalCode: getFieldValue(prefix, 'ZipPostalCode'),
        PhoneNumber: getFieldValue(prefix, 'PhoneNumber'),
        FaxNumber: getFieldValue(prefix, 'FaxNumber')
      });

      return postForm(cfg.routes.saveAddress, payload)
        .then(function (result) {

          if (!result || result.error) {
            showModalError(prefix, result && result.message);
            return;
          }

          // Address book is shared between Billing and Shipping - sync
          // BOTH from the fresh server list, then re-render both cards
          // and (if open) both radio lists. No window.location.reload().
          addressPrefixes.forEach(function (p) {
            addressState[p].addresses = result.addresses;
          });

          addressState[prefix].selectedId = result.addressId;

          addressPrefixes.forEach(function (p) {
            renderAddressCard(p);
            renderAddressRadioList(p);
          });

          closeAddressModal(
            document.getElementById('cc-' + prefix + '-new-address-modal')
          );
        })
        .catch(function () {
          showModalError(prefix);
        });
    }


    // ---- Wire everything up per prefix ----

    addressPrefixes.forEach(function (prefix) {

      renderAddressCard(prefix);

      // Card: "Select new address" / "Edit address" (event delegation -
      // card content is re-rendered after every save).
      var card = document.getElementById('cc-' + prefix + '-address-card');
      if (card) {
        card.addEventListener('click', function (e) {

          var selectLink = e.target.closest('[data-select-new]');
          if (selectLink) {
            e.preventDefault();
            openSelectAddressModal(prefix);
            return;
          }

          var editLink = e.target.closest('[data-edit-current]');
          if (editLink) {
            e.preventDefault();
            openEditAddressModal(prefix, addressState[prefix].selectedId);
          }
        });
      }

      // Select-Address popup
      var selectModal = document.getElementById('cc-' + prefix + '-select-address-modal');

      if (selectModal) {

        selectModal.querySelectorAll('[data-modal-close]').forEach(function (closer) {
          closer.addEventListener('click', function (e) {
            e.preventDefault();
            closeAddressModal(selectModal);
          });
        });

        selectModal.addEventListener('click', function (e) {
          if (e.target === selectModal) closeAddressModal(selectModal);
        });

        var radioList = document.getElementById('cc-' + prefix + '-address-radio-list');
        if (radioList) {
          radioList.addEventListener('click', function (e) {
            var editBtn = e.target.closest('[data-edit-address]');
            if (editBtn) {
              e.preventDefault();
              openEditAddressModal(prefix, editBtn.getAttribute('data-address-id'));
            }
          });
        }

        var addNewBtn = selectModal.querySelector('[data-add-new-address="' + prefix + '"]');
        if (addNewBtn) {
          addNewBtn.addEventListener('click', function (e) {
            e.preventDefault();
            openAddNewAddressModal(prefix);
          });
        }

        var chooseBtn = selectModal.querySelector('[data-choose-address="' + prefix + '"]');
        if (chooseBtn) {
          chooseBtn.addEventListener('click', function (e) {
            e.preventDefault();

            var checked = radioList &&
              radioList.querySelector('input[type="radio"]:checked');

            if (checked) {
              addressState[prefix].selectedId = parseInt(checked.value, 10);
              renderAddressCard(prefix);
            }

            closeAddressModal(selectModal);
          });
        }
      }

      // New/Edit-Address popup (existing modal, reused)
      var newAddressModal = document.getElementById('cc-' + prefix + '-new-address-modal');

      if (newAddressModal) {

        newAddressModal.querySelectorAll('[data-modal-close]').forEach(function (closer) {
          closer.addEventListener('click', function (e) {
            e.preventDefault();
            closeAddressModal(newAddressModal);
          });
        });

        newAddressModal.addEventListener('click', function (e) {
          if (e.target === newAddressModal) closeAddressModal(newAddressModal);
        });

        var saveBtn = document.getElementById('cc-' + prefix + '-new-address-save');
        if (saveBtn) {
          saveBtn.addEventListener('click', function (e) {

            e.preventDefault();

            var isValid = true;

            if (window.jQuery && window.jQuery.fn && window.jQuery.fn.valid) {
              isValid = window.jQuery(newAddressModal)
                .find('input, select, textarea')
                .valid();
            }

            if (!isValid) return;

            saveBtn.disabled = true;

            saveAddress(prefix).then(function () {
              saveBtn.disabled = false;
            });
          });
        }
      }
    });


    // ============================================================
    // SHIP TO SAME ADDRESS
    // ============================================================

    var shipToSameCheckbox =
      document.getElementById(
        'ShipToSameAddress'
      );


    var shippingFormElement =
      document.getElementById(
        'cc-shipping-form'
      );


    console.log(
      'ccCheckout: ShipToSameAddress =',
      shipToSameCheckbox
    );


    console.log(
      'ccCheckout: shipping form =',
      shippingFormElement
    );


    if (
      shipToSameCheckbox &&
      shippingFormElement
    ) {

      var toggleShippingForm =
        function () {

          shippingFormElement.style.display =
            shipToSameCheckbox.checked
              ? 'none'
              : 'block';
        };


      shipToSameCheckbox.addEventListener(
        'change',
        toggleShippingForm
      );


      toggleShippingForm();
    }


    // ============================================================
    // STEP 1 -> STEP 2
    // ============================================================

    var contactContinue =
      document.getElementById(
        'cc-contact-details-continue'
      );


    if (contactContinue) {

      contactContinue.addEventListener(
        'click',
        function () {

          console.log(
            'ccCheckout: Contact Details Continue clicked'
          );


          clearError(
            'cc-contact-details-error'
          );


          contactContinue.disabled =
            true;


          var billingForm =
            document.getElementById(
              'cc-billing-form'
            );


          // ------------------------------------------------
          // SAVE BILLING
          // ------------------------------------------------

          postForm(
            cfg.routes.billing,
            serializeForm(
              billingForm
            )
          )
            .then(function (
              billingResult
            ) {

              console.log(
                'ccCheckout: billing result',
                billingResult
              );


              if (
                billingResult &&
                billingResult.error
              ) {

                showError(
                  'cc-contact-details-error',
                  billingResult.message
                );


                contactContinue.disabled =
                  false;


                return;
              }


              // ------------------------------------------------
              // DIGITAL PRODUCT
              // ------------------------------------------------

              if (
                !cfg.shippingRequired
              ) {

                markCompleted(
                  'cc-step-contact-details'
                );


                loadPaymentMethod();


                return;
              }


              // ------------------------------------------------
              // SHIP TO SAME ADDRESS
              // ------------------------------------------------

              var shipToSame =
                billingForm.querySelector(
                  'input[name="ShipToSameAddress"]'
                );


              var sameAddress =
                shipToSame &&
                shipToSame.checked;


              if (sameAddress) {

                markCompleted(
                  'cc-step-contact-details'
                );


                loadShippingMethod();


                return;
              }


              // ------------------------------------------------
              // SAVE SHIPPING ADDRESS
              // ------------------------------------------------

              var shippingForm =
                document.getElementById(
                  'cc-shipping-form'
                );


              if (!shippingForm) {

                showError(
                  'cc-contact-details-error',
                  'Shipping address form could not be found.'
                );


                contactContinue.disabled =
                  false;


                return;
              }


              return postForm(
                cfg.routes.shipping,
                serializeForm(
                  shippingForm
                )
              )
                .then(
                  function (
                    shippingResult
                  ) {

                    console.log(
                      'ccCheckout: shipping result',
                      shippingResult
                    );


                    if (
                      shippingResult &&
                      shippingResult.error
                    ) {

                      showError(
                        'cc-contact-details-error',
                        shippingResult.message
                      );


                      contactContinue.disabled =
                        false;


                      return;
                    }


                    markCompleted(
                      'cc-step-contact-details'
                    );


                    loadShippingMethod();

                  }
                );

            })
            .catch(function (
              error
            ) {

              console.error(
                'ccCheckout: contact details error',
                error
              );


              showError(
                'cc-contact-details-error',
                'Unable to save your address. Please try again.'
              );


              contactContinue.disabled =
                false;

            });

        }
      );

    }


    // ============================================================
    // LOAD SHIPPING METHOD
    //
    // Re-fetches the ShippingMethod ViewComponent (the exact same
    // component / partial the cart page renders) using the address the
    // customer just saved in Step 1, via
    // CustomCheckoutController.RefreshShippingMethod. This replaces the
    // previous behavior of leaving whatever was server-rendered at the
    // very first GET /onepagecheckout untouched - which, for a customer
    // with no previously-saved default shipping address, was a
    // permanently empty "please provide an address" state.
    //
    // After the swap, we re-bind the cart page's own shipping-panel event
    // handlers (fulfillment-method toggle, country/state cascade, Apply
    // button) via window.ccBindShippingPanelEvents, exposed by
    // customcart.js - the SAME wiring the cart page uses, not a second
    // copy of it.
    // ============================================================

    function loadShippingMethod() {

      console.log(
        'ccCheckout: loadShippingMethod()'
      );


      clearError(
        'cc-shipping-method-error'
      );


      var container =
        document.getElementById(
          'cc-shipping-method-container'
        );


      if (!container) {

        console.error(
          'ccCheckout: shipping container not found'
        );


        showError(
          'cc-contact-details-error',
          'Shipping methods could not be loaded.'
        );


        if (contactContinue) {

          contactContinue.disabled =
            false;
        }


        return;
      }


      if (!cfg.routes.refreshShippingMethod) {

        console.error(
          'ccCheckout: refreshShippingMethod route missing'
        );


        showError(
          'cc-shipping-method-error',
          'Unable to load shipping methods.'
        );


        if (contactContinue) {

          contactContinue.disabled =
            false;
        }


        showStep(
          'cc-step-shipping-method'
        );


        return;
      }


      getHtml(
        cfg.routes.refreshShippingMethod
      )
        .then(function (
          html
        ) {

          container.innerHTML =
            html;


          wireCountryStateCascade(
            container
          );


          if (
            window.ccBindShippingPanelEvents
          ) {

            window.ccBindShippingPanelEvents();

          } else {

            console.warn(
              'ccCheckout: customcart.js shipping panel binder not found - is customcart.js loaded?'
            );

          }


          showStep(
            'cc-step-shipping-method'
          );


          if (contactContinue) {

            contactContinue.disabled =
              false;
          }


          console.log(
            'ccCheckout: ShippingMethod panel refreshed with current address'
          );

        })
        .catch(function (
          error
        ) {

          console.error(
            'ccCheckout: loadShippingMethod error',
            error
          );


          showError(
            'cc-shipping-method-error',
            'Unable to load shipping methods. Please try again.'
          );


          showStep(
            'cc-step-shipping-method'
          );


          if (contactContinue) {

            contactContinue.disabled =
              false;
          }

        });
    }


    // ============================================================
    // STEP 2 BACK
    // ============================================================

    var shippingBack =
      document.getElementById(
        'cc-shipping-method-back'
      );


    if (shippingBack) {

      shippingBack.addEventListener(
        'click',
        function () {

          showStep(
            'cc-step-contact-details'
          );

        }
      );

    }


    // ============================================================
    // STEP 2 -> STEP 3
    // SAVE SHIPPING METHOD
    // ============================================================

    var shippingContinue =
      document.getElementById(
        'cc-shipping-method-continue'
      );


    if (shippingContinue) {

      shippingContinue.addEventListener(
        'click',
        function () {

          console.log(
            'ccCheckout: Shipping Continue clicked'
          );


          clearError(
            'cc-shipping-method-error'
          );


          var shippingContainer =
            document.getElementById(
              'cc-shipping-method-container'
            );


          if (!shippingContainer) {

            showError(
              'cc-shipping-method-error',
              'Shipping methods could not be loaded.'
            );


            return;
          }


          // ------------------------------------------------
          // FIND SELECTED SHIPPING OPTION
          // ------------------------------------------------

          var selectedShipping =
            shippingContainer.querySelector(
              'input[name="shippingoption"]:checked'
            );


          /*
           * Some custom implementations may use
           * shippingOption instead of shippingoption.
           *
           * Support both.
           */

          if (!selectedShipping) {

            selectedShipping =
              shippingContainer.querySelector(
                'input[name="shippingOption"]:checked'
              );
          }


          if (!selectedShipping) {

            /*
             * If your custom component uses another
             * input name, log the inputs so it is easy
             * to identify.
             */

            console.warn(
              'ccCheckout: no shippingoption selected'
            );


            console.log(
              'ccCheckout: shipping inputs:',
              shippingContainer.querySelectorAll(
                'input[type="radio"]'
              )
            );


            showError(
              'cc-shipping-method-error',
              'Please select a shipping method.'
            );


            return;
          }


          console.log(
            'ccCheckout: selected shipping value =',
            selectedShipping.value
          );


          shippingContinue.disabled =
            true;


          var params =
            new URLSearchParams();


          params.append(
            'shippingoption',
            selectedShipping.value
          );


          // ------------------------------------------------
          // ANTIFORGERY TOKEN
          // ------------------------------------------------

          var token =
            shippingContainer.querySelector(
              'input[name="__RequestVerificationToken"]'
            );


          if (!token) {

            token =
              document.querySelector(
                '#cc-billing-form input[name="__RequestVerificationToken"]'
              );
          }


          if (!token) {

            token =
              document.querySelector(
                '#cc-shipping-form input[name="__RequestVerificationToken"]'
              );
          }


          if (token) {

            params.append(
              '__RequestVerificationToken',
              token.value
            );
          }


          // ------------------------------------------------
          // SAVE SHIPPING METHOD
          // ------------------------------------------------

          postForm(
            cfg.routes.shippingMethod,
            params
          )
            .then(function (
              result
            ) {

              console.log(
                'ccCheckout: save shipping method result',
                result
              );


              if (
                result &&
                result.error
              ) {

                showError(
                  'cc-shipping-method-error',
                  result.message
                );


                shippingContinue.disabled =
                  false;


                return;
              }


              markCompleted(
                'cc-step-shipping-method'
              );


              loadPaymentMethod();

            })
            .catch(function (
              error
            ) {

              console.error(
                'ccCheckout: save shipping method error',
                error
              );


              shippingContinue.disabled =
                false;


              showError(
                'cc-shipping-method-error',
                'Unable to save the shipping method. Please try again.'
              );

            });

        }
      );

    }


    // ============================================================
    // LOAD PAYMENT METHOD
    // ============================================================

    function loadPaymentMethod() {

      console.log(
        'ccCheckout: loadPaymentMethod()'
      );


      clearError(
        'cc-payment-method-error'
      );


      if (
        !cfg.routes.paymentMethodView
      ) {

        console.error(
          'ccCheckout: paymentMethodView route missing'
        );


        showError(
          'cc-payment-method-error',
          'Unable to load payment methods.'
        );


        return;
      }


      getHtml(
        cfg.routes.paymentMethodView
      )
        .then(function (
          html
        ) {

          var container =
            document.getElementById(
              'cc-payment-method-container'
            );


          if (!container)
            return;


          container.innerHTML =
            html;


          // Fresh Step 3 render - always starts in
          // "payment-method" mode (the radio-list form), never
          // "payment-info" mode.
          container.dataset.ccMode =
            'payment-method';


          wirePaymentMethodContainer(
            container
          );


          showStep(
            'cc-step-payment-method'
          );


          if (shippingContinue) {

            shippingContinue.disabled =
              false;
          }

        })
        .catch(function (
          error
        ) {

          console.error(
            'ccCheckout: loadPaymentMethod error',
            error
          );


          showError(
            'cc-payment-method-error',
            'Unable to load payment methods. Please try again.'
          );


          if (shippingContinue) {

            shippingContinue.disabled =
              false;
          }

        });
    }


    // ============================================================
    // LOAD CONFIRM ORDER (STEP 4)
    //
    // Called whenever the real nopCommerce pipeline (via
    // OpcSaveShippingMethod / OpcSavePaymentMethod / OpcSavePaymentInfo)
    // signals goto_section = confirm_order. We deliberately IGNORE the raw
    // core HTML those responses carry in update_section.html - that markup
    // is core's own OpcConfirmOrder partial, not our styled Step 4. The
    // real logic that decided "confirm order" is reachable already ran
    // server-side; this just re-fetches OUR custom-styled version of the
    // same real ConfirmOrderModel via CustomCheckoutController.ConfirmOrder.
    // ============================================================

    function loadConfirmOrder() {

      console.log(
        'ccCheckout: loadConfirmOrder()'
      );


      clearError(
        'cc-confirm-order-error'
      );


      if (
        !cfg.routes.confirmOrderView
      ) {

        console.error(
          'ccCheckout: confirmOrderView route missing'
        );


        showError(
          'cc-confirm-order-error',
          'Unable to load your order confirmation.'
        );


        return;
      }


      getHtml(
        cfg.routes.confirmOrderView
      )
        .then(function (
          html
        ) {

          var container =
            document.getElementById(
              'cc-confirm-order-container'
            );


          if (!container)
            return;


          container.innerHTML =
            html;


          wireConfirmOrderContainer(
            container
          );


          markCompleted(
            'cc-step-payment-method'
          );


          showStep(
            'cc-step-confirm-order'
          );

        })
        .catch(function (
          error
        ) {

          console.error(
            'ccCheckout: loadConfirmOrder error',
            error
          );


          showError(
            'cc-confirm-order-error',
            'Unable to load your order confirmation. Please try again.'
          );

        });
    }


    // ============================================================
    // CONFIRM ORDER CONTAINER
    //
    // Wires the "Apply Coupon" button (reuses the SAME real coupon-code
    // pipeline the cart page uses via CustomShoppingCartController.
    // ApplyCoupon) and, after a coupon is applied, simply reloads Step 4
    // so every total shown comes straight back out of
    // IOrderTotalCalculationService against the customer's now-updated
    // coupon code - nothing is recalculated by hand here.
    // ============================================================

    function wireConfirmOrderContainer(
      container
    ) {

      if (!container)
        return;


      var applyCouponBtn =
        container.querySelector(
          '#cc-confirm-apply-coupon'
        );


      var discountInput =
        container.querySelector(
          '#cc-confirm-discount-code'
        );


      if (applyCouponBtn && discountInput) {

        applyCouponBtn.addEventListener(
          'click',
          function () {

            var messageEl =
              container.querySelector(
                '#cc-confirm-discount-message'
              );


            applyCouponBtn.disabled =
              true;


            var params =
              new URLSearchParams();


            params.append(
              'couponCode',
              discountInput.value || ''
            );


            params.append(
              'method',
              'HaveOrderDelivered'
            );


            postForm(
              cfg.routes.applyCoupon ||
              '/cart/apply-coupon',
              params
            )
              .catch(function () {

                // The apply-coupon endpoint returns HTML (a partial view),
                // not JSON - postForm's response.json() will reject, which
                // is expected here. We don't use its body; we only care
                // that the request completed, then we reload Step 4 to
                // pick up the real recalculated totals.

              })
              .then(function () {

                return loadConfirmOrder();

              })
              .then(function () {

                applyCouponBtn.disabled =
                  false;

              });

          }
        );

      }


      // ------------------------------------------------
      // REMOVE COUPON
      //
      // Same endpoint/reload pattern as Apply above, just with an
      // empty couponCode - the real removal path already
      // implemented server-side in
      // CustomCartModelFactory.ApplyCouponCodeAsync.
      // ------------------------------------------------

      var removeCouponBtn =
        container.querySelector(
          '#cc-confirm-remove-coupon'
        );


      if (removeCouponBtn) {

        removeCouponBtn.addEventListener(
          'click',
          function (e) {

            e.preventDefault();

            removeCouponBtn.disabled =
              true;

            var params =
              new URLSearchParams();

            params.append(
              'couponCode',
              ''
            );

            params.append(
              'method',
              'HaveOrderDelivered'
            );

            postForm(
              cfg.routes.applyCoupon ||
              '/cart/apply-coupon',
              params
            )
              .catch(function () {

                // Same non-JSON response as Apply - expected, ignored.

              })
              .then(function () {

                return loadConfirmOrder();

              });

          }
        );

      }
    }


    // ============================================================
    // PAYMENT METHOD CONTAINER
    // ============================================================

    function wirePaymentMethodContainer(
      container
    ) {

      if (!container)
        return;


      var form =
        container.querySelector(
          '#cc-payment-method-form'
        );


      if (!form)
        return;


      container
        .querySelectorAll(
          'input[name="paymentmethod"]'
        )
        .forEach(function (
          radio
        ) {

          radio.addEventListener(
            'change',
            function () {

              container
                .querySelectorAll(
                  'input[name="paymentmethod"]'
                )
                .forEach(
                  function (
                    item
                  ) {

                    item.checked =
                      item === radio;

                  }
                );

            }
          );

        });
    }


    // ============================================================
    // STEP 3 BACK
    // ============================================================

    var paymentBack =
      document.getElementById(
        'cc-payment-method-back'
      );


    if (paymentBack) {

      paymentBack.addEventListener(
        'click',
        function () {

          showStep(
            'cc-step-shipping-method'
          );

        }
      );

    }


    // ============================================================
    // STEP 3 -> PAYMENT
    // ============================================================

    var paymentContinue =
      document.getElementById(
        'cc-payment-method-continue'
      );


    if (paymentContinue) {

      paymentContinue.addEventListener(
        'click',
        function () {

          clearError(
            'cc-payment-method-error'
          );


          var container =
            document.getElementById(
              'cc-payment-method-container'
            );


          if (!container)
            return;


          // ------------------------------------------------
          // PAYMENT INFO REQUIRED
          //
          // ROOT CAUSE FIX: this used to detect "we're showing
          // payment-info content" by sniffing the DOM for
          // '.payment-info-next-step-button' or '[data-payment-info]'.
          //
          // Verified against real nopCommerce 4.90 source: for
          // Payments.CheckMoneyOrder (SkipPaymentInfo == false, so it
          // DOES get a real "payment info" step - goto_section:
          // "payment_info" is correct, expected nopCommerce behavior,
          // not a bug), the actual HTML nopCommerce returns for that
          // step (OpcPaymentInfo -> CheckMoneyOrder's own PaymentInfo.
          // cshtml) is JUST a <table> of descriptive text - no <form>,
          // no button, no data attribute of any kind. The DOM sniff
          // never matched, so this branch never ran, the code fell
          // through to "no #cc-payment-method-form found" further
          // down, and returned without doing anything - exactly the
          // reported symptom.
          //
          // Fixed by tracking an explicit mode flag
          // (container.dataset.ccMode) set at the moment we swap in
          // payment-info content below, instead of guessing from
          // markup that different payment plugins render completely
          // differently (some have real forms, CheckMoneyOrder has
          // none).
          // ------------------------------------------------

          if (
            container.dataset.ccMode ===
            'payment-info'
          ) {

            paymentContinue.disabled =
              true;


            savePaymentInfo();


            setTimeout(
              function () {

                paymentContinue.disabled =
                  false;

              },
              500
            );


            return;
          }


          // ------------------------------------------------
          // PAYMENT METHOD FORM
          // ------------------------------------------------

          var form =
            container.querySelector(
              '#cc-payment-method-form'
            );


          if (!form)
            return;


          var selectedPayment =
            form.querySelector(
              'input[name="paymentmethod"]:checked'
            );


          if (!selectedPayment) {

            showError(
              'cc-payment-method-error',
              'Please select a payment method.'
            );


            return;
          }


          paymentContinue.disabled =
            true;


          postForm(
            cfg.routes.paymentMethod,
            serializeForm(form)
          )
            .then(function (
              result
            ) {

              console.log(
                'ccCheckout: payment method result',
                result
              );


              if (
                result &&
                result.error
              ) {

                showError(
                  'cc-payment-method-error',
                  result.message
                );


                paymentContinue.disabled =
                  false;


                return;
              }


              var section =
                result &&
                (
                  result.update_section ||
                  result.updateSection ||
                  result['update-section']
                );


              var sectionName =
                (
                  section &&
                  section.name
                ) ||
                result.goto_section ||
                result.gotoSection ||
                '';


              sectionName =
                sectionName
                  .toString()
                  .toLowerCase()
                  .replace(
                    '_',
                    '-'
                  );


              // ------------------------------------------------
              // PAYMENT INFO
              // ------------------------------------------------

              if (
                section &&
                section.html
              ) {

                if (
                  sectionName ===
                  'payment-info' ||
                  sectionName ===
                  'paymentinfo'
                ) {

                  container.innerHTML =
                    section.html;


                  // Flip the mode flag so the NEXT click of
                  // #cc-payment-method-continue routes to
                  // savePaymentInfo() instead of re-submitting the
                  // (now-gone) payment-method radio form. See the
                  // root-cause note above.
                  container.dataset.ccMode =
                    'payment-info';


                  wirePaymentInfoContainer(
                    container
                  );


                  paymentContinue.disabled =
                    false;


                  return;
                }


                // ------------------------------------------------
                // CONFIRM ORDER
                //
                // Ignore the raw core HTML in section.html - fetch our
                // own custom-styled Step 4 instead (see loadConfirmOrder).
                // ------------------------------------------------

                if (
                  sectionName ===
                  'confirm-order' ||
                  sectionName ===
                  'confirmorder'
                ) {

                  paymentContinue.disabled =
                    false;


                  loadConfirmOrder();


                  return;
                }

              }


              paymentContinue.disabled =
                false;

            })
            .catch(function (
              error
            ) {

              console.error(
                'ccCheckout: payment method error',
                error
              );


              paymentContinue.disabled =
                false;


              showError(
                'cc-payment-method-error',
                'Unable to save the payment method. Please try again.'
              );

            });

        }
      );

    }


    // ============================================================
    // PAYMENT INFO
    // ============================================================

    function wirePaymentInfoContainer(
      container
    ) {

      if (!container)
        return;


      // NOTE: no longer requires a <form> element to exist - real
      // payment plugin partials (e.g. CheckMoneyOrder) don't always
      // include one. See serializeContainerFields / savePaymentInfo.


      var nativeButton =
        container.querySelector(
          '.payment-info-next-step-button'
        );


      if (nativeButton) {

        // Some payment plugins (e.g. PayPalCommerce) render their own
        // "Continue" button inside the partial. Our external
        // #cc-payment-method-continue button is the one actually
        // wired up, so hide any native duplicate to avoid confusing
        // the customer with two Continue buttons.
        nativeButton.style.display =
          'none';
      }
    }


    // ============================================================
    // SAVE PAYMENT INFO
    // ============================================================

    function savePaymentInfo() {

      var container =
        document.getElementById(
          'cc-payment-method-container'
        );


      if (!container)
        return;


      // Was: required container.querySelector('form') and silently
      // returned (did nothing) if absent - which is exactly what
      // happens for CheckMoneyOrder's real partial (no <form> at all).
      // Now: collects every named field anywhere in the container,
      // <form> or not. An empty payload is valid here - real
      // nopCommerce's OpcSavePaymentInfo binds an IFormCollection, and
      // CheckMoneyOrder's own ValidatePaymentFormAsync accepts an
      // empty submission (verified against plugin source).
      var params =
        serializeContainerFields(
          container
        );


      postForm(
        cfg.routes.paymentInfo,
        params
      )
        .then(function (
          result
        ) {

          console.log(
            'ccCheckout: payment info result',
            result
          );


          if (
            result &&
            result.error
          ) {

            showError(
              'cc-payment-method-error',
              result.message
            );


            return;
          }


          var section =
            result &&
            (
              result.update_section ||
              result.updateSection ||
              result['update-section']
            );


          var sectionName =
            (
              section &&
              section.name
            ) ||
            result.goto_section ||
            result.gotoSection ||
            '';


          sectionName =
            sectionName
              .toString()
              .toLowerCase()
              .replace(
                '_',
                '-'
              );


          if (
            sectionName ===
            'confirm-order' ||
            sectionName ===
            'confirmorder'
          ) {

            markCompleted(
              'cc-step-payment-method'
            );


            loadConfirmOrder();


            return;
          }


          // ------------------------------------------------
          // VALIDATION FAILED
          //
          // Real OpcSavePaymentInfo returns update_section with name
          // "payment-info" again (not "confirm-order") when
          // paymentMethod.ValidatePaymentFormAsync/ModelState finds
          // errors - e.g. a credit-card form with a missing/invalid
          // field. Previously this code advanced to Confirm Order
          // regardless, silently skipping real validation for any
          // payment method that actually has form fields to validate.
          // ------------------------------------------------

          if (
            section &&
            section.html
          ) {

            container.innerHTML =
              section.html;


            container.dataset.ccMode =
              'payment-info';


            wirePaymentInfoContainer(
              container
            );


            showError(
              'cc-payment-method-error',
              'Please check the payment information below and try again.'
            );

          }

        })
        .catch(function (
          error
        ) {

          console.error(
            'ccCheckout: savePaymentInfo error',
            error
          );


          showError(
            'cc-payment-method-error',
            'Unable to save payment information.'
          );

        });
    }


    // ============================================================
    // STEP 4 BACK
    // ============================================================

    var confirmBack =
      document.getElementById(
        'cc-confirm-order-back'
      );


    if (confirmBack) {

      confirmBack.addEventListener(
        'click',
        function () {

          showStep(
            'cc-step-payment-method'
          );

        }
      );

    }


    // ============================================================
    // STEP 4 PLACE ORDER
    // ============================================================

    var placeOrder =
      document.getElementById(
        'cc-confirm-order-place'
      );


    if (placeOrder) {

      placeOrder.addEventListener(
        'click',
        function () {

          clearError(
            'cc-confirm-order-error'
          );


          var container =
            document.getElementById(
              'cc-confirm-order-container'
            );


          if (!container)
            return;


          // ------------------------------------------------
          // TERMS OF SERVICE
          //
          // Mirrors core's own client-side gate: if a
          // "termsofservice" checkbox is present (rendered
          // whenever TermsOfServiceOnOrderConfirmPage is true),
          // block submission until it's checked.
          // ------------------------------------------------

          var termsCheckbox =
            container.querySelector(
              '#termsofservice'
            );


          if (
            termsCheckbox &&
            !termsCheckbox.checked
          ) {

            showError(
              'cc-confirm-order-error',
              'Please accept the terms of service before placing your order.'
            );


            return;
          }


          placeOrder.disabled =
            true;


          var params =
            new URLSearchParams();


          container
            .querySelectorAll(
              'input, select, textarea'
            )
            .forEach(function (
              el
            ) {

              if (
                !el.name ||
                el.disabled
              ) {

                return;
              }


              if (
                el.type === 'checkbox' ||
                el.type === 'radio'
              ) {

                if (el.checked) {

                  params.append(
                    el.name,
                    el.value
                  );
                }

              } else {

                params.append(
                  el.name,
                  el.value
                );

              }

            });


          var token =
            document.querySelector(
              'input[name="__RequestVerificationToken"]'
            );


          if (token) {

            params.append(
              '__RequestVerificationToken',
              token.value
            );
          }


          postForm(
            cfg.routes.confirmOrder,
            params
          )
            .then(function (
              result
            ) {

              console.log(
                'ccCheckout: place order result',
                result
              );


              if (
                result.success
              ) {

                window.location.href =
                  '/checkout/completed/';

                return;
              }


              if (
                result.redirect
              ) {

                window.location.href =
                  result.redirect;

                return;
              }


              var section =
                result &&
                (
                  result.update_section ||
                  result.updateSection ||
                  result['update-section']
                );


              // Order placement failed - OpcConfirmOrder returns the
              // warnings inside update_section.html (core's own markup).
              // We don't want to replace our whole custom Step 4 layout
              // with that, so just surface the message and let the
              // customer retry from the same custom UI.

              placeOrder.disabled =
                false;


              showError(
                'cc-confirm-order-error',
                (
                  result &&
                  result.message
                ) ||
                'An error occurred while placing your order. Please review your details and try again.'
              );


              if (
                section &&
                section.html &&
                window.console
              ) {

                console.warn(
                  'ccCheckout: order placement returned warnings',
                  section
                );

              }

            })
            .catch(function (
              error
            ) {

              console.error(
                'ccCheckout: placeOrder error',
                error
              );


              placeOrder.disabled =
                false;


              showError(
                'cc-confirm-order-error',
                'Unable to confirm the order. Please try again.'
              );

            });

        }
      );

    }


    // ============================================================
    // DIGITAL-ONLY CART
    // ============================================================

    if (!cfg.shippingRequired) {

      var shippingStep =
        document.getElementById(
          'cc-step-shipping-method'
        );


      if (shippingStep) {

        shippingStep.style.display =
          'none';
      }


      loadPaymentMethod();
    }


    console.log(
      'ccCheckout: initialization complete'
    );

  });

})();