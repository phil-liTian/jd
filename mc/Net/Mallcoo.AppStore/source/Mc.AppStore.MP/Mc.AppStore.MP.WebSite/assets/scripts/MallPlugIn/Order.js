var Order = function () {
    var getList = function (pageIndex) {
        var pageContent = $('#divList');

        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 20,
            jsFunc: "Order.getList",
            mallID: $("#MallID").val(),
            pluginID: $("#PID").val(),
            keyWord: $("#OrderNo").val(),
            status: $("#Status").val(),
            pluginTypeID: $("#PluginTypeID").val(),
            settlementStatus: $("#SettlementStatus").val()
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallPlugIn/OrderListView",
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
    }

    var parseParam = function (param, key) {
        var paramStr = "";
        for (var ig in param)
            paramStr += "&" + ig + "=" + param[ig];
        return paramStr.substr(1);
    };

    var exportOrderList = function () {
        var postData = {
            mallID: $("#MallID").val(),
            pluginID: $("#PID").val(),
            keyWord: $("#OrderNo").val(),
            status: $("#Status").val(),
            pluginTypeID: $("#PluginTypeID").val(),
            settlementStatus: $("#SettlementStatus").val()
        };

        // 导出
        location.href = "/MallPlugin/PluginOrderExport?" + parseParam(postData);
    }



    return {
        init: function () {
            getList();
        },
        getList:getList,
        exportOrderList:exportOrderList
    };
}()