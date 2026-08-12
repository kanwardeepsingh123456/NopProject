var CustomTaxPopup = (function () {
  'use strict';

  var config = {};
  var modal = null;
  var originalCheckoutUrl = '';

  function init(options) {
    config = options || {};
    modal = document.getElementById('customTaxConfirmationModal');

    if (!modal) return;

    // Initialize Bootstrap modal if jQuery is available (nopCommerce uses jQuery)
    if (typeof jQuery !== 'undefined' && jQuery.fn.modal) {
      jQuery(modal).modal({ show: false, backdrop: 'static', keyboard: false });
    }

    bindEvents();
  }

  function bindEvents() {
    // Intercept checkout buttons
    var selectors = ['.checkout-button', 'a[href*="checkout"]', 'button.checkout'];

    selectors.forEach(function (selector) {
      document.querySelectorAll(selector).forEach(function (btn) {
        // Use 'true' for capture phase to intercept BEFORE nopCommerce's click handler
        btn.addEventListener('click', handleCheckoutClick, true);
      });
    });

    // Modal buttons
    var btnYes = document.getElementById('customTaxBtnYes');
    var btnNo = document.getElementById('customTaxBtnNo');

    if (btnYes) btnYes.addEventListener('click', onYesClick);
    if (btnNo) btnNo.addEventListener('click', onNoClick);
  }

  function handleCheckoutClick(e) {
    e.preventDefault();
    e.stopPropagation();
    e.stopImmediatePropagation();

    if (e.currentTarget.tagName.toLowerCase() === 'a') {
      originalCheckoutUrl = e.currentTarget.href;
    }

    showModal();
  }

  function showModal() {
    if (typeof jQuery !== 'undefined' && jQuery.fn.modal) {
      jQuery(modal).modal('show');
    } else {
      modal.style.display = 'block';
    }
  }

  function hideModal() {
    if (typeof jQuery !== 'undefined' && jQuery.fn.modal) {
      jQuery(modal).modal('hide');
    } else {
      modal.style.display = 'none';
    }
  }

  function onYesClick() {
    hideModal();
    proceedToCheckout();
  }

  function onNoClick() {
    hideModal();
  }

  function proceedToCheckout() {
    if (originalCheckoutUrl) {
      window.location.href = originalCheckoutUrl;
    } else if (config.checkoutUrl) {
      window.location.href = config.checkoutUrl;
    }
  }

  return { init: init };
})();