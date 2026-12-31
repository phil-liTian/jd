var _oid = util.getQueryString('oid');//订单编号
var pay_type;//支付方式
var payCash;//支付现金
var ordertime;//下订单的时间
var sign;//支付签名

var payment = {
    get: function () {
        var postData = {
            MallId: $mid,
            OrderId: _oid
        };
        invokeAPI($SiteDomain_API + "Order/Detail", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    payment.status_handel(res.d.Order, res.d.RefundOrder, res.d.Phone);
                    payment.OrderItem_handel(res.d.Order, res.d.Orders);
                    payment.order_handel(res.d.Order);
                    payCash = res.d.Order.PayCash;
                    ordertime = util.dateFormat(new Date(res.d.Order.CreateTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");
                    sign = res.d.Sign;
                }
            }
        })
    },
    status_handel: function (order, RefundOrder, phone) {//状态处理:  正常未支付 订单超时 订单超时但用户已支付
        if (order.OrderStatus == 0 || order.OrderStatus == 10) {//正常未支付
            $('#pay-time').show();
            countdown(+new Date(order.ExpireTimestamp * 1000));
            pay_type = order.Channel;
            if (order.Channel == 2 || order.Channel == 10) {//支付宝
                $('#pay-type').html('支付方式<span class="fr">支付宝</span>');
            } else {//微信
                $('#pay-type').html('支付方式<span class="fr">微信</span>');
            }
            $('#pay-type').show();
            $('#total').html('<em>¥</em>' + order.TotalPrice.toFixed(2));
            $('#pay').show();
        } else if (order.OrderStatus == 30) {
            if (order.CashPayStatus == 10) {//订单超时
                $('#fail').show();
                //跳转团购列表页
                $('.icon-back_previous').removeAttr('data-back').attr('href', $SiteDomain + $mid + "/tuan/index")
            } else if (order.CashPayStatus == 20) {//订单超时但用户已支付
                refundflow.render(RefundOrder, order, phone, 'refundLogTemplate', 'ref_pro');
                
                var refundChannel = '原路径';
                if (RefundOrder.RefundStatus == 60) {//退款成功
                    if (RefundOrder.RefundFlow == 2) {//手动退款
                        if (RefundOrder.ManualRefundChannel) refundChannel = RefundOrder.ManualRefundChannel;
                    }
                }
                $('#ref_type').text("退款形式：" + refundChannel);
                $('#ref_type').show();
                $('#ref_pro').show();
                $('#fail-pay').html('<i class="Sicon-failure"></i>订单超时支付，已' + refundChannel + '返回请等待到账').show();
            }
        } else {
            app.gotoPage($SiteDomain + $mid + "/order/detail?oid=" + order.Id);
        }

    },
    order_handel: function (order) {//订单信息处理
        $('#order-id').text(order.Id);
        $('#order-time').text(util.dateFormat(new Date(order.CreateTimestamp * 1000), "yyyy-MM-dd HH:mm:ss"));
        $('#order-count').text(order.Count);
        $('#order-total').text('￥' + order.TotalPrice.toFixed(2));
    },
    OrderItem_handel: function (order, orders) {//订单详单处理
        var html = '';
        var imgSrc = '';//Logo
        if (!util.isNullOrEmpty(order.TuanSmallImage))
            imgSrc = util.formatImgUrl(order.TuanSmallImage, 160, 160);
        else
            imgSrc = util.formatImgUrl(order.TuanBigImage, 750, 312, 1);
        var title = order.TuanName;
        var Price = order.TuanPrice.toFixed(2);
        var tuan_href = $SiteDomain + $mid + '/Tuan/Snap?tid=' + order.TuanId + '&v=' + order.TuanVersion;
        if (orders != null && orders.length > 0) {
            for (var i in orders) {
                html += '<div class="grp-item mart10"><div class="grp-nubr font14"><span class="type">订单项 </span><span class="ord-nub fr">' + orders[i].Id + '</span></div><div class="flm-inner dis_box" data-href="' + tuan_href + '"><div class="pic"><img src="' + imgSrc + '" alt="" width="80px" height="80px"></div><div class="flm-box box_flex"><p class="tit font16">' + title + '</p><p class="fc_default font14 price">¥' + Price + '</p></div></div></div>';
            }
        }
        $('#orders').html(html);
    },
}

//倒计时处理
var countdown = function (end) {//obj:dom对象 end:过期时间
    var now = +new Date();
    if (now < end) {
        var leftTime = parseInt((end - now) / 1000);
        var s = leftTime % 60;//秒
        var m = parseInt(leftTime / 60);//分

        var html = '<i class="Sicon-time"></i>请在' + m + '分' + s + '秒内完成支付，超时将取消订单';
        $('#pay-time').html(html);

        setTimeout(function () {
            countdown(end);
        }, 1000);
    } else {
        ui_ctrl.mcDialog("订单已经取消，请重新下单", "确定", function () {
            app.backPage();
        })
    }
}
    
//点击支付
$(document).tapDelegate('#btn-pay', function () {
    var curHttpProtocol = window.location.protocol;
    var reUrl = curHttpProtocol + $SiteDomain + $mid + "/order/success?pid=" + _oid;
    var faUrl = curHttpProtocol + $SiteDomain + $mid + "/order/failure?pid=" + _oid;
    var re = encodeURIComponent(reUrl);
    var fa = encodeURIComponent(faUrl);
    switch (pay_type) {
        case 2://支付宝客户端
            if (_type != 1 && _type != 2) {
                ui_ctrl.showError('请在App中打开进行支付');
                return false;
            }
            var strUrl = encodeURIComponent(curHttpProtocol + $SiteDomain_API + 'Order/GetPayToken?MallId=' + $mid + '&OrderId=' + _oid + '&SuccessCallbackUrl=' + re + '&FailCallbackUrl=' + fa + '&datasource=' + _type + '&_token=' + $token);
            appNative.pay.alipay(strUrl, re);
            break;
        case 10://支付宝Wap
            AliPayWap(_oid, reUrl, faUrl);
            break;
        case 8://微信公众平台
            if (_type != 5) {
                ui_ctrl.showError('请在微信中打开进行支付');
                return false;
            }
            var strUrl = $SiteDomain_Home + "pay/WXPay?_mid=" + _mid + "&oid=" + _oid.substr(3) + "&orderNo=" + _oid + "&price=" + payCash + "&api=" + encodeURIComponent('SPTuan/Pay/GetPayToken') + "&murl=" + re + "&createTime=" + ordertime + '&md5Str=' + sign + '&ptr=3';
            app.gotoPage(strUrl);
            break;
        case 9://微信开放平台
            if (_type != 1 && _type != 2) {
                ui_ctrl.showError('请在App中打开进行支付');
                return false;
            }
            var strUrl = encodeURIComponent(curHttpProtocol + $SiteDomain_API + 'Order/GetPayToken?MallId=' + $mid + '&OrderId=' + _oid + '&SuccessCallbackUrl=' + re + '&FailCallbackUrl=' + fa + '&datasource=' + _type + '&_token=' + $token);
            appNative.pay.weixinpay(strUrl, re);
            break;
    }
});


var AliPayWap = function (oid, curl, murl) {
    /**
     * 支付宝Wap支付
     * @param {oid:long} 订单ID.
     * @param {curl:string} 成功后跳转地址
     * @param {murl:string} 终止付款跳转地址
     */

    var postData = {
        MallId:$mid,
        OrderId: oid,
        SuccessCallbackUrl: curl,
        FailCallbackUrl: murl,
        OpenId: '',
        datasource: _type
    };
    invokeAPI($SiteDomain_API + "Order/GetPayToken", postData, {
        successCallback: function (res) {
            if (res != null && res.m == 1) {
                var url = "http://wappaygw.alipay.com/service/rest.htm?" + res.d.sn;
                app.gotoPage(url);
            } else {
                ui_ctrl.showError(data.e);
            }
        }
    })
}