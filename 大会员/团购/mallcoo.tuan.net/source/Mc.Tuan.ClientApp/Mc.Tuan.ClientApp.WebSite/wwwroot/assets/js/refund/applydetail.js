var _oid = util.getQueryString('oid');
var _refundOrderId = util.getQueryString('refundOrderId');
var applydetail = {
    onApplyDetail: function (res) {
        if (!res) return;
        var redirect = false;
        var redirectTo = '';
        if (res.d == null || res.d.RefundOrder == null) {
            redirect = true;//未申请退款跳转申请页
            redirectTo = "/Refund/Apply?oid=" + _oid;
        }
        else {
            var refundOrder = res.d.RefundOrder;
            redirect = refundOrder.RefundStatus != 10 && refundOrder.RefundStatus != 30 && refundOrder.RefundStatus != 40 && refundOrder.RefundStatus != 90;
            if (redirect)
                switch (refundOrder.RefundStatus) {
                    case 0://未申请
                    case 20://取消退款
                        redirectTo = "/Refund/Apply?oid=" + _oid;
                        break;
                    default://其他状态跳转订单详情页
                        redirectTo = "/Order/Detail?oid=" + _oid;
                        break;
                }
        }
        if (redirect) {
            app.gotoPage($SiteDomain + $mid + redirectTo);
            return;
        }
        var data = res.d;
        var imgSrc = '';//Logo
        if (!util.isNullOrEmpty(data.TuanSmallImage))
            imgSrc = util.formatImgUrl(data.TuanSmallImage, 80, 80);
        else
            imgSrc = util.formatImgUrl(data.TuanBigImage, 80, 80, 1);
        $("#logo").attr('src', imgSrc);

        var refundOrder = res.d.RefundOrder;
        //$('#refund_content').text(res.d.TuanName);
        $('#order_name').text(data.TuanName);
        $('#order_price').text(ShowMoney(data.TuanPrice));
        $("#orderitem_count").text("×" + data.OrderItemCount);
        $("#order_totalprice").text(ShowMoney(data.OrderTotalPrice));
        $("#refund_num").text(data.RefundNum);
        $('#refund_price').text('¥'+refundOrder.Cash.toFixed(2));
        $('#refundorderid').text(refundOrder.Id);
        $('#reason').html(refundOrder.RefundReason);

        if (refundOrder.RefundStatus == 30) {
            //退款审核失败提示
            ui_ctrl.mcDialog('退款请求被驳回，请重新申请', '确定', function () {
                var postData = {
                    MallId: $mid,
                    OrderId: _oid,
                    RefundOrderId: _refundOrderId
                };
                invokeAPI($SiteDomain_API + "Refund/ResetApply", postData, {
                    successCallback: function (res) {
                        app.gotoPage($SiteDomain + $mid + "/Refund/Apply?oid=" + _oid);
                    }
                });
            })
        } else 
            if (refundOrder.RefundStatus == 40) {
                $("#reason").html(refundOrder.RefundReason +'<i class="icon-review"></i>');
                $("#btnApply").hide();
            }
    },
    init: function () {
        var postData = {
            MallId: $mid,
            OrderId: _oid,
            RefundOrderId: _refundOrderId
        };
        invokeAPI($SiteDomain_API + "Refund/ApplyDetail", postData, {
            successCallback: applydetail.onApplyDetail
        });
    },
};