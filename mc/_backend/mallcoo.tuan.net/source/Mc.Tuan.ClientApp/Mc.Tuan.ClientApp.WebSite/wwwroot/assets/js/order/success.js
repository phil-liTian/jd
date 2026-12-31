var _pid = util.getQueryString('pid');//订单ID

var success = {
    handel: function () {
        var p_href = $SiteDomain + $mid + '/order/detail?oid=' + _pid;//查看订单链接
        var h_href = $SiteDomain_Home + $mid ;//首页链接
        $("#check").attr("data-href", p_href);
        $("#goback").attr("data-href", h_href);
    }
}