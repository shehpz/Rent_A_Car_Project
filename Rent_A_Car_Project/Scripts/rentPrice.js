$(function () {
    var daily = parseFloat($('#dailyPrice').data('price'));

    function updateTotal() {
        var start = new Date($('#pickupDate').val());
        var end = new Date($('#returnDate').val());
        var days = Math.round((end - start) / 86400000);

        if (isNaN(days) || days <= 0) {
            $('#totalPrice').text('-');
            return;
        }
        $('#totalPrice').text((days * daily).toLocaleString('tr-TR') + ' TL (' + days + ' gün)');
    }

    $('#pickupDate, #returnDate').on('change', updateTotal);
    updateTotal();
});