; (function () {
    var currentIndex = 1;

    //获取请求连接
    var getParams = function (index) {
        var data = {};
        data.SubsidyId = $.trim($("#txt_SubsidyId").val());
        data.SubsidyOrderNo = $.trim($("#txt_SubsidyOrderNo").val());
        data.PayOrderId = $.trim($("#txt_PayOrderId").val());
        data.MchId = $.trim($("#txt_MchId").val());
        data.Status = $("#txt_Status").val();
        data.Pager = {
            PageIndex: index || 1,
            PageSize: 10
        };
        data.MallId = $("#mallID").val();

        data.StartCreateTime = $("#startCreateTime").val();
        data.EndCreateTime = $("#endCreateTime").val();
        return data;
    };

    //初始化事件
    function initEvent() {
        //搜索按键点击事件
        $("#btnSearch").click(function () {
            searchList();
        });

        //重试补差相关任务
        $(".btnRetry").live("click", function () {
            var subsidyorderid = $.trim($(this).attr("data-subsidyorderid"));
            retrySubsidy(subsidyorderid);
        });

        addTip();
        //设置基本值
        getParamsFromUrl();

        //导出
        $("#btnExport").click(function () {
            dataExport();
        });
    }
    //从url上面读取值，写入文本框
    function getParamsFromUrl() {
        $("#txt_PayOrderId").val(App.getURLParameter("payOrderId"));
    }


    //添加补差失败描述
    function addTip() {
        var x = 10;
        var y = 10;
        $(".lbSubsidyState").live("mouseover", function (e) {
            var isSuccess = $(this).attr("data-showtips");
            if (isSuccess && isSuccess.toLowerCase() == "true") {
                return false;
            }
            var settleSubsidyStateResult = $(this).attr("data-settlement-result");
            var channelSubsidyStateResult = $(this).attr("data-channel-result");
            var channelAdditionalcontentResult = $(this).attr("data-additionalcontent-result");


            var tooltip = "<div id='tooltip'>"
                + "结算中心补差状态：" + settleSubsidyStateResult + "<br/>"
                + "支付渠道补差状态：" + channelSubsidyStateResult + channelAdditionalcontentResult + "<br/>"
                + "</div>"; //创建DIV元素
            $("#tips").append(tooltip); //追加到文档中
            $("#tooltip").css({
                "top": (e.pageY + y) + "px",
                "left": (e.pageX + x) + "px",
                opacity: "0.9",
                position: "absolute",
                background: "#458bc8",
                color: "#fff",
                padding: "5px"
            }).show(250); //设置X  Y坐标， 并且显示
        }).live("mouseout", function () {
            $("#tooltip").remove(); //移除
        });
    };

    //重试补差
    function retrySubsidy(subsidyOrderId) {
        if (!confirm("请确认相关补差金额是否充足，确定要进行重试补差？")) {
            return false;
        }

        var postData = {
            SubsidyOrderId: subsidyOrderId,
            MallId: $("#mallID").val()
        };
        var pageContent = $('#tbSubsidyOrderList');
        App.blockUI(pageContent, false);
        $.ajax({
            data: postData,
            type: "POST",
            url: "/SubsidyOrder/RetrySubsidy",
            success: function (res) {
                if (res.Code == 1) {
                    alert("重试补差成功");
                } else {
                    alert("重试补差失败");
                }
                searchList(currentIndex);
            },
            error: function (res) {
                App.showTips(res.e);
            },
            complete: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }
    //获取资金池余额
    function getLastestTotalAmount() {
        $.ajax({
            data: { MallId: $("#mallID").val() },
            type: "Get",
            url: "/SubsidyOrder/GetCashPoolMoney",
            success: function (res) {
                if (res.Code == 1 && res.Data != null && res.Data.length > 0) {

                    var data = res.Data;
                    var dataArray = [];

                    for (var j in data) {
                        var cashInfo = {};
                        var amount = number_format(Math.round(data[j].AvailableMoney) / 100.0, 2);
                        if (data[j].Type == 1) {

                            cashInfo.CashPoolDesc = "本商场微信电商收付通资金池余额：" + amount + "元";
                        }
                        else {
                            cashInfo.CashPoolDesc = "本商场微信商圈收付通资金池余额：" + amount + "元";
                        }
                        dataArray.push(cashInfo);
                    }
                    var strHtml = doT.template($("#cashPoolTemplate").html())(dataArray);
                    $('#divCashPool').html(strHtml);
                }
                else {
                    $("#divCashPool").html("");
                }
            },
            error: function (res) {
                App.showTips(res.e);
            },
            complete: function (res) {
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

    //处理显示结果
    function formatSubsidyOrder(subsidyOrderList) {
        for (var i = 0; i < subsidyOrderList.length; i++) {
            var subsidyOrder = subsidyOrderList[i];
            var settlementState = subsidyOrder.SettleSubsidyState;
            var channelSubsidyState = subsidyOrder.ChannelSubsidyState;

            subsidyOrder.SubsidyState = "补差失败";
            subsidyOrder.CanRetry = false;
            subsidyOrder.IsSuccess = true;
            if (subsidyOrder.SharingChannel == 70) {
                subsidyOrder.SubsidyState = "补差中";
                if (subsidyOrder.SettleSubsidyState == 1) {
                    subsidyOrder.SubsidyState = "补差中";
                } else if (subsidyOrder.SettleSubsidyState == 2) {
                    subsidyOrder.SubsidyState = "补差失败";
                } else if (subsidyOrder.SettleSubsidyState == 3) {
                    subsidyOrder.SubsidyState = "补差成功";
                } else if (subsidyOrder.SettleSubsidyState == 4) {
                    subsidyOrder.SubsidyState = "待补差";
                }
                continue;
            }

            //补差失败
            if (settlementState == 6 || channelSubsidyState > 1) {
                subsidyOrder.SubsidyState = "补差失败";
                subsidyOrder.IsSuccess = false;
                subsidyOrder.CanRetry = subsidyOrder.IsSupportRetrySubsidy;
            }
            //补差成功
            else if (settlementState == 4 && channelSubsidyState == 1) {
                subsidyOrder.SubsidyState = "补差成功";
            }
            //补差中
            else {
                subsidyOrder.SubsidyState = "补差中";
                subsidyOrder.IsSuccess = false;
            }
            if (subsidyOrder.IsRetried) {
                subsidyOrder.CanRetry = false;
            }
        }
        return subsidyOrderList;
    }

    //补差订单导出
    function dataExport() {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = getParams();

        $.ajax({
            type: "POST",
            data: postData,
            url: "/SubsidyOrder/SubsidyOrdersExport",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divRemarkContent").html(res.mess);
                $("#divRemark").modal('show');
            },
            error: function (res) {

            }
        });
    }

    //查询方法
    function searchList(index) {
        //获取资金池余额
        getLastestTotalAmount();
        //获取统计金额
        getLastestStatisticsAmount();
        var postData = getParams(index);
        //设置当前页面地址
        currentIndex = index || 1;
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            data: postData,
            type: "POST",
            url: "/SubsidyOrder/GetOrderList",
            success: function (res) {

                var subsidyOrderList = res.Data.OrderList.Data;
                subsidyOrderList = formatSubsidyOrder(subsidyOrderList);
                var strHtml = doT.template($("#subsidyOrderTemplate").html())(subsidyOrderList);
                $('.divSubsidyOrderTable').html(strHtml);

                $("#pager").mcPager({
                    pageIndex: res.Data.OrderList.PageIndex,
                    pageSize: 10,
                    className: "pagination",
                    totalPageCount: res.Data.OrderList.TotalCount,
                    ajaxProviderFormat: "List.searchList({0})"
                });
                fixedTableColumn('', '', 2);
            },
            error: function (res) {
                App.showTips(res.e);
            },
            complete: function (res) {
                App.unblockUI(pageContent);
            }
        });

    }

    //获取统计金额
    function getLastestStatisticsAmount() {

        $("#divSubsidyOrderStatisticsAmount").html("补差成功金额合计：计算中...");
        var postData = {
            MallId: $("#mallID").val(),
            SubsidyId: $.trim($("#txt_SubsidyId").val()),
            SubsidyOrderNo: $.trim($("#txt_SubsidyOrderNo").val()),
            PayOrderId: $.trim($("#txt_PayOrderId").val()),
            MchId: $.trim($("#txt_MchId").val()),
            Status: $("#txt_Status").val(),
            StartCreateTime: $("#startCreateTime").val(),
            EndCreateTime: $("#endCreateTime").val()
        };

        $.ajax({
            data: postData,
            type: "POST",
            url: "/SubsidyOrder/GetSubsidyStatisticsAmountMoney",
            success: function (res) {
                if (res.Code == 1 && res.Data != null) {
                    if (res.Data.Amount && parseFloat(res.Data.Amount) > 0) {
                        var amount = number_format(Math.round(res.Data.Amount) / 100.0, 2);

                        $("#divSubsidyOrderStatisticsAmount").html("补差成功金额合计：" + amount + " 元");
                    }
                    else {
                        $("#divSubsidyOrderStatisticsAmount").html("补差成功金额合计：0.00 元");
                    }
                }
                else {
                    $("#divSubsidyOrderStatisticsAmount").html("");
                }
            },
            error: function (res) {
                App.showTips(res.e);
            },
            complete: function (res) {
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



    window.List = {
        init: function () {
            timer.initTimer("time", "startCreateTime", "endCreateTime");
            initEvent();
            $("#btnSearch").click();
        },
        searchList: searchList
    };
}())