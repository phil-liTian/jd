var List = function () {
    var getting = false;
    //获取分页列表
    var getList = function (pageIndex) {
        if (getting)
            return;
        getting = true;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            name: $("#name").val(),
            status: $("#status").val(),
            jsFunc: "List.getList",
            PageIndex: (pageIndex == null) ? 1 : pageIndex,
            PageSize: App.PageSize,
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Enterprise/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                getting = false;
            },
            error: function (res) {
                getting = false;
            }
        });
    }


    //执行删除操作
    var changeConfigStatus = function (id,status,text) {

        var rqData = {
            id: id,
            mallId: $("#mallID").val(),
            status: status
        };
        if (confirm(text)) {
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Enterprise/ChangeStatus",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success) {
                            getList();
                        }
                        else {
                            ShowError(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.showTips('操作失败，请重试！');
                }
            });
        }

    }

    //配置导出
    var configExport = function () {
        var rqData = {
            MallID: $("#mallID").val(),
            Name: $("#name").val(),
            Status: $("#status").val(),
        };

        $.ajax({
            url: "/Enterprise/Export",
            data: rqData,
            type: "post",
            success: function (res) {
                var msg;
                if (res.code !== 1) {
                    msg = res.Message;
                } else {
                    msg = '任务创建成功，请稍后至下载列表页查看';
                }
                App.showTips(msg);
            }
        });
    }

    var handle = function () {

        //查询
        $("#btnSearch").click(function () {
            getList();
        });

        //导出
        $("#btnExport").click(function () {
            configExport();
        });
    }


    return {
        init: function () {
            handle();
            getList();
        },
        getList: getList,
        changeConfigStatus: changeConfigStatus
    };

}();