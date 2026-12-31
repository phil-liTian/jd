/// <reference path="../zepto.min.js" />
/// <reference path="../app.js?v=1.1" />
/// <reference path="CouponUtil.js" />
;
var index = {
    //每页显示的数量
    pageSize: 10,
    //最小ID
    minID: 0,
    //是否有数据
    isData: false,
    //是否结束加载数据
    isOver: false,
    //已加载数据数量
    LoadDataCount: 0,
    //本地存储数据Key
    localDataName: "coupon/index",
    //本地存储数据
    localData: {
        tab: "all"
    },
    //初始化
    init: function () {
        ////是否为第一次进入页面
        //if (localStorage[index.localDataName] == undefined) {
        //    localStorage[index.localDataName] = JSON.stringify(index.localData);
        //} else {
        //    localData = $.parseJSON(localStorage[index.localDataName]);
        //    index.SwitchTab(localData.tab);
        //}
        index.GetAboutToExpireCoupon();
    },
    //更新本地缓存
    UpdatelocalStorage: function () {
        localStorage[index.localDataName] = JSON.stringify(index.localData);
    },
    //获取即将到期的券
    GetAboutToExpireCoupon: function () {
        var postData = {};
        postData.minID = index.minID;
        postData.pageSize = 9999;
        postData.mallID = $mid;
        invokeAPI($SiteDomain_API + "coupon/GetAboutToExpireCoupon", postData, {
            successCallback: function (res) {
                index.minID = 0;
                index.pageSize = 10;
                index.GetNotAboutToExpireCoupon();
                if (res != null) {
                    if (res.d == null) {
                        //index.isData ? $(".nodatas").hide() : $(".nodatas").show();
                        return;
                    }
                    index.isData = true;
                    //加载数据
                    index.LoadCouponData(res.d, "div_AboutToExpireCoupon");
                    $("#div_AboutToExpireCoupon").show();
                    $("#h_OtherCoupon").show();
                }

            }
        });
    },
    //获取非即将到期的券
    GetNotAboutToExpireCoupon: function () {
        //判断是否还需要继续加载数据
        if (index.isOver) {
            return;
        }
        index.isOver = true;
        var postData = {};
        postData.minID = index.minID;
        postData.pageSize = index.pageSize;
        postData.mallID = $mid;
        invokeAPI($SiteDomain_API + "coupon/GetNotAboutToExpireCoupon", postData, {
            successCallback: function (res) {
                if (res != null) {
                    if (res.d == null) {
                        index.isOver = true;
                        index.isData ? $(".nodatas").hide() : $(".nodatas").show();;
                        return;
                    }
                    index.isData = true;
                    if (res.d.Item1 == undefined) {
                        res.d.Item1 = res.d.m_Item1;
                        res.d.Item2 = res.d.m_Item2;
                    }
                    //加载数据
                    index.LoadCouponData(res.d.Item1, "div_OtherCoupon");
                    //设置已加载数据的数量
                    index.LoadDataCount += res.d.Item1.length;
                    //是否结束下啦加载数据
                    index.isOver = (((res.d.Item2 <= index.pageSize) || (index.LoadDataCount >= res.d.Item2)) ? true : false);
                    if (index.isOver) {
                        $('#loadmsg').html('以上为全部');
                    }
                    //隐藏无数据提示
                    $(".nodatas").hide();
                    //加载滑动删除事件
                    CUtil.SlideDeleteEvent();
                }
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        });
    },
    //加载券数据 data:待加载的数据 id:待加载数据容器的ID
    LoadCouponData: function (data, id) {
        var minid = 0;
        $(data).each(function (index, item) {
            //取得最小ID
            minid = (minid == 0 ? item.ID : (item.ID < minid ? item.ID : minid));
            //取得模板
            var html = $($("#div_CouponTemplate")).clone().removeAttr("style").removeAttr("id");
            //设置券ID
            html.find("div:eq(0)").attr(CUtil.couponIDName, item.ID);
            //设置券ICON的CSS
            html.find("div:eq(1)").addClass("icobg" + item.Type);
            //设置券类型简称
            html.find("div:eq(3)").find("em").text(CUtil.GetCouponTypeName(item.Type));
            //跳转详情页面
            html.find("div:eq(6)").on("click", function () {
                //CUtil.Jump(item.ID);
            });
            //设置券名称
            html.find("div:eq(6)").find("span:eq(0)").text(item.Name);
            //设置券副标题
            html.find("div:eq(6)").find("span:eq(1)").text(item.Subtitle);
            //设置有效期
            html.find("div:eq(6)").find("span:eq(2)").text("有效期：" + util.dateFormat(item.EnableTime, 'yyyy.MM.dd') + "-" + util.dateFormat(item.OverdueTime, 'yyyy.MM.dd'));
            //判断是否在微信中没有领取并且是在微信打开
            if ((item.WXReceiveState == 2 || item.WXReceiveState == 0) && $IsFromMp && item.WXCardID != undefined && item.WXCardID != null && item.WXCardID != "") {
                html.find("i:eq(1)").on("click", function () {
                    //打开微信券包
                    var openid = util.getCookie($OpenIDCookieName);
                    mp.addWxCard($WxCardSignatureAPI, $mid, item.WXCardID, item.VCode, openid);
                });
            } else {
                html.find("i:eq(1)").hide();
            }

            $("#" + id).append(html);
        });
        index.minID = minid;
    },
    //切换选项卡
    SwitchTab: function (op) {
        switch (op) {
            case "all":
                $("#a_all").addClass("cur");
                $("#a_type").removeClass("cur");
                $("#div_coupon").show();
                $("#div_type").hide();
                $('#loadmsg').show();
                //index.init();
                index.localData.tab = "all";
                index.UpdatelocalStorage();
                break;
            case "type":
                $("#a_all").removeClass("cur");
                $("#a_type").addClass("cur");
                $("#div_coupon").hide();
                $("#div_type").show();
                $(".nodatas").hide();
                $('#loadmsg').hide();
                index.localData.tab = "type";
                index.UpdatelocalStorage();
                break;
        }
    },
    //跳转页面
    Jump: function (type) {
        app.gotoPage($SiteDomain + $mid + "/Coupon/CouponType?type=" + type);
    }
};