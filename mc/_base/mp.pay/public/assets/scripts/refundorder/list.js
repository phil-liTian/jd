var List = function () {

    var getting = false;
    var _pageIndex = 0;

    var getlist = function (pageIndex) {
        if (getting)
            return;
        getting = true;
        _pageIndex = (pageIndex == null) ? 1 : pageIndex;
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
                RefundType: $("#sel_RefundType").val() || 0,
                PayTarget: $("#sel_PayTarget").val(),
                RefundTransaction: $("#txt_Transaction").val(),
                StartCreateTime: $("#startCreateTime").val(),
                EndCreateTime: $("#endCreateTime").val()
            },
            jsFunc: "List.getlist",
            pageIndex: _pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            contentType: "application/json;charset=UTF-8",
            data: JSON.stringify(postData),
            url: mpGlobalUtils.createRequestPath("/RefundOrder/ListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    var list = res.d && res.d.List ? res.d.List : [];

                    var subsidyMap = {};
                    (res.d.SubsidyReturnOrderList || []).forEach(function (s) { subsidyMap[s.RefundOrderId] = s; });

                    var channelMap = window.channelMap || {};
                    var appMap = window.appMap || {};

                    list.forEach(function (item) {
                        item.PayChannelName = channelMap[item.Channel] || '';
                        item.AppAccountName = appMap[item.PayTarget] || '';
                        var subsidy = subsidyMap[item.Id] || null;
                        item.SubsidyReturnStatus = subsidy ? subsidy.subsidyReturnStatus : '';
                        item.SubsidyReturnAmount = subsidy && subsidy.ReturnAmount ? subsidy.ReturnAmount : '';
                        item.SubsidyReturnOrderId = subsidy ? subsidy.ID : '';
                        item.ShowRetrySubsidyReturn = subsidy && subsidy.subsidyReturnStatus === 'Fail';
                    });

                    var data = { dataList: list };
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: data
                    });
                    $("#pager").mcPager({
                        pageIndex: _pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.d && res.d.TotalCount ? res.d.TotalCount : 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.getlist({0})"
                    });
                    fixedTableColumn('', '', 1);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                $('#divList').html("暂无数据");
            },
            complete: function () {
                getting = false;
            }
        });
    }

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
            RefundType: $("#sel_RefundType").val() || 0,
            PayTarget: $("#sel_PayTarget").val(),
            RefundTransaction: $("#txt_Transaction").val(),
            StartCreateTime: $("#startCreateTime").val(),
            EndCreateTime: $("#endCreateTime").val()
        };

        $.ajax({
            data: JSON.stringify(postData),
            type: "POST",
            contentType: "application/json;charset=UTF-8",
            url: mpGlobalUtils.createRequestPath("/api/PaymentOrderApi/GetRefundOrderStatisticsAmount"),
            success: function (res) {
                if (res.Code == 1 && res.Data != null) {
                    if (res.Data.Amount && parseFloat(res.Data.Amount) > 0) {
                        var amount = number_format(res.Data.Amount, 2);
                        $("#divRefundOrderStatisticsAmount").html("退款成功金额合计：" + amount + " 元");
                    } else {
                        $("#divRefundOrderStatisticsAmount").html("退款成功金额合计：0.00 元");
                    }
                } else {
                    $("#divRefundOrderStatisticsAmount").html("");
                }
            },
            error: function (res) {
                App.showTips(res.Message);
            }
        });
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
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: mpGlobalUtils.createRequestPath("/RefundOrder/RefundOrdersExport"),
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.d.mess);
                $("#divTipsForm").modal('show');
            },
            error: function () {
                App.unblockUI(pageContent);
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
                    "format": "YYYY-MM-DD HH:mm:ss"
                },
                "startDate": new Date().dateAdd("d", -6),
                "endDate": new Date().dateAdd("d", 1)
            }, function (start, end, label) {
                $("input[name=" + startName + "]").val(start.format('YYYY-MM-DD HH:mm:ss'));
                $("input[name=" + endName + "]").val(end.format('YYYY-MM-DD HH:mm:ss'));
                $("#" + inputId).val(start.format('YYYY-MM-DD HH:mm:ss') + ' 至 ' + end.format('YYYY-MM-DD HH:mm:ss'));
            });
            $('#' + inputId).on('apply.daterangepicker', function (ev, picker) {
                $("#" + inputId).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' 至 ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
                $("input[name=" + startName + "]").val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
                $("input[name=" + endName + "]").val(picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            });
            $("#" + inputId).on('cancel.daterangepicker', function (ev, picker) {
                $("#" + inputId).val('');
                $("input[name=" + startName + "]").val('');
                $("input[name=" + endName + "]").val('');
            });
        }
    }

    var handForm = function () {
        timer.initTimer("createtime", "startCreateTime", "endCreateTime");

        $("#btnSearch").click(function () {
            getlist();
        });

        $("#btnExport").click(function () {
            dataExport();
        });

        getParamsFromUrl();
        getlist();

        $(document).delegate("label[name=check]", 'click', function () {
            var id = $(this).data("id");
            $.ajax({
                url: mpGlobalUtils.createRequestPath('/RefundOrder/Check'),
                data:{id},
                type: 'GET',
                success: function (res) {
                    if (res && res.m === 1 && res.d) {
                        var resData = res.d;
                        var entity = resData.Entity || {};
                        entity.PayChannelName = res.d.PayChannelName;
                        entity.AppAccountName = res.d.AppAccount.Name;
                        var subsidyReturnOrder = resData.SubsidyReturnOrder || {};
                        var subsidyOrder = resData.SubsidyOrder || {};

                        var hasSubsidyReturn = subsidyReturnOrder.ID
                            && resData.RefundOrderExtend
                            && resData.RefundOrderExtend.SubsidyReturnData
                            && resData.RefundOrderExtend.SubsidyReturnData.SubsidyReturnAmount > 0;

                        var data = {
                            entity: entity,
                            subsidyReturnOrder: subsidyReturnOrder,
                            subsidyOrder: subsidyOrder,
                            hasSubsidyReturn: hasSubsidyReturn
                        };

                        mpGlobalUtils.renderNjkTemplate({
                            containerId: 'modelDetail',
                            templateId: 'c-template',
                            data: data
                        });
                    }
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
                    url: mpGlobalUtils.createRequestPath('/RefundOrder/RertySubsidyReturn'),
                    data: JSON.stringify({ subsidyReturnOrderId: id }),
                    type: 'POST',
                    contentType: "application/json;charset=UTF-8",
                    success: function (res) {
                        if (res.m === 1) {
                            $("#divMsg").html("重试补差成功");
                            getlist(_pageIndex);
                        } else {
                            $("#divMsg").html("重试补差失败");
                        }
                        $("#divTipsForm").modal('show');
                    },
                    error: function () {
                        $("#divMsg").html("获取数据失败");
                        $("#divTipsForm").modal('show');
                    }
                });
            }
        });
    }

    function getParamsFromUrl() {
        $("#txt_PayOrderId").val(App.getURLParameter("payOrderId"));
    }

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
