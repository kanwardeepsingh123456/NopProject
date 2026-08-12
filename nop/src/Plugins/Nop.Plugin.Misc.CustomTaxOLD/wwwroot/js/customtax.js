var CustomTaxPopup = (function () {

  'use strict';

  var config = {};

  var confirmed = false;

  var initialized = false;

  var overlay = null;

  function init(options) {

    if (initialized)
      return;

    initialized = true;

    config = options || {};

    overlay = document.getElementById("customTaxOverlay");

    if (!overlay)
      return;

    bindCheckoutButtons();

    document
      .getElementById("customTaxBtnYes")
      .addEventListener("click", onYes);

    document
      .getElementById("customTaxBtnNo")
      .addEventListener("click", onNo);
  }

  function bindCheckoutButtons() {

    var selectors = [

      ".checkout-button",

      "button[name='checkout']",

      "input[name='checkout']",

      ".btn-checkout"

    ];

    selectors.forEach(function (selector) {

      document.querySelectorAll(selector).forEach(function (button) {

        if (button.dataset.customtaxbound)
          return;

        button.dataset.customtaxbound = "true";

        button.addEventListener("click", onCheckoutClick, true);

      });

    });

  }

  function onCheckoutClick(e) {

    if (confirmed)
      return;

    e.preventDefault();

    e.stopImmediatePropagation();

    show();

  }

  function show() {

    overlay.style.display = "flex";

  }

  function hide() {

    overlay.style.display = "none";

  }

  function onYes() {

    hide();

    confirmed = true;

    var btn = document.querySelector(
      ".checkout-button,button[name='checkout'],input[name='checkout']"
    );

    if (btn) {

      btn.click();

    }
    else {

      window.location.href = config.checkoutUrl;

    }

  }

  function onNo() {

    hide();

    confirmed = false;

  }

  return {

    init: init

  };

})();