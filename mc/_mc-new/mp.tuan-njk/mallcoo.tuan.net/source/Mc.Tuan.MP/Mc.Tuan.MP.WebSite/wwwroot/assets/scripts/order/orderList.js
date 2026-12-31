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
            data: postData,
            url: "/Order/OrderListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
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
            url: "/Order/OrderExport",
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
            url: "/Order/OrderItemExport",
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
    var getCouponsView = function (orderId, orderItemId, refundOrderId) {
        $("#currentOrderId").val(orderId);
        var pageContent = $('#div1List');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            url: "/Order/CouponsView?orderId=" + orderId + "&orderItemId=" + orderItemId + "&refundOrderId=" + refundOrderId,
            success: function (res) {
                $("#div1List").html(res);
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
            url: "/Order/Refund?orderId=" + orderId + "&orderItemId=" + orderItemId + "&refundReason=" + reason + "&mallid=" + mallId,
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
            url: "/Order/ReDeliveryCoupon",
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