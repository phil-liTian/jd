;
(function (n) {
    n.fn.outerHeight = function () {
        return n(this).height() + parseInt(n(this).css("margin-top").replace("px", ""))
            + parseInt(n(this).css("margin-right").replace("px", ""))
            + parseInt(n(this).css("margin-bottom").replace("px", ""))
            + parseInt(n(this).css("margin-left").replace("px", ""));
    }

    var ontouchstartSupported = 'ontouchstart' in window;
    n.fn.tapLive = function (f) {
        if (ontouchstartSupported) {
            this.live("tap", f);
        }
        else {
            this.live("click", f);
        }
    };

    n.fn.tapDie = function (f) {
        if (ontouchstartSupported) {
            this.die("tap", f);
        }
        else {
            this.die("click", f);
        }
    };

    // one
    n.fn.tapOne = function (f) {
        if (ontouchstartSupported) {
            this.one("tap", f);
        }
        else {
            this.one("click", f);
        }
    };

    //点击事件委托
    n.fn.tapDelegate = function (n, f) {
        if (ontouchstartSupported) {
            this.delegate(n, "tap", f);
        } else {
            this.delegate(n, "click", f);
        }
    }

    n.fn.tapUnDelegate = function (n, f) {
        if (ontouchstartSupported) {
            this.undelegate(n, "tap", f);
        } else {
            this.undelegate(n, "click", f);
        }
    }

    n.tapEventName = ontouchstartSupported ? "tap" : "click";
})(Zepto || jQuery);
