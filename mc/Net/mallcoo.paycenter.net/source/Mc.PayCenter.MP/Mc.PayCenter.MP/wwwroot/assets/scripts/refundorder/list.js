var List = function () {

    var getting = false;
    var _pageIndex = 0;
    //查询
    var getlist = function (pageIndex) {
        if (getting)
            return;
        getting = true;
        _pageIndex = pageIndex;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        getLastestStatisticsAmount();

        var postData = {
            refundModel: {
                MallID: $("#mallID").val(),
                ID: $("#txt_Id").val(),
                RefundNo: $("#txt_refundNo").val(),
                OrderNo: $("#txt_orderNo").val(),
                PayOrderId: $("#txt_PayOrderId").val(),
                RefundState: $("#sel_RefundState").val(),
                Channel: $("#sel_Channel").val(),
                RefundType: $("#sel_RefundType").val(),
                PayTarget: $("#sel_PayTarget").val(),
                RefundTransaction: $("#txt_Transaction").val(),
                StartCreateTime: $("#startCreateTime").val(),
                EndCreateTime: $("#endCreateTime").val()
            },
            jsFunc: "List.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/RefundOrder/ListView",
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
                getting = false;
                //alert("获取列表失败");
            }
        });
    }


    //获取统计金额
    function getLastestStatisticsAmount() {

        $("#divRefundOrderStatisticsAmount").html("退款成功金额合计：计算中...");

        var postData = {
            MallID: $("#mallID").val(),
            ID: $("#txt_Id").val(),
            RefundNo: $("#txt_refundNo").val(),
            OrderNo: $("#txt_orderNo").val(),
            PayOrderId: $("#txt_PayOrderId").val(),
            RefundState: $("#sel_RefundState").val(),
            Channel: $("#sel_Channel").val(),
            RefundType: $("#sel_RefundType").val(),
            PayTarget: $("#sel_PayTarget").val(),
            RefundTransaction: $("#txt_Transaction").val(),
            StartCreateTime: $("#startCreateTime").val(),
            EndCreateTime: $("#endCreateTime").val()
        };

        $.ajax({
            data: postData,
            type: "POST",
            url: "/api/PaymentOrderApi/GetRefundOrderStatisticsAmount",
            success: function (res) {
                if (res.Code == 1 && res.Data != null) {

                    if (res.Data.Amount && parseFloat(res.Data.Amount) > 0) {
                        var amount = number_format(res.Data.Amount, 2);

                        $("#divRefundOrderStatisticsAmount").html("退款成功金额合计：" + amount + " 元");
                    }
                    else {
                        $("#divRefundOrderStatisticsAmount").html("退款成功金额合计：0.00 元");
                    }
                }
                else {
                    $("#divRefundOrderStatisticsAmount").html("");
                }
            },
            error: function (res) {
                App.showTips(res.e);
            },
            complete: function (res) {
            }
        });
    }

    //数据处理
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



    //导出
    var dataExport = function () {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            refundModel: {
                MallID: $("#mallID").val(),
                ID: $("#txt_Id").val(),
                RefundNo: $("#txt_refundNo").val(),
                OrderNo: $("#txt_orderNo").val(),
                PayOrderId: $("#txt_PayOrderId").val(),
                RefundState: $("#sel_RefundState").val(),
                Channel: $("#sel_Channel").val(),
                RefundType: $("#sel_RefundType").val(),
                PayTarget: $("#sel_PayTarget").val(),
                RefundTransaction: $("#txt_Transaction").val(),
                StartCreateTime: $("#startCreateTime").val(),
                EndCreateTime: $("#endCreateTime").val()
            }
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/RefundOrder/RefundOrdersExport",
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


    //初始化
    var handForm = function () {

        timer.initTimer("createtime", "startCreateTime", "endCreateTime");

        $("#btnSearch").click(function () {
            getlist();
        })

        //导出数据
        $("#btnExport").click(function () {
            dataExport();
        });

        //设置基本值
        getParamsFromUrl();

        getlist();
        $(document).delegate("label[name=check]", 'click', function () {
            var id = $(this).data("id");
            $.ajax({
                url: '/refundorder/Check/' + id,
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

        $(document).delegate("label[name=retrySubsidyReturn]", 'click', function () {
            if (confirm("请先确认商户金额足够，需要进行补差重试吗？")) {
                var id = $(this).data("id");
                $.ajax({
                    url: '/refundorder/RertySubsidyReturn/',
                    data: { subsidyReturnOrderId: id },
                    type: 'POST',
                    success: function (res) {
                        if (res.Code == 1) {
                            $("#divMsg").html("重试补差成功");
                            getlist(_pageIndex);
                            return;
                        } else {
                            $("#divMsg").html("重试补差失败");
                        }
                    },
                    error: function () {
                        $("#divMsg").html("获取数据失败");
                        $("#divTipsForm").modal('show');
                    }
                });
            }
        });
    }

    //从url上面读取值，写入文本框
    function getParamsFromUrl() {
        $("#txt_PayOrderId").val(App.getURLParameter("payOrderId"));
    }

    //选择退款详情
    function CheckRefundDetail(item, index) {
        $(item).parent().removeClass("active").addClass("active").siblings().removeClass("active");
        if (index == 0) {
            $("#divRefundDetail").show();
            $("#divSubsidyRefundDetail").hide();
        } else {
            $("#divRefundDetail").hide();
            $("#divSubsidyRefundDetail").show();
        }
    }

    return {
        init: function () {
            handForm();
        },
        getlist: getlist,
        CheckRefundDetail: CheckRefundDetail
    }
}();