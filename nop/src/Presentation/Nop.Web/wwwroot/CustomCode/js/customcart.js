(function () {
    'use strict';

    function postJson(url, body) {
        return fetch(url, {
            method: 'POST',
            headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
            body: new URLSearchParams(body)
        }).then(function (r) { return r.json(); });
    }

    function postHtml(url, body) {
        return fetch(url, {
            method: 'POST',
            headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
            body: new URLSearchParams(body)
        }).then(function (r) { return r.text(); });
    }

    document.addEventListener('DOMContentLoaded', function () {
        var routes = window.ccCartRoutes || {};
        var table = document.getElementById('cc-cart-table');
        if (!table) return;

        // --- select all checkbox ---
        var selectAll = document.getElementById('cc-select-all');
        if (selectAll) {
            selectAll.addEventListener('change', function () {
                table.querySelectorAll('.cc-row-check').forEach(function (cb) {
                    cb.checked = selectAll.checked;
                });
            });
        }

        // --- quantity change ---
        table.addEventListener('change', function (e) {
            if (!e.target.classList.contains('cc-qty-input')) return;

            var input = e.target;
            var itemId = input.getAttribute('data-item-id');
            var row = input.closest('tr');

            postJson(routes.updateQuantity, { itemId: itemId, quantity: input.value })
                .then(function (result) {
                    if (result.success) {
                        var totalCell = row.querySelector('.cc-line-total');
                        if (totalCell) totalCell.textContent = result.lineTotal;
                    } else {
                        alert(result.message || 'Could not update quantity.');
                    }
                });
        });

        // --- remove single item ---
        table.addEventListener('click', function (e) {
            var btn = e.target.closest('.cc-remove-btn');
            if (!btn) return;
            e.preventDefault();

            var itemId = btn.getAttribute('data-item-id');
            var row = btn.closest('tr');

            postJson(routes.removeItem, { itemId: itemId }).then(function (result) {
                if (result.success && row) {
                    row.remove();
                }
            });
        });

        // --- save single item for later ---
        table.addEventListener('click', function (e) {
            var link = e.target.closest('.cc-save-later-link');
            if (!link) return;
            e.preventDefault();

            var itemId = link.getAttribute('data-item-id');
            var row = link.closest('tr');

            postJson(routes.saveForLater, { itemId: itemId }).then(function (result) {
                if (result.success && row) {
                    row.remove();
                } else if (result.message) {
                    alert(result.message);
                }
            });
        });

        // --- remove all items ---
        var removeAllBtn = document.getElementById('cc-remove-all');
        if (removeAllBtn) {
            removeAllBtn.addEventListener('click', function (e) {
                e.preventDefault();
                if (!confirm('Remove all items from your cart?')) return;

                postJson(routes.removeAll, {}).then(function (result) {
                    if (result.success) location.reload();
                });
            });
        }

        // =====================================================
        // Shipping Method + Order Summary panels
        // (server re-renders the same ShippingMethod/OrderSummary
        //  partials used on initial load - we just swap innerHTML)
        // =====================================================
        var checkoutGrid = document.querySelector('.cc-checkout-grid');
        if (!checkoutGrid) return;

        function shippingPanelEl() { return document.getElementById('cc-shipping-panel'); }
        function summaryPanelEl() { return document.getElementById('cc-order-summary-panel'); }

        function currentSelectedMethod() {
            var checked = checkoutGrid.querySelector('input[name="cc-fulfillment-method"]:checked');
            return checked ? checked.value : 'HaveOrderDelivered';
        }

        function currentAddressInputs() {
            var cityEl = document.getElementById('cc-input-city');
            var stateEl = document.getElementById('cc-input-state-id');
            var zipEl = document.getElementById('cc-input-zip');
            var countryEl = document.getElementById('cc-input-country-id');
            return {
                city: cityEl ? cityEl.value : '',
                stateProvinceId: stateEl ? stateEl.value : '',
                zipPostalCode: zipEl ? zipEl.value : '',
                countryId: countryEl ? countryEl.value : ''
            };
        }

        function refreshShippingPanel(method, addr) {
            return postHtml(routes.estimateShipping, {
                method: method,
                city: addr.city,
                stateProvinceId: addr.stateProvinceId,
                zipPostalCode: addr.zipPostalCode,
                countryId: addr.countryId
            }).then(function (html) {
                var panel = shippingPanelEl();
                if (panel) panel.outerHTML = html;
                bindShippingPanelEvents();
            });
        }

        function refreshSummaryPanel(method, addr) {
            return postHtml(routes.orderSummary || '/cart/order-summary', {
                method: method,
                city: addr.city,
                stateProvinceId: addr.stateProvinceId,
                zipPostalCode: addr.zipPostalCode,
                countryId: addr.countryId
            }).then(function (html) {
                var panel = summaryPanelEl();
                if (panel) panel.outerHTML = html;
                bindSummaryPanelEvents();
            });
        }

        function refreshBoth(method, addr) {
            return Promise.all([refreshShippingPanel(method, addr), refreshSummaryPanel(method, addr)]);
        }

        // --- events inside the Shipping Method panel (re-bound after every swap) ---
        function bindShippingPanelEvents() {
            var panel = shippingPanelEl();
            if (!panel) return;

            panel.querySelectorAll('input[name="cc-fulfillment-method"]').forEach(function (radio) {
                radio.addEventListener('change', function () {
                    var method = radio.value;
                    var addr = method === 'HaveOrderDelivered' ? currentAddressInputs() : { city: '', stateProvinceId: '', zipPostalCode: '', countryId: '' };
                    refreshBoth(method, addr);
                });
            });

            var changePostalLink = document.getElementById('cc-change-postal');
            var postalForm = document.getElementById('cc-postal-form');
            if (changePostalLink && postalForm) {
                changePostalLink.addEventListener('click', function (e) {
                    e.preventDefault();
                    postalForm.style.display = postalForm.style.display === 'none' ? 'flex' : 'none';
                });
            }

            var postalSubmit = document.getElementById('cc-postal-submit');
            if (postalSubmit) {
                postalSubmit.addEventListener('click', function () {
                    refreshBoth('HaveOrderDelivered', currentAddressInputs());
                });
            }
        }

        // --- events inside the Order Summary panel (re-bound after every swap) ---
        function bindSummaryPanelEvents() {
            var panel = summaryPanelEl();
            if (!panel) return;

            var applyCouponBtn = document.getElementById('cc-apply-coupon');
            if (applyCouponBtn) {
                applyCouponBtn.addEventListener('click', function () {
                    var codeEl = document.getElementById('cc-discount-code');
                    var code = codeEl ? codeEl.value : '';
                    var method = currentSelectedMethod();
                    var addr = currentAddressInputs();

                    postHtml(routes.applyCoupon, {
                        couponCode: code,
                        method: method,
                        city: addr.city,
                        stateProvinceId: addr.stateProvinceId,
                        zipPostalCode: addr.zipPostalCode,
                        countryId: addr.countryId
                    }).then(function (html) {
                        panel.outerHTML = html;
                        bindSummaryPanelEvents();
                    });
                });
            }
        }

        bindShippingPanelEvents();
        bindSummaryPanelEvents();
    });
})();
