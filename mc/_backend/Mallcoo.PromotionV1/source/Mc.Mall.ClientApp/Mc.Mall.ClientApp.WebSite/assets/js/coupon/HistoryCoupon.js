/// <reference path="../zepto.min.js" />
/// <reference path="../app.js?v=1.1" />
/// <reference path="CouponUtil.js" />
;
window.$mcMoveIcon = { hasHome: true, hasRefresh: true, hasTop: true };
var hc = {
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
    //初始化
    init: function () {
        hc.GetHistoryCoupon();
    },
    //获取历史券
    GetHistoryCoupon: function () {
        //判断是否还需要继续加载数据
        if (hc.isOver) {
            return;
        }
        hc.isOver = true;
        var postData = {};
        postData.minID = hc.minID;
        postData.pageSize = hc.pageSize;
        postData.mallID = $mid;
        invokeAPI($SiteDomain_API + "coupon/GetHistoryCoupon", postData, {
            successCallback: function (res) {
                if (res != null) {
                    if (res.d == null) {
                        hc.isOver = true;
                        hc.isData ? $(".nodatas").hide() : $(".nodatas").show();;
                        return;
                    }
                    hc.isData = true;
                    if (res.d.Item1 == undefined) {
                        res.d.Item1 = res.d.m_Item1;
                        res.d.Item2 = res.d.m_Item2;
                    }
                    //加载数据
                    hc.LoadCouponData(res.d.Item1, "div_HistoryCoupon");
                    //设置已加载数据的数量
                    hc.LoadDataCount += res.d.Item1.length;
                    //是否结束下啦加载数据
                    hc.isOver = (((res.d.Item2 <= hc.pageSize) || (hc.LoadDataCount >= res.d.Item2)) ? true : false);
                    if (hc.isOver) {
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
                CUtil.Jump(item.ID);
            });
            //设置券名称
            html.find("div:eq(6)").find("span:eq(0)").text(item.Name);
            //设置副标题
            html.find("div:eq(6)").find("span:eq(1)").text(item.Subtitle);
            //设置有效期
            html.find("div:eq(6)").find("span:eq(2)").text("有效期：" + util.dateFormat(item.EnableTime, 'yyyy.MM.dd') + "-" + util.dateFormat(item.OverdueTime, 'yyyy.MM.dd'));
            //设置状态
            html.find("div:eq(6)").find("i:eq(0)").addClass("archstate" + item.UseState);
            $("#" + id).append(html);
        });
        hc.minID = minid;
    },   
};