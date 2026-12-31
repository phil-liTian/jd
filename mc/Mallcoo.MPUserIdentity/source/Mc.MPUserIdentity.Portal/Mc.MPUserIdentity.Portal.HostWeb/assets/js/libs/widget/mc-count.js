; define(["jquery"], function () {
    function mcCount(options, obj) {
        var defaults = {
            min: 0,
            max: 1000,
            v: 1,
            grade: 1,
            callback: function () { }
        }
        this.settings = $.extend(true, {}, defaults, options);
        this.settings.min = Math.min(this.settings.min, this.settings.grade),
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
                max = this.max = this.input.data('maxcount') || settings.max,
                min = this.min = settings.min,
                callback = settings.callback;

            this.v = Math.min(this.input.val() || settings.v, settings.grade);
            this.input.val(this.v)

            this.isDisabled();
            //判断当前是否绑定过事件，如果绑定过就不做二次绑定
            //var isbind = false;
            //var objevt = $._data($(".minus")[0], "events")
            //if (objevt && objevt["click"] && objevt["click"]) {
            //    for (var i = 0; i < objevt["click"].length; i++) {
            //        if (objevt["click"][i].namespace == "mccount") {
            //            isbind = true;
            //            break;
            //        }
            //    }
            //}
            //if (!isbind) {
            //绑定减号的方法
            this.btnMinus.unbind("click").bind("click", function () {
                _this.minus();
            })
            this.btnPlus.unbind("click").bind("click", function () {
                _this.plus();
            })

            this.input.unbind('input propertychange').bind('input propertychange', function () {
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
            this.input.unbind("blur").bind('blur', function (e) {
                var v = $(this).val();
                if (v == '' || v < _this.settings.min) {
                    _this.v = min;
                    $(this).val(min);
                    callback(min, _this);
                }
                _this.isDisabled();
            })
            //}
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

})