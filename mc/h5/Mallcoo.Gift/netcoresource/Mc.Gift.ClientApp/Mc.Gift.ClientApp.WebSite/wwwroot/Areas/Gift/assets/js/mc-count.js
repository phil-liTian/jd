function mcCount(options,obj){
    var defaults = {
        min: 1,
        max: 1000,
        v: 1,
        grade:1,
        callback: function(){}
    }
    this.settings = $.extend( true, {}, defaults, options );
    this.settings.min = Math.max(this.settings.min,this.settings.grade),
	this.obj = $(obj);
    this.btnMinus = $('.minus',this.obj);
    this.btnPlus = $('.plus',this.obj);
    this.input = $('.num',this.obj);
	this.init();
}
mcCount.prototype = {
    init: function(){
        this.isSupportTouch();
        var tapClick = "click";
        var _this = this,
            settings = this.settings,
            max = this.max = this.input.data('maxcount') || settings.max,
            min = settings.min,
            callback = settings.callback;

        this.v = Math.max(this.input.val() || settings.v, settings.grade);
        this.input.val(this.v)

        this.isDisabled();
        this.btnMinus.bind(tapClick, function () {
            _this.minus();
        })
        this.btnPlus.bind(tapClick,function(){
            _this.plus();
        })

        this.input.bind('input propertychange',function(){
            var v1 = $.trim($(this).val()), v2;
            if(v1!=''){
                v1 = parseInt(v1), v2;
				//非负整数判断
				if(/^[1-9]\d*/.test(v1)){
                    v2 = v1>max ? max : v1;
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
                callback(min);
            }
            _this.isDisabled();
        })
    },
    plus: function(){
        var settings = this.settings;
        if(this.v < this.max){
            this.v = parseInt(this.v)+settings.grade;
            this.input.val(this.v);
            this.isDisabled();
        }
        settings.callback(this.v);
    },
    minus: function(){
        var settings = this.settings;
        if(this.v > settings.min){
            this.v = parseInt(this.v) - settings.grade;
            this.input.val(this.v);
            this.isDisabled();
        }
        settings.callback(this.v);
    },
    isDisabled: function(){
        var settings = this.settings;
        this.btnMinus.removeClass('minus_disabled');
        this.btnPlus.removeClass('plus_disabled');
        if(this.v == this.min){
            this.btnMinus.addClass('minus_disabled');
        }
        if(this.v == this.max){
            this.btnPlus.addClass('plus_disabled');
        }
    },
    isSupportTouch: function(){
        this.tapClick = 'ontouchend' in document ? 'tap' : 'click';
    },
    updateVal: function(n){
        this.v = n;
        this.input.val(n);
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
