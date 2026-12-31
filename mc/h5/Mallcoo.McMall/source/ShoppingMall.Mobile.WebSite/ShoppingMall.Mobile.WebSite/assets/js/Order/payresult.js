//支付结果页js
var payResult = {
    payOrderID: null, //支付单ID
    orderTradeID: null, //积分商城交易单ID
    //获取数据
    getData: function () {
        //提交
        invokeAPIAsync("/Order/GetPayResult", { tradeNo: util.getQueryString("shoppingTradeNo") }, true, "post", function (res) {
            payOrderID = res.d.PayOrderID;
            orderTradeID = res.d.OrderTradeID;
            htmlStr = orderInfoTemp.render(res.d);
            $("#div_content").html(htmlStr);
        });
    },
    init: function () {
        //模板缓存
        orderInfoTemp = new EJS({ text: $("#orderInfoTemp").html() });

        payResult.getData();
    },
    event: function () {
        //返回积分商城首页
        $(document).tapDelegate("#btn_gotoHome", function () {
            app.gotoPage($ShoppingHomeUrl);
        });
        //重新支付
        $(document).tapDelegate("#btn_gotoPay", function () {
            var goPayUrl = domain_goPay + "?id=" + payOrderID;
            app.gotoPage(goPayUrl);
        });
        //查看订单
        $(document).tapDelegate(".gotoOrder", function () {
            var orderDetailUrl = domain + mallId + "/order/detail?orderTradeId=" + orderTradeID;
            app.gotoPage(orderDetailUrl);
        });
    }
}