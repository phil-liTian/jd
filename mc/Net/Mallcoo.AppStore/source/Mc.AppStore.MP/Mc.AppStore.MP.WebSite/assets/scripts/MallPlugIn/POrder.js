var Order = function () {
    var getList = function (pageIndex) {
        var pageContent = $('#divList');

        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 20,
            jsFunc: "Order.getList",
            mallPluginID: $("#ID").val(),
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallPlugIn/POrderListView",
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

    var exportOrderList = function () {
        // 导出
        location.href = "/MallPlugin/PluginOrderExport?mallPluginID=" + $("#ID").val();
    }



    return {
        init: function () {
            getList();
        },
        exportOrderList:exportOrderList
    };
}()