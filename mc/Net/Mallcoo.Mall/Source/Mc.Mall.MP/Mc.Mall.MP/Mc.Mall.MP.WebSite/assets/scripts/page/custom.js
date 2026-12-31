//自定义组件
function Custom(pageItem) {
    BasePageItem.call(this, pageItem);//BasePageItem为基类

    var getIsChangeCurData = function () {
        return Edit.getIsChangeCurData();
    }
    function getCurPageItem() {
        return Edit.getCurPageItem();
    }

    var editPageItem = function () {
        var pageItem = this.Data;
        $("#CustomID").val(pageItem.ID);
    }

    function valid() {
        var tips = "";
        var pageItem = this.Data;
        if (!pageItem.PageAsseID) {
            tips = "请选择自定义组件";
        }

        if (tips) {
            App.showTips(tips);
            Edit.editFunction(null, pageItem._pageItemIndex);
        }

        var flag = !tips;
        return flag;
    }


    var handle = function () {
        $("#CustomID").change(function () {
            if (getIsChangeCurData()) {
                chgCustom($(this).val());
            }
        });
    }

    var chgCustom = function (val) {
        var pageItem = getCurPageItem();
        pageItem.ID = parseInt(val);
        pageItem.PageAsseID = pageItem.ID;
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
    Custom.prototype = new Super();
})();

var CustomInstance = new Custom();
