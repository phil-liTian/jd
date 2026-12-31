var _id = util.getQueryString('id');//退款单编号
var refundDetail = {
    initRefund: function () {
        //查询支付单信息
        var postData = {
            OrderNo: _id,
            MallId: $mid
        };
        invokeAPI(config.RefundLogUrl, postData, {
            successCallback: function (res) {
                if (res.m !== 1) {
                    //todo 错误提示
                } else {
                    var interText = doT.template($("#refundTemplate").text());
                    $("#refundInfo").html(interText(res.d));
                }
            }
        });
    }
};