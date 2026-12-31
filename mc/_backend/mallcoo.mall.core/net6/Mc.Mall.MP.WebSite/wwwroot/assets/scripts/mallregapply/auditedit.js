var AuditEdit = function () {
    var LoadAdvancedConfig = function () {
        var rqData = "mid=" + $("#MallID").val();
        var pageContent = $('#advancedconfig');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "GET",
            data: rqData,
            url: "/Mall/AuditConfig",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#advancedconfig").html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("页面加载失败!");
            }
        });
    }

    //保存
    var saveInfo = function (state) {
            var pageContent = $('form');
            App.blockUI(pageContent, false);
            var data = {
                mallID: $("#MallID").val(),
                auditAdvice: $("#AuditAdvice").val(),
                applyState: state
            };
            $.ajax({
                type: "POST",
                data: data,
                url: "/MallRegApply/SaveAuditInfo",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success == true) {
                            App.showTips("提交成功！", 1500, function () {
                                setTimeout(function () {
                                    JumpUrl("/MallRegApply/List");
                                });
                            })
                        }
                        else {
                            App.showTips(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips("提交失败，请重试!");
                }
            });
        }
    return {
        //main function to initiate the module
        init: function () {
            LoadAdvancedConfig();
            $("#btnAudit").click(function () {
                if (confirm("确认审核通过？")) {
                    saveInfo(2);//通过
                }
            });
            $("#btnReject").click(function () {
                saveInfo(1);//驳回
            });
        }
    };

}();