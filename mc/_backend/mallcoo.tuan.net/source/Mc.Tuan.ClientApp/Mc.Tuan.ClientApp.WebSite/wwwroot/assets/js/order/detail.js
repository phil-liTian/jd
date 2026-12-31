var _oid = util.getQueryString('oid');//订单编号
var phone = '';

var detail = {
    get: function () {
        $('#order_id').text(_oid);
        var postData = {
            MallId: $mid,
            OrderId: _oid
        };
        invokeAPI($SiteDomain_API + "Order/Detail", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    if (res.d.Order.OrderStatus == 0 || res.d.Order.OrderStatus == 10) {
                        
                        if (res.d.NewPay) {//显示底部去支付按钮
                            if (res.d.Order.PayOrderCreated) {
                                var payUri = GetNewPayUri(res.d.Order.PayOrderId);//支付页
                                $('#paybtn').attr('data-href', payUri);
                                $('#paydiv').show();
                            } else {
                                $('#paybtn').tapDelegate(detail.createPayOrder);
                                $('#paydiv').show();
                            }
                        } else {//跳转到未付款状态页
                            app.gotoPage($SiteDomain + $mid + "/order/Payment?oid=" + _oid);
                            return;
                        }
                    }
                    var tuandetailurl = $SiteDomain + $mid + "/order/TuanDetail?oid=" + _oid;
                    var order_status = "";
                    switch (res.d.Order.OrderStatus) {
                    case 0://初始化
                    case 10://待支付
                        order_status = '待支付';
                        break;
                    case 40://已支付
                    case 60://已完成
                        order_status = '已支付';
                        break;
                    default:
                        order_status = '订单关闭';
                        break;
                    }
                    detail.handel_item(res.d.Order, res.d.GoodsInfos, order_status);
                    if (order_status == '待支付') {
                        $('#pay-time').show();
                        countdown(+new Date(res.d.Order.ExpireTimestamp * 1000), +new Date(res.d.Order.ServiceTimestamp * 1000));
                    }
                    if (order_status != '已支付') {
                        $('#order_status').text(order_status);
                        $('#liOrderStatus').show();
                    } else {
                        var paydetailhref = GetNewPayUri(_oid);
                        $('#paydetailhref').attr('data-href', paydetailhref);
                        $('#tuanDetailCheckDiv').show();
                        $('#tuanDetailCheckDiv').attr('data-href', tuandetailurl);
                    }
                    
                    var order = res.d.Order;
                    $('#order_time').text(util.dateFormat(new Date(order.CreateTimestamp * 1000), "yyyy-MM-dd HH:mm:ss"));
                    var tuan_type = order.TuanType == 1 ? '团购' : '秒杀';
                    $('#tuan_type').text(tuan_type);

                    if (res.d.IsOpenBuyerMsg) {
                        var buyerMsgTitle = "买家留言";
                        if (order.BuyerMsgTitle != "") {
                            buyerMsgTitle = order.BuyerMsgTitle;
                        }
                        $("#buyerMsgTitle").text(buyerMsgTitle);

                        var buyerMsg = "无";
                        if (order.BuyerMsg != "") {
                            buyerMsg = order.BuyerMsg;
                        }
                        $("#buyer_Msg").text(buyerMsg);

                        $("#liBuyerMsg").show();
                    }
                    {
                        $("#liBuyerMsg").hide;
                    }
                    //商场电话
                    if (!util.isNullOrEmpty(res.d.Phone) && order.OrderStatus !=10) {
                        $('#phone').show();
                        phone = res.d.Phone;
                    }
                    if (order.PayOrderCreated && order.OrderStatus != 0 && order.OrderStatus != 10 && order_status != '订单关闭') {//显示支付明细链接
                        $('#paydetailhref').show();
                    }
                }
            }
        });
    },
    handel_item: function (order, orders, order_status) {//处理详单
        var html = '';
        var imgSrc = '';//Logo
        if (!util.isNullOrEmpty(order.TuanSmallImage))
            imgSrc = util.formatImgUrl(order.TuanSmallImage, 80, 80);
        else
            imgSrc = util.formatImgUrl(order.TuanBigImage, 80, 80, 1);
        var title = order.TuanName;
        var tuantype = order.TuanType == 1 ? '普通团购' : order.TuanType == 3 ? '秒杀' : '多人拼团';
        var tuan_href = $SiteDomain + $mid + '/Tuan/Snap?tid=' + order.TuanId + '&v=' + order.TuanVersion;
        var orderCount = order.Count;
        var orderTotalPrice = ShowMoney(order.TotalPrice);
        var isPaid = false;
        var order_status_text = order_status;
        if (order_status == "已支付") {
            isPaid = true;
            order_status_text = "";
        } 
        if (order_status == "待支付") {
            html +='<div class="flm-prot font14" style="display: none" id="pay-time"><i class="Sicon-time"></i>请在14分52秒内完成支付，超时将取消订单</div>';// 添加倒计时
        }
        html += '<div class="grp-item">' +
                    '<div class="flm-inner dis_box" data-href="' + tuan_href + '">' +
                        '<div class="pic">' +
                            '<img src="' + imgSrc + '" alt="" width="100%">' +
                        '</div>' +
                        '<div class="flm-box box_flex">' +
                            '<p class="tit font16">' + title + '</p>' +
                            '<p class="fc_default spgrp-pirce">' +
                            '<span class="font18">' + ShowMoney(order.TuanPrice) + '</span>' +
                               '<span class="type fr font14">×' + orderCount + '</span>' +
                            '</p>' +
                        '</div>' +
                     '</div>' +
                '</div>';
        html += '<div class="grptotal"><span class="cor-blue lword">' + order_status_text + '</span><span class="fr">小计：<strong class="fc_default">' + orderTotalPrice + '</strong></span></div>';

        html += '<div class="groupwords">' +
                    '<div class="tit font16">团购物品</div>' +
                        '<div class="purchaselist">';
        for (var i in orders) {
            var data = orders[i];
            var useStr = "";
            if (order_status == "已支付") {
                if (data.RemainingCount == 0) {//使用完
                    useStr = '<div class="codeboxs">' +
                        '<i class="Sicon-code"></i>' +
                        '<div class="lnum"><em class="fc_default">' + data.RemainingCount + '</em>/' + data.TotalCount + '张</div>' +
                        '</div>';
                }
                else if (data.TotalCount == data.RemainingCount) {//未使用
                    useStr = '<div class="codeboxs" data-name="' + data.GoodsName + '" data-imgurl="' + encodeURIComponent($SiteDomain_Home + data.ImageUrl) + '" data-code="' + data.CardVcode + '" name="showCard">' +
                                '<i class="Sicon-code"></i>' +
                                '<div class="lnum">' + data.TotalCount + '张</div>' +
                             '</div>';
                }else if (data.TotalCount > data.RemainingCount) {//部分使用
                    useStr = '<div class="codeboxs" data-name="' + data.GoodsName + '" data-imgurl="' + encodeURIComponent($SiteDomain_Home + data.ImageUrl) + '" data-code="' + data.CardVcode + '" name="showCard">' +
                                '<i class="Sicon-code"></i>' +
                                '<div class="lnum"><em class="fc_default">' + data.RemainingCount + '</em>/' + data.TotalCount + '张</div>' +
                             '</div>';
                }
            }
            html+= ' <div class="event_bar">' +
                        '<div class="event_icon">' + data.CardVoucherTypeShort + '</div>' +
                        '<div class="inner">' +
                            '<div class="event_title font16">' + data.GoodsName + '</div>' +
                            '<div class="event_time">' + data.ExpDate + '</div>' +
                        '</div>' +
                        useStr +
                    '</div>';
        }

        html +=         '</div>' +
                    '</div>' +
                '</div>';
      
        $('#orderitem').html(html);
    },
    createPayOrder: function () {
        var postData = {
            MallId: $mid,
            SSL: 'https:' == document.location.protocol,
            Id: _oid,
        };
        var paybtn = $('#paybtn');
        if (paybtn[0].committing) return false;
        paybtn[0].committing = true;
        paybtn.css("background-color", "#cccccc !important");
        invokeAPI($SiteDomain_API + "Order/CreatePayOrder", postData, {
            successCallback: function (res) {
                if (res != null && res.m == 1) {
                    var href = GetNewPayUri(_oid);//跳转支付页
                    app.gotoPage(href);
                } else {
                    paybtn[0].committing = false;
                    paybtn.removeAttr("style");
                }
            },
            errorCallback: function (res) {
                paybtn[0].committing = false;
                paybtn.removeAttr("style");
            }
        });
    }
}


//倒计时处理
var countdown = function (end, service) {//obj:dom对象 end:过期时间戳,service:系统时间戳
    var now = +new Date();
    //获取系统时间和本地时间的差额
    var timeSpan = service - now;
    var timer = setInterval(function () {
        //获取此刻服务器时间
        var nowServiceTime = new Date().getTime()+timeSpan;
        //获得结束时间与当前服务器时间的差值
        var spanMillisecond = end - nowServiceTime;
        //剩余秒数
        var spanSecond = spanMillisecond / 1000;
        if (spanSecond > 0) {
            var s = parseInt(spanSecond % 60);//秒
            var m = parseInt(spanSecond / 60);//分
            var html = '<i class="Sicon-time"></i>请在' + m + '分' + s + '秒内完成支付，超时将取消订单';
            $('#pay-time').html(html);
        }
        else {
            clearInterval(timer);
            ui_ctrl.mcDialog("订单已经取消，请重新下单", "确定", function () {
                app.backPage();
            })
        }
    }, 1000);
}


$('#phone').tapDelegate(function() {
    if ($IsFromApp) {
        appNative.device.phoneCall(phone);
    } else {
        $('#call').attr('href', 'tel:' + phone);
    }
});
$(document).delegate("div[name=showCard]", "click", function () {
    var name = $(this).data("name");
    var url = $(this).data("imgurl");
    var code = $(this).data("code");
    ui_ctrl.mcAlert("<p class='taC'><img style='width:50%' src='" +decodeURIComponent(url)+ "'/><br/><div class='mart10 taC font18'>"+code+"</div></p>", name,
        function () { app.pageRefresh();});

});
//取消订单
$(document).delegate("button[name=cancelOrder]", "click", function () {
    var postData = {
        MallId: $mid,
        OrderId: _oid
    };
    ui_ctrl.mcConfirm("确定取消订单吗？", "", function () {
        invokeAPI($SiteDomain_API + "Order/CancelOrder", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    if (res.d.OrderCanceled == true) {
                        app.gotoPage($SiteDomain + $mid + "/order/index");
                    }
                }
            },
            errorCallback: function (res) {
                ui_ctrl.showError(errMsg(res));
            }
        });

    });

});

var diag = function (reason) {
    ui_ctrl.mcDialog(reason, "确定", function () { });
}

