/// <reference path="http://res-t.mallcoo.net/mobile/js/common/1.0.0/common.js" />
/// <reference path="http://res-t.mallcoo.net/libs/zepto/1.1.6/zepto.min.js" />
/// <reference path="http://res-t.mallcoo.net/mobile/js/app/1.0.1/app.js?v=1.1" />
/// <reference path="../global.js" />
/// <reference path="CouponUtil.js" />
;

var sendCoupon = {
    //初始数据
    initData: {},
    //初始化
    init: function () {
        if (sendCoupon.initData.Verification == 3) {
            sendCoupon.GetShop();
        }        
        if (sendCoupon.initData.ConsumerHotline == "" || sendCoupon.initData.ConsumerHotline == null) {
            $("#p_ConsumerHotline").hide();
        }
        $('#btn_Receive').bind('click', function (e) {
            sendCoupon.GetCoupon();
        });
    },
    //获取商户信息
    GetShop: function () {
        var postData = {};
        invokeAPI($SiteDomain_API + "coupon/GetShopAndCommercialType?id=" + sendCoupon.initData.ID, postData, {
            successCallback: function (res) {
                if (res != null) {
                    //判断数据是否获取失败
                    if (res.m == 0) {
                        lib.showError(res.e);
                        return;
                    }
                    //循环加载商户信息
                    $(res.d).each(function (index, item) {
                        var p = $("#div_shopList").find('p:eq(0)').clone().removeAttr("style");
                        p.find('label:eq(0)').text(item.Name);
                        p.find('span:eq(0)').text(item.ShopName);
                        $("#div_shopList").find('div:eq(0)').append(p);
                    });
                    //显示商户信息
                    $("#div_shopList").removeAttr("style");
                }
            }
        });
    },
    //领券
    GetCoupon: function () {
        $('#btn_Receive').addClass("disabled").attr({ "disabled": "disabled" });
        var postData = {};
        postData.ID = util.getQueryString("id");
        postData.Type = util.getQueryString("type");
        postData.OPType = $IsFromMp ? 3 : 2;
        postData.MallID = _mid;
        invokeAPI($SiteDomain_API + "coupon/GetCoupon", postData, {
            successCallback: function (res) {
                //判断是否领取成功
                if (res.m == 1) {
                    $('#btn_Receive').text("已领取");
                    lib.mcDialog("<span style='color:#2c2c2c;'>领取成功</span>", "确定", function () {
                        app.gotoPage($SiteDomain + $mid + "/coupon/Details?couponID=" + res.d.ID);
                    });                    
                }
            },
            errorCallback: function (res) {
                //到上限啦
                if (res.m == 637) {
                    res.e = "你已经领过多次啦，不能太贪心哦！";
                }
                //扫描之后发现已经领取过啦
                if (res.m == 638) {
                    res.e = "你来晚了，券已经被领取过啦！";
                }
                $('#btn_Receive').removeClass("disabled").removeAttr("disabled");
                lib.mcDialog("<span style='color:#2c2c2c;'>" + res.e + "</span>", "确定", function () {
                });
            }
        });
    },
};