//券详情的商户信息展示
var data;
var shopInfo = {
    Verification:0, //核销方
    //获取商户信息（根据券规则ID）
    GetShop: function (cvrID, verification) {
        shopInfo.Verification = verification;
        var postData = {};
        invokeAPI($SiteDomain_API + "mycoupon/GetShopByCVRID?cvrID=" + cvrID + "&mallID=" + $mid, postData, {
            successCallback: function (res) {
                shopInfo.DataConduct(res);
            }
        });
    },
    //获取商户信息（根据券ID）
    GetShopByCouponID: function (couponID, verification) {
        shopInfo.Verification = verification;
        var postData = {};
        invokeAPI($SiteDomain_API + "mycoupon/GetShopByCouponID?couponID=" + couponID + "&mallID=" + $mid, postData, {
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
    //获取适用范围中的所有不重复商场ID
    GetMallIDs: function (mallShopList) {
        if (!mallShopList || mallShopList.length == 0) { return; }

        var mallIDs = [];
        for (var i = 0; i < mallShopList.length; i++) {
            var mallID = mallShopList[i].MallID;
            if ($.inArray(mallID, mallIDs) == -1) {
                mallIDs.push(mallID);
            }
        }

        return mallIDs;
    },
    //获取适用范围中指定商场的所有商场及商户信息
    GetShopListForMall: function (mallID, mallShopList) {
        var shopListForMall = [];
        for (var i = 0; i < mallShopList.length; i++) {
            if (mallID != mallShopList[i].MallID) { continue; }

            shopListForMall.push(mallShopList[i]);
        }

        return shopListForMall;
    },
    //初始化商户信息相关动画
    InitShopAnimation: function () {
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
        });

        //商场 展开/收起 点击事件
        $('.applyshop-item .applyshop-btn').on('click', function (e) {
            var $this = $(e.currentTarget),
                $btnTxt = $this.find('.btnTxt'),
                $arrBtn = $this.find('.arrBtn'),
                $con = $this.parents('.applyshop-tit').next('.con'),
                bool = $arrBtn.hasClass('arr-down'),
                txt = bool ? '收起' : '展开'

            $btnTxt.text(txt);
            $arrBtn.toggleClass('arr-down', !bool).toggleClass('arr-up', bool);
            $con.toggleClass('applyhide');
        });

        //默认将第一个商场展开
        $('.applyshop-item .applyshop-btn').first().trigger("click");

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
        });
    }
}