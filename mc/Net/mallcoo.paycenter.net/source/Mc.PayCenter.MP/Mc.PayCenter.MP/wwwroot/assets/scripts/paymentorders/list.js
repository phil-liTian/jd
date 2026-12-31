var List = function () {

    var getting = false;
    /*将Inputmask的时分秒字符（hh:mm:ss）替换为0*/
    var inputmaskHMS = function (str) {
        if (str != undefined && str != "") {
            return str.replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0');
        } else {
            return "";
        }
    };

    ///判断时间是否在正确区间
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
        // 计算时间差（以毫秒为单位）
        var timeDiff = endDateTime.getTime() - startDateTime.getTime();
        // 将时间差转换为天数
        var daysDiff = timeDiff / (1000 * 60 * 60 * 24);
        if (daysDiff > 92) {
            $("#divMsg").html("查询订单创建时间间隔不能超过3个月");
            $("#divTipsForm").modal('show');
            return false;
        }
        return true;
    }

    //查询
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
                    StartPaymentTime: $("#startPaymentTime").val(),// == "" ? "" : $("#startPaymentTime").val() + " " + $("#startPaymentTime_HH").val(),
                    EndPaymentTime: $("#endPaymentTime").val(),// == "" ? "" : $("#endPaymentTime").val() + " " + $("#endPaymentTime_HH").val()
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
                data: postData,
                url: "/PaymentOrders/ListView",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        $('#divList').html(res);
                        fixedTableColumn('', '', 1);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                    getting = false;
                },
                error: function (res) {
                    //alert("获取列表失败");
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


    //获取统计金额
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
            data: postData,
            type: "POST",
            url: "/api/PaymentOrderApi/GetOrderStatisticsAmount",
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
                App.showTips(res.e);
            },
            complete: function (res) {
            }
        });
    }



    //导出
    var dataExport = function () {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            debugger;
            var postData = {
                searchModel: {
                    MallID: $("#mallID").val(),
                    ID: $("#txt_Id").val(),
                    OrderNo: $("#txt_orderNo").val(),
                    PayState: $("#sel_PayState").val(),
                    Channel: $("#sel_PayChannel").val(),
                    PayTarget: $("#sel_PayTarget").val(),
                    TransactionId: $("#txt_Transactionid").val(),
                    StartPaymentTime: $("#startPaymentTime").val(),//== "" ? "" : $("#startPaymentTime").val() + " " + $("#startPaymentTime_HH").val(),
                    EndPaymentTime: $("#endPaymentTime").val(),// == "" ? "" : $("#endPaymentTime").val() + " " + $("#endPaymentTime_HH").val()
                    CombineOrderId: $("#txt_CombineOrderId").val(),
                    StartPaymentTime2: $("#startPaymentTime2").val(),
                    EndPaymentTime2: $("#endPaymentTime2").val(),
                    Payee: $.trim($("#txt_Payee").val()),
                    PayeeAccount: $.trim($("#txt_PayeeAccount").val())
                }
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: "/PaymentOrders/PayMentOrdersExport",
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#divMsg").html(res.mess);
                    $("#divTipsForm").modal('show');
                },
                error: function (res) {
                    //alert("获取列表失败");
                }
            });
        }
    }

    var timer = {
        initTimer: function (inputId, startName, endName,isNeedClear, cancelLabel) {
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
                    "format": "YYYY/MM/DD HH:mm",
                },
                "startDate": initStartDate,
                "endDate": initEndDate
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
                if (isNeedClear) {
                    $("#" + inputId).val('');
                    $("input[name=" + startName + "]").val('');
                    $("input[name=" + endName + "]").val('');
                }
                else {
                    $("input[name=" + startName + "]").val(initStartDate.Format('yyyy/MM/dd hh:mm'));
                    $("input[name=" + endName + "]").val(initEndDate.Format('yyyy/MM/dd hh:mm'));
                    $("#" + inputId).val(initStartDate.Format('yyyy/MM/dd hh:mm') + " 至 " + initEndDate.Format('yyyy/MM/dd hh:mm'));
                }
            });
        }
    }

    //初始化
    var handForm = function () {
        Inputmask("hh:mm:ss").mask($(".inputmask"));
        timer.initTimer("time", "startPaymentTime", "endPaymentTime", false, "重置");
        timer.initTimer("paytime", "startPaymentTime2", "endPaymentTime2", true, "清除");
        //初始日期
        $('.date-picker').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd'
        });
        //var date = new Date();
        //$("#endPaymentTime").val(date.Format('yyyy-MM-dd hh:mm'));
        //查询
        $("#btnSearch").click(function () {
            getlist();
        });

        //导出数据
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
                url: '/PaymentOrders/Check/' + id,
                type: 'get',
                success: function (res) {
                    $("#modelDetail").html(res);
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
            location.href = "/SubsidyOrder/List/?mallID=" + $("#mallID").val() + "&groupID=3&payOrderId=" + id;
        });

        $(document).delegate("label[name=goCombineOrder]", 'click', function () {
            var id = $(this).data("id");
            location.href = "/PaymentOrders/CombineOrderList/?mallID=" + $("#mallID").val() + "&groupID=3&combineOrderId=" + id;
        });
        $(document).delegate("label[name=goSubOrder]", 'click', function () {
            var id = $(this).data("id");
            location.href = "/PaymentOrders/SubOrderList/?mallID=" + $("#mallID").val() + "&groupID=3&payOrderId=" + id;
        });
        $(document).delegate("label[name=goRefund]", 'click', function () {
            var id = $(this).data("id");
            location.href = "/RefundOrder/List/?mallID=" + $("#mallID").val() + "&groupID=3&payOrderId=" + id;
        });
        //分帐单
        $(document).delegate("label[name=goShareOrder]", 'click', function () {
            var id = $(this).data("id");
            location.href = "/ShareOrder/List/?mallID=" + $("#mallID").val() + "&groupID=3&payOrderId=" + id;
        });

        //商品详情
        $(".btnGoodsDetail").live("click", function () {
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

    //初始化页面的基本数据
    var initPageData = function () {
        //订单号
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