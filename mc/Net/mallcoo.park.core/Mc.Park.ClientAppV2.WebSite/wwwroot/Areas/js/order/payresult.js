//订单id
var orderid = util.getQueryString("orderid");
var parkid = util.getQueryString("pid");
orderid = orderid == "0" ? util.getQueryString("orid") : orderid;
var payresult = {
    initData: function (res) {
        $(".parkname").text(res.d.ParkName);
        $(".parkingfee").text(parseFloat(res.d.ParkingFee / 100.0).toFixed(2) + '元');
        $(".orderprice strong").text(parseFloat(res.d.OrderPrice / 100.0).toFixed(2));
        var deduction = res.d.ParkingFee - res.d.OrderPrice;
        $(".deduction").text(parseFloat(deduction / 100.0).toFixed(2) + '元');

        if (deduction != 0) {
            $(".parkingfee").show();
            $(".dedudiv").show();
        }

        $(".delaytime").text(res.d.DelayTime + '分钟内');
        $(".cusword a").text(res.d.ParkTel).attr("data-tel", res.d.ParkTel).attr("data-telList", res.d.ParkTel);

        //res.d.OrderStatus = false;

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

        payresult.clickBtn(res);
    },

    clickBtn: function (res) {
        //返回停车首页
        $(".parkhomeindex").click(function () {

        });
        //再试一次
        $(".tryagain").click(function () {

        });
        //订单详情
        $(".orderdetial").click(function () {
            app.gotoPage(CreateWholeUrl("/ParkV3/Order/Details?orderid=" + orderid + "&pid=" + parkid));
        });
    },

    recommend: function () {
        var postData = {
            RefID: 0,
            MallID: $mid,
            ModuleID: 2,    //车场
            SubModuleID: 23 //车场缴费结果
        };
        invokeAPI($SiteDomain_Content_API + "Recommend/GetRecommend", postData, {
            successCallback: function (res) {
                console.log(res);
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