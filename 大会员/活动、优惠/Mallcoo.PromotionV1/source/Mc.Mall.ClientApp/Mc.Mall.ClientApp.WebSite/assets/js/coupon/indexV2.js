/// <reference path="../common.js" />
/// <reference path="../zepto.min.js" />
/// <reference path="../app.js?v=1.1" />
/// <reference path="../global.js" />
/// <reference path="CouponUtil.js" />
/// <reference path="../jquery-2.2.4.min.js" />
;
window.$mcMoveIcon = { hasHome: true, hasRefresh: true, hasTop: true };
var index = {
    //每页显示的数量
    pageSize: 10,
    //最小ID
    minID: 0,
    //是否有数据
    isData: false,
    //是否结束加载数据
    isOver: false,
    //券类型 0：代表全部
    type: 0,
    //券状态 1：代表正常状态的券 2：代表非正常状态的券
    UseState: 1,
    //已加载数据数量
    LoadDataCount: 0,
    //初始化
    init: function () {
        index.GetAboutToExpireCoupon();
        $("#li_TypeAll").click(function () {
            index.GetType(0);
            $("#span_Type").text("全部分类");
            $("#div_Menu_Type").removeClass("cur");
        });
        $("#li_Type1").click(function () {
            index.GetType(1);
            $("#span_Type").text("代金券");
        });
        $("#li_Type2").click(function () {
            index.GetType(2);
            $("#span_Type").text("折扣券");
        });
        $("#li_Type3").click(function () {
            index.GetType(3);
            $("#span_Type").text("兑换券");
        });
        $("#li_Type4").click(function () {
            index.GetType(4);
            $("#span_Type").text("优惠券");
        });
        $("#li_Type5").click(function () {
            index.GetType(5);
            $("#span_Type").text("停车券");
        });
        $("#li_Normal").click(function () {
            index.GetState(1);
            $("#span_State").text("可用券");
            $("#div_Menu_State").removeClass("cur");
        });
        $("#li_History").click(function () {
            index.GetState(2);
            //$("#ul_Type li").unbind();
            $("#span_State").text("历史券");

        });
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
                    index.LoadCouponData(res.d, "div_AboutToExpireCoupon", false);
                    $("#div_AboutToExpireCoupon").show();
                    $("#h_AboutToExpireCoupon").show();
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
                        index.isData ? $(".nodatas").hide() : $(".nodatas").show();
                        //加载滑动删除事件
                        //CUtil.SlideDeleteEvent();
                        return;
                    }
                    index.isData = true;
                    if (res.d.Item1 == undefined) {
                        res.d.Item1 = res.d.m_Item1;
                        res.d.Item2 = res.d.m_Item2;
                    }
                    //加载数据
                    index.LoadCouponData(res.d.Item1, "div_OtherCoupon", false);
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
                    //CUtil.SlideDeleteEvent();
                }
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        });
    },
    //加载券数据 data:待加载的数据 id:待加载数据容器的ID  isExpire:true 已经过期 false:未过期
    LoadCouponData: function (data, id, isExpire) {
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
                if (!isExpire) {
                    CUtil.Jump(item.ID);
                }
            });
            //设置券名称
            html.find("div:eq(6)").find("span:eq(0)").text(item.Name);
            //设置券副标题
            html.find("div:eq(6)").find("span:eq(1)").text(item.Subtitle);
            //设置有效期
            html.find("div:eq(6)").find("span:eq(2)").text("有效期：" + util.dateFormat(item.EnableTime, 'yyyy.MM.dd') + "-" + util.dateFormat(item.OverdueTime, 'yyyy.MM.dd'));
            //历史券中显示“已过期”或“已使用”的标记
            if (item.UseState == 1 || item.UseState == 2) {
                html.find("div:eq(6)").find("i:eq(0)").show();
                //已使用
                if (item.UseState == 1) {
                    html.find("div:eq(6)").find("i:eq(0)").removeClass("archstate2").addClass("archstate1");
                } else if (item.UseState == 2) { //已过期
                    html.find("div:eq(6)").find("i:eq(0)").removeClass("archstate1").addClass("archstate2");
                }
            }
            else {
                html.find("div:eq(6)").find("i:eq(0)").hide();
            }
            //判断是否在微信中没有领取并且是在微信打开
            if ((item.WXReceiveState == 2 || item.WXReceiveState == 0) && $IsFromMp && item.WXCardID != undefined && item.WXCardID != null && item.WXCardID != "") {
                html.find("i:eq(2)").on("click", function (e) {
                    //打开微信券包
                    var openid = util.getCookie($OpenIDCookieName);
                    mp.addWxCard($WxCardSignatureAPI, $mid, item.WXCardID, item.VCode, openid);
                    e.stopPropagation();
                });
            } else {
                html.find("i:eq(2)").hide();
            }

            $("#" + id).append(html);
        });
        index.minID = minid;
    },
    //获取分类下的券
    GetCouponByType: function () {
        //判断是否还需要继续加载数据
        if (index.isOver) {
            return;
        }
        index.isOver = true;
        var postData = {};
        postData.minID = index.minID;
        postData.pageSize = index.pageSize;
        postData.type = index.type;
        postData._UseState = index.UseState;
        postData.mallID = $mid;
        invokeAPI($SiteDomain_API + "coupon/GetCouponByType", postData, {
            successCallback: function (res) {
                if (res != null) {
                    if (res.d == null) {
                        index.isOver = true;
                        index.isData ? $(".nodatas").hide() : $(".nodatas").show();
                        return;
                    }
                    index.isData = true;
                    if (res.d.Item1 == undefined) {
                        res.d.Item1 = res.d.m_Item1;
                        res.d.Item2 = res.d.m_Item2;
                    }
                    //加载数据
                    index.LoadCouponData(res.d.Item1, "div_OtherCoupon", false);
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
                    //CUtil.SlideDeleteEvent();
                }
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        });
    },
    //获取历史券
    GetHistoryCoupon: function () {
        //判断是否还需要继续加载数据
        if (index.isOver) {
            return;
        }
        index.isOver = true;
        var postData = {};
        postData.minID = index.minID;
        postData.pageSize = index.pageSize;
        postData.Type = index.type;
        postData.mallID = $mid;
        invokeAPI($SiteDomain_API + "coupon/GetHistoryCoupon", postData, {
            successCallback: function (res) {
                if (res != null) {
                    if (res.d == null) {
                        index.isOver = true;
                        index.isData ? $(".nodatas").hide() : $(".nodatas").show();
                        return;
                    }
                    index.isData = true;
                    if (res.d.Item1 == undefined) {
                        res.d.Item1 = res.d.m_Item1;
                        res.d.Item2 = res.d.m_Item2;
                    }
                    //加载数据
                    index.LoadCouponData(res.d.Item1, "div_OtherCoupon", true);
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
    //通过券类型查询的数据
    GetType: function (type) {
        index.type = type;
        index.Controllers();
    },
    //通过券状态查询数据
    GetState: function (state) {
        index.UseState = state;
        index.Controllers();
    },
    //路由
    Controllers: function () {
        index.minID = 0;
        index.isOver = false;
        index.isData = false;
        index.LoadDataCount = 0;
        $("#div_AboutToExpireCoupon").hide();
        $("#h_AboutToExpireCoupon").hide();
        $("#div_AboutToExpireCoupon").html("");
        $("#h_OtherCoupon").hide();
        $("#div_OtherCoupon").html("");
        if (index.type == 0 && index.UseState == 1) {
            index.GetAboutToExpireCoupon();
        } else if (index.type == 0 && index.UseState == 2) {
            index.GetHistoryCoupon();
        } else {
            index.GetCouponByType();
        }
    }
};