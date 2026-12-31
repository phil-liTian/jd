var _id = util.getQueryString('id');//支付单编号
var _repay = util.getQueryString('rp');//重新支付
var _appInfos = {//应用信息
    "1": {
        payType: "团购支付",//支付类型
        extendTemplate: "tuanOrderTemplate",//扩展信息模板id
    },
    "2": {//团购预发布
        payType: "团购支付",//支付类型
        extendTemplate: "tuanOrderTemplate",//扩展信息模板id
    },
};
var _channelInfos = {//渠道信息
    "88": {
        css: 'icon-alipay item-1',//图标样式
        name: '支付宝',//渠道名字
        payFunc: alipayapp,//支付点击事件处理函数
    },
    "89": {
        css: 'icon-alipay item-1',
        name: '支付宝',
        payFunc: alipaywap,
    },
    "10": {
        css: 'icon-alipay item-1',
        name: '支付宝',
        payFunc: alipaywap,
    },
    "2": {
        css: 'icon-alipay item-1',
        name: '支付宝',
        payFunc: alipayapp,
    },
    "8": {
        css: 'icon-wechat item-2',
        name: '微信支付',
        payFunc: mppay,
    },
    "9": {
        css: 'icon-wechat item-2',
        name: '微信支付',
        payFunc: wxOpenPay,
    },
};


var payIndex = {
    //初始化订单信息
    initOrder: function () {
        //查询支付单信息
        var postData = {
            Id: _id,
            MallId: $mid,
            datasource: _type,
            SupportAliOpenPay: $IsFromApp && appNative.pay.supportaliopenpay != null && appNative.pay.supportaliopenpay(),
        };
        invokeAPI($SiteDomain_API + "Pay/GetPayOrder", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    payIndex.detailUrl = res.d.DetailUrl;
                    var order = res.d;
                    if (order.PayState == 1 || order.PayState == 2) {
                        //待支付
                        payIndex.renderOrder(order);
                        payIndex.renderChannel(order);
                        $('#fee').html('¥' + order.Price.toFixed(2));
                        payIndex.bindEvent(order.Channels == null || order.Channels.length == 0);
                        payIndex.countdown(+new Date(order.ExpireTimestamp * 1000));
                    }
                    else if (order.PayState == 3) {
                        //已支付
                        app.gotoPage(getPayResultUrl());
                    }
                    else if (order.PayState == 4) {
                        //已关闭
                        app.gotoPage(getPayResultUrl());
                    }
                }
            }
        });
    },
    //渲染订单信息
    renderOrder: function (order) {
        var appInfo = _appInfos[order.AppId];
        order.payType = appInfo.payType;
        payIndex.renderTemplate(order, 'orderInfoTemplate', 'orderInfo');

        if (order.ExtendStr) {
            try {
                order.extendObj = eval("(" + order.ExtendStr + ")");
            } catch (err) {
                console.log("parse extendstr failed ," + order.ExtendStr + "," + err);
            }
        }
        payIndex.renderTemplate(order, appInfo.extendTemplate, 'orderExtendInfo');
    },
    //渲染渠道信息
    renderChannel: function (order) {
        var channelObjs = [];
        if (order.Channels != null && order.Channels.length > 0) {
            for (var i = 0; i < order.Channels.length; i++) {
                var channelInfo = _channelInfos[order.Channels[i]];
                channelObjs.push({
                    css: channelInfo.css,
                    name: channelInfo.name,
                    val: order.Channels[i],
                    checked: i == 0,
                });
            }
        }
        var channelHtml = payIndex.renderTemplate(channelObjs, 'channelInfoTemplate');
        $('#channelInfo').html(channelHtml);
    },
    //绑定页面事件
    bindEvent: function (channelNull) {
        $(".consumer-list .list-content .content").click(function () {
            if ($(this).hasClass("open")) {
                $(this).removeClass("open");
                $(this).siblings().hide();
            } else {
                $(this).addClass("open");
                $(this).siblings().show();
            }
        });
        $(".payment-container .payment-content").click(function () {
            $(".Sicon-nocheck").removeClass("Sicon-radio");
            $(this).find(".Sicon-nocheck").addClass("Sicon-radio");
        });
        if (channelNull) {
            //disable btn
            $('#btn-pay').css("background-color", "#cccccc !important");
        }
        else {
            //点击支付按钮
            $(document).tapDelegate('#btn-pay', function () {
                var selectedChannel = $(".Sicon-radio").attr('val');
                var channelInfo = _channelInfos[selectedChannel];
                return channelInfo.payFunc();
            });
        }
    },
    //倒计时处理 todo 使用服务器时间戳计算倒计时
    countdown: function (end) {//obj:dom对象 end:过期时间
        var now = +new Date();
        if (now < end) {
            var leftTime = parseInt((end - now) / 1000);
            var s = leftTime % 60;//秒
            var m = parseInt(leftTime / 60);//分
            payIndex.renderTemplate({ m: m, s: s }, 'countTemplate', 'count');
            setTimeout(function () { payIndex.countdown(end); }, 1000);
        } else {
            ui_ctrl.mcDialog("订单已经取消，请重新下单", "确定", function () {
                if (_repay) {
                    if (payIndex.detailUrl) {
                        app.gotoPage(payIndex.detailUrl);
                    } else {
                        app.gotoPage(getPayResultUrl());
                    }
                } else {
                    app.backPage();
                }
            });
        }
    },
    //渲染模板
    renderTemplate: function (data, templateId, containerId) {
        var template = doT.template($('#' + templateId).html());
        var html = template(data);
        if (containerId) {
            $('#' + containerId).html(html);
        }
        return html;
    },
    //详情url
    detailUrl : '',
};

