var _oid = util.getQueryString('oid');//订单编号
var _refundIndex = '/Refund/Index';//退款详情页面
var refundNum = 0;
var apply = {
    get: function () {
        var postData = {
            MallId:$mid,
            OrderId: _oid
        };
        invokeAPI($SiteDomain_API + "Refund/Detail", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    if (res.d && res.d.PayOrderCreated)
                        _refundIndex = '/Refund/ApplyDetail';//退款申请详情页，仅限支付中心退款单使用
                    var data = res.d.OrderItemDetail;
                    var imgSrc = '';//Logo
                    if (!util.isNullOrEmpty(data.TuanSmallImage))
                        imgSrc = util.formatImgUrl(data.TuanSmallImage, 80, 80);
                    else
                        imgSrc = util.formatImgUrl(data.TuanBigImage, 80, 80, 1);
                    var tuantype = data.TuanType == 1 ? '普通团购' : data.TuanType == 3 ? '秒杀' : '多人拼团';
                    $('#tuan').attr('data-href', $SiteDomain + $mid + '/Tuan/Snap?tid=' + data.TuanId + '&v=' + data.TuanVersion);
                    //$('#orderid').text(_id);
                    $("#logo").attr('src', imgSrc);
                    $('#order_name').text(data.TuanName);
                    $('#order_price').text(ShowMoney(data.TuanPrice));
                    $("#orderitem_count").text("×" + data.OrderItemCount);
                    $("#order_totalprice").text(ShowMoney(data.OrderTotalPrice));
                    $("#total_num").text(data.RefundOrderItemCount);
                    $('#price').val(data.TuanPrice);
                    $('#totalnum').val(data.RefundOrderItemCount);

                    $('#mc_count').mcCount({//计算总价和剩余数量
                        max: data.RefundOrderItemCount,
                        min: 0,
                        callback: function (v) {
                            calculate(v);
                        }
                    });
                    calculate(0);//初始化时候，先计算一次
                    //已经没有退款审核失败逻辑
                    //if (res.d.RefundOrder != null && res.d.RefundOrder.RefundStatus == 30) {
                    //    //退款审核失败提示
                    //    ui_ctrl.mcDialog('退款请求被驳回，请重新申请', '确定', function () {
                    //        var postData = {
                    //            MallId: $mid,
                    //            OrderId: _oid,
                    //            OrderItemId: _id
                    //        };
                    //        invokeAPI($SiteDomain_API + "Refund/ResetApply", postData, {
                    //            successCallback: function (res) {
                    //                app.pageRefresh();
                    //            }
                    //        });
                    //    })
                    //}
                }
            }
        });
    }
}
$(document).tapDelegate('#apply', function () {
    $("#apply").attr("disabled", "disabled");
    $("#apply").addClass("disabled");
    if (refundNum == 0) {
        lib.showError("退款数量不能为0");
        $("#apply").removeAttr("disabled");
        $("#apply").removeClass("disabled");
        return;
    }
    var text = $('#text').val();
    if (util.isNullOrEmpty(text)) {
        lib.showError("请先填写退款理由");
        $("#apply").removeAttr("disabled");
        $("#apply").removeClass("disabled");
        $('#text').focus();
        return;
    }
    var postData = {
        MallId: $mid,
        OrderId: _oid,
        RefundNum: refundNum,
        RefundReason: text
    };
    invokeAPI($SiteDomain_API + "Refund/Apply", postData, {
        successCallback: function (res) {
            if (res != null && res.m == 1) {
                app.gotoPage($SiteDomain + $mid + _refundIndex + "?oid=" + _oid + "&refundOrderId=" + res.d);//跳转退款详情页
            } 
        }
    });
});

//计算价格
function calculate(v) {
    var price = $('#price').val();
    var total = (v * price).toFixed(2);
    $('#all-price').html(total);
    //$('#apply').html('￥' + total);
    var new_total_num = parseInt($('#totalnum').val()) - v;
    $("#total_num").text(new_total_num);
    refundNum = v;
    if (v == 0) {
        $("#apply").attr("disabled", "disabled");
        $("#apply").addClass("disabled");
    } else {
        $("#apply").removeAttr("disabled");
        $("#apply").removeClass("disabled");
    }
};