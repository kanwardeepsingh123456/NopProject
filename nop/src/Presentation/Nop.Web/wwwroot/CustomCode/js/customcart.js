(function () {

  'use strict';


  // =========================================================
  // POST JSON
  // =========================================================

  function postJson(url, body) {

    return fetch(url, {

      method: 'POST',

      headers: {
        'Content-Type':
          'application/x-www-form-urlencoded'
      },

      body: new URLSearchParams(body)

    }).then(function (r) {

      if (!r.ok) {
        throw new Error(
          'HTTP error ' + r.status
        );
      }

      return r.json();
    });
  }


  // =========================================================
  // POST HTML
  // =========================================================

  function postHtml(url, body) {

    return fetch(url, {

      method: 'POST',

      headers: {
        'Content-Type':
          'application/x-www-form-urlencoded'
      },

      body: new URLSearchParams(body)

    }).then(function (r) {

      if (!r.ok) {
        throw new Error(
          'HTTP error ' + r.status
        );
      }

      return r.text();
    });
  }


  document.addEventListener(
    'DOMContentLoaded',
    function () {

      var routes =
        window.ccCartRoutes || {};


      // =================================================
      // TERMS & CONDITIONS MODAL
      // =================================================

      var termsModal =
        document.getElementById(
          'cc-terms-modal'
        );

      if (termsModal) {

        var lastFocusedEl = null;


        function onTermsModalKeydown(e) {

          if (
            e.key === 'Escape' ||
            e.key === 'Esc'
          ) {
            closeTermsModal();
          }
        }


        function openTermsModal(checkoutUrl) {

          lastFocusedEl =
            document.activeElement;

          termsModal.dataset.checkoutUrl =
            checkoutUrl || '';

          termsModal.style.display =
            'flex';

          termsModal.setAttribute(
            'aria-hidden',
            'false'
          );

          document.body.classList.add(
            'cc-modal-open'
          );


          var dialog =
            termsModal.querySelector(
              '.cc-modal'
            );

          if (dialog) {
            dialog.focus();
          }


          document.addEventListener(
            'keydown',
            onTermsModalKeydown
          );
        }


        function closeTermsModal() {

          termsModal.style.display =
            'none';

          termsModal.setAttribute(
            'aria-hidden',
            'true'
          );

          document.body.classList.remove(
            'cc-modal-open'
          );

          document.removeEventListener(
            'keydown',
            onTermsModalKeydown
          );


          if (
            lastFocusedEl &&
            typeof lastFocusedEl.focus ===
            'function'
          ) {
            lastFocusedEl.focus();
          }
        }


        document.addEventListener(
          'click',
          function (e) {

            var trigger =
              e.target.closest(
                '#cc-checkout-btn'
              );

            if (!trigger) {
              return;
            }

            e.preventDefault();

            openTermsModal(
              trigger.getAttribute(
                'data-checkout-url'
              )
            );
          }
        );


        var closeLink =
          document.getElementById(
            'cc-terms-close'
          );

        if (closeLink) {

          closeLink.addEventListener(
            'click',
            function (e) {

              e.preventDefault();

              closeTermsModal();
            }
          );
        }


        termsModal.addEventListener(
          'click',
          function (e) {

            if (
              e.target ===
              termsModal
            ) {
              closeTermsModal();
            }
          }
        );


        var agreeCheckbox =
          document.getElementById(
            'cc-terms-agree'
          );

        var modalCheckoutBtn =
          document.getElementById(
            'cc-modal-checkout'
          );


        if (
          agreeCheckbox &&
          modalCheckoutBtn
        ) {

          agreeCheckbox.addEventListener(
            'change',
            function () {

              modalCheckoutBtn.disabled =
                !agreeCheckbox.checked;
            }
          );


          modalCheckoutBtn.addEventListener(
            'click',
            function () {

              if (
                !agreeCheckbox.checked
              ) {
                return;
              }

              window.location.href =
                termsModal.dataset
                  .checkoutUrl ||
                '/onepagecheckout';
            }
          );
        }
      }


      // =================================================
      // PANEL HELPERS
      // =================================================

      function shippingPanelEl() {

        return document.getElementById(
          'cc-shipping-panel'
        );
      }


      function summaryPanelEl() {

        return document.getElementById(
          'cc-order-summary-panel'
        );
      }


      function currentSelectedMethod() {

        var checked =
          document.querySelector(
            'input[name="cc-fulfillment-method"]:checked'
          );

        return checked
          ? checked.value
          : 'HaveOrderDelivered';
      }


      // =================================================
      // REFRESH SHIPPING PANEL
      // =================================================

      function refreshShippingPanel(method) {

        if (!routes.estimateShipping) {
          return Promise.resolve();
        }


        return postHtml(
          routes.estimateShipping,
          {
            method: method
          }
        )
          .then(function (html) {

            var panel =
              shippingPanelEl();

            if (panel) {

              panel.outerHTML =
                html;
            }


            bindShippingPanelEvents();
          });
      }


      // =================================================
      // REFRESH ORDER SUMMARY
      // =================================================

      function refreshSummaryPanel(method) {

        var url =
          routes.orderSummary ||
          '/cart/order-summary';


        return postHtml(
          url,
          {
            method: method
          }
        )
          .then(function (html) {

            var panel =
              summaryPanelEl();


            if (panel) {

              panel.outerHTML =
                html;
            }


            // The panel was replaced,
            // therefore bind the coupon
            // events again.
            bindSummaryPanelEvents();
          });
      }


      // =================================================
      // REFRESH BOTH
      // =================================================

      function refreshBoth(method) {

        return Promise.all([

          refreshShippingPanel(
            method
          ),

          refreshSummaryPanel(
            method
          )

        ]);
      }


      // =================================================
      // CART TABLE
      // =================================================

      var table =
        document.getElementById(
          'cc-cart-table'
        );


      if (table) {


        // =============================================
        // SELECT ALL
        // =============================================

        var selectAll =
          document.getElementById(
            'cc-select-all'
          );


        if (selectAll) {

          selectAll.addEventListener(
            'change',
            function () {

              table
                .querySelectorAll(
                  '.cc-row-check'
                )
                .forEach(
                  function (cb) {

                    cb.checked =
                      selectAll.checked;
                  }
                );
            }
          );
        }


        // =============================================
        // QUANTITY CHANGE
        // =============================================

        table.addEventListener(
          'change',
          function (e) {

            if (
              !e.target.classList.contains(
                'cc-qty-input'
              )
            ) {
              return;
            }


            var input =
              e.target;


            var itemId =
              input.getAttribute(
                'data-item-id'
              );


            var row =
              input.closest('tr');


            var quantity =
              input.value;


            // Disable while request is running
            input.disabled = true;


            postJson(
              routes.updateQuantity,
              {
                itemId: itemId,
                quantity: quantity
              }
            )
              .then(
                function (result) {

                  if (!result.success) {

                    alert(
                      result.message ||
                      'Could not update quantity.'
                    );

                    return;
                  }


                  // ---------------------------------
                  // Update line total
                  // ---------------------------------

                  var totalCell =
                    row
                      ? row.querySelector(
                        '.cc-line-total'
                      )
                      : null;


                  if (totalCell) {

                    totalCell.textContent =
                      result.lineTotal;
                  }


                  // ---------------------------------
                  // IMPORTANT
                  //
                  // Recalculate and re-render
                  // the complete Order Summary.
                  // ---------------------------------

                  return refreshSummaryPanel(
                    currentSelectedMethod()
                  );
                }
              )
              .catch(
                function (error) {

                  console.error(
                    'Quantity update failed:',
                    error
                  );

                  alert(
                    'Could not update quantity.'
                  );
                }
              )
              .finally(
                function () {

                  input.disabled =
                    false;
                }
              );
          }
        );


        // =============================================
        // REMOVE SINGLE ITEM
        // =============================================

        table.addEventListener(
          'click',
          function (e) {

            var btn =
              e.target.closest(
                '.cc-remove-btn'
              );


            if (!btn) {
              return;
            }


            e.preventDefault();


            var itemId =
              btn.getAttribute(
                'data-item-id'
              );


            var row =
              btn.closest('tr');


            postJson(
              routes.removeItem,
              {
                itemId: itemId
              }
            )
              .then(
                function (result) {

                  if (!result.success) {
                    return;
                  }

                  if (row) {
                    row.remove();
                  }

                  // Cart is now empty (server already cleared any
                  // applied coupon before responding) - full
                  // navigation to Home, exactly like the existing
                  // "Agree & Checkout" redirect pattern above.
                  if (result.cartEmpty) {

                    window.location.href =
                      result.redirectUrl || '/';

                    return;
                  }

                  return refreshSummaryPanel(
                    currentSelectedMethod()
                  );
                }
              )
              .catch(
                function (error) {

                  console.error(
                    'Remove item failed:',
                    error
                  );
                }
              );
          }
        );


        // =============================================
        // SAVE FOR LATER
        // =============================================

        table.addEventListener(
          'click',
          function (e) {

            var link =
              e.target.closest(
                '.cc-save-later-link'
              );


            if (!link) {
              return;
            }


            e.preventDefault();


            var itemId =
              link.getAttribute(
                'data-item-id'
              );


            var row =
              link.closest('tr');


            postJson(
              routes.saveForLater,
              {
                itemId: itemId
              }
            )
              .then(
                function (result) {

                  if (
                    result.success &&
                    row
                  ) {

                    row.remove();


                    return refreshSummaryPanel(
                      currentSelectedMethod()
                    );
                  }


                  if (
                    result.message
                  ) {

                    alert(
                      result.message
                    );
                  }
                }
              );
          }
        );
      }


      // =================================================
      // REMOVE ALL
      // =================================================

      var removeAllBtn =
        document.getElementById(
          'cc-remove-all'
        );


      if (removeAllBtn) {

        removeAllBtn.addEventListener(
          'click',
          function (e) {

            e.preventDefault();


            if (
              !confirm(
                'Remove all items from your cart?'
              )
            ) {
              return;
            }


            postJson(
              routes.removeAll,
              {}
            )
              .then(
                function (result) {

                  if (
                    result.success
                  ) {
                    location.reload();
                  }
                }
              );
          }
        );
      }


      // =================================================
      // SHIPPING PANEL EVENTS
      // =================================================

      function bindShippingPanelEvents() {

        var panel =
          shippingPanelEl();


        if (!panel) {
          return;
        }


        panel
          .querySelectorAll(
            'input[name="cc-fulfillment-method"]'
          )
          .forEach(
            function (radio) {

              radio.addEventListener(
                'change',
                function () {

                  refreshBoth(
                    radio.value
                  );
                }
              );
            }
          );


        // =============================================
        // APPLY SHIPPING
        // =============================================

        var applyShippingBtn =
          panel.querySelector(
            '.apply-shipping-button'
          );


        if (applyShippingBtn) {

          applyShippingBtn.addEventListener(
            'click',
            function () {

              var checkedOption =
                panel.querySelector(
                  'input[name="shippingoption"]:checked'
                );


              postHtml(
                routes.selectShippingMethod,
                {
                  method:
                    currentSelectedMethod(),

                  shippingoption:
                    checkedOption
                      ? checkedOption.value
                      : ''
                }
              )
                .then(
                  function (html) {

                    var panel2 =
                      shippingPanelEl();


                    if (panel2) {

                      panel2.outerHTML =
                        html;
                    }


                    bindShippingPanelEvents();


                    return refreshSummaryPanel(
                      currentSelectedMethod()
                    );
                  }
                );
            }
          );
        }
      }


      // =================================================
      // ORDER SUMMARY EVENTS
      // =================================================
      // function bindSummaryPanelEvents() {

      //   var panel = summaryPanelEl();

      //   if (!panel) {
      //     return;
      //   }

      //   // =====================================================
      //   // APPLY COUPON
      //   // =====================================================

      //   var applyCouponBtn =
      //     panel.querySelector('#cc-apply-coupon');

      //   if (applyCouponBtn) {

      //     applyCouponBtn.addEventListener(
      //       'click',
      //       function () {

      //         var codeEl =
      //           panel.querySelector('#cc-discount-code');

      //         var code =
      //           codeEl
      //             ? codeEl.value.trim()
      //             : '';

      //         if (!code) {
      //           alert('Please enter a coupon code.');
      //           return;
      //         }


      //         // Prevent double click
      //         applyCouponBtn.disabled = true;


      //         postHtml(
      //           routes.applyCoupon,
      //           {
      //             couponCode: code,

      //             method:
      //               currentSelectedMethod(),

      //             // These are currently not used by your
      //             // standard saved-address flow, but the
      //             // controller accepts them.
      //             city: '',
      //             stateProvinceId: '',
      //             zipPostalCode: '',
      //             countryId: ''
      //           }
      //         )
      //           .then(function (html) {

      //             // Get the CURRENT panel because it may
      //             // already have been replaced by another
      //             // AJAX operation.
      //             var currentPanel =
      //               summaryPanelEl();

      //             if (currentPanel) {

      //               // Replace the complete Order Summary
      //               // with the server-rendered version.
      //               currentPanel.outerHTML = html;
      //             }


      //             // The HTML contains a NEW
      //             // #cc-apply-coupon button, so bind
      //             // the event again.
      //             bindSummaryPanelEvents();
      //           })
      //           .catch(function (error) {

      //             console.error(
      //               'Apply coupon failed:',
      //               error
      //             );

      //             alert(
      //               'Could not apply coupon. Please try again.'
      //             );

      //           })
      //           .finally(function () {

      //             // If the panel was not replaced because
      //             // of an error, re-enable the button.
      //             var currentPanel =
      //               summaryPanelEl();

      //             if (currentPanel) {

      //               var currentButton =
      //                 currentPanel.querySelector(
      //                   '#cc-apply-coupon'
      //                 );

      //               if (currentButton) {
      //                 currentButton.disabled = false;
      //               }
      //             }
      //           });
      //       }
      //     );
      //   }
      // }

      // =================================================
      // ORDER SUMMARY EVENTS
      // =================================================
      function bindSummaryPanelEvents() {

        var panel = summaryPanelEl();

        if (!panel) {
          return;
        }

        // =================================================
        // APPLY COUPON
        // =================================================
        var applyCouponBtn =
          panel.querySelector('#cc-apply-coupon');

        if (!applyCouponBtn) {
          return;
        }

        applyCouponBtn.addEventListener('click', function () {

          var codeEl =
            panel.querySelector('#cc-discount-code');

          var code =
            codeEl
              ? codeEl.value.trim()
              : '';

          if (!code) {
            alert('Please enter a coupon code.');
            return;
          }

          applyCouponBtn.disabled = true;

          postHtml(
            routes.applyCoupon,
            {
              couponCode: code,
              method: currentSelectedMethod(),

              // Kept because the controller accepts these.
              city: '',
              stateProvinceId: '',
              zipPostalCode: '',
              countryId: ''
            }
          )
            .then(function (html) {


              // The server returns the COMPLETE
              // CustomOrderSummary partial.

              var currentPanel =
                summaryPanelEl();

              if (!currentPanel) {
                return;
              }

              // Replace the old Order Summary with
              // the newly calculated server-side HTML.
              currentPanel.outerHTML = html;

              // The old #cc-apply-coupon button was
              // destroyed, so bind the new one.
              bindSummaryPanelEvents();
            })
            .catch(function (error) {

              console.error(
                'Apply coupon failed:',
                error
              );

              alert(
                'Could not apply coupon. Please try again.'
              );

            })
            .finally(function () {

              // Only re-enable if the same panel/button
              // still exists.
              var currentPanel =
                summaryPanelEl();

              if (!currentPanel) {
                return;
              }

              var currentButton =
                currentPanel.querySelector(
                  '#cc-apply-coupon'
                );

              if (currentButton) {
                currentButton.disabled = false;
              }
            });
        });

        // =================================================
        // REMOVE COUPON
        //
        // Reuses the exact same apply-coupon endpoint/partial-swap
        // as above, just with an empty couponCode - that is the
        // real removal path already implemented server-side in
        // CustomCartModelFactory.ApplyCouponCodeAsync.
        // =================================================
        var removeCouponBtn =
          panel.querySelector('#cc-remove-coupon');

        if (removeCouponBtn) {

          removeCouponBtn.addEventListener('click', function (e) {

            e.preventDefault();

            postHtml(
              routes.applyCoupon,
              {
                couponCode: '',
                method: currentSelectedMethod(),
                city: '',
                stateProvinceId: '',
                zipPostalCode: '',
                countryId: ''
              }
            )
              .then(function (html) {

                var currentPanel =
                  summaryPanelEl();

                if (!currentPanel) {
                  return;
                }

                currentPanel.outerHTML = html;

                bindSummaryPanelEvents();
              })
              .catch(function (error) {

                console.error(
                  'Remove coupon failed:',
                  error
                );

                alert(
                  'Could not remove the coupon. Please try again.'
                );

              });
          });
        }
      }
      // function bindSummaryPanelEvents() {

      //   var panel =
      //     summaryPanelEl();


      //   if (!panel) {
      //     return;
      //   }


      //   // =============================================
      //   // APPLY COUPON
      //   // =============================================

      //   var applyCouponBtn =
      //     panel.querySelector(
      //       '#cc-apply-coupon'
      //     );


      //   if (applyCouponBtn) {

      //     applyCouponBtn.addEventListener(
      //       'click',
      //       function () {

      //         var codeEl =
      //           panel.querySelector(
      //             '#cc-discount-code'
      //           );


      //         var code =
      //           codeEl
      //             ? codeEl.value
      //             : '';


      //         postHtml(
      //           routes.applyCoupon,
      //           {
      //             couponCode: code,

      //             method:
      //               currentSelectedMethod()
      //           }
      //         )
      //           .then(
      //             function (html) {

      //               var currentPanel =
      //                 summaryPanelEl();


      //               if (currentPanel) {

      //                 currentPanel.outerHTML =
      //                   html;
      //               }


      //               bindSummaryPanelEvents();
      //             }
      //           );
      //       }
      //     );
      //   }
      // }


      // =================================================
      // INITIAL BINDING
      // =================================================

      bindShippingPanelEvents();

      bindSummaryPanelEvents();


      // =================================================
      // EXPOSE FUNCTIONS
      // =================================================

      window.ccBindShippingPanelEvents =
        bindShippingPanelEvents;


      window.ccBindSummaryPanelEvents =
        bindSummaryPanelEvents;

    }
  );

})();