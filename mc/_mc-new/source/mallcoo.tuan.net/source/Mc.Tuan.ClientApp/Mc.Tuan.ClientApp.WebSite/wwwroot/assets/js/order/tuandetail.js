var _oid = util.getQueryString('oid');//订单编号
var refunddatahref;

var couponfilterstatus = "0";

var tuandetail = {
    init: function () {
        var _this = this;
        //选项卡点击事件
        $(".couponfilterstatus").click(function () {
            $(".couponfilterstatus").removeClass().addClass("couponfilterstatus");
            $(this).addClass("cur");

            couponfilterstatus = $(this).attr("data-state");
            _this.get();
        });
        //第一个点击
        $(".couponfilterstatus").eq(0).click();
    },

    get: function () {
        var postData = {
            MallId: $mid,
            OrderId: _oid,
            CouponFilterStatus: couponfilterstatus
        };
        invokeAPI($SiteDomain_API + "Order/TuanDetail", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    tuandetail.handel_item(res.d.Order, res.d.Orders);
                }
            }
        });
    },
    handel_item: function (order, orders) {//处理详单
        var html = '';
        for (var i in orders) {
            var data = orders[i];
            if (!data.IsRefund) {
                html += 
                '<div class="grp-item">' +
                    '<div class="oitemtit"> ' +
                        '<span class="oitemstit">团购单</span><span class="f_color999 font14">（' + data.Id + '）</span>' +
                    '</div>' +
                    '<div class="groupcodebox">' +
                        '<ul>';
                for (var j in data.Coupons) {
                    var coupon = data.Coupons[j];
                    var couponStatuesClass;
                    if (coupon.CouponStatus == "未使用") {
                        couponStatuesClass = "cor-blue ";
                    } else if (coupon.CouponStatus == "已使用") {
                        couponStatuesClass = "cor-green ";
                    } else if (coupon.CouponStatus == "已过期") {
                        couponStatuesClass = "f_color666 ";
                    } else {
                        couponStatuesClass = "f_color666 ";
                    }
                    html += '<li class="dis_flex" data-name="' + coupon.Name + '" data-imgurl="' + encodeURIComponent($SiteDomain_Home + coupon.ImgUrl)
                        + '" data-code="' + coupon.CardVcode + '" name="showCard">' +
                                '<label class="marr10">券码</label><div class="box_flex"><span class="fc_default">' + coupon.CardVcode + '</span></div><span><em class="' + couponStatuesClass + ' marr10">' +
                        coupon.CouponStatus + '</em><i class="Sicon-code"></i></span>' +
                            '</li>';
                }
               html += '</ul>' +
                    '</div>' +
                  '</div>';
            } else {
                var refundStatusText;
                var refundStatusClass;

                switch (data.RefundStatus) {
                //case 0://申请退款
                case 10://待审核
                case 40://审核成功
                case 50://等待退款
                case 80://手动退款
                case 90://退款申请中
                    refundStatusClass = "cor-blue";
                    refundStatusText = "退款中";
                    break;
                case 60://退款成功
                    refundStatusClass = "cor-green";
                    refundStatusText = "退款成功";
                    break;
                }
             
                tuandetail.handel_refund(data, order);
                refunddatahref = refunddatahref + "&refundOrderId=" + data.RefundOrderId;
                //if (refundStatusText == "退款成功") {
                html +=
                    '<div class="oitembar mart10 font14">' +
                    '<label><span class="oitemstit">团购单(' + data.SequenceCodeText + ')</span><span class="f_color999 font14"></span></label><span class="' + refundStatusClass + ' fr" data-href="' + refunddatahref + '">' + refundStatusText + '<i class="arrow-r"></i></span>' +
                    '</div>'
                //} else {
                //    html +=
                //        '<div class="oitembar mart10 font14">' +
                //        '<label><span class="oitemstit">团购单' + data.SequenceCode + '</span><span class="f_color999 font14">（' + data.Id + '）</span></label><span class="' + refundStatusClass + ' fr" data-href="' + refunddatahref + '">' + refundStatusText + '<i class="arrow-r"></i></span>' +
                //        '</div>'
                //}
            }
        }
        if (order.IsCanRefund) {
            var applyUrl = $SiteDomain + $mid + '/Refund/Apply?oid=' + order.Id;
            html += '<div class="fixb_btn" data-href="' + applyUrl + '"><button class="btn2" >申请退款</button></div>';
        }
        if (order.IsAllRefunded) {
            html += '<div class="fixb_btn"><button class="btn2 disabled" >已退款</button></div>';//改样式
        }
        $('#couponlist').html(html);
    },
    handel_refund: function (data, order) {//退款处理
        if (order.OrderStatus == 0 || order.OrderStatus == 10 || order.OrderStatus == 30)
            return '';//未支付订单，不显示查看券和退款

        var refundUrl = '';//退款按钮跳转地址
        var refundText = '';//退款按钮文案
        var displayTicket = false;//显示券按钮
        var applyUrl = $SiteDomain + $mid + '/Refund/Apply?oid=' + order.Id + '&id=' + data.Id;
        var applyDetailUrl = $SiteDomain + $mid + '/Refund/ApplyDetail?oid=' + order.Id + '&id=' + data.Id;
        var indexUrl = $SiteDomain + $mid + '/Refund/Index?oid=' + order.Id + '&id=' + data.Id;
        var payCenterRefundDetailUrl = $SiteDomain_Pay + $mid + '/pay/refunddetail?id=' + data.RefundOrderId;
        switch (data.RefundStatus) {
            case 0://申请退款
                refundText = '申请退款';
                refundUrl = applyUrl;
                displayTicket = true;
                break;
            case 10://待审核
            case 90://退款申请中
                refundText = '待审核';
                if (order.PayOrderCreated)
                    refundUrl = applyDetailUrl;
                else
                    refundUrl = indexUrl;
                break;
            case 20://手动取消
                refundText = '退款失败';
                refundUrl = indexUrl;
                displayTicket = true;
                break;
            case 30://审核失败
                refundText = '审核失败';
                if (order.PayOrderCreated)
                    refundUrl = applyUrl;
                else
                    refundUrl = indexUrl;
                displayTicket = true;
                break;
            case 40://审核成功
            case 50://等待退款
            case 80://手动退款
                refundText = '退款中';
                if (order.PayOrderCreated)
                    refundUrl = payCenterRefundDetailUrl;
                else
                    refundUrl = indexUrl;
                break;
            case 60://退款成功
                refundText = '退款成功';
                if (order.PayOrderCreated)
                    refundUrl = payCenterRefundDetailUrl;
                else
                    refundUrl = indexUrl;

                break;
            case 70://退款失败
                displayTicket = true;
                refundText = '退款失败';
                if (order.PayOrderCreated)
                    refundUrl = payCenterRefundDetailUrl;
                else
                    refundUrl = indexUrl;
                break;
        }
        var str = '';
        refunddatahref = refundUrl;

        if (displayTicket)
            str = '<button class="refund grp-btn" data-href="' + refundUrl + '">' + refundText + '</button >' + ticket;
        else
            str = '<button class="def" data-href="' + refundUrl + '">' + refundText + '</button >';
        return '<div class="sp-grpbtns">' + str + '</div>';
        
    }
}
$(document).delegate("li[name=showCard]", "click", function () {
    var name = $(this).data("name");
    var url = $(this).data("imgurl");
    var code = $(this).data("code");
    ui_ctrl.mcAlert("<p class='taC'><img style='width:50%' src='" + decodeURIComponent(url) + "'/><br/><div class='mart10 taC font18'>" + code + "</div></p>", name, function () { app.pageRefresh(); });

});

var diag = function (reason) {
    ui_ctrl.mcDialog(reason, "确定", function () { });
}

