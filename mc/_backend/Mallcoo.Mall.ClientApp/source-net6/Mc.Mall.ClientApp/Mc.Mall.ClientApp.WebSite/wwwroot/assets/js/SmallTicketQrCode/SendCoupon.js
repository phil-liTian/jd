
var sendCoupon = {
    //初始数据
    initData: {},
    //初始化
    init: function () {
        if (sendCoupon.initData.Verification == 3) {
            shopInfo.GetShop(sendCoupon.initData.ID);
        }
        if (sendCoupon.initData.ConsumerHotline == "" || sendCoupon.initData.ConsumerHotline == null) {
            $("#p_ConsumerHotline").hide();
        }
        $('#btn_Immediately_Receive').bind('click', function (e) {
            sendCoupon.GetCoupon();
        });
    },
    //领券
    GetCoupon: function () {
        $('#btn_Immediately_Receive').addClass("disabled").attr({ "disabled": "disabled" });
        var postData = {};
        postData.ID = util.getQueryString("id");
        postData.sendType = util.getQueryString("type");
        postData.MallID = _mid;
        invokeAPI($SiteCouponCoupon_API + "MyCoupon/GetCoupon", postData, {
            successCallback: function (res) {
                //判断是否领取成功
                if (res.m == 1) {
                    $('#btn_Immediately_Receive').text("已领取");
                    lib.mcDialog("<span style='color:#2c2c2c;'>领取成功</span>", "确定", function () {
                        app.gotoPage($SiteDomain_MyCoupon_WebSite + "/MyCoupon/Details?couponID=" + res.d);
                    });
                }
            },
            errorCallback: function (res) {
                if (res.m == 636) {
                    res.e = "您今日已达到此券的领取数量上限";
                }
                //到上限啦
                if (res.m == 637) {
                    res.e = "您已达到此券的领取数量上限";
                }
                //扫描之后发现已经领取过啦
                if (res.m == 638) {
                    res.e = "抱歉，此券已无库存";
                }
                $('#btn_Immediately_Receive').removeClass("disabled").removeAttr("disabled");
                lib.alertCommon({ title: "<span style='color:red;'>领取失败</span>", message: "<div class='taC'>" + res.e + "</div>", buttonYes: "确定" });
                //lib.mcDialog("<span style='color:#2c2c2c;'>" + res.e + "</span>", "确定", function () {});
            }
        });
    },
};