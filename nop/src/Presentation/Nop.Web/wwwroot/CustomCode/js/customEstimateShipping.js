/*
 * CustomCode Estimate Shipping widget - Apply / option-select AJAX only.
 * No popup/modal behavior - the panel (#es-panel) is always visible on
 * both the Cart page and Checkout Step 2, so there is nothing to
 * open/close here.
 *
 * Delegated on document + a one-time bind guard, so including this file
 * more than once on a page (it's referenced from both Popup.cshtml and
 * Inline.cshtml, though only one of those ever renders on a given page)
 * never double-registers handlers or double-fires requests.
 */
window.CustomEstimateShipping = (function ($) {

    var bound = false;


    function bind() {
        if (bound) return;
        bound = true;

        // Country -> State cascade, using nopCommerce's own existing
        // stock endpoint (Url.RouteUrl("GetStatesByCountryId")) - the
        // same one the real address forms use. Without this, the state
        // dropdown stays populated with every state from every country
        // and lets mismatched combinations (e.g. a US country with an
        // Indian state) reach the shipping-rate calculation, which is
        // why it was failing/returning nothing.
        $(document).on('change', '#es-country', function () {
            var $form = $(this).closest('#es-address-form');
            var $state = $form.find('#es-state');
            var url = $form.data('states-url');
            var countryId = $(this).val();

            if (!url) return;

            $.ajax({
                cache: false,
                type: 'GET',
                url: url,
                data: { countryId: countryId, addEmptyStateIfRequired: true },
                success: function (data) {
                    $state.empty();
                    $.each(data, function (i, option) {
                        $state.append($('<option></option>').val(option.id).text(option.name));
                    });
                }
            });
        });

        $(document).on('click', '#es-apply', function () {
            var $panel = $(this).closest('#es-panel');
            var url = $panel.data('estimate-url');

            var data = {
                method: 'HaveOrderDelivered',
                countryId: $panel.find('#es-country').val(),
                stateProvinceId: $panel.find('#es-state').val(),
                city: $panel.find('#es-city').val(),
                zipPostalCode: $panel.find('#es-zip').val()
            };

            $.ajax({
                cache: false,
                url: url,
                type: 'POST',
                data: data,
                beforeSend: function () { setLoading(true); },
                success: function (html) {
                    $panel.find('#es-options').replaceWith(html);
                },
                complete: function () { setLoading(false); }
            });
        });

        $(document).on('change', '.es-option-radio', function () {
            var $panel = $(this).closest('#es-panel');
            var url = $panel.data('select-url');

            var data = {
                combinedValue: $(this).val(),
                countryId: $panel.find('#es-country').val(),
                stateProvinceId: $panel.find('#es-state').val(),
                city: $panel.find('#es-city').val(),
                zipPostalCode: $panel.find('#es-zip').val()
            };

            $.ajax({
                cache: false,
                url: url,
                type: 'POST',
                data: data,
                beforeSend: function () { setLoading(true); },
                success: function (response) {
                    if (!response || !response.success) return;

                    if (response.optionsHtml) {
                        $panel.find('#es-options').replaceWith(response.optionsHtml);
                    }
                    if (response.orderTotalsHtml) {
                        $('#cc-order-summary-container, .total-info, .order-summary-content')
                            .first()
                            .replaceWith(response.orderTotalsHtml);
                    }
                },
                complete: function () { setLoading(false); }
            });
        });
    }

    function setLoading(show) {
        if (typeof displayAjaxLoading === 'function') {
            displayAjaxLoading(show);
        }
    }

    bind();

    return {};

})(jQuery);
