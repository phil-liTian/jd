var List = function () {
    var getting = false;
    var _currentPageIndex = 0;



    ///判断时间是否在正确区间
    var declareDTime = function () {
        var startDate = $("#startPaymentTime").val();
        var endDate = $("#endPaymentTime").val();
        if (endDate != "" && startDate > endDate) {
            $("#divMsg").html("创建结束时间必须大于开始时间");
            $("#divTipsForm").modal('show');
            return false;
        }
        return true;
    }


    //获取分页列表
    var getList = function (pageIndex) {
        if (declareDTime()) {
            if (getting)
                return;
            getting = true;
            _currentPageIndex = pageIndex;
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            var postData = {
                mallID: Tools.GetParam("mallid"),
                beginCreateTime: $("#beginCreateTime").val()?.replaceAll('/', '-'),
                endCreateTime: $("#endCreateTime").val()?.replaceAll('/', '-'),
                beginRefundTime: $("#beginRefundTime").val()?.replaceAll('/', '-'),
                endRefundTime: $("#endRefundTime").val()?.replaceAll('/', '-'),
                id: $("#id").val(),
                tuanId: $("#tuanName").val(),
                orderRefundStatus: $("#orderRefundStatus").val(),
                payType: $("#payType").val(),
                keyword: $("#keyword").val(),
                orderName: "",// $('#tuanName').val(),
                tuanType: $('#tuanType').val(),
                orderId: $('#orderId').val(),
                jsFunc: "List.getList",
                pageIndex: (pageIndex == null) ? 1 : pageIndex,
                pageSize: App.PageSize
            };
            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                contentType: "application/json;charset=UTF-8",
                url: "/api/tuan/Order/RefundOrderListView",
                success: function (res) {
                    App.unblockUI(pageContent);

                    // 使用新的渲染函数处理响应数据
                    if (typeof renderRefundOrderTable === 'function') {
                        renderRefundOrderTable(res);
                    } else {
                        // 兼容旧格式，直接显示HTML
                        if (res != null && res != "") {
                            $('#divList').html(res);
                        } else {
                            $('#divList').html("暂无数据");
                        }
                    }
                    fixedTableColumn('', '', 2);
                    getting = false;
                },
                error: function (res) {
                    getting = false;
                }
            });
        }
    }

    //审核 50|退款成功，30|退款审核失败
    var doRefundAudit = function (id, status) {

        if (confirm("您确定" + (status == 60 || status == 40 ? "同意退款吗？" : "驳回吗？"))) {
            var rqData = {
                id: id,
                status: status,
                mallId: Tools.GetParam("mallid")
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/tuan/Order/DoRefundAudit",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.m === 1) {
                            getList(_currentPageIndex);
                        }
                        else {
                            ShowError(res.e);
                        }
                    }
                },
                error: function (res) {
                    App.showTips('审核失败，请重试!');
                }
            });
        }
    }


    var reTryReturnScore = function (id) {

        if (confirm("确定重新退还积分")) {
            var rqData = {
                Id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Order/ReTryReturnScore",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success) {
                            getList(_currentPageIndex);
                        }
                        else {
                            ShowError(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.showTips('退还失败，请重试!');
                }
            });
        }
    }

    var doSignReturnResult = function (id) {

        if (confirm("本功能仅用于标记退款状态,请确保已为用户成功退款")) {
            var rqData = {
                Id: id
            };
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Order/doSignReturnResult",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success) {
                            getList(_currentPageIndex);
                        }
                        else {
                            ShowError(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.showTips('标记失败，请重试!');
                }
            });
        }
    }



    var getCouponsView = function (orderId, orderItemId, refundOrderId) {

        var pageContent = $('#div1List');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            //xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: "/api/tuan/Order/CouponsView?orderId=" + orderId + "&orderItemId=" + orderItemId + "&refundOrderId=" + refundOrderId,
            success: function (res) {
               // 处理不同格式的响应数据
               if (typeof res === 'object' && res.m === 1 && res.d) {
                    // JSON格式数据，使用渲染函数生成HTML
                    if (window.renderCouponTable) {
                        window.renderCouponTable(res.d);
                    } else {
                        // 如果渲染函数不可用，显示暂无数据
                        $("#div1List").html("暂无数据");
                    }
                } else if (typeof res === 'string') {
                    // HTML格式数据，直接显示（兼容旧格式）
                    $("#div1List").html(res);
                }
                
                var refundAble = $("#refundAble").val();
                if (refundAble == "true") {
                    $("#refund").show();
                    $('#status').html('');
                } else {
                    $("#refund").hide();
                    var status = $("#refundStatus").val();
                    if (status) {
                        $('#status').html(status);
                    } else
                        $('#status').html('');
                }
                App.unblockUI(pageContent);
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
        $('#divOrderItem').modal('show');
    }

    //订单导出
    var orderExport = function () {

        var rqData = {
            mallID: $("#mallID").val(),
            beginCreateTime: $("#beginCreateTime").val()?.replaceAll('/', '-'),
            endCreateTime: $("#endCreateTime").val()?.replaceAll('/', '-'),
            beginRefundTime: $("#beginRefundTime").val()?.replaceAll('/', '-'),
            endRefundTime: $("#endRefundTime").val()?.replaceAll('/', '-'),
            id: $("#id").val(),
            tuanId: $('#tuanName').val(),
            orderRefundStatus: $("#orderRefundStatus").val(),
            payType: $("#payType").val(),
            keyword: $("#keyword").val(),
            orderName:"",// $('#tuanName').val(),
            tuanType: $('#tuanType').val(),
            orderId: $('#orderId').val()
        };

        $.ajax({
            url: "/api/tuan/Order/RefundOrderExport",
            data: JSON.stringify(rqData),
            type: "post",
            contentType: "application/json; charset=UTF-8",
            success: function (res) {
                var msg;
                if (res.m !== 1) {
                    msg = res.Message;
                } else {
                    msg = '任务创建成功，请稍后至下载列表页查看';
                }
                App.showTips(msg);
            }
        });
        // window.open("/Order/RefundOrderExport?" + rqData);
    }

    var timer = {
        initTimer: function (inputId, startName, endName) {
            inputId = inputId || "time";
            startName = startName || "beginTime";
            endName = endName || "endTime";
            var initStartDate = new Date().dateAdd("d", -6);
            var initEndDate = new Date().dateAdd("d", 1);


            $('#' + inputId).daterangepicker({
                "timePicker": true,
                "timePicker24Hour": true,
                "autoUpdateInput": false,
                "locale": {
                    "separator": " 至 ",
                    "applyLabel": "确认",
                    "cancelLabel": "重置",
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
                $("input[name=" + startName + "]").val(initStartDate.Format('yyyy/MM/dd hh:mm'));
                $("input[name=" + endName + "]").val(initEndDate.Format('yyyy/MM/dd hh:mm'));
                $("#" + inputId).val(initStartDate.Format('yyyy/MM/dd hh:mm') + " 至 " + initEndDate.Format('yyyy/MM/dd hh:mm'));
            });
        }
    }

    var getQueryString = function (name) {
        var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)", "i");
        var r = window.location.search.substr(1).match(reg);
        if (r != null) return unescape(r[2]); return null;
    }

    var handle = function () {

        timer.initTimer("applytime", "beginCreateTime", "endCreateTime");
        timer.initTimer("refundtime", "beginRefundTime", "endRefundTime");

        $(document).delegate('#selectAll', 'click', function () {
            var allSelects = $('input[name=refund]');
            var selecteds = $('input[name=refund]:checked');
            var notallSelected = allSelects.length > selecteds.length;
            for (var i = 0; i < allSelects.length; i++) {
                if (notallSelected) {
                    $(allSelects[i]).attr('checked', 'checked');
                    $(this).attr('checked', 'checked');
                } else {
                    $(allSelects[i]).removeAttr('checked');
                    $(this).removeAttr('checked');
                }
            }

        });
        $(document).delegate('#batchRefund', 'click', function () {
            if (confirm("您确定批量退款吗?")) {
                var pageContent = $('#divList');
                App.blockUI(pageContent, false);
                var selects = $('input[name=refund]:checked');
                if (selects.length == 0) {
                    App.showTips('请选择需要同意退款的订单');
                    App.unblockUI(pageContent);
                    return false;
                }
                var ids = [];
                for (var i = 0; i < selects.length; i++) {
                    ids.push($(selects[i]).data("id"));
                }
                $.ajax({
                    url: '/order/BatchRefundAudit/',
                    data: { ids: ids },
                    type: 'post',
                    success: function (res) {
                        if (res.Code == 1) {
                            App.showTips(res.Data);
                        } else {
                            App.showTips("错误码:" + res.Code + ",错误消息:" + res.Message);
                        }
                        App.unblockUI(pageContent);
                        getList();
                    },
                    error: function (res) {
                        App.showTips('批量退款失败!');
                        App.unblockUI(pageContent);
                    }
                });
            }
        });

        $('#keyword').keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
        });

        $("#btnSearch").click(function () {
            getList();
        });



        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
        $("#btnExport").click(function () {
            orderExport();
        });
        var orderRefundStatusValue = getQueryString("orderRefundStatus");
        if (orderRefundStatusValue) {
            $("#orderRefundStatus option").each(function () {
                var value = $(this).val();
                if (orderRefundStatusValue == value) {
                    $("#orderRefundStatus").val(orderRefundStatusValue);
                    return false;
                }
            });
        }
    }

    function initPageData() {
        var mobile = $.trim(App.getURLParameter("mobile"));
        if (mobile) {
            $("#keyword").val(mobile);
        }
    }

    return {
        init: function () {
            initPageData();
            handle();
            getList();
        },
        getList: getList,
        getCouponsView: getCouponsView,
        doRefundAudit: doRefundAudit,
        reTryReturnScore: reTryReturnScore,
        doSignReturnResult: doSignReturnResult
    };

}();