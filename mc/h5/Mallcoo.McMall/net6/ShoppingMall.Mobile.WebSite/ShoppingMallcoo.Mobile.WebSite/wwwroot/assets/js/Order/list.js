//订单列表js
var orderList = {
    more: function (data, callback, type) {
        isLoading = true;
        invokeAPIAsync("/Order/GetList", data, true, "post" , function (res) {
            if (res.m == 1) {
                orderList.callback(res.d);
            }
            else {
                dialog(res.e);
            }
        });
    },
    callback: function (res) {
        if (res.length > 0) {
            pc += 2;
        }
        else {
            pc = pi;
        }
        if (res.length > 0) {
            $(".nothings").hide();
            var html = new EJS({ text: $('#listview').html() }).render({ itemlist: res });
            $(".all-scroll2").append(html);
        } else {
            $(".nothings").show();
            if ($(".all-scroll2").html() == "") {
                $(".nothings").html("很遗憾，没有找到所查询的订单～");
            } else {
                $(".nothings").html("已加载全部");
            }
            //在点击待付款、待发货、全部等不同列表时将当前页码和总页码初始化
            pi = 1;
            pc = 1;
        }
        isLoading = false;
    },
    getMore: function () {
        if (isLoading) {
            return;
        }
        pi++;
        if (pi < pc) {
            var data = {
                orderType: orderType,
                pi: pi,
                ps: ps
            };
            orderList.more(data, orderList.callback, 1);
        }
    },
    confirmReceive: function (orderId) {
        $mcConfirm("确认已收货？", "提示", function () {
            invokeAPIAsync("/Order/ConfirmReceive", {
                orderId: orderId
            }, true, "post"
                , function (res) {
                    isLoading = false;
                    if (res.m == 1) {
                        dialog("确认收货成功", function () {
                            orderList.initData();
                        });
                    }
                    else {
                        dialog(res.e);
                    }
                });

        }, "确认", function () {

        }, "取消");
    },
    curOrderType: function () {
        if (currentType) {
            currentType.removeClass("cur");
        }
        switch (orderType) {
            case 0:
                currentType = $("#ALL");//全部
                break;
            case 1:
                currentType = $("#WaitPay");//待付款
                break;
            case 2:
                currentType = $("#WaitSend");//待发货
                break;
            case 3:
                currentType = $("#WaitReceive");//待收货
                break;
            case 4:
                currentType = $("#Accomplished");//已发货，不包含全额退款的情况
                break;
            case 5:
                currentType = $("#WaitComment");//待评价
                break;
            case 6:
                currentType = $("#Refund");//售后(所有存在非【取消退款 | 审核驳回 | 退款失败】的退款单对应的订单)
                break;
            case 7:
                currentType = $("#Complete");//已完成
                break;
        }
        if (currentType) {
            currentType.addClass("cur");
        }
    },
    initData: function(){
        isLoading = true;
        pi = 1;
        pc = 1;
        $(".all-scroll2").html("");
        var data = {
            orderType: orderType,
            pi: pi,
            ps: ps
        };
        orderList.more(data, orderList.callback, 0)
    },
    init: function () {
        isLoading = true;
        currentType = $("#ALL");
        orderList.curOrderType();

        orderList.initData();
    },
    event: function () {
        $(window).scroll(function () {
            if ($(document).scrollTop() >= $(document).height() - $(window).height()) {
                orderList.getMore();
            }
        });

        //头部的返回按钮（固定跳转到首页）
        $("#a_orderListBack").tapLive(function () {
            app.gotoPage($ShoppingHomeUrl);
        });

        //确认收货
        $(".confirmReceive").tapLive(function () {
            var orderid = $(this).attr("orderid")
            orderList.confirmReceive(orderid)
        });

        //取消订单
        $(".btnCancel").tapLive(function () {
            var orderTradeId = $(this).attr("ordertradeid");
            $mcConfirm("确认取消订单？", "提示", function () {
                invokeAPIAsync("/Order/CancelOrder", { orderTradeId: orderTradeId }, true, "post" , function (res) {
                    isLoading = false;
                    if (res.m == 1) {
                        dialog("取消成功", function () {
                            orderList.initData();
                        });
                    }
                    else {
                        dialog(res.e);
                    }
                });

            }, "确认", null, "取消");
        });

        //全部
        $("#ALL").tapLive(
            function () {
                orderType = 0;
                orderList.curOrderType();
                orderList.initData();
            });
        //待付款
        $("#WaitPay").tapLive(
            function () {
                orderType = 1;
                orderList.curOrderType();
                orderList.initData();
            });
        //待发货
        $("#WaitSend").tapLive(
            function () {
                orderType = 2;
                orderList.curOrderType();
                orderList.initData();
            });
        //待收货
        $("#WaitReceive").tapLive(
            function () {
                orderType = 3;
                orderList.curOrderType();
                orderList.initData();
            });
        ////已提货
        //$("#Accomplished").tapLive(
        // function () {
        //     CurOrderType();
        //     orderType = 4;
        //     Init();
        // });
        //待评价
        $("#WaitComment").tapLive(
            function () {
                orderType = 5;
                orderList.curOrderType();
                orderList.initData();
            });
        //退款
        $("#Refund").tapLive(
            function () {
                orderType = 6;
                orderList.curOrderType();
                orderList.initData();
            });
        //已完成
        $("#Complete").tapLive(
            function () {
                orderType = 7;
                orderList.curOrderType();
                orderList.initData();
            });
    }
}