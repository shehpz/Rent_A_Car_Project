$(function () {
    var path = window.location.pathname.toLowerCase().replace(/\/$/, '');

    $('#adminSidebar .nav-link').each(function () {
        var href = $(this).attr('href').toLowerCase().replace(/\/$/, '');
        if (path === href || (href !== '' && path.indexOf(href + '/') === 0)) {
            $(this).addClass('active');
        }
    });

    var name = $.trim($('#userName').text());
    $('#userAvatar').text(name ? name.charAt(0).toUpperCase() : 'A');

    // close the menu on mobile after a click
    $('#adminSidebar .nav-link').on('click', function () {
        var oc = bootstrap.Offcanvas.getInstance(document.getElementById('adminSidebar'));
        if (oc && $(window).width() < 992) oc.hide();
    });
});