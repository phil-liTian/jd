;
(function (n) {
    var ontouchstartSupported = 'ontouchstart' in window;

    //点击事件委托
    n.fn.tapDelegate = function (n, f) {
        this.delegate(n, "click", f);
    }
    n.fn.tapUnDelegate = function (n, f) {
        this.undelegate(n, "click", f);
    }

    n.tapEventName = ontouchstartSupported ? "tap" : "click";

    $.fn.slideUp = function (duration) {
        //this.show();
        // get naturally height
        var height = this.height() || $(this).data('height');
        this.data('height', height);

        // set initial css for animation
        this.css({
            overflow: 'hidden',
            height: height
        });

        // animate to gotten height
        this.animate({
            height: 0
        }, duration);
    };
    $.fn.slideDown = function (duration) {
        //this.show();
        // get naturally height
        var height = this.height() || $(this).data('height');
        this.data('height', height);

        // set initial css for animation
        this.css({
            overflow: 'hidden',
            height: 0
        });

        // animate to gotten height
        this.animate({
            height: height
        }, duration);
    };

})(Zepto || jQuery);
