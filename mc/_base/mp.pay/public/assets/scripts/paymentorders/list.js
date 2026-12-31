var List = function () {

    var getting = false;

    var inputmaskHMS = function (str) {
        if (str != undefined && str != "") {
            return str.replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0');
        } else {
            return "";
        }
    };

    var declareDTime = function () {
        var startDate = $("#startPaymentTime").val();
        var endDate = $("#endPaymentTime").val();

        if (startDate == "" || endDate == "") {
            $("#divMsg").html("订单创建时间不能为空");
            $("#divTipsForm").modal('show');
            return false;
        }
        if (endDate != "" && startDate > endDate) {
            $("#divMsg").html("创建结束时间必须大于开始时间");
            $("#divTipsForm").modal('show');
            return false;
        }
        var startDateTime = new Date(startDate);
        var endDateTime = new Date(endDate);
        var timeDiff = endDateTime.getTime() - startDateTime.getTime();
        var yearsDiff = timeDiff / (1000 * 60 * 60 * 24 * 366);
        if (yearsDiff >= 1) {
            $("#divMsg").html("查询订单创建时间间隔不能超过一年");
            $("#divTipsForm").modal('show');
            return false;
        }
        return true;
    }

    var getlist = function (pageIndex) {
        if (getting)
            return;
        getting = true;
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            getLastestStatisticsAmount();

            var postData = {
                searchModel: {
                    MallID: $("#mallID").val(),
                    ID: $("#txt_Id").val(),
                    OrderNo: $("#txt_orderNo").val(),
                    PayState: $("#sel_PayState").val(),
                    Channel: $("#sel_PayChannel").val(),
                    PayTarget: $("#sel_PayTarget").val(),
                    TransactionId: $("#txt_Transactionid").val(),
                    StartPaymentTime: $("#startPaymentTime").val(),
                    EndPaymentTime: $("#endPaymentTime").val(),
                    CombineOrderId: $("#txt_CombineOrderId").val(),
                    StartPaymentTime2: $("#startPaymentTime2").val(),
                    EndPaymentTime2: $("#endPaymentTime2").val(),
                    Payee: $.trim($("#txt_Payee").val()),
                    PayeeAccount: $.trim($("#txt_PayeeAccount").val()),
                },
                jsFunc: "List.getlist",
                pageIndex: (pageIndex == null) ? 1 : pageIndex,
                pageSize: App.PageSize
            }

            $.ajax({
                type: "POST",
                contentType: "application/json;charset=UTF-8",
                data: JSON.stringify(postData),
                url: mpGlobalUtils.createRequestPath("/PaymentOrders/ListView"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res && res.m === 1) {
                        var data = {
                            dataList: res.d.List || res.d.list || []
                        };
                        mpGlobalUtils.renderNjkTemplate({
                            containerId: 'divList',
                            templateId: 'b-template',
                            data: data
                        });
                        $("#pager").mcPager({
                            pageIndex: pageIndex,
                            pageSize: App.PageSize,
                            totalPageCount: res.d.TotalCount || res.d.totalCount || 0,
                            className: "pagination",
                            ajaxProviderFormat: "List.getlist({0})"
                        });
                        fixedTableColumn('', '', 1);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                    getting = false;
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    getting = false;
                }
            });
        }
        else {
            getting = false;
        }
    }


    function number_format(number, decimals, dec_point, thousands_sep) {
        number = (number + '').replace(/[^0-9+-Ee.]/g, '');
        var n = !isFinite(+number) ? 0 : +number,
            prec = !isFinite(+decimals) ? 2 : Math.abs(decimals),
            sep = (typeof thousands_sep === 'undefined') ? ',' : thousands_sep,
            dec = (typeof dec_point === 'undefined') ? '.' : dec_point,
            s = '',
            toFixedFix = function (n, prec) {
                var k = Math.pow(10, prec);
                return '' + Math.round(n * k) / k;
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


    function getLastestStatisticsAmount() {

        $("#divOrderStatisticsAmount").html("支付成功金额合计：计算中...");

        var postData = {
            MallID: $("#mallID").val(),
            ID: $("#txt_Id").val(),
            OrderNo: $("#txt_orderNo").val(),
            PayState: $("#sel_PayState").val(),
            Channel: $("#sel_PayChannel").val(),
            PayTarget: $("#sel_PayTarget").val(),
            TransactionId: $("#txt_Transactionid").val(),
            StartPaymentTime: $("#startPaymentTime").val(),
            EndPaymentTime: $("#endPaymentTime").val(),
            CombineOrderId: $("#txt_CombineOrderId").val(),
            StartPaymentTime2: $("#startPaymentTime2").val(),
            EndPaymentTime2: $("#endPaymentTime2").val(),
            Payee: $.trim($("#txt_Payee").val()),
            PayeeAccount: $.trim($("#txt_PayeeAccount").val()),
            };

        $.ajax({
            data: JSON.stringify(postData),
            type: "POST",
            contentType: "application/json;charset=UTF-8",
            url: mpGlobalUtils.createRequestPath("/api/PaymentOrderApi/GetOrderStatisticsAmount"),
            success: function (res) {
                if (res.Code == 1 && res.Data != null) {

                    if (res.Data.Amount && parseFloat(res.Data.Amount) > 0) {
                        var amount = number_format(res.Data.Amount, 2);

                        $("#divOrderStatisticsAmount").html("支付成功金额合计：" + amount + " 元");
                    }
                    else {
                        $("#divOrderStatisticsAmount").html("支付成功金额合计：0.00 元");
                    }
                }
                else {
                    $("#divOrderStatisticsAmount").html("");
                }
            },
            error: function (res) {
                App.showTips(res.Message);
            },
            complete: function (res) {
            }
        });
    }



    var dataExport = function () {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            var postData = {
                searchModel: {
                    MallID: $("#mallID").val(),
                    ID: $("#txt_Id").val(),
                    OrderNo: $("#txt_orderNo").val(),
                    PayState: $("#sel_PayState").val(),
                    Channel: $("#sel_PayChannel").val(),
                    PayTarget: $("#sel_PayTarget").val(),
                    TransactionId: $("#txt_Transactionid").val(),
                    StartPaymentTime: $("#startPaymentTime").val(),
                    EndPaymentTime: $("#endPaymentTime").val(),
                    CombineOrderId: $("#txt_CombineOrderId").val(),
                    StartPaymentTime2: $("#startPaymentTime2").val(),
                    EndPaymentTime2: $("#endPaymentTime2").val(),
                    Payee: $.trim($("#txt_Payee").val()),
                    PayeeAccount: $.trim($("#txt_PayeeAccount").val())
                }
            }

            $.ajax({
                type: "POST",
                contentType: "application/json;charset=UTF-8",
                data: JSON.stringify(postData),
                url: mpGlobalUtils.createRequestPath("/PaymentOrders/PayMentOrdersExport"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#divMsg").html(res.d.mess);
                    $("#divTipsForm").modal('show');
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                }
            });
        }
    }

    var timer = {
        initTimer: function (inputId, startName, endName, isNeedClear, cancelLabel) {
            inputId = inputId || "time";
            startName = startName || "beginTime";
            endName = endName || "endTime";
            cancelLabel = cancelLabel || "清除";

            var initStartDate = new Date().dateAdd("d", -6);
            var initEndDate = new Date().dateAdd("d", 1);
            $('#' + inputId).daterangepicker({
                "timePicker": true,
                "timePicker24Hour": true,
                "autoUpdateInput": false,
                "locale": {
                    "separator": " 至 ",
                    "applyLabel": "确认",
                    "cancelLabel": cancelLabel,
                    "format": "YYYY-MM-DD HH:mm:ss",
                },
                "startDate": initStartDate,
                "endDate": initEndDate
            }, function (start, end, label) {
                $("input[name=" + startName + "]").val(start.format('YYYY-MM-DD HH:mm:ss'));
                $("input[name=" + endName + "]").val(end.format('YYYY-MM-DD HH:mm:ss'));
                $("#" + inputId).val(start.format('YYYY-MM-DD HH:mm:ss') + ' 至 ' + end.format('YYYY-MM-DD HH:mm:ss'));
            });
            $('#' + inputId).on('apply.daterangepicker', function (ev, picker) {
                $("#" + inputId + "").val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' 至 ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
                $("input[name=" + startName + "]").val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
                $("input[name=" + endName + "]").val(picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            });
            $("#" + inputId).on('cancel.daterangepicker', function (ev, picker) {
                if (isNeedClear) {
                    $("#" + inputId).val('');
                    $("input[name=" + startName + "]").val('');
                    $("input[name=" + endName + "]").val('');
                }
                else {
                    $("input[name=" + startName + "]").val(initStartDate.Format('yyyy-MM-dd hh:mm:ss'));
                    $("input[name=" + endName + "]").val(initEndDate.Format('yyyy-MM-dd hh:mm:ss'));
                    $("#" + inputId).val(initStartDate.Format('yyyy-MM-dd hh:mm:ss') + " 至 " + initEndDate.Format('yyyy-MM-dd hh:mm:ss'));
                }
            });
        }
    }

    var handForm = function () {
        Inputmask("hh:mm:ss").mask($(".inputmask"));
        timer.initTimer("time", "startPaymentTime", "endPaymentTime", false, "重置");
        timer.initTimer("paytime", "startPaymentTime2", "endPaymentTime2", true, "清除");
        $('.date-picker').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd'
        });
        $("#btnSearch").click(function () {
            getlist();
        });

        $("#btnExport").click(function () {
            dataExport();
        });
        $("#clearTime").click(function () {
            $("#endPaymentTime").val('');
            $("#startPaymentTime").val('');
        });

        getlist();
        $(document).delegate("label[name=check]", 'click', function () {
            var id = $(this).data("id");
            $.ajax({
                url: mpGlobalUtils.createRequestPath('/PaymentOrders/Check'),
                data: {
                    id: id,
                },
                type: 'POST',
                success: function (res) {
                    var data = {
                        title: '支付单查看详细',
                        entity: res.d.Entity || {},
                        payChannelName: res.d.PayChannelName || {},
                        appAccountName: res.d.AppAccount? res.d.AppAccount.Name : {},
                    };
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'modelDetail',
                        templateId: 'c-template',
                        data: data
                    });
                    $("#myModal").modal('show');
                },
                error: function () {
                    $("#divMsg").html("获取数据失败");
                    $("#divTipsForm").modal('show');
                }
            });
        });

        $(document).delegate("label[name=goSubsidy]", 'click', function () {
            var id = $(this).data("id");
            location.href = mpGlobalUtils.createPageRoutePath("/SubsidyOrder/List?mallID=" + $("#mallID").val() + "&groupID=3&payOrderId=" + id);
        });

        $(document).delegate("label[name=goCombineOrder]", 'click', function () {
            var id = $(this).data("id");
            location.href = mpGlobalUtils.createPageRoutePath("/PaymentOrders/CombineOrderList?mallID=" + $("#mallID").val() + "&groupID=3&combineOrderId=" + id);
        });
        $(document).delegate("label[name=goSubOrder]", 'click', function () {
            var id = $(this).data("id");
            location.href = mpGlobalUtils.createPageRoutePath("/PaymentOrders/SubOrderList?mallID=" + $("#mallID").val() + "&groupID=3&payOrderId=" + id);
        });
        $(document).delegate("label[name=goRefund]", 'click', function () {
            var id = $(this).data("id");
            location.href = mpGlobalUtils.createPageRoutePath("/RefundOrder/List?mallID=" + $("#mallID").val() + "&groupID=3&payOrderId=" + id);
        });
        $(document).delegate("label[name=goShareOrder]", 'click', function () {
            var id = $(this).data("id");
            location.href = mpGlobalUtils.createPageRoutePath("/ShareOrder/List?mallID=" + $("#mallID").val() + "&groupID=3&payOrderId=" + id);
        });

        $(document).delegate(".btnGoodsDetail", 'click', function () {
            var detail = $(this).attr("data-detail");
            if (detail != "") {
                try {
                    var goodsDesc = JSON.parse(detail);
                    var showText = "";
                    for (var item in goodsDesc) {
                        var key = item;
                        var value = goodsDesc[item];
                        if (item == "count") {
                            key = "数量";
                            value = "X" + value;
                        }
                        else if (item == "unitprice") {
                            key = "单价";
                            value = "￥" + value;
                        }
                        showText += key + ":" + value + ";";
                    }

                    $("#txtGoodsDetail").html(showText)
                    $("#divGoodsDetail").modal("show");
                } catch (ex) { }
            }
        });
    }

    var initPageData = function () {
        var orderNo = $.trim(App.getURLParameter("orderNo"));
        if (orderNo) {
            $("#txt_orderNo").val(orderNo);
        }
    }

    return {
        init: function () {
            initPageData();
            handForm();
            window.inputmaskHMS = inputmaskHMS;

        },
        getlist: getlist
    }

}();
