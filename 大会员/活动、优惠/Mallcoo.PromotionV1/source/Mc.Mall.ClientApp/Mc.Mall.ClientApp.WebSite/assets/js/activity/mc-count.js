function mcCount(options, obj) {
    var defaults = {
        min: 1,
        max: 1000,
        v: 1,
        grade: 1,
        callback: function () { }
    }
    this.settings = $.extend(true, {}, defaults, options);
    this.obj = $(obj);
    this.btnMinus = $('.minus', this.obj);
    this.btnPlus = $('.plus', this.obj);
    this.input = $('.num', this.obj);
    this.init();
}
mcCount.prototype = {
    init: function () {
        var _this = this,
            settings = this.settings,
            callback = settings.callback;
        this.max = parseInt(this.input.data('maxcount')) || settings.max;
        this.min = settings.min;

        this.v = parseInt(this.input.val() || settings.v);
        this.input.val(this.v)

        this.isDisabled();
        this.btnMinus.bind("click", function () {
            _this.minus();
        })
        this.btnPlus.bind("click", function () {
            _this.plus();
        })

        this.input.bind('input propertychange', function () {
            var max = _this.max,
                min = _this.min;
            var v1 = $.trim($(this).val()), v2;
            if (v1 != '') {
                v1 = parseInt(v1), v2;
                //非负整数判断
                if (/^[1-9]\d*/.test(v1)) {
                    v2 = v1 > max ? max : v1;
                } else {
                    v2 = min;
                }
                $(this).val(v2);
                _this.v = v2;
                _this.isDisabled();
                callback(v2, _this);
            }
        })
        this.input.bind('blur', function (e) {
            var min = _this.min;
            var v = $(this).val();
            if (v == '' || v < _this.settings.min) {
                _this.v = min;
                $(this).val(min);
                callback(min, _this);
            }
            _this.isDisabled();
        })
    },
    plus: function () {
        var settings = this.settings, v = this.v, max = this.max;
        if (v < max) {
            this.v = v = Math.min(v + settings.grade, max);
            this.input.val(v);
            this.isDisabled();
            settings.callback(v, this);
        }
    },
    minus: function () {
        var settings = this.settings, v = this.v, min = this.min;
        if (v > min) {
            this.v = v = Math.max(v - settings.grade, min);
            this.input.val(v);
            this.isDisabled();
            settings.callback(v, this);
        }
    },
    isDisabled: function () {
        var settings = this.settings;
        this.btnMinus.removeClass('minus_disabled');
        this.btnPlus.removeClass('plus_disabled');
        if (this.v == this.min) {
            this.btnMinus.addClass('minus_disabled');
        }
        if (this.v == this.max) {
            this.btnPlus.addClass('plus_disabled');
        }
    },
    updateVal: function (n) {
        this.v = n;
        this.input.val(n);
        this.isDisabled();
    },
    updateMaxVal: function (n) {
        this.max = n;
        this.isDisabled();
    }
}

$.fn.mcCount = function (options) {
    if (!this.length) {
        if (options && options.debug && window.console) {
            console.warn("Nothing selected, can't validate, returning nothing.");
        }
        return;
    }
    $(this).each(function () {
        var count = $(this).data('count');
        if (count) return count;
        $(this).data('count', new mcCount(options, this));
    })
}

$.fn.SetV = function (options) {
    if (options == undefined) {
        return;
    }
    $(this).each(function () {
        var count = $(this).data('count');
        if (count) {
            //count.v = options.v;
            options.max = count.max;
            options.min = count.min;
            $(this).data('count', new mcCount(options, this));

        } else {
            $(this).data('count', new mcCount(options, this));
        }
    })
}