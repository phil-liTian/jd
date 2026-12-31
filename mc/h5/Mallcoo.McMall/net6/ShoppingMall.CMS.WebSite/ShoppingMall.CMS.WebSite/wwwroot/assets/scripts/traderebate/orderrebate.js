
/***用于订单列表页面查看分佣***/

//查看分佣
function ViewOrderRebate(orderId) {
    $("#orderRebateOrderId").val(orderId);

    var url = "/TradeRebate/GetOrderRebateInfo";

    $.ajax({
        type: "POST",
        timeout: 2000,
        data: { orderID: orderId },
        url: urlChange(url),
        success: function (res) {
            LoadOrderRabate(res.model);
        },
        error: function (res) {
            App.showTips("操作失败");
        }
    });
}

//Load分佣结果
function LoadOrderRabate(model) {

    $("#reabateDetailList").html("");

    var html_Sec1 = '<tr><td>商户账号</td><td>1.12</td></tr>';
    $("#reabateDetailList").append(html_Sec1);

    //循环加载列表
    $(model.RebateDetailList).each(function (index, item) {

        var html_Sec = ' <tr><td>' + item.AccountName + '</td><td>' + item.AccountAmount + '</td></tr>';

        $("#reabateDetailList").append(html_Sec);
    });
}