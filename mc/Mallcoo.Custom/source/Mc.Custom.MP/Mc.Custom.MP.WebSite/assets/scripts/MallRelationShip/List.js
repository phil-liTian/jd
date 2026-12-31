var List = function () {

    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.getList",
            CrmMallID: $("#CrmMallID").val() || "",
            mallID: $("#MallID").val()
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/MallRelationShip/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var form = $("#formList");
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        $('#CrmMallID').keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
        });

        $("#btnSearch").click(function () {
            getList();
        });
    }

    var deleteConfig = function (id) {
        var message = "确认要删除该配置信息吗？";
        if (confirm(message)) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/MallRelationShip/DeleteConfig",
                data: { ID: id },
                type: "POST",
                success: function (result) {
                    if (result && result.success) {
                        getList();
                    }
                    else {
                        App.showTips(result.message||"操作失败");
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }
    var reAllSyncData = function (mallid) {
        if (confirm("确定格式化同步时间吗？")) {
            $.ajax({
                url: "/MallRelationShip/ReSyncData",
                type: "POST",
                data: { mallid: mallid },
                success: function (res) {
                    if (res.success) {
                        App.showTips('操作成功', 1500, function () {
                            getList();
                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                },
                error: function () {
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }
    return {
        init: function () {
            handleForm();
            getList();
        },
        getList: getList,
        deleteConfig: deleteConfig,
        reAllSyncData: reAllSyncData
    };
}();