//支付宝app支付
function alipayapp() {
    var curHttpProtocol = window.location.protocol;
    var selectedChannel = $(".Sicon-radio").attr('val');
    var resultUrl = encodeURIComponent(getPayResultUrl());
    var strUrl = encodeURIComponent(curHttpProtocol + $SiteDomain_API + 'Pay/GetPaySign?MallId=' + $mid + '&Id=' + _id + '&_token=' + $token + '&Channel=' + selectedChannel + '&ResultUrl=' + resultUrl);
    appNative.pay.alipay(strUrl, resultUrl);
    return false;
}
//支付宝wap支付
function alipaywap() {
    var curHttpProtocol = window.location.protocol;
    var selectedChannel = $(".Sicon-radio").attr('val');
    var postData = {
        MallId: $mid,
        Id: _id,
        Channel: selectedChannel,
        ResultUrl: getPayResultUrl(),
    };
    invokeAPI($SiteDomain_API + "Pay/GetPaySign", postData, {
        successCallback: function (res) {
            if (res != null && res.m == 1) {
                app.gotoPage(res.d.sn);
            } else {
                ui_ctrl.showError(data.e);
            }
        }
    });
    return false;
}
//微信公众号支付
function mppay() {
    var strUrl = $SiteDomain + "/mppay?mallId=" + $mid + "&id=" + _id;
    app.gotoPage(strUrl);
    return false;
}
//微信开放平台支付
function wxOpenPay() {
    var curHttpProtocol = window.location.protocol;
    var selectedChannel = $(".Sicon-radio").attr('val');
    var resultUrl = encodeURIComponent(getPayResultUrl());
    var strUrl = encodeURIComponent(curHttpProtocol + $SiteDomain_API + 'Pay/GetPaySign?MallId=' + $mid + '&Id=' + _id + '&_token=' + $token + '&Channel=' + selectedChannel + '&ResultUrl=' + resultUrl);
    appNative.pay.weixinpay(strUrl, resultUrl);
    return false;
}
//获取支付回跳地址
function getPayResultUrl() {
    var resultUrl = $SiteDomain + $mid + '/PayResult/Index?id=' + _id;
    return resultUrl;
}


