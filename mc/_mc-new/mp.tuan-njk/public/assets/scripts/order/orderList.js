var List = function () {
    //var form = $('#formSetStock');
    var getting = false;
    var _submitReDelivery = false;
    //获取分页列表
    var getList = function (pageIndex) {
        if (getting)
            return;
        getting = true;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            beginCreateTime: $("#beginCreateTime").val(),
            endCreateTime: $("#endCreateTime").val(),
            beginPayTime: $("#beginPayTime").val(),
            endPayTime: $("#endPayTime").val(),
            id: $("#id").val(),
            tuanId: $("#orderName").val() != "0" ? $("#orderName").val():"",
            orderStatus: $("#orderStatus").val(),
            payType: $("#payType").val(),
            keyword: $("#keyword").val(),
            tuanType: $('#tuanType').val(),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize,
            groupStatus: $("#groupStatus").val(),
            scoreStatus: $("#scoreStatus").val(),
            activityId: $("#txt_activityId").val(),
            gId: $("#txt_groupId").val(),
            sendCouponStatus: $("#sendCouponStatus").val(),
            userId: $("#txt_userId").val(),

        };

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: "/api/tuan/Order/OrderListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // 处理不同格式的响应数据
                    if (typeof res === 'object' && res.d && res.d.data) {
                        // JSON格式数据，使用渲染函数生成HTML
                        if (window.renderOrderTable) {
                            window.renderOrderTable(res.d);
                        } else {
                            // 如果渲染函数不可用，使用内联渲染
                            $('#divList').html("暂无数据");
                        }
                    } else if (typeof res === 'string') {
                        // HTML格式数据，直接显示（兼容旧格式）
                        $('#divList').html(res);
                    }
                } else {
                    $('#divList').html("暂无数据");
                }
                getting = false;
            },
            error: function (res) {
                getting = false;
            }
        });
    }

    //订单导出
    var orderExport = function () {
        var rqData = {
            mallID: $("#mallID").val(),
            beginCreateTime: $("#beginCreateTime").val(),
            endCreateTime: $("#endCreateTime").val(),
            beginPayTime: $("#beginPayTime").val(),
            endPayTime: $("#endPayTime").val(),
            id: $("#id").val(),
            tuanId: $("#orderName").val() != "0" ? $("#orderName").val() : "",
            orderStatus: $("#orderStatus").val(),
            payType: $("#payType").val(),
            keyword: $("#keyword").val(),
            tuanType: $('#tuanType').val(),
            scoreStatus: $('#scoreStatus').val(),
            groupStatus: $('#groupStatus').val(),
            activityId: $("#txt_activityId").val(),
            gId: $("#txt_groupId").val(),
            sendCouponStatus: $("#sendCouponStatus").val(),
            userId: $("#txt_userId").val(),
        };

        $.ajax({
            url: "/a/tuan/Order/OrderExport",
            data: rqData,
            type: "post",
            success: function (res) {
                var msg;
                if (res.Code !== 1) {
                    msg = res.Message;
                } else {
                    msg = '任务创建成功，请稍后至下载列表页查看';
                }
                App.showTips(msg);
            }
        });
    }
    var orderItemExport = function () {
        var rqData = {
            mallID: $("#mallID").val(),
            beginCreateTime: $("#beginCreateTime").val(),
            endCreateTime: $("#endCreateTime").val(),
            beginPayTime: $("#beginPayTime").val(),
            endPayTime: $("#endPayTime").val(),
            id: $("#id").val(),
            tuanId: $("#orderName").val() != "0" ? $("#orderName").val() : "",
            orderStatus: $("#orderStatus").val(),
            payType: $("#payType").val(),
            keyword: $("#keyword").val(),
            tuanType: $('#tuanType').val(),
            scoreStatus: $('#scoreStatus').val(),
            groupStatus: $('#groupStatus').val(),
            activityId: $("#txt_activityId").val(),
            gId: $("#txt_groupId").val(),
            sendCouponStatus: $("#sendCouponStatus").val(),
            userId: $("#txt_userId").val(),
        };

        $.ajax({
            url: "/a/tuan/Order/OrderItemExport",
            data: rqData,
            type: "post",
            success: function (res) {
                var msg;
                if (res.Code !== 1) {
                    msg = res.Message;
                } else {
                    msg = '任务创建成功，请稍后至下载列表页查看';
                }
                App.showTips(msg);
            }
        });
    }
    var getCouponsView = function (orderId, orderItemId, refundOrderId, groupStatus) {
        $("#currentOrderId").val(orderId);
        var pageContent = $('#div1List');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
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
    
    var refundConfirm = function () {
        var amount = $("#orderAmount").val();
        $("#amount").html(amount);
        $('#divRefundConfirm').modal('show');
    }
    var doRefund = function () {
        var orderId = $("#currentOrderId").val();
        var orderItemId = $("#orderItemId").val();
        var reason = $("#reason").text();
        var mallId = $("#mallID").val();
        $.ajax({
            type: "post",
            url: "/a/tuan/Order/Refund?orderId=" + orderId + "&orderItemId=" + orderItemId + "&refundReason=" + reason + "&mallid=" + mallId,
            success: function (res) {
                $('#divRefundConfirm').modal('hide');
                if (res.Code == 1) {
                    getCouponsView(orderId, orderItemId);
                    App.showTips('退款中');
                } else {
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.showTips('退款失败!');
            }
        });
    }
    //发券重试弹出框
    var reDeliveryConfirm = function () {
        _submitReDelivery = false;
        $('#divReDeliveryConfirm').modal('show');
    }

    //重试发券
    var doReDelivery = function () {
        //防止重复提交
        if (_submitReDelivery) {
            return false;
        }
        _submitReDelivery = true;

        var orderId = $("#currentOrderId").val();
        var orderItemId = $("#orderItemId").val();
        var postData = {
            orderId: orderId,
            mallID: $("#mallID").val(),
        };

        $.ajax({
            type: "post",
            data: postData,
            url: "/a/tuan/Order/ReDeliveryCoupon",
            success: function (res) {
                $("#divOrderItem").modal('hide');
                $('#divReDeliveryConfirm').modal('hide');
                if (res.Code == 1) {
                    App.showTips('发券中，请稍后查看发券结果');
                } else {
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.showTips('重试发券失败!');
            }
        });
    }

    var handle = function () {
        $("#refund").click(function () {
            refundConfirm();
        });


        $('#keyword').keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
        });

        $("#btnSearch").click(function () {
            getList();
        });

        $(".startForm_Date").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $(".endForm_Date").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });


        //设置创建时间默认值
        $(".startForm_Date").datepicker("setDate", new Date($("#createDate_Start").val()));
        $(".endForm_Date").datepicker("setDate", new Date($("#createDate_End").val()));

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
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
        $("#btnItemExport").click(function () {
            orderItemExport();
        });
        $(document).delegate("#dorefund", "click", function () {
            doRefund();
        });

    }


    //初始化页面的基本数据
    var initPageData = function () {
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
    };

}();