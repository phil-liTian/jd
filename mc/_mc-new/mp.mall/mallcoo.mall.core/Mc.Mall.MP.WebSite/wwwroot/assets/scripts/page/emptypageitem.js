//会员信息
function EmptyPageItem(pageItem) {
    BasePageItem.call(this, pageItem);//BasePageItem为基类

    var getIsChangeCurData = function () {
        return Edit.getIsChangeCurData();
    }
    var getCurPageItem = function() {
        return Edit.getCurPageItem();
    }
    var reflashLeft = function () {
        Edit.reflashLeft();
    }

    var editPageItem = function () {
        var pageItem = this.Data;
        $("#EmptyHeight").val(pageItem.Height);
    }


    var valid = function () {
        return true;
    }

    var handle = function () {
        $("#EmptyHeight").change(function () {
           // debugger
            if (getIsChangeCurData()) {
                var val = $(this).val();
                if (!val) {
                    val = 0;
                }
                chgEmptyHeight(val);
            }
            reflashLeft();
        });

    }


    var chgEmptyHeight = function (val) {
        var pageItem = getCurPageItem();
        pageItem.Height = val;

        reflashLeft();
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
    EmptyPageItem.prototype = new Super();
})();

var EmptyPageItemInstance = new EmptyPageItem();