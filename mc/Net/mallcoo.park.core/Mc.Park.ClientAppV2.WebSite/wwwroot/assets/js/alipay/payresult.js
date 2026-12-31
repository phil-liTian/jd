//订单id
var orderid = util.getQueryString("orderid");
orderid = orderid == "0" ? util.getQueryString("orid") : orderid;
var payresult = {
    initData: function (res) {      
        $(".parkname").text(res.d.ParkName);
        $(".parkingfee").text(parseFloat(res.d.ParkingFee / 100.0).toFixed(2) + '元');
        $(".orderprice").text(parseFloat(res.d.OrderPrice / 100.0).toFixed(2) + '元');
        var deduction = res.d.ParkingFee - res.d.OrderPrice;
        $(".deduction").text(parseFloat(deduction / 100.0).toFixed(2) + '元');
        
        if (deduction != 0) {
            $(".parkingfee").show();
            $(".freenum").show();
        }

        $(".delaytime").text(res.d.DelayTime + '分钟内');
        $(".fixedword a").text(res.d.ParkTel).attr("data-tel", res.d.ParkTel);
        
        //成功
        if (res.d.OrderStatus == true) {
            $(".pay_result").text("订单完成");
            $(".success").show();
            $(".fail").hide();
        }
        else {
            $(".pay_result").text("支付失败");
            $(".pay_reson").text(res.d.FailReason);
            $(".success").hide();
            $(".fail").show();
        }
    },

    //商场简介
    detail: function () {
        var postData = {
            MallID: $mid,
            OrderID: orderid
        };

        var timer; //定时器
        var trycount = 5; // 尝试次数
        var that = this;
        invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeOrderDetail", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    that.initData(res);
                    if ((!(res.d.PayTime == null || res.d.PayTime == '') && res.d.OrderStatus == true)) {
                        $(".carPark-container").show();
                    }
                    else {
                        $('#loadon').css('z-index', '100');
                        ui_ctrl.showLoading("进行中..."); $('div.mask').show();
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
                                $(".carPark-container").show();
                                ui_ctrl.hideLoading(); $('div.mask').hide();
                            } else {
                                retry();
                            }
                        }
                    },
                    showLoadingFun: function () { },
                    hideLoadingFun: function () { ui_ctrl.showLoading("进行中..."); $('div.mask').show(); }
                }, 1);
            }, 1500);
        }
    },
}