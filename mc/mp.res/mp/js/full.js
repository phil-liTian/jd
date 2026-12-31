jQuery(document).ready(function () {
    var $scaleBtn = $("#scaleBtn");
    $scaleBtn.on('click', function () {
        $('#body_Content').fullScreen({
            callback: function () {
                if ($scaleBtn.hasClass('micon-quanpingzuidahua')) {
                    $scaleBtn.removeClass('micon-quanpingzuidahua').addClass('micon-tuichuquanping')
                } else {
                    $scaleBtn.removeClass('micon-tuichuquanping').addClass('micon-quanpingzuidahua')
                }
                $('#svgFrame,.form-typein').css({
                    height: $(window).height() - 45
                })
            }
        });

    })
});