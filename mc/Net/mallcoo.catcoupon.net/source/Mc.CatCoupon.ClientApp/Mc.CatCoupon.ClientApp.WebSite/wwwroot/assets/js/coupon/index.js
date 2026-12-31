/// <reference path="../common.js" />
/// <reference path="../zepto.min.js" />
/// <reference path="../app.js" />
/// <reference path="../global.js" />
/// <reference path="CouponUtil.js" />
/// <reference path="../jquery-2.2.4.min.js" />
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
    //券类型 0：代表全部
    type: 0,
    //券状态 1：代表可用券 3：代表历史券
    UseState: 1,
    //已加载数据数量
    LoadDataCount: 0,
    //是否已调用过初始化方法
    isInit: false,
    //即将过期的券是否有数据
    isAboutToExpireCoupon:false,
    //初始化
    init: function () {
        index.isInit = true;
        index.GetAboutToExpireCoupon();
        //可用券/历史券
        $(".archtype_menu .tabs span").click(function () {
            $(this).addClass("cur").siblings().removeClass("cur");
            index.GetState($(this).data("state"));
        })
    },
    //券类别选中事件
    typeSelect: function (event, inst) {
        var text = event.valueText;
        var value = inst.getVal();
        index.GetType(value);
    },
    //获取即将到期的券
    GetAboutToExpireCoupon: function () {
        var postData = {};
        postData.MinID = index.minID;
        postData.PageSize = 999;
        postData.MallID = $mid;
        invokeAPI($SiteDomain_API + "mycoupon/GetAboutToExpireCoupon", postData, {
            successCallback: function (res) {
                if (res.d != null) {
                    index.isData = true;
                    index.isAboutToExpireCoupon = true;
                    //加载数据
                    index.LoadCouponData(res.d, "div_AboutToExpireCoupon", false);
                    $("#div_AboutToExpireCoupon").show();
                    $("#h_AboutToExpireCoupon").show();
                }
                index.minID = 0;
                index.GetNotAboutToExpireCoupon();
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
        postData.MinID = index.minID;
        postData.PageSize = index.pageSize;
        postData.MallID = $mid;
        invokeAPI($SiteDomain_API + "mycoupon/GetNotAboutToExpireCoupon", postData, {
            successCallback: function (res) {
                if (res.d == null) {
                    index.isOver = true;
                    index.isData ? $(".nodatas").hide() : $(".nodatas").show();
                    return;
                }
                if (index.isAboutToExpireCoupon) {
                    $("#h_OtherCoupon").show();
                }
                index.isData = true;
                //加载数据
                index.LoadCouponData(res.d, "div_OtherCoupon", false);
                //设置已加载数据的数量
                index.LoadDataCount += res.d.length;
                //是否结束下拉加载数据
                index.isOver = (res.d.length < index.pageSize) ? true : false;
                if (index.isOver) {
                    $('#loadmsg').html('以上为全部');
                }
                //隐藏无数据提示
                $(".nodatas").hide();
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
            minid = (minid == 0 ? item.CouponID : (item.CouponID < minid ? item.CouponID : minid));
            //取得模板
            var html = $($("#div_CouponTemplate")).clone().removeAttr("style").removeAttr("id");
            //设置券ID
            html.find("div:eq(0)").attr(CUtil.couponIDName, item.CouponID);
            //设置券ICON的CSS
            html.find("div:eq(1)").addClass("icobg" + item.Type);
            //设置券类型简称
            html.find("div:eq(3)").find("em").text(CUtil.GetCouponTypeName(item.Type));
            //跳转详情页面
            html.find("div:eq(6)").on("click", function () {
                //if (!isExpire) {
                //券删除功能去掉了，所以过期的券也从此处跳转
                CUtil.Jump(item.CouponID);
                //}
            });
            
            html.find("div:eq(6)").find("span:eq(0)").text(item.Name);
            //设置券副标题
            html.find("div:eq(6)").find("span:eq(1)").text(item.Subtitle);
            //设置有效期
            if (item.ValidityPeriodDesc && item.ValidityPeriodDesc.length > 0) {
                html.find("div:eq(6)").find("span:eq(2)").find("span:eq(0)").text(item.ValidityPeriodDesc);
            }
            else {  //没有有效期的不展示
                html.find("div:eq(6)").find("span:eq(2)").hide();
            }
            //历史券中显示“已过期”或“已使用”的标记
            if (item.UseState == 1 || item.UseState == 2 || item.UseState == 5) {
                //当券不可用时，将该券前面的图标置为灰色
                html.find("div:eq(0)").find("div[class='event_box']").addClass("ctype_ddd");

                html.find("div:eq(6)").find("span:eq(4)").show();
                //已使用
                if (item.UseState == 1) {
                    html.find("div:eq(6)").find("span:eq(4)").addClass("staleicon");
                } else if (item.UseState == 2) { //已过期
                    html.find("div:eq(6)").find("span:eq(4)").addClass("expiredicon");
                } 
            }
            else {
                html.find("div:eq(6)").find("span:eq(4)").hide();
            }
            ////判断是否在微信中没有领取并且是在微信打开
            //if ((item.WXReceiveState == 2 || item.WXReceiveState == 0) && $IsFromMp && item.WXCardID != undefined && item.WXCardID != null && item.WXCardID != "") {
            //    html.find("i:eq(2)").on("click", function (e) {
            //        //打开微信券包
            //        var openid = util.getCookie($OpenIDCookieName);
            //        mp.addWxCard($WxCardSignatureAPI, $mid, item.WXCardID, item.VCode, openid);
            //        e.stopPropagation();
            //    });
            //} else {
                html.find("i:eq(2)").hide();
            //}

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
        postData.MinID = index.minID;
        postData.PageSize = index.pageSize;
        postData.CouponTypeList = [index.type];
        postData.SearchType = index.UseState;
        postData.MallID = $mid;
        invokeAPI($SiteDomain_API + "mycoupon/GetCouponByType", postData, {
            successCallback: function (res) {
                if (res.d == null) {
                    index.isOver = true;
                    index.isData ? $(".nodatas").hide() : $(".nodatas").show();
                    return;
                }
                index.isData = true;
                //加载数据
                index.LoadCouponData(res.d, "div_OtherCoupon", false);
                //设置已加载数据的数量
                index.LoadDataCount += res.d.length;
                //是否结束下啦加载数据
                index.isOver = (res.d.length < index.pageSize) ? true : false;
                if (index.isOver) {
                    $('#loadmsg').html('以上为全部');
                }
                //隐藏无数据提示
                $(".nodatas").hide();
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
        postData.MinID = index.minID;
        postData.PageSize = index.pageSize;
        if (index.type > 0) {
            postData.CouponTypeList = [index.type];
        }
        postData.MallID = $mid;
        invokeAPI($SiteDomain_API + "mycoupon/GetHistoryCoupon", postData, {
            successCallback: function (res) {
                if (res.d == null) {
                    index.isOver = true;
                    index.isData ? $(".nodatas").hide() : $(".nodatas").show();
                    return;
                }
                index.isData = true;
                //加载数据
                index.LoadCouponData(res.d, "div_OtherCoupon", true);
                //设置已加载数据的数量
                index.LoadDataCount += res.d.length;
                //是否结束下啦加载数据
                index.isOver = (res.d.length < index.pageSize) ? true : false;
                if (index.isOver) {
                    $('#loadmsg').html('以上为全部');
                }
                //隐藏无数据提示
                $(".nodatas").hide();
                ////加载滑动删除事件（去掉券包的删除功能）
                //CUtil.SlideDeleteEvent();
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
        $(".nodatas").hide();
        $("#div_AboutToExpireCoupon").hide();
        $("#h_AboutToExpireCoupon").hide();
        $("#div_AboutToExpireCoupon").html("");
        $("#h_OtherCoupon").hide();
        $("#div_OtherCoupon").html("");
        if (index.type == 0 && index.UseState == 1) {
            index.GetAboutToExpireCoupon();
        } else if (index.type == 0 && index.UseState == 3) {
            index.GetHistoryCoupon();
        } else {
            index.GetCouponByType();
        }
    }
};