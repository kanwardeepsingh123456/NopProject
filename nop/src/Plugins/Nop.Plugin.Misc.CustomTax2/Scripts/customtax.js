var CustomTaxPopup = (function () {
  'use strict';

  var config = {};
  var modal = null;
  var originalCheckoutUrl = '';

  function init(options) {
    config = options || {};
    modal = document.getElementById('customTaxConfirmationModal');

    if (!modal) return;

    // Initialize Bootstrap modal if jQuery/Bootstrap is available
    if (typeof $ !== 'undefined' && $.fn.modal) {
      $(modal).modal({ show: false, backdrop: 'static', keyboard: false });
    }

    bindEvents();
  }

  function bindEvents() {
    // Intercept all potential checkout buttons on the cart page
    var selectors = [
      '.checkout-button',
      'a[href*="checkout"]',
      'button.checkout',
      '.cart-footer .checkout-button'
    ];

    selectors.forEach(function (selector) {
      document.querySelectorAll(selector).forEach(function (btn) {
        // Use capture phase to intercept before nopCommerce handlers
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
    // Prevent default navigation immediately
    e.preventDefault();
    e.stopPropagation();
    e.stopImmediatePropagation();

    // Store the original href if it's an anchor tag
    if (e.currentTarget.tagName.toLowerCase() === 'a') {
      originalCheckoutUrl = e.currentTarget.href;
    }

    // Show the modal
    showModal();
  }

  function showModal() {
    if (typeof $ !== 'undefined' && $.fn.dialog) {
      $(modal).dialog({
        modal: true,
        width: 450,
        closeOnEscape: false,
        draggable: false,
        resizable: false
      });
    } else {
      modal.style.display = 'block';
    }
  }

  function hideModal() {
    if (typeof $ !== 'undefined' && $.fn.dialog && $(modal).hasClass('ui-dialog-content')) {
      $(modal).dialog('close');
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
    // Do nothing, stay on cart page
  }

  function proceedToCheckout() {
    if (originalCheckoutUrl) {
      window.location.href = originalCheckoutUrl;
    } else if (config.checkoutUrl) {
      window.location.href = config.checkoutUrl;
    }
  }

  return {
    init: init
  };
})();