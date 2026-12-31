var MemberList = function () {
    var userCardNo = "";
    var Initial = function () {

        $('[data-toggle="tooltip"]').tooltip();

        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            clearBtn: true,
            language: 'cn'
        });

    };

    var GetMemberList = function (pageIndex) {
        var pageContent = $('#divList');

        if (parseInt($("#MoneyStart").val()) > parseInt($("#MoneyEnd").val())) {
            App.showTips('充值金额填写有误，请重试！');
            return false;
        }

        App.blockUI(pageContent, false);

        var postData = {
            MallID: $("#MallID").val(),
            CardNo: $("#CardNo").val(),
            CardTimeStart: $("#CardTimeStart").val(),
            CardTimeEnd: $("#CardTimeEnd").val(),
            Mobile: $("#Mobile").val(),
            MoneyStart: $("#MoneyStart").val(),
            MoneyEnd: $("#MoneyEnd").val(),
            HadChild: $("#HadChild").val(),
            jsFunc: "MemberList.GetMemberList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Deposit/MemberListView?groupID=" + App.getQueryStringByName('groupID'),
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

    var ShowRecordModel = function (uid) {
        userCardNo = uid;
        $("#myModalLabel").text('用户 ' + uid + ' 消费记录列表');
        GetExpenseList();
        $("#recordModel").modal('show');
    };

    var GetExpenseList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            MallID: $("#MallID").val(),
            CardNo: userCardNo,
            jsFunc: "MemberList.GetExpenseList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Deposit/ExpenseListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#recordList').html(res);

                } else {
                    $('#recordList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

            }
        });


    };

    var RefreshBalance = function (cardno, event) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        console.log(event);
        $.ajax({
            type: "POST",
            data: {
                MallID: $("#MallID").val(),
                CardNo: cardno,
            },
            async: false,
            url: $Custom_API_Address + "Deposit/GetDepositAomunt",
            success: function (res) {
                App.unblockUI(pageContent);
                $(event).prev().text(res.d.toFixed(2));
                App.showTips('操作成功');
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    //导出
    var ShowExport = function () {

        var rqData = "";
        var formJson = $('#formSearch').serializeObject();

        if (formJson.CardTimeStart && formJson.CardTimeEnd) {
            var start = new Date(Date.parse(formJson.CardTimeStart));
            var end = new Date(Date.parse(formJson.CardTimeEnd));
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
        location.href = "/Deposit/ExportDepositMemberRecordData?" + rqData;
    }

    return {
        init: function () {
            Initial();
            GetMemberList();
        },
        GetMemberList: GetMemberList,
        ShowRecordModel: ShowRecordModel,
        RefreshBalance: RefreshBalance,
        ShowExport: ShowExport,
        GetExpenseList: GetExpenseList,

    }
}();