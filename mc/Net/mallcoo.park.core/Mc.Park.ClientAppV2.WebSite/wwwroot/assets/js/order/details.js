//订单id
var orderid = util.getQueryString("orderid");
orderid = orderid == "0" ? util.getQueryString("orid") : orderid;
var channel = util.getQueryString("channel");

var order = {
    initData: function (res) {
        $("#plate").text(res.d.PlateNo);
        if (res.d.PlateNo == '' || res.d.PlateNo == 'null') {
            $('#plate').parent().find('strong').text('小票号');
            $("#plate").text(res.d.Barcode);
        }
        $("#parkname").text(res.d.ParkName);
        $("#entrytime").text(res.d.EntryTime);
        $("#parkminutes").text(res.d.ParkingMinutes);
        $("#parkingfee").text(parseFloat(res.d.ParkingFee / 100.0).toFixed(2));
        $("#memberrights").html(res.d.MemberRights);
        $('.otherOffers strong').html(res.d.ThirdPrivilegeDescribe);
        $('.otherOffers span').html(res.d.ThirdPrivileges);
        $("#pointsdiscount").text(res.d.BonusOffset);
        $("#couponsdiscount").text(parseFloat(res.d.CouponAmountOffset / 100.0).toFixed(2) + "元");
        $("#mallallowance").text(parseFloat(res.d.MallAllowanceAmount / 100.0).toFixed(2) + "元");
        $("#payfee").text(parseFloat(res.d.OrderPrice / 100.0).toFixed(2));
        $("#paytime").text(res.d.PayTime);
        $(".timer").html(res.d.DelayTime + "分钟");

        if (res.d.MemberRights == "无")
            $('.memberonly').hide();
        if (res.d.ThirdPrivileges == "无")
            $('.otherOffers').hide();
        if (res.d.BonusOffset == "无")
            $('.potdiscount').hide();
        if (res.d.CouponAmountOffset == 0)
            $('.couponsdiscount').hide();
        if (res.d.MallAllowanceAmount == 0)
            $('.mallallowance').hide();

        if ($IsSpMall && res.d.OrderPrice != 0) {
            $('.baronly a').attr('href', $PayCenter + $mid + '/Pay/PayOrder?id=' + res.d.PayOrderID);
            $('.baronly').show();
        }

        //成功
        if (res.d.OrderStatus == true) {
            $(".pay_result").text("支付成功");
            $(".pay_success").show();
            $(".pay_failed").hide();

            if (channel != null && channel != "") {
                GaPageInit("Payment record details", "缴费记录详情");//ga插码
            }
            else {
                GaPageInit("payment completed", "订单完成");//ga插码
            }
        }
        else {
            $(".pay_result").text("支付失败");
            $(".pay_reson").text(res.d.FailReason);
            $(".pay_failed").show();
            $(".pay_success").hide();

            GaPageInit("Payment failed", "缴费失败");//ga插码
        }
    },

    recommend: function () {
        var postData = {
            RefID: 0,
            MallID: $mid,
            ModuleID: 2,    //车场
            SubModuleID: 21 //车场缴费详情
        };
        invokeAPI($SiteDomain_Content_API + "Recommend/GetRecommend", postData, {
            successCallback: function (res) {
                if (res.d != null) {
                    var html = new EJS({ text: $("#shopRecommend").html() }).render({ recommend: res.d });
                    $("#div_Recommend").append(html);
                    $("#div_Recommend").show();
                }
            }
        });
    },

    //商场简介
    detail: function () {
        //alert(orderid);
        var postData = {
            MallID: $mid,
            OrderID: orderid
        };

        var timer; //定时器
        var trycount = 8; // 尝试次数
        var that = this;
        invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeOrderDetail", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    that.initData(res);
                    if (channel != null || (!(res.d.PayTime == null || res.d.PayTime == '') && res.d.OrderStatus == true)) {
                        $(".carPark-container").show();
                    }
                    else {
                        $('#loadon').css('z-index', '100');
                        ui_ctrl.showLoading("支付中..."); $('div.mask').show();
                        retry();
                    }
                }
            }
        }, 1);

        function retry() {
            var timer = setInterval(function () {
                clearInterval(timer);
                invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeOrderDetail", postData, {
                    successCallback: function (res) {
                        if (res != null && res.d != null) {
                            trycount--;
                            that.initData(res);
                            if ((!(res.d.PayTime == null || res.d.PayTime == '') && res.d.OrderStatus == true) || trycount < 1) {
                                //clearInterval(timer);
                                $(".carPark-container").show();
                                ui_ctrl.hideLoading(); $('div.mask').hide();
                            } else {
                                retry();
                            }
                        }
                    },
                    showLoadingFun: function () { },
                    hideLoadingFun: function () { ui_ctrl.showLoading("支付中..."); $('div.mask').show(); }
                }, 1);
            }, 1500);
        }
    },
}