(function ($) {
    $.fn.outerHeight = function () {
        return $(this).height() + parseInt($(this).css("margin-top").replace("px", ""))
            + parseInt($(this).css("margin-right").replace("px", ""))
            + parseInt($(this).css("margin-bottom").replace("px", ""))
            + parseInt($(this).css("margin-left").replace("px", ""));
    }

    //var isTouchPad = (/hp-tablet/gi).test(navigator.appVersion);
    //var ontouchstartSupported = 'ontouchstart' in window;
    var ontouchstartSupported = false;
    $.fn.tapLive = function (f) {
        if (ontouchstartSupported) {
            this.live("tap", f);
        }
        else {
            this.live("click", f);
        }
    };

    $.fn.tapDie = function (f) {
        if (ontouchstartSupported) {
            this.die("tap", f);
        }
        else {
            this.die("click", f);
        }
    };

    // one
    $.fn.tapOne = function (f) {
        if (ontouchstartSupported) {
            this.one("tap", f);
        }
        else {
            this.one("click", f);
        }
    };


    $.fn.tapDelegate = function (childSelector, f) {
        if (ontouchstartSupported) {
            this.delegate(childSelector, "tap", f);
        } else {
            this.delegate(childSelector, "click", f);
        }
    }

    $.fn.tapUnDelegate = function (childSelector, f) {
        if (ontouchstartSupported) {
            this.undelegate(childSelector, "tap", f);
        } else {
            this.undelegate(childSelector, "click", f);
        }
    }

    //$.tapEventName = ontouchstartSupported ? "tap" : "click";


})(Zepto || jQuery);