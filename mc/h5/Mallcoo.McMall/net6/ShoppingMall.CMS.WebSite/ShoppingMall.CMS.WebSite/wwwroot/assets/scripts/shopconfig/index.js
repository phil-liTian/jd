(function () {
    function init() {
        //折扣率文本框值变更事件
        $(document).delegate("input[data-inputname='discountRate']", "change focus blur", function () {
            discountRateCheck(this);
        });
    }

    //折扣率文本框输入校验
    function discountRateCheck(e) {
        var val = $(e).val();

        if (val == "") {
            return;
        }
        if (val > 9.9) {
            $(e).val(9.9);
            return;
        }
        if (val < 0.1) {
            $(e).val(0.1);
            return;
        }

        //最多一位小数
        var valArr = val.toString().split(".");
        if (valArr.length > 1) {
            item = valArr[0] + '.' + (valArr[1].length > 1 ? valArr[1].substr(0, 1) : valArr[1]);
            $(e).val(parseFloat(item));
        }
    }


    var flag = false;
    //保存
    function save() {
        $("input[data-inputname='discountRate']").trigger("change");

        //重复点击处理
        if (flag) {
            App.showTips("数据提交中，请稍后！", 2500);
            return;
        }
        $('#btnSave').attr("disabled", "disabled");

        var data = $("#form1").ToMVCData();

        if ($("#IsOpenCLDiscount").is(':checked') == true) {
            data.IsOpenCLDiscount = true;
        } else {
            data.IsOpenCLDiscount = false;
        }

        $.ajax({
            type: "POST",
            data: data,
            url: "/ShopConfig/AddOrUpdate",
            success: function (res) {
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                } else {
                    App.showTips("保存成功", 2500);
                }
            },
            error: function (res) {
                App.showTips("保存失败", 2500);
            },
            complete: function (res) {
                flag = false;
                $("#btnSave").removeAttr("disabled");
            }
        });
    }

    var shopconfig = {
        save: save,
        init: init
    };

    window.shopconfig = shopconfig;
})();