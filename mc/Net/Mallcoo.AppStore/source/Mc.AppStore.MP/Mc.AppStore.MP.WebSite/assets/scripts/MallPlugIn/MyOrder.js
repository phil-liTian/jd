var MyOrder = function () {
    var getList = function (pageIndex) {
        var pageContent = $('#divList');

        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 20,
            jsFunc: "MyOrder.getList",
            mallID: Tools.GetParam("mallID"),
            orderNo: $("#OrderNo").val(),
            pID: $("#PID").val(),
            orderStatus: $("#Status").val(),
            settlementStatus: $("#SettlementStatus").val()

        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallPlugIn/MyOrderListView",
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

    return {
        init: function () {
            getList();
        },
        getList:getList,
    };
}()