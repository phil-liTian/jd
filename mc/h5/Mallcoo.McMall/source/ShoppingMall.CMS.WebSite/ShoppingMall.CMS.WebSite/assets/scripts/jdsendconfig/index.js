(function () {
    function init() {
    }
    var flag = false;
    //保存
    function save() {

        if (flag) {
            return;
        }
        $('#btnSave').attr("disabled", "disabled");

        var data = $("#form1").ToMVCData();

        $.ajax({
            type: "POST",
            data: data,
            url: "/JDSendConfig/AddUpdate",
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

    var jdsendconfig = {
        save: save,
        init: init
    }
    window.jdsendconfig = jdsendconfig;
})();