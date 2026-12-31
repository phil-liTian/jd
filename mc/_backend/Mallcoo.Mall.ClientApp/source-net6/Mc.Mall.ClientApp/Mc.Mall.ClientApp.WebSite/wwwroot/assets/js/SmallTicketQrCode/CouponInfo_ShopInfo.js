//券详情的商户信息展示
var data;
var shopInfo = {
    //获取商户信息（根据券规则ID）
    GetShop: function (cvrID) {
        var postData = {};
        invokeAPI($SiteCouponCoupon_API + "mycoupon/GetShopByCVRID?cvrID=" + cvrID, postData, {
            successCallback: function (res) {
                shopInfo.DataConduct(res);
            }
        });
    },
    //获取商户信息（根据券ID）
    GetShopByCouponID: function (couponID) {
        var postData = {};
        invokeAPI($SiteCouponCoupon_API + "mycoupon/GetShopByCouponID?couponID=" + couponID, postData, {
            successCallback: function (res) {
                shopInfo.DataConduct(res);
            }
        });
    },
    //接口结果处理
    DataConduct: function (res) {
        if (res != null) {
            //判断数据是否获取失败
            if (res.m == 0) {
                lib.showError(res.e);
                return;
            }
            data = res.d;
            var tempShopList = doT.template($("#shopInfoTemp").html());
            var htmlShopList = tempShopList(res.d);
            //赋值商户信息并展示
            $("#div_shopList").html(htmlShopList);
            $("#div_shopList").show();
            shopInfo.InitShopAnimation();
        }
    },
    //初始化商户信息相关动画
    InitShopAnimation: function () {
        $(".worditem .bar").each(function () {
            if ($(this).find(".sorttags").height() > 90) {
                $(this).find(".sorttags").css({
                    height: '30px',
                    overflow: 'hidden'
                });
                $(this).find(".showall").show();
            } else {
                $(this).find(".showall").hide();
            }
        })


        $(".showall").click(function () {
            if ($(this).html() == "展开") {
                $(this).prev().css({
                    height: 'auto',
                    overflow: 'auto'
                });
                $(this).html("收起");
            } else if ($(this).html() == "收起") {
                $(this).prev().css({
                    height: '30px',
                    overflow: 'hidden'
                });
                $(this).html("展开");
            }
        })
    }
}