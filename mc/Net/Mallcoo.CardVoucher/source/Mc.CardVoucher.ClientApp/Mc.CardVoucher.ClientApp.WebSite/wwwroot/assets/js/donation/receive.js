
//券转赠领取页面js
var receive = {
    //获取转赠记录详情
    getDetail: function () {
        var postData = {
            MallID: $mid,
            DonationNo: util.getQueryString("donationno")
        };
        invokeAPI($SiteDomain_API + "donation/GetByNo", postData, {
            successCallback: function (res) {
                $("#div_mallInfo").html(mallInfoTemp(res.d));
                $("#div_userInfo").html(userInfoTemp(res.d));
                $("#div_couponInfo").html(couponInfoTemp(res.d));

                //是否登陆
                if (!res.d.IsLogin) {
                    $("#p_loginTit").show();
                }

                //处理分享信息
                receive.hangdleShare(res.d);
            },
            errorCallback: function (res) {
                receive.errorCallback(res);
            }
        });
    },
    //领取转赠
    receiveDonation: function () {
        var postData = {
            MallID: $mid,
            DonationNo: util.getQueryString("donationno")
        };
        invokeAPI($SiteDomain_API + "donation/receive", postData, {
            successCallback: function (res) {
                lib.showTip("领取成功");

                setTimeout(function () {
                    //跳转到券包
                    app.gotoPage($SiteDomain + $mid);
                }, 1000)
            },
            errorCallback: function (res) {
                receive.errorCallback(res);
            }
        });
    },
    //ajax统一错误处理
    errorCallback: function (res) {
        $("#div_couponInfo").hide();
        $("#div_getCoupon").hide();
        switch (res.m) {
            case 7507:
                receive.alterErrMsg("此券转赠已被领取");
                break;
            case 616:
                receive.alterErrMsg("此券已被使用了");
                break;
            case 617:
                receive.alterErrMsg("此券已过期了");
                break;
            default:
                lib.showError(res.e);
                break;
        }
    },
    //错误弹窗提示
    alterErrMsg: function (msg) {
        var str = "<p class='taC'>"
            + "<img src=" + $DynamicImagePath +"'sp_mall/69m9ye77-77ff-4c8a-a122-eed063699f9e.png' width='148px'/><br/>"
            + "<div class='mart10 taC font14 f_color999'>您来晚了，" + msg + "…<br>去商场看看其他精彩内容吧~~</div></p>"
        ui_ctrl.mcAlert(str, "领取失败", receive.gotoMore, "去看看更多内容");
    },
    //失败跳转
    gotoMore: function () {
        app.gotoPage($SiteDomain_Home + $mid);
    },
    //跳转登陆
    gotoLogin: function () {
        app.gotoPage($AcceptTokenUrl);
    },
    //获取转赠人姓名
    getBestowName: function (bestowName) {
        if (util.isNullOrEmpty(bestowName)) {
            bestowName = "";
        }
        if (bestowName.toLowerCase().indexOf("mallcoo") == 0) {
            bestowName = "";
        }
        return bestowName;
    },
    //获取转赠人logo
    getBestowLogo: function (bestowLogo) {
        if (bestowLogo == null || bestowLogo == "") { return ""; }

        if (bestowLogo.indexOf("//") >= 0) { return bestowLogo; }

        return util.formatImgUrl(bestowLogo, 70, 70, 0, 100, "jpg");
    },
    //处理微信中的分享信息
    hangdleShare: function (data) {
        if (!$IsFromMp) { return; }

        $mcShare = {
            Title: "送给你一张" + data.DonationCouponInfo.TypeDesc + "，快收下吧",
            Content: "您的好友" + receive.getBestowName(data.BestowName) + "送您一张" + data.DonationCouponInfo.TypeDesc + "快领到券包使用吧",
            Image: $SiteDomain + "assets/images/coupon_share.png",
            URL: $SiteDomain + $mid + "/donation/receive?donationno=" + util.getQueryString("donationno")
        };
        mcWeiXinShare.wxShareMsg();
    },
    //初始化
    init: function () {
        //获取转赠记录信息
        receive.getDetail();

        //绑定 领取到券包 按钮点击事件
        $(document).delegate("#getarch", "click", receive.receiveDonation);

        //跳转到登陆
        $(document).delegate("#p_loginTit", "click", receive.gotoLogin);
    }
}
