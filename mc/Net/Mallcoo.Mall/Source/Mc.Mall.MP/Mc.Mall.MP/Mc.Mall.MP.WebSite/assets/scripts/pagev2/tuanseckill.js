//电商团购秒杀组件
function TuanSeckill(pageItem) {
    BasePageItem.call(this, pageItem);//BasePageItem为基类
    var getCurPageItem = function () {
        return Edit.getCurPageItem();
    }
    var getIsChangeCurData = function () {
        return Edit.getIsChangeCurData();
    }
    var reflashLeft = function () {
        return Edit.reflashLeft();
    }
    var editPageItem = function () {
        var pageItem = this.Data;
        $("#TuanBgColor").val(pageItem.BgColor);
        $("#TuanBgColor").siblings('.coner-color').css("background-color", pageItem.BgColor);
    }

    var valid = function () {
        return true;
    }

    var handle = function () {
        $("#TuanBgColor").change(function () {
            if (!getIsChangeCurData()) {
                return;
            }
            var pageItem = getCurPageItem();
            pageItem.BgColor = $(this).val();
            //reflashLeft();
        });
    }
    var init = function () {
        handle();
    }

    this.init = init;
    this.editPageItem = editPageItem;
    this.valid = valid;

}

(function () {
    var Super = function () { };
    Super.prototype = BasePageItem.prototype;
    TuanSeckill.prototype = new Super();
})();

var TuanSeckillInstance = new TuanSeckill();