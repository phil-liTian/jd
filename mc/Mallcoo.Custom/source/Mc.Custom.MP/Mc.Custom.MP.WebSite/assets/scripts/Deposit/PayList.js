var PayList = function () {

    var Initial = function () {
        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            clearBtn: true,
            language: 'cn'
        });
    };

    var GetPayList = function (pageIndex) {
        var pageContent = $('#divList');
        var postData = $('#formSearch').serializeObject();

        if (parseInt(postData.MoneyStart) > parseInt(postData.MoneyEnd)) {
            App.showTips('充值金额填写有误，请重试！');
            return false;
        }
        App.blockUI(pageContent, false);

        postData.jsFunc = "PayList.GetPayList";
        postData.pageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.pageSize = App.PageSize;

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Deposit/PayListView?groupID=" + App.getQueryStringByName('groupID'),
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

            }
        });
    };

    var Refunding = function (refundid) {
        console.log("refunding = " + refundid);
        //$("#payModal").modal('show');
        //https://pay.mp-t.mallcoo.cn/ManualRefund/List?mallID=10008&groupID=3

    };

    var UpdatePayStatus = function (orderid) {
        console.log("UpdatePayStatus = " + orderid);
        $("#payModal").modal('show');
        $('#DepositPayStatus').data('orderid', orderid);

    };
    var SubmitPayStatus = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var status = "1";
        var zf = $("input[name='updatestock']:checked").val();
        if (zf == 'False') {
            status = "11";
        }


        var postData = {
            MallID: $("#MallID").val(),
            OrderId: $("#DepositPayStatus").data('orderid'),
            Status: status,
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Deposit/UpdatePayStatus",
            success: function (res) {

                App.unblockUI(pageContent);
                App.showTips('操作成功！');
                $('#payModal').modal('hide');
                GetPayList();

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

    }

    var LogModal = function (orderid) {
        console.log("logModal = " + orderid);
        $logContent = $('#logModalContent');
        $logContent.html('');
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: { mallId: $("#MallID").val(), orderNo: orderid },
            url: "/Deposit/OrderLog",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    console.log(res);
                    $.each(res.data, function (i) {
                        $_tr = $('<tr>');
                        $_tr.append($('<td>').html(i + 1));
                        $_tr.append($('<td>').html(this.Operation));
                        $_tr.append($('<td>').html(this.UpdateTime));
                        $logContent.append($_tr);
                    });
                    $('#logModal').modal('show');
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');

            }
        });

    }

    //导出
    var ShowPayListExport = function () {

        var rqData = "";
        var formJson = $('#formSearch').serializeObject();

        if (formJson.TimeStart && formJson.TimeEnd) {
            var start = new Date(Date.parse(formJson.TimeStart));
            var end = new Date(Date.parse(formJson.TimeEnd));
            // 计算六个月后的日期
            var sixMonthsLater = new Date(start.getTime());
            sixMonthsLater.setMonth(sixMonthsLater.getMonth() + 6);
            // 比较六个月后的日期是否大于结束日期
            if (end > sixMonthsLater) {
                App.showTips("仅支持导出六个月内的数据", 3000);
                return;
            }
        }

        $.each(formJson, function (i, v) {
            rqData += i + "=" + v + "&";
        });
        rqData += Math.random();
        location.href = "/Deposit/ExportDepositPayRecordData?" + rqData;

    }

    return {
        init: function () {
            Initial();
            GetPayList();

        },
        GetPayList: GetPayList,
        Refunding: Refunding,
        UpdatePayStatus: UpdatePayStatus,
        LogModal: LogModal,
        SubmitPayStatus: SubmitPayStatus,
        ShowPayListExport: ShowPayListExport,
    }
}();