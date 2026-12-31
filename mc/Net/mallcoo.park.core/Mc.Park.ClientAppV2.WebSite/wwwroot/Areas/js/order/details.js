//订单id
var orderid = util.getQueryString("orderid");
orderid = orderid == "0" ? util.getQueryString("orid") : orderid;
var details = {
    initData: function (res) {
        var deduAmount = parseFloat((res.d.ParkingFee - res.d.OrderPrice) / 100.0).toFixed(2);

        $(".orderprice").text(parseFloat(res.d.OrderPrice / 100.0).toFixed(2));
        $(".plateno div").text(res.d.PlateNo);
        $(".totalparkfee div").text(parseFloat(res.d.ParkingFee / 100.0).toFixed(2) + "元");
        $(".entrytime div").text(res.d.EntryTime);
        $(".parkingminutes div").text(res.d.ParkingMinutes);
        $(".exittime div").text(res.d.ExitTime);
        $(".createtime div").text(res.d.CreateTime);
        $(".paytime div").text(res.d.PayTime);
        $(".paytype div").text(res.d.PayChannel);
        $(".payChannel div").text(res.d.PayType + "支付");
        $('.memberrights div').text("-" + (res.d.MemberRightTimeOffset > 0 ? res.d.MemberRightTimeOffset + "分钟" : parseFloat(res.d.MemberRightAmountOffset / 100.0).toFixed(2)) + "元");
        $('.otheroffers div').text("-" + (res.d.ThirdPrivilegeTimeOffset > 0 ? res.d.ThirdPrivilegeTimeOffset + "分钟" : parseFloat(res.d.ThirdPrivilegeAmountOffset / 100.0).toFixed(2)) + "元");
        $('.bonus div').text("-" + (res.d.BonusTimeOffset > 0 ? res.d.BonusTimeOffset + "分钟" : parseFloat(res.d.BonusAmountOffset / 100.0).toFixed(2)) + "元");
        $('.coupons div').text("-" + (res.d.CouponTimeOffset > 0 ? res.d.CouponTimeOffset + "分钟" : parseFloat(res.d.CouponAmountOffset / 100.0).toFixed(2)) + "元");
        $('.mallallowance div').text("-" + (res.d.MallTimeOffset > 0 ? res.d.MallTimeOffset + "分钟" : parseFloat(res.d.MallAllowanceAmount / 100.0).toFixed(2)) + "元");
        $('.deduamount div').text("-" + deduAmount + "元");

        if (res.d.MemberRightAmountOffset == 0)
            $('.memberrights').hide();
        if (res.d.ThirdPrivilegeAmountOffset == 0)
            $('.otheroffers').hide();
        if (res.d.BonusAmountOffset == 0)
            $('.bonus').hide();
        if (res.d.CouponAmountOffset == 0)
            $('.coupons').hide();
        if (res.d.MallAllowanceAmount == 0)
            $('.mallallowance').hide();
        if (deduAmount == 0)
            $('.deduamount').hide();
    },
    detail: function () {
        var postData = {
            MallID: $mid,
            OrderID: orderid
        };

        invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeOrderDetail", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    if ((!(res.d.PayTime == null || res.d.PayTime == '') && res.d.OrderStatus == true)) {
                        details.initData(res);
                    }
                }
                else {
                    //错误页
                }
            },
            errorCallback: function (res) {

            }
        }, 1);
    },
}