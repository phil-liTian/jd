var list = function () {

    var pageContent = $('#content');

    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "list.getList",
            mallId: $("#MallID").val(),
            userID: $("#UserID").val(),
            orderStatus: $("#OrderStatus").val(),
            mobile: $("#Mobile").val(),
            vipStatus: $("#VipStatus").val(),
            shopID: $("#ShopName").val() == "" ? 0 : $("#ShopName").val(),
            startdate: $("#StartDate").val(),
            enddate: $("#EndDate").val()
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Restaurant/QueueListView",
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


    var formRank = $("#formRank");
    var handleForm = function () {
        var error = $('.alert-danger', formRank);
        var success = $('.alert-success', formRank);

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });


        $("#btnSearch").click(function () {
            getList();
        });

        $("#btnExport").click(function () {
            var rqData = "mallID=" + $("#MallID").val();
            rqData += "&userID=" + $("#UserID").val();
            rqData += "&orderStatus=" + $("#OrderStatus").val();
            rqData += "&shopID=" + ($("#ShopName").val() == "" ? 0 : $("#ShopName").val());
            rqData += "&startdate=" + $("#StartDate").val();
            rqData += "&enddate=" + $("#EndDate").val();
            rqData += "&mobile=" + $("#Mobile").val();
            rqData += "&vipStatus=" + $("#VipStatus").val();
            rqData += "&" + Math.random();

            $.ajax({
                type: "GET",
                url: "/Restaurant/ExportQueueRecordData?" + rqData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#divMsg").html(res.mess);
                    $("#divTipsForm").modal('show');
                },
                complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                    App.unblockUI(pageContent);
                    $("#divMsg").html("请等待一段时间后去下载中心下载");
                    $("#divTipsForm").modal('show');
                },
                error: function (res) {
                    //alert("发生错误，导出失败！");
                }
            });
        });
    }

    var showLog = function (id) {
        var param = {
            tid: id,
        };
        $.ajax({
            type: "POST",
            data: param,
            url: "/Restaurant/TicketLogView",
            success: function (res) {
                if (res != null && res != "") {
                    $("#TicketLog").html(res);
                    $('#divLog').modal('show');
                }
            },
            error: function (res) {
            }
        });
    }
    return {
        init: function () {
            handleForm();
            getList();
        },
        getList: getList,
        showLog: showLog
    };
}();