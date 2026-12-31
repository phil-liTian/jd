//订单详情页面js
var orderDetail = {
    //获取数据
    get: function (url, data, callback) {
        invokeAPIAsync(url, data, true, "post", function (res) {
            isLoading = false;
            if (res.m == 1) {
                orderDetail.callback(res);
            }
            else {
                dialog(res.e);
            }
        });
    },
    callback: function (res) {
        var html = new EJS({ text: $('#detail').html() }).render({ list: res.d });
        $(".all-scroll").html(html);

        //android电话处理
        if (_type == 1) {
            $('a[data-tel]').each(function () {
                var tel = $(this).attr("data-tel");
                if (!util.isNullOrEmpty) {
                    appNative.device.phoneCall(tel);
                }
            });
        }

        var showBueryMsg = false;
        if (res.d) {
            for (var i = 0; i < res.d.length; i++) {
                if (res.d[i].DeliverType == 2) {
                    showBueryMsg = true;
                }
            }
            if (showBueryMsg) {
                $('#buyerMsg').show();
            }
            else {
                $('#buyerMsg').hide();
            }
        }
    },
    //确认收货
    confirmReceive: function (orderId) {
        $mcConfirm("确认已收货？", "提示", function () {
            invokeAPIAsync("/Order/ConfirmReceive", {
                orderId: orderId
            }, true, "post"
                , function (res) {
                    isLoading = false;
                    if (res.m == 1) {
                        dialog("确认收货成功", function () {
                            orderDetail.initData();
                        });
                    }
                    else {
                        dialog(res.e);
                    }
                });

        }, "确认", function () {

        }, "取消");
    },
    initData: function () {
        pi = 0;
        isLoading = true;
        var data = {
            orderId: orderID,
            orderTradeId: orderTradeId,
            orderTradeNo: orderTradeNo
        };
        orderDetail.get("/Order/GetDetail", data, orderDetail.callback);
    },
    init: function () {
        orderDetail.initData();
    },
    event: function () {
        //头部的返回按钮（固定跳转到订单列表页）
        $("#a_orderDetailBack").tapLive(function () {
            app.gotoPage(orderListUlr);
        });

        //确认收货
        $("#confirmReceive").tapLive(function () {
            var orderid = $(this).attr("orderid")
            orderDetail.confirmReceive(orderid)
        });

        //付款
        $("#btnPay").tapLive(function () {
            var payOrderID = $(this).data("payorderid");
            var goPayUrl = domain_goPay + "?id=" + payOrderID;
            app.gotoPage(goPayUrl);
        });
    }
}