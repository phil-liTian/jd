var _pid = util.getQueryString('pid');//订单ID

var failure = {
    handel: function () {
        var p_href = $SiteDomain + $mid + '/order/payment?oid=' + _pid;//重新支付链接
        var h_href = $SiteDomain_Home + $mid;//首页链接
        $("#check").attr("data-href", p_href);
        $("#goback").attr("data-href", h_href);
    }
}