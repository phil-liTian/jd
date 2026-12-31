function mcCount(options,obj){
    var defaults = {
        min: 1,
        max: 1000,
        v: 1,
        callback: function(){}
    }
    this.settings = $.extend( true, {}, defaults, options );
	this.obj = $(obj);
    this.btnMinus = $('.minus',this.obj);
    this.btnPlus = $('.plus',this.obj);
    this.input = $('.num',this.obj);
	this.init();
}
mcCount.prototype = {
    init: function(){
        this.isSupportTouch();
        var tapClick = this.tapClick;
        var _this = this,
            settings = this.settings,
            max = this.max = this.input.data('maxcount') || settings.max,
            min = settings.min,
            callback = settings.callback;

        this.v = this.input.val() || settings.v;
        this.isDisabled();
        this.btnMinus.bind(tapClick, function () {
            _this.minus();
        })
        this.btnPlus.bind(tapClick,function(){
            _this.plus();
        })
        this.input.bind('keyup',function(e){
            if($(this).val()!=''){
				var v1 = parseInt($(this).val()), v2;
				//非负整数判断
                if (/^[1-9]\d*/.test(v1)) {
                    if (v1 > max) {
                        v2 = max;
                    }
                    else if (v1 < min) {
                        v2 = min;
                    }
                    else {
                        v2 = v1;
                    }
				}else{
                    v2 = min;
				}
                $(this).val(v2);
                _this.v = v2;
                _this.isDisabled();
                callback(v2);
			}
        })
        this.input.bind('blur',function(e){
            if($(this).val()==''){
                _this.v = min;
                $(this).val(min);
            }
            _this.isDisabled();
        })
    },
    plus: function () {
        var settings = this.settings, max = this.max, min = settings.min, callback = settings.callback;
        if(this.v < max){
            this.v++;
            this.input.val(this.v);
            this.isDisabled();
        }
        callback(this.v,this.obj);
    },
    minus: function(){
        var settings = this.settings, max = this.max, min = settings.min, callback = settings.callback;
        if(this.v > min){
            this.v--;
            this.input.val(this.v);
            this.isDisabled();
        }
        callback(this.v,this.obj);
    },
    isDisabled: function(){
        var settings = this.settings, max = this.max, min = settings.min;
        this.btnMinus.removeClass('minus_disabled');
        this.btnPlus.removeClass('plus_disabled');
        if(this.v == min){
            this.btnMinus.addClass('minus_disabled');
        }
        if(this.v == max){
            this.btnPlus.addClass('plus_disabled');
        }
    },
    isSupportTouch: function(){
        //this.tapClick = 'ontouchend' in document ? 'tap' : 'click';
        this.tapClick = 'click';
    }
}

$.fn.mcCount = function(options){
    if ( !this.length ) {
		if ( options && options.debug && window.console ) {
			console.warn( "Nothing selected, can't validate, returning nothing." );
		}
		return;
	}
    $(this).each(function(){
        var count = $(this).data('count');
        if(count) return count;
        $(this).data('count',new mcCount(options,this));
    })
}
