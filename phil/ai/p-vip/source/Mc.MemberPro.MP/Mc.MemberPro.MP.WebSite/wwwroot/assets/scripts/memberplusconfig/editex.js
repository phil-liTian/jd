
var Edit = function () {

    var form = $('#form');
    var _Saving = false;

    //保存
    var doSave = function () {

        var formJson = form.serializeObject();
        if (formJson.IncomeVisible) {
            formJson.IncomeVisible = true;
        }
        if (formJson.IsCheckIdCard) {
            formJson.IsCheckIdCard = true;
        }
        if (formJson.DelayRenewInform) {
            formJson.DelayRenewInform = true;
        }

        if (!formJson.IsCheckIdCard) {
            formJson.AppID = "";
            formJson.AppSecret = "";
            formJson.AppCode = "";
        }

        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: formJson,
            url: "/MemberPlusConfig/DoSaveEx",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        window.location.reload();
                    });
                } else {
                    App.showTips(res.err, 1500, function () {
                        _Saving = false;
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("保存失败，请重试!");
                _Saving = false;
            }
        });
    }

    //处理表单
    var handleForm = function () {

        //$("#IsCheckIdCard").change(function (e) {
        //    if ($(this).is(":checked")) {
        //        $("#AppID").closest(".row").show();
        //        $("#AppSecret").closest(".row").show();
        //        $("#AppCode").closest(".row").show();
        //    }
        //    else {
        //        $("#AppID").closest(".row").hide();
        //        $("#AppSecret").closest(".row").hide();
        //        $("#AppCode").closest(".row").hide();
        //    }
        //});

        $('#btnSave').click(function () {
            if (_Saving) {
                return;
            }
            _Saving = true;
            doSave();
        });

        //提示
        $("label.frm_tips").hover(function () {
            $(this).siblings("p.frm_tips").show();
        }, function () {
            $(this).siblings("p.frm_tips").hide();
        });

        // 是否开启实名认证变更事件
        $('#IsCheckIdCard').change(function () {
            // 检查checkbox是否被选中
            if (this.checked) {
                // 如果选中，显示div
                $('#div_CheckIdCardType').show();
            } else {
                // 如果没有选中，隐藏div
                $('#div_CheckIdCardType').hide();
            }
        });


    }

    return {
        init: function () {
            handleForm();

        },
    };
}();