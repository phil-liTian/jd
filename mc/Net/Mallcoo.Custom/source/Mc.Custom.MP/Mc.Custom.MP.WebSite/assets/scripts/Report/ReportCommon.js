var report_common = function () {
    var dppx = 1;
    var init = function () {
        $('table td').each(function () {
            if (this.innerHTML.indexOf('-') === 0) {
                $(this).addClass('minus');
            } else {
                $(this).addClass('increased');
            }
            if (this.innerHTML.indexOf('%') > -1) {
                $(this).addClass('percentage');
            } else {
                $(this).addClass('value');
            }
        });

        for (var i = 4; i >= 1; i = Number((i - 0.05).toFixed(2))) {
            if (window.matchMedia("(-webkit-min-device-pixel-ratio: " + i + ")").matches || window.matchMedia("(min-resolution: " + i + "dppx)").matches) {
                dppx = i;
                break;
            }
        }

    };
    var reSize = function (func) {
        if (typeof (func) === "function") {
            func();
        }
        //resize page-content
        $('#body_Content .page-content').first().css('min-height', Math.floor($('#body_Content .page-content').first().innerHeight() / dppx) + 'px');
    };
    return {
        init: init,
        reSize: reSize,
        dppx: Number(dppx)
    };
}();