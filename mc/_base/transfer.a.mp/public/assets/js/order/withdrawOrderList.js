var withdrawOrderList = function () {

    var getCondition = function () {
        var postData = {
            WithdrawOrderId: $("#txtSettleOrderNo").val(),
            TransferOrderId: $("#txtTransferOrderId").val(),
            TransactionId: $("#txtTransactionId").val(),
            ChannelOrg: $("#selChannelOrg").val(),
            TransferChannel: $("#selTransferChannel").val(),
            TransferBusiness: $("#selTransferBusiness").val(),
            BusinessNode: $("#selTransferBusiness").val(),
            UserType: $("#selUserType").val(),
            //LiteUserId: $("#txtLiteUserId").val(),
            ChannelUserId: $("#txtChannelUserId").val(),
            WithdrawState: $("#selTransferState").val(),
            RealName: $("#txtRealName").val(),
            MallId: $("#mallID").val(),
            CreateUserId: $("#txtUserId").val(),
            StartCreateTime: $("#startCreateTime").val(),
            EndCreateTime: $("#endCreateTime").val(),
            //PageIndex: (pageIndex == null) ? 1 : pageIndex,
            //PageSize: App.PageSize
        };

        if ($("#selUserType").val() == 1) {
            postData.MpUserId = $("#txtUserId").val();
        }

        if ($("#selUserType").val() == 1) {
            postData.LiteUserId = $("#txtUserId").val();
        }

        return postData;
    };

    var validateConditions = function () {
        if ($.trim($("#txtUserId").val()) && $("#selUserType").val() == 0) {
            return "需要选择用户类型！";
        }
        return "";
    }


    var getList = function (pageIndex) {
        //验证condition数据
        var validateMsg = "";
        if (validateMsg = validateConditions()) {
            alert(validateMsg);
            return false;
        }

        var pageContent = $('#tbWithdrawOrderList');
        App.blockUI(pageContent, false);
        var postData = getCondition();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.PageSize = App.PageSize;
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: mpGlobalUtils.createRequestPath("/api/Withdrawal/QueryWithdrawOrders"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1 && res.d && res.d.totalCount != null && res.d.data != null && parseInt(res.d.totalCount) > 0) {
                    var strHtml = doT.template($("#withdrawOrderTemplate").html())(res.d.data);
                    $('#tbWithdrawOrderList').html(strHtml);
                }
                else {
                    $('#tbWithdrawOrderList').html('<tr><td colspan="14" style="text-align: center;">暂无数据</td></tr>');
                }
                $("#pager").mcPager({
                    pageIndex: pageIndex,
                    pageSize: App.PageSize,
                    className: "pagination",
                    totalPageCount: (res.d && res.d.totalCount)|| 0,
                    ajaxProviderFormat: "withdrawOrderList.getList({0})"
                });
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    //下载订单
    var exportOrder = function () {
        var pageContent = $('#tbWithdrawOrderList');
        App.blockUI(pageContent, false);
        var postData = getCondition();
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: mpGlobalUtils.createRequestPath("/api/Withdrawal/ExportWithdrawOrders"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m == 1) {
                    alert("稍后请去下载中心下载！");
                } else {
                    alert((res && res.e) || "系统异常请稍后再试！");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    //初始化输入框
    var initInput = function () {
        var withdrawOrderId = App.getURLParameter("WithdrawOrderId");
        $("#txtSettleOrderNo").val(withdrawOrderId);
    }

    var timer = {
        initTimer: function (inputId, startName, endName) {
            inputId = inputId || "time";
            startName = startName || "beginTime";
            endName = endName || "endTime";
            $('#' + inputId).daterangepicker({
                "timePicker": true,
                "timePicker24Hour": true,
                "autoUpdateInput": false,
                "locale": {
                    "separator": " 至 ",
                    "applyLabel": "确认",
                    "cancelLabel": "清除",
                    "format": "YYYY/MM/DD HH:mm",
                },
                "startDate": new Date().dateAdd("d", -6),
                "endDate": new Date().dateAdd("d", 1)
            }, function (start, end, label) {
                $("input[name=" + startName + "]").val(start.format('YYYY/MM/DD HH:mm'));
                $("input[name=" + endName + "]").val(end.format('YYYY/MM/DD HH:mm'));
                $("#" + inputId).val(start.format('YYYY/MM/DD HH:mm') + ' 至 ' + start.format('YYYY/MM/DD HH:mm'));
            });
            $('#' + inputId).on('apply.daterangepicker', function (ev, picker) {
                $("#" + inputId + "").val(picker.startDate.format('YYYY/MM/DD HH:mm') + ' 至 ' + picker.endDate.format('YYYY/MM/DD HH:mm'));
                $("input[name=" + startName + "]").val(picker.startDate.format('YYYY-MM-DD HH:mm'));
                $("input[name=" + endName + "]").val(picker.endDate.format('YYYY-MM-DD HH:mm'));
            });
            $("#" + inputId).on('cancel.daterangepicker', function (ev, picker) {
                $("#" + inputId).val('');
                $("input[name=" + startName + "]").val('');
                $("input[name=" + endName + "]").val('');
            });
        }
    }

    /* 初始化 */
    var handForm = function () {

        timer.initTimer("time", "startCreateTime", "endCreateTime");

        $("#btnSearch").click(function () {
            getList(1);
        });
        $(".exportOrder").click(function () {
            exportOrder();
        });

        initInput();
        $("#btnSearch").click();
    }


    return {
        init: function () {
            handForm();
        },
        getList: getList
    }
}();