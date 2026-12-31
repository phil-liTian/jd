(function () {
    var timer;

    $(document).on('mouseover mouseout', '.mousebar_ele', function (e) {
        var i = 1;
        var _that = $(this);

        if (_that.hasClass("cur")) return;

        if (e.type.toLowerCase() == 'mouseover') {
            _that.css("color", 'transparent').addClass('cursor' + i);
            _that.children(".picons").css("visibility", "hidden");
            _that.children(".menuicons").css("visibility", "hidden");
            _that.children("span").css("visibility", "hidden");
            timer = setInterval(function () {
                i += 1;
                if (i == 4) {
                    _that.removeClass('cursor3').css("color", "white").trigger('click');
                    clearInterval(timer);
                } else {
                    _that.removeClass('cursor' + (i - 1)).addClass('cursor' + i);
                }
            }, 1000);
        }

        if (e.type.toLowerCase() == 'mouseout') {
            _that.removeClass('cursor1 cursor2 cursor3').css("color", "white");
            _that.children(".picons").css("visibility", "visible");
            _that.children(".menuicons").css("visibility", "visible");
            _that.children("span").css("visibility", "visible");
            clearInterval(timer);
        }
    })
})();