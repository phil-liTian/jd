var transferOrderList = function () {

    var getCondition = function () {
        var postData = {
            OrderNo: $("#txtOrderNo").val(),
            TransferOrderID: $("#txtTransferOrderID").val(),
            ChannelOrg: $("#selChannelOrg").val(),
            TransferChannel: $("#selTransferChannel").val(),
            SystemTransferBusiness: $("#selTransferBusiness").val(),
            SystemBusinessNode: $("#selBusinessNode").val(),
            UserType: $("#selUserType").val(),
            //MpUserId: $("#txtLiteUserId").val(),
            ChannelUserId: $("#txtChannelUserId").val(),
            WithDrawalId: $("#txtSettleOrderId").val(),
            TransferOrderState: $("#selTransferState").val(),
            MallId: $("#mallID").val(),
            TempWithOrderId: $("#hidTempWithOrderId").val(),
            StartCreateTime: $("#startCreateTime").val(),
            EndCreateTime: $("#endCreateTime").val(),
            //PageIndex: (pageIndex == null) ? 1 : pageIndex,
            //PageSize: App.PageSize


        };
        if ($("#selUserType").val() == 1) {
            postData.MpUserId = $("#txtUserId").val();
        }

        if ($("#selUserType").val() == 2) {
            postData.LiteUserId = $("#txtUserId").val();
        }

        return postData;
    }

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

        var pageContent = $('#tbTransferOrderList');
        App.blockUI(pageContent, false);
        var postData = getCondition();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.PageSize = App.PageSize;
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: mpGlobalUtils.createRequestPath("/api/Transfer/QueryTransferOrders"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.m === 1 && res.d && res.d.totalCount != null && res.d.data != null && parseInt(res.d.TotalCount) > 0) {
                    var strHtml = doT.template($("#transferOrderTemplate").html())(res.d.data);
                    $('#tbTransferOrderList').html(strHtml);
                }
                else {
                    $('#tbTransferOrderList').html('<tr><td colspan="14" style="text-align: center;">暂无数据</td></tr>');
                }
                $("#pager").mcPager({
                    pageIndex: pageIndex,
                    pageSize: 10,
                    className: "pagination",
                    totalPageCount: (res.d && res.d.totalCount) || 0,
                    ajaxProviderFormat: "transferOrderList.getList({0})"
                });
            },
            error: function (res) {

            }
        });

        getLastestTotalAmount();
    }

    //下载订单
    var exportOrder = function () {
        var pageContent = $('#tbTransferOrderList');
        App.blockUI(pageContent, false);
        var postData = getCondition();
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: mpGlobalUtils.createRequestPath("/api/Transfer/ExportTransferOrders"),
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

    //获取资金池余额
    function getLastestTotalAmount() {

        var postData = {
            MallId: $("#mallID").val(),
            pageSize: 1,
            pageIndex: 10,
        };

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: mpGlobalUtils.createRequestPath("/api/Transfer/GetCashPoolMoney"),
            success: function (res) {
                if (res.m == 1 && res.d != null && res.d.length > 0) {
                    var data = res.d;
                    var dataArray = [];
                    for (var j in data) {
                        if (data[j].DataSources.length > 0) {
                            var amount = number_format(Math.round(data[j].AvailableMoney) / 100.0, 2);
                            var cashInfo = {};
                            var wxIndex = $.inArray(3, data[j].DataSources);
                            if (wxIndex >= 0) {
                                cashInfo.CashPoolDesc = "向店员（猫管家）付款余额：" + amount + "元";
                                dataArray.push(cashInfo);
                            }
                            else {
                                var clientIndex = $.inArray(4, data[j].DataSources);
                                if (clientIndex >= 0) {
                                    cashInfo.CashPoolDesc = "向用户付款余额：" + amount + "元";
                                    dataArray.push(cashInfo);
                                }
                            }
                        }
                    }                    
                    var strHtml = doT.template($("#cashPoolTemplate").html())(dataArray);
                    $('#divCashPool').html(strHtml);
                } else {
                    $("#divCashPool").html("");
                }
            },
            error: function (res) {
                //App.showTips(res.e);
            },
            complete: function (res) {
            }
        });
    }

    //数值转换
    function number_format(number, decimals, dec_point, thousands_sep) {
        number = (number + '').replace(/[^0-9+-Ee.]/g, '');
        var n = !isFinite(+number) ? 0 : +number,
            prec = !isFinite(+decimals) ? 2 : Math.abs(decimals),
            sep = (typeof thousands_sep === 'undefined') ? ',' : thousands_sep,
            dec = (typeof dec_point === 'undefined') ? '.' : dec_point,
            s = '',
            toFixedFix = function (n, prec) {
                var k = Math.pow(10, prec);
                return '' + Math.ceil(n * k) / k;
            };

        s = (prec ? toFixedFix(n, prec) : '' + Math.round(n)).split('.');
        var re = /(-?\d+)(\d{3})/;
        while (re.test(s[0])) {
            s[0] = s[0].replace(re, "$1" + sep + "$2");
        }

        if ((s[1] || '').length < prec) {
            s[1] = s[1] || '';
            s[1] += new Array(prec - s[1].length + 1).join('0');
        }
        return s.join(dec);
    }


    //初始化输入框
    var initInput = function () {
        var tranferOrderId = App.getURLParameter("TranferOrderId");
        $("#txtTransferOrderID").val(tranferOrderId);

        var withdrawOrderId = App.getURLParameter("WithdrawOrderId");
        $("#txtSettleOrderId").val(withdrawOrderId);

        var tempWithOrderId = App.getURLParameter("TempWithOrderId");
        $("#hidTempWithOrderId").val(tempWithOrderId);

    }

    var tempConditionUsed = false;

    //初始化数据
    var initData = function () {
        $.ajax({
            type: "POST",
            url: mpGlobalUtils.createRequestPath("/api/Common/GetSystemTransferBusinesses"),
            success: function (res) {
                //App.unblockUI(pageContent);
                if (res && res.m == 1) {
                    var strHtml = doT.template($("#transferBusinessListTemplate").html())(res.d);
                    $('#selTransferBusiness').html(strHtml);
                } else {
                    alert((res && res.e) || "系统异常请稍后再试！");
                }
            },
            error: function (res) {
                //App.unblockUI(pageContent);
            }
        });

        $.ajax({
            type: "POST",
            url: mpGlobalUtils.createRequestPath("/api/Common/GetSystemBusinessNodes"),
            success: function (res) {
                //App.unblockUI(pageContent);
                if (res && res.m == 1) {
                    var strHtml = doT.template($("#businessNodeListTemplate").html())(res.d);
                    $('#selBusinessNode').html(strHtml);
                } else {
                    alert((res && res.e) || "系统异常请稍后再试！");
                }
            },
            error: function (res) {
                //App.unblockUI(pageContent);
            }
        });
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
            if (tempConditionUsed) {
                $("#hidTempWithOrderId").val("");
            }
            tempConditionUsed = true;
            getList(1);
        });

        $(".exportOrder").click(function () {
            exportOrder();
        });

        //初始化输入框
        initInput();

        $("#btnSearch").click();
    }

    return {
        init: function () {
            initData();
            handForm();
        },
        getList: getList
    }
}();