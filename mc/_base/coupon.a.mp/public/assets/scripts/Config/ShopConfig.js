var auditConfig = function () {
    //初始化
    var init = function () {
        getConfig();

        //保存按钮 点击事件绑定
        $(document).delegate("#btn_Save", "click", save);

        //重置按钮 点击事件绑定
        $(document).delegate("#btn_Reset", "click", getConfig);
    }

    //获取配置信息
    var getConfig = function () {
        var pageContent = $('#form_config');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "Post",
            data: null,
            url: "/api/coupon/api/Config/GetConfig?mallID=" + Tools.GetParam("mallID"),
            success: function (res) {
                App.unblockUI(pageContent);

                if ($("#cb_IsAuditShopRule").is(":checked") != res.Data.IsAuditShopRule) {
                    $("#cb_IsAuditShopRule").trigger('click');
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    }

    //保存配置信息
    var save = function () {
        var pageContent = $('#form_config');
        App.blockUI(pageContent, false);

        var data = getSaveData();

        $.ajax({
            type: "Post",
            data: JSON.stringify(data),
            contentType: "application/json",
            url: "/api/coupon/api//Config/SaveShopConfig",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res.Code == 1) {
                    ShowErrMess('操作成功', true);
                }
                else {
                    ShowErrMess(res.Message, true);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    }

    //或许需要保存的数据对象
    var getSaveData = function () {
        return {
            MallID: Tools.GetParam("mallID"),
            IsAuditShopRule: $("#cb_IsAuditShopRule").prop("checked")
        };
    }

    //对外暴漏调用
    return {
        init: init
    }
    //window.auditConfig = function () {
    //    this.init = init;
    //}
}();