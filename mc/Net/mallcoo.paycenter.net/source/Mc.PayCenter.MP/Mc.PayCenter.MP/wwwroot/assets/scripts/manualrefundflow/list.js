var List = function () {

    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            searchModel: {
                MallID: $("#mallID").val(),
                ID: $("#txt_Id").val(),
                PayTarget: $("#sel_PayTarget").val(),
                OrderNo: $("#txt_orderNo").val(),
                RefundSeller: $("#txt_refundSeller").val(),
                RefundTransactionId: $("#txt_TransactionId").val()
            },
            jsFunc: "List.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/ManualRefundFlow/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                //alert("获取列表失败");
            }
        });
    }

    var btnExport = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            searchModel: {
                MallID: $("#mallID").val(),
                ID: $("#txt_Id").val(),
                PayTarget: $("#sel_PayTarget").val(),
                OrderNo: $("#txt_orderNo").val(),
                RefundSeller: $("#txt_refundSeller").val(),
                RefundTransactionId: $("#txt_TransactionId").val()
            }
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/ManualRefundFlow/ManualRefundFlowExport",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.mess);
                $("#divTipsForm").modal('show');
            },
            error: function (res) {
                //alert("获取列表失败");
                App.unblockUI(pageContent);
            }
        });
    }

    var handleForm = function () {
        $("#btnSearch").click(function () {
            getlist();
        });

        $("#btnExport").click(function () {
            //导出
            btnExport();
        });

        getlist();

    }

    return {
        init: function () {
            handleForm();
        },
        getlist: getlist
    }

}();