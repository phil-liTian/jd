var _tid = util.getQueryString('tid');//团购编号
var _v = util.getQueryString('v');//团购版本
var _newPay = false;

var detail = {
    get: function () {
        var postData = {
            MallID: _mid,
            TuanId: _tid,
            Version:_v
        };
        invokeAPI($SiteDomain_API + "Tuan/DetailSnapshot", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    var data = res.d;
                    _newPay = data.NewPay;
                    detail.handel_Tuan(data.Tuan);
                    detail.handel_Goods(data.TuanGoods);
                    
                    var iner = '<span class="prices fc_default padlr10">¥<em>' + data.Tuan.Price.toFixed(2) + '</em></span>';
                    if (data.Tuan.MarketPrice != null && data.Tuan.MarketPrice > 0) {
                        iner += "<del>￥ " + data.Tuan.MarketPrice.toFixed(2) + '</del>';
                    }                    
                    $('#t_footer').html(iner);
                }
            },
            errorCallback: function (res) {
                ui_ctrl.showError(errMsg(res));
                if (res != null) {
                    if (res.m == 1601 || res.m == 1602 || res.m == 1607) {
                        app.gotoPage($SiteDomain + $mid + '/tuan/index');
                    }
                }
            }
        });
    },
    handel_Tuan: function (data) {
        var tag = '';
        if (data.Remarks != null && data.Remarks.length > 0) {
            for (var i in data.Remarks) {
                tag += '<span class="tag" style="color:' + data.Remarks[i].Color + ';">' + data.Remarks[i].Text + '</span>';
            }
        }
        var topic = '<img src="' + util.formatImgUrl(data.BigImage, 750, 448, 1) + '" width="100%" />' + tag;
        $('#toppic').html(topic);
        $('#name').html(data.Name);
        var type = data.Type == 1 ? '普通团购' : (data.Type == 3 ? '秒杀!' : '多人拼团');     
        if (!data.CanRefund) {
            $('#refund').hide();
        }

        //任性退标记
        var refundFree = "";
        if (data.CanRefund) {
            refundFree = '<span class="fc_default">[任性退]</span>';
        }

        //过期退标记
        var expireRefund = "";
        if (data.ExpireAutoRefund) {
            expireRefund = '<span class="fc_default">[过期退]</span>';
        }

        //不可退逻辑
        var notAllowRefund = "";
        if (!refundFree && !expireRefund) {
            notAllowRefund = '<span class="fc_default">[不可退]</span>';
        }
        var baylimit = '';
        //营销活动标签
        if (data.ActivityTagName != "" && data.ActivityTagName != null) {
            baylimit = '<span class="limitag marr10">' + data.ActivityTagName + '</span>';
        }
        else {
            var isLimit = data.BuyLimit > 0;
            if (isLimit) {
                baylimit = '<span class="fc_default">[限购' + data.BuyLimit + '件]</span>';
            } else {
                baylimit = '<span class="fc_default">[不限购]</span>';
            }
        }
        $('#state').html('<span class="fc_default">[' + type + ']</span>' + baylimit + refundFree + expireRefund + notAllowRefund);
        //handleTime(data.BeginTime, data.EndTime);
        $('#readme').html(data.Readme);//购买须知
        $('#detail').html(data.Detail);//团购说明
    },
    handel_Goods: function (data) {
        if (data != null && data.length > 0) {
            var html = '';
            for (var i in data) {
                var style = i < 2 ? '' : 'style="display:none;"';
                var icon, icontext;
                switch (data[i].Type) {
                    case 1:
                        icon = 'icobg1';
                        icontext = '代';
                        break;
                    case 2:
                        icon = 'icobg2';
                        icontext = '折';
                        break;
                    case 3:
                        icon = 'icobg3';
                        icontext = '兑';
                        break;
                    case 4:
                        icon = 'icobg4';
                        icontext = '优';
                        break;
                    case 5:
                        icon = 'icobg5';
                        icontext = '停';
                        break;
                    case 6:
                        icon = 'icobg6';
                        icontext = '团';
                        break;
                };
                html += '<div class="event_bar" name="popcon" id="popcon" ' + style + ' data="' + data[i].Id + '"><div class="event_icon">' + icontext + '</div><div class="inner"><span class="event_title font16">' + data[i].Name + '</span><span class="event_time">有效期: ' + data[i].expDate + '</span></div><div class="purchasenum font16">×1</div></div>';
            }
            $('#purchaselist').html(html);
            $('#nocoupon').hide();
            if (data.length > 2) {
                var left = data.length - 2;
                $('#more').html('查看更多（' + left + '项）').show();
            } else {
                $('#more').hide();
            }
        } else {
            $('#more').hide();
            $('#nocoupon').show();
        }
    }
}
//团购时间状态处理
var handleTime = function (beginTime, endTime) {
    var dateNow = +new Date();
    var begin = +new Date(beginTime * 1000);
    var end = +new Date(endTime * 1000);
    var htm = '';
    if (dateNow < begin) {//团购未开始
        var leftTime = parseInt((begin - dateNow) / 1000);
        var day = parseInt(leftTime / 3600 / 24);
        var day = day == 0 ? 1 : day;
        html = '<div class="lasttime fr">还有' + day + '天开始</div>';
        $('#state').append(html);
    } else {
        if (dateNow <= end) {//团购已开始
            var leftTime = parseInt((end - dateNow) / 1000);
            var day = parseInt(leftTime / 3600 / 24);
            if (day > 0) {
                html = '<div class="lasttime fr">还有' + day + '天结束</div>';
                $('#state').append(html);
            } else {
                html = '<div class="lasttime fr" id="lasttime">倒计时<span class="fc_default font16"><em id="h">23</em>:<em id="m">23</em>:<em id="s">12</em></span></div>';
                $('#state').append(html);
                countdown("#lasttime", end);
            }

        } else {//团购已结束
            html = '<div class="lasttime fr">已过期</div>';
            $('#state').append(html);
        }
    }
}
//倒计时处理
var abc = function (s) { return document.querySelector(s) };
function countdown(obj, end) {
    var now = +new Date();
    if (end > now) {
        var leftTime = parseInt((end - now) / 1000);
        var s = leftTime % 60;
        var m = parseInt(leftTime / 60 % 60);
        var h = parseInt(leftTime / 3600 % 24);

        abc('#m').innerHTML = m < 10 ? ('0' + m) : m;
        abc('#s').innerHTML = s < 10 ? ('0' + s) : s;
        abc('#h').innerHTML = h < 10 ? ('0' + h) : h;

        setTimeout(function () {
            countdown(obj, end);
        }, 1000);
    } else {
        $(obj).html('已过期');
        $('#btngopay').text("已售罄");
        $('#btngopay').css("background-color", "#cccccc !important");
        $('#btngopay').attr("onclick", "");
    }

}
//点击查看更多
$('#groupgoods').delegate('#more', 'click', function () {
    $("div[name='popcon']").show();
    //$('#popcon').show();
    $('#more').hide();
})
//点击具体商品,弹窗
$(document).delegate("div[name='popcon']", 'click', function () {
    var _this = $(this);
    var id = $(this).attr('data');
    var postData = {
        MallId: $mid,
        CVRID: id
    };
    if (_this.data('open')) { return }
    _this.data('open', true)
    invokeAPI($SiteDomain_API + "Tuan/CouponDetail", postData, {
        successCallback: function (res) {
            _this.data('open', false)
            if (res != null && res.d != null) {
                $('#bar1').html('');
                $('#bar2').html('');
                var data = res.d.TuanGoodDetail;
                var iconclass, icontext;
                switch (data.Type) {
                    case 1:
                        iconclass = 'event_icon icobg1';
                        icontext = '代';
                        break;
                    case 2:
                        iconclass = 'event_icon icobg2';
                        icontext = '折';
                        break;
                    case 3:
                        iconclass = 'event_icon icobg3';
                        icontext = '兑';
                        break;
                    case 4:
                        iconclass = 'event_icon icobg4';
                        icontext = '优';
                        break;
                    case 5:
                        iconclass = 'event_icon icobg5';
                        icontext = '停';
                        break;
                    case 6:
                        iconclass = 'event_icon icobg6';
                        icontext = '团';
                        break;
                };
                $('#d_icon').attr('class', iconclass);
                abc('#d_icontext').innerHTML = icontext;
                $('#d_name').text(data.Name);
                $('#d_descri').text(data.Subtitle);
                var consumerHotline = util.isNullOrEmpty(data.ConsumerHotline) ? '' : '<dd>客服电话: ' + data.ConsumerHotline + '</dd>';

                $('#bar1').html('<dt>券详情</dt><dd>内容描述：' + data.Desc + '</dd><dd id="d_time">有效期: ' + data.expDate + '</dd><dd>使用时段: ' + data.PartTime + '</dd> ' + consumerHotline + '<dd>使用须知: ' + data.UseDesc + '</dd>');
                if (data.shoplistdic != null && data.shoplistdic.length > 0) {
                    var str = '<dt>适用商户</dt>';
                    for (var i in data.shoplistdic) {
                        var shops = data.shoplistdic[i].substring(1, data.shoplistdic[i].length - 1);
                        str += '<dd>' + shops.replace(',', ':') + '</dd>';
                    }
                    $('#bar2').html(str);
                }

                $.Zebra_Dialog('', {
                    'source': { 'inline': $('#card_modal').html() },
                    'buttons': ['知道了'],
                    'custom_class': 'customer_pop gdetails_pop2',
                    'show_close_button': false,
                });
            }
        }
    });

});
//点击参团
var pay = function (tid) {
    if (util.isNullOrEmpty($token)) {
        ui_ctrl.mcConfirm("<div class='taC'>请先登录</div>", "", function () {
            app.gotoPage($LoginUrl);
        })
    } else {
        var href = $SiteDomain + $mid + (_newPay ? '/order/create?tid=' : '/order/confirm?tid=') + tid;//参团跳转链接
        app.gotoPage(href);
    }
};
//退款说明
var refsuc = function () {
    var postData = {
        MallId: $mid
    };
    invokeAPI($SiteDomain_API + "Tuan/RefundReadme", postData, {
        successCallback: function (res) {
            if (res != null && res.d != null) {
                var diag = '';
                if (!util.isNullOrEmpty(res.d)) {
                    diag = res.d.replace(/(\r\n)|(\n)/g, '<br>').replace(/[ ]/g, "&npsp;");
                }

                $('#refundDesc').html(diag);
                $.Zebra_Dialog('', {
                    'source': { 'inline': $('#refund_modal').html() },
                    'buttons': ['知道了'],
                    'custom_class': 'customer_pop gdetails_pop2',
                    'show_close_button': false,
                });
            }
        }
    });
}