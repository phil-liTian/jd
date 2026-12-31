var _oid = util.getQueryString('oid');//订单编号
var _id = util.getQueryString('id');//详单编号
var _channelInfos = {//渠道信息
    "88": {
        name: '支付宝',//渠道名字
    },
    "89": {
        name: '支付宝',
    },
    "10": {
        name: '支付宝',
    },
    "2": {
        name: '支付宝',
    },
    "8": {
        name: '微信',
    },
    "9": {
        name: '微信',
    },
};

var index = {
    get: function () {
        var postData = {
            MallId: $mid,
            OrderId: _oid,
            OrderItemId: _id
        };
        invokeAPI($SiteDomain_API + "Refund/Detail", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    var data = res.d.OrderItemDetail;
                    var imgSrc = '';//Logo
                    if (!util.isNullOrEmpty(data.TuanSmallImage))
                        imgSrc = util.formatImgUrl(data.TuanSmallImage, 160, 160);
                    else
                        imgSrc = util.formatImgUrl(data.TuanBigImage, 750, 312, 1);
                    var tuantype = data.TuanType == 1 ? '普通团购' : data.TuanType == 3 ? '秒杀' : '多人拼团';
                    $('#tuan').attr('data-href', $SiteDomain + $mid + '/Tuan/Snap?tid=' + data.TuanId + '&v=' + data.TuanVersion);
                    $('#ord-num').text(_id);
                    $("#logo").attr('src', imgSrc);
                    $('#order_name').text(data.TuanName);
                    $('#order_price').text(data.TuanPrice.toFixed(2));
                    $('#order_delprice').text('￥' + data.MarketPrice.toFixed(2));
                    $('#order_type').text(tuantype);

                    var refund = res.d.RefundOrder;
                    $('#refund_price').text('￥' + refund.Cash.toFixed(2));
                    $('#apply_time').text(util.dateFormat(new Date(refund.ApplyTimestamp * 1000), "yyyy-MM-dd HH:mm:ss"));
                    $('#reason').text(refund.RefundReason);
                    if (!refund.RefundFlow || refund.RefundStatus == 0 || refund.RefundStatus == 10 || refund.RefundStatus == 20 || refund.RefundStatus == 30) {
                        index.handel(refund, data.RefundAvailable);
                    } else {
                        $('#foot_btn').hide();
                        index.renderPayCenterRefundOrder(refund, data, res.d.Phone);
                    }

                }
            }
        });
    },
    handel: function (refund, RefundAvailable) {//根据状态判断退款进度
        var status = refund.RefundStatus;
        var html = '';
        var applyTime = util.dateFormat(new Date(refund.ApplyTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");//申请退款时间
        var auditTime = util.dateFormat(new Date(refund.AuditTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");//退款审核时间
        var refundTime = util.dateFormat(new Date(refund.RefundTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");//退款时间
        var usercancelTime = util.dateFormat(new Date(refund.UserCancelTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");//用户撤销时间
        if (status == 0 || status == 10) {
            html = '<li class="act fc_default"><p class="ref-schd-tit font14">正在审核中，预计1天内得到答复</p><p class="ref-schd-time">' + applyTime + '</p></li>';
            $('#foot_btn').html('<button class="s_btn_lg font16 s_btn_50" onclick="cancelRefund()">取消退款</button>');
        } else if (status == 20) {
            html = '<li class="act fc_default"><p class="ref-schd-tit font14">您已取消退款</p><p class="ref-schd-time">' + usercancelTime + '</p></li><li><p class="ref-schd-tit font14">正在审核中，预计1天内得到答复</p><p class="ref-schd-time">' + applyTime + '</p></li>';
            if (RefundAvailable)
                $('#foot_btn').html('<button class="s_btn_lg font16 s_btn_50" data-href="' + $SiteDomain + $mid + '/Refund/Apply?oid=' + _oid + '&id=' + _id + '">重新退款</button>');
            else
                $('#foot_btn').hide();
        } else if (status == 30) {
            html = '<li class="act fc_default"><p class="ref-schd-tit font14">审核失败，您的申请已被驳回，详情请拨打客服热线</p><p class="ref-schd-time">' + auditTime + '</p></li><li><p class="ref-schd-tit font14">正在审核中，预计1天内得到答复</p><p class="ref-schd-time">' + applyTime + '</p></li>';
            if (RefundAvailable)
                $('#foot_btn').html('<button class="s_btn_lg font16 s_btn_50" data-href="' + $SiteDomain + $mid + '/Refund/Apply?oid=' + _oid + '&id=' + _id + '">重新退款</button>');
            else
                $('#foot_btn').hide();
        } else if (status == 40 || status == 50) {
            html = '<li class="act fc_default"><p class="ref-schd-tit font14">审核完成，正在发起退款</p><p class="ref-schd-time">' + auditTime + '</p></li><li><p class="ref-schd-tit font14">正在审核中，预计1天内得到答复</p><p class="ref-schd-time">' + applyTime + '</p></li>';
            $('#foot_btn').hide();
        } else if (status == 60) {
            html = '<li class="act fc_default"><p class="ref-schd-tit font14">审核完成，钱款将在1-7个工作日内返还您的账户</p><p class="ref-schd-time">' + refundTime + '</p></li><li><p class="ref-schd-tit font14">审核完成，正在发起退款</p><p class="ref-schd-time">' + auditTime + '</p></li><li><p class="ref-schd-tit font14">正在审核中，预计1天内得到答复</p><p class="ref-schd-time">' + applyTime + '</p></li>';
            $('#foot_btn').hide();
        } else if (status == 70) {
            html = '<li class="act fc_default"><p class="ref-schd-tit font14">退款失败，详情请拨打客服热线</p><p class="ref-schd-time">' + refundTime + '</p></li><li><p class="ref-schd-tit font14">审核完成，正在发起退款</p><p class="ref-schd-time">' + auditTime + '</p></li><li><p class="ref-schd-tit font14">正在审核中，预计1天内得到答复</p><p class="ref-schd-time">' + applyTime + '</p></li>';
            if (RefundAvailable)
                $('#foot_btn').html('<button class="s_btn_lg font16 s_btn_50" data-href="' + $SiteDomain + $mid + '/Refund/Apply?oid=' + _oid + '&id=' + _id + '">重新退款</button>');
            else
                $('#foot_btn').hide();
        }
        $('#refundFlow').html(html);
    },
    //展示支付中心退款单
    renderPayCenterRefundOrder: function (refundOrder, orderItem, phone) {
        refundflow.render(refundOrder, orderItem, phone, 'refundLogTemplate', 'refundFlow');
        if (refundOrder.RefundStatus == 60) {//退款成功
            if (refundOrder.RefundFlow == 2) {//手动退款
                if (refundOrder.ManualRefundChannel) $('#refundChannel').html(refundOrder.ManualRefundChannel);
            }
        } else if (refundOrder.RefundStatus == 70) {//退款失败
            if (orderItem.RefundAvailable) {
                index.showRefundBtn();
            }
        }
    },
    //显示底部重新退款按钮
    showRefundBtn: function () {
        $('#foot_btn').html('<button class="s_btn_lg font16 s_btn_50" data-href="' + $SiteDomain + $mid + '/Refund/Apply?oid=' + _oid + '&id=' + _id + '">重新退款</button>');
        $('#foot_btn').show();
    }
}

//取消退款
var cancelRefund = function () {
    var postData = {
        MallId: $mid,
        OrderItemId: _id
    };
    invokeAPI($SiteDomain_API + "Refund/Cancel", postData, {
        successCallback: function (res) {
            if (res != null && res.m == 1) {//取消退款成功
                app.gotoPage($SiteDomain + $mid + "/order/detail?oid=" + _oid);//跳转到订单详情页
            }
        }
    });
}