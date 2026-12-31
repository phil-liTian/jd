var _tid = util.getQueryString('tid');//团购编号
var $st_rid = _tid;
var $st_title = '';
var tuanType = 1;//团购类型
var tuanStartTime = 0;
var tuanEndTime = 0;
var applied = false;
var _newPay = false;
var IsAllowMixedPay = false;   //是否允许混合支付
var IsEnableShareProfit = false;
$st_isLazy = true;//是否不需要调用埋点方法
var weixin_timeout;
var paidMembersOnly = false;

var detail = {
    get: function () {
        var postData = {
            MallID: _mid,
            TuanId: _tid
        };
        invokeAPI($SiteDomain_API + "Tuan/Detail", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    var data = res.d;
                    _newPay = data.NewPay;
                    IsAllowMixedPay = data.Tuan.IsAllowScoreDeduct;
                    IsEnableShareProfit = data.Tuan.EnableShareProfit;
                    $st_title = data.Tuan.Name;
                    $('title').text($st_title);

                    $('.title').text($st_title);
                    applied = data.Applied;
                    statistics.doTrackPv();
                    //funTrackPV();//埋点方法
                    detail.handel_Tuan(data.Tuan, data.Tuan.BuyLimitParams.IsOpenLimit, data.TuanImageShowType);                    if (!data.DisplayRefund) {
                        $('#refund').hide();
                    }
                    tuanType = data.Tuan.Type;
                    tuanStartTime = data.Tuan.BeginTime;
                    tuanEndTime = data.Tuan.EndTime;
                    paidMembersOnly = data.Tuan.PaidMembersOnly;
                    detail.handel_Goods(data.TuanGoods);
                    var str2 = '';
                    var strbuy = '';
                    var text = data.Tuan.Type == 3 ? "马上抢" : "立即抢购";
                    var str = '<button class="flm-pay-btn fr" id="btngopay" onclick="pay(' + data.Tuan.Id + ')" >' + text + '</button>';//团购按钮状态
                    //if (data.IsLimit && data.BuyLimit == 0) {
                    //    str = '<button class="flm-pay-btn fr" id="btngopay" style="background-color: #cccccc !important;">已达上限</button>';
                    //}
                    //else {
                        //判断营销活动购买机会
                        if (data.IsBuyChanceLimit && data.CanUseBuyChance == 0) {
                            var chanceDes = data.Tuan.ActivityTagName;
                            if (!util.isNullOrEmpty(data.ExtraChanceDesc)) {
                                chanceDes = '<br>' + data.ExtraChanceDesc.replace(/(\r\n)|(\n)/g, '<br>');

                                $("#extraChanceDesc").html(chanceDes);
                                openBuyChanceTip();
                            }
                            else if (!util.isNullOrEmpty(chanceDes))
                            {
                                chanceDes += "活动商品，您最多可选购" + data.BuyChanceTotalLimit + "件";
                                $("#activityLimit").html(chanceDes);
                                openActivityTip();
                            }
                            else
                            {
                                chanceDes += "活动商品，您最多可选购" + data.BuyChanceTotalLimit + "件";
                                $("#activityLimit").html(chanceDes);
                                openActivityTip();
                            }
                        }
                    //}
                    if (data.ServerTime <= data.Tuan.BeginTime) {
                        text = applied ? "取消提醒" : "提醒我";
                        var style = applied ? ' style="background-color: #f4f4f4 !important;color:#ff8500"' : '';
                        str = '<button class="flm-pay-btn fr" id="btngopay" onclick="detail.applyMsg()"' + style + '>' + text + '</button>';
                    } else {
                        if (data.Tuan.IsHidePresetBuy == null || data.Tuan.IsHidePresetBuy != true) {
                            strbuy = '<em class="fc_default font14">' + data.Tuan.TotalSaled + '</em>人已团';
                        }
                        str2 = data.Tuan.Type == 3 ? '<em class="fc_default font14">仅剩' + data.Tuan.Stock + '</em>件' : strbuy;
                    }
                    if (data.Tuan.Stock <= 0) {
                        str = '<button class="flm-pay-btn fr" id="btngopay" style="background-color: #cccccc !important;">已售罄</button>';
                    }
                    if (data.ServerTime >= data.Tuan.EndTime) {
                        str = '<button class="flm-pay-btn fr" id="btngopay" style="background-color: #cccccc !important;">已结束</button>';
                        str2 = '';
                    }
                    var iner = '<span class="prices fc_default padlr10"><em>' + ShowMoney(data.Tuan.Price) + '</em></span>';

                    if (data.Tuan.MarketPrice != null && data.Tuan.MarketPrice > 0) {
                        iner += '<del>' + ShowMoney(data.Tuan.MarketPrice) + '</del>';
                    }
                    iner += str + '<span class="fr" id="stock">' + str2 + '</span>';
                    $('#t_footer').html(iner);

                    if (data.Tuan.ActivityInfo && data.Tuan.ActivityInfo.activityDetails.length > 0) {
                        var html = ''
                        for (var i in data.Tuan.ActivityInfo.activityDetails) {
                            var activityDetail = data.Tuan.ActivityInfo.activityDetails[i]
                            html += '<div class="tit">【' + activityDetail.ActivityTagName + '】</div><div class="des">说明：' + activityDetail.ActivityDes + '</div>'
                        }
                        $('#activityDesc').html(html);
                    }
                }
            },
            errorCallback: function (res) {
                if (res.m == 1629) {
                    app.redirectUrl($SiteDomain_Liteapp + $mid + '/navigateToMiniProgram');
                }
                else {
                    ui_ctrl.showError(errMsg(res));
                    if (res != null) {
                        if (res.m == 1601 || res.m == 1602 || res.m == 1607 || res.m==1608) {
                            app.gotoPage($SiteDomain + $mid + '/tuan/index');
                        }
                    }
                }
                
            }
        });
    },

    //团购相关状态标记
    arrangeState: function (data, isLimit) {
        if (!data) { return null; }

        //团购类型标记
        var type = "";
        switch (data.Type) {
            case 1: type = ''; break;
            case 3: type = '<span class="fc_default">[秒杀!]</span>'; break;
            default: type = '';
        }

        //限购标记
        var buylimit = "";
        //营销活动标记
        var activitylimit = "";
        if (data.ActivityInfo != "" && data.ActivityInfo != null && data.ActivityInfo.activityDetails.length > 0) {
            for (var i in data.ActivityInfo.activityDetails) {
                activitylimit += '<span class="limitags marr10" style="margin-top:-1px">' + data.ActivityInfo.activityDetails[i].ActivityTagName + '</span>';
            }  
        }
        else {
            var buylimit = "";
            let bLiParams = data.BuyLimitParams
            if (isLimit) {
                let limitStr = bLiParams.DayBuyLimit > 0 ? '[每日限购' + bLiParams.DayBuyLimit + '件]' : ''
                limitStr = bLiParams.WeekBuyLimit > 0 ? '[每周限购' + bLiParams.WeekBuyLimit + '件]' : limitStr
                limitStr = bLiParams.MonthBuyLimit > 0 ? '[每月限购' + bLiParams.MonthBuyLimit + '件]' : limitStr
                limitStr += bLiParams.SingleBuyLimit > 0 ? limitStr ? ' [单笔限购' + bLiParams.SingleBuyLimit + '件]' : '[单笔限购' + bLiParams.SingleBuyLimit + '件]' : limitStr
                var maxLimit = bLiParams.GeneralBuyLimit
                
                buylimit = limitStr ? '<span class="fc_default">' + limitStr + '</span>' : '<span class="fc_default">[限购' + maxLimit + '件]</span>';
            } else {
                buylimit = '<span class="fc_default">[不限购]</span>';
            }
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
        return activitylimit+ type + buylimit + refundFree + expireRefund + notAllowRefund;
    },


    handel_Tuan: function (data, isLimit, tuanImageShowType) {
        var tag = '';
        if (data.Remarks != null && data.Remarks.length > 0) {
            for (var i in data.Remarks) {
                tag += '<span class="tag" style="color:' + data.Remarks[i].Color + ';">' + data.Remarks[i].Text + '</span>';
            }
        }
        var imgWidth = tuanImageShowType == 1 ? 738 : 750
        var imgHeight = tuanImageShowType == 1 ? 410 : 750
        var topic = '<img src="' + util.formatImgUrl(data.BigImage, imgWidth, imgHeight, 1) + '" width="100%" /><div class="labeltags">' + tag + '</div>';
        $('#toppic').html(topic);
        $('#name').html(data.Name);

        var memberCard = '';
        $("#memberCarddl").html('');
        if (data.CardTypes != undefined && data.CardTypes != null && data.CardTypes.length > 0) {
            for (var i = 0; i < data.CardTypes.length; i++) {
                memberCard += data.CardTypes[i] + "、";
            }
            memberCard = memberCard.substring(0, memberCard.length - 1);
            $("#memberCarddl").html(memberCard);
        }
        
        //如果是付费会员专享
        var paidMembersOnlyTip = '';
        $("#paidMembersOnlydl").html('');
        $("#divPaidMembersOnly").attr("style", "display:none;");
        if (data.PaidMembersOnly) {
            paidMembersOnlyTip = "<dt style='color:#ff8500'>本活动仅限" + data.PaidMembersName + "可参与</dt>";
            $("#paidMembersOnlydl").html(paidMembersOnlyTip);
            $("#divPaidMembersOnly").attr("style", "display:block;");
        }
      
        $("#divMemberCard").attr("style", "display:none;");
        if (memberCard || paidMembersOnlyTip) {
            $("#divMemberCard").attr("style", "display:block;");
        }

        $('#state').html(this.arrangeState(data, isLimit) + '<div class="lasttime fr" id="lasttime"></div>');
        handleTime(data.BeginTime, data.EndTime, data.Type);
        $('#readme').html(data.Readme);//购买须知
        $('#detail').html(data.Detail);//团购说明
        if (data.Type == 3) {
            //设置秒杀详情
            $('#tuanDetailDiv').html('秒杀详情');
        }
        //营销活动营销浮层
        $("#activityFloat").attr("style", "display:none;");
        if (data.ActivityInfo && data.ActivityInfo.activityDetails.length > 0) {
            $("#activityFloat").prepend("该商品正在参与商场活动，点击查看详情");
            $("#activityFloat").show();
        }
        $("#activityFloat").click(function () {
            if (data.ActivityInfo && data.ActivityInfo.activityDetails.length > 0) {
                $.Zebra_Dialog('', {
                    'source': { 'inline': $('#activity_modal').html() },
                    'buttons': ['确定'],
                    'custom_class': 'customer_pop gdetails_pop2',
                    'show_close_button': false,
                    'onClose': function () {
                        $('body').css({ 'position': 'static', "width": "100%" });
                    }
                });
                $('body').css({ 'position': 'fixed', "width": "100%" });
            }
        })
    },
    handel_Goods: function (quandata) {
        if (quandata != null && quandata.length > 0) {
            var html = '';

            var picmIdList = quandata.map(item => {
                return item.CouponPutId;
            })

            var postData = {
                MallID: $mid,
                PICMIDList: picmIdList,
            };

            invokeAPI($SiteDomain_Coupon_API + "CouponRule/GetRuleByPutIDs", postData, {
                successCallback: function (res) {
                    if (res != null && res.d != null) {
                        var data = res.d;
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
                            html += '<div class="event_bar" name="popcon" id="popcon" ' + style + ' data="' + data[i].CouponRuleID + '"><div class="event_icon">' + icontext + '</div><div class="inner"><span class="event_title font16">' + data[i].Name + '</span><span class="event_time">有效期: ' + data[i].ValidityPeriod + '</span></div><div class="purchasenum font16">×1</div></div>';
                        }
                    }
                    $('#purchaselist').html(html);
                    $('#nocoupon').hide();
                    if (data.length > 2) {
                        var left = data.length - 2;
                        $('#more').html('查看更多（' + left + '项）').show();
                    } else {
                        $('#more').hide();
                    }
                }
            });
        } else {
            $('#more').hide();
            $('#nocoupon').show();
        }
    },
    applyMsg: function () {
        var postData = {
            TuanId: _tid,
            Canceled: applied,
        };
        invokeAPI($SiteDomain_API + "TuanMessage/ApplyMessage", postData, {
            successCallback: function (res) {
                if (res.d)
                    applied = !applied;
                if (applied) {
                    $('#btngopay').css("background-color", "#f4f4f4 !important");
                    $('#btngopay').css('color', '#ff8500');
                    $("#btngopay").text("取消提醒");
                } else {
                    $("#btngopay").text("提醒我");
                    $('#btngopay').css("background-color", "");
                    $('#btngopay').css('color', '#fff');
                }
                $('#error').show().html(res.e);
                //2秒钟后 隐藏提示
                setTimeout(function () {
                    $('#error').hide();
                }, 2000);
            }
        });
    }
}
//更新团购状态
var UpdateStatus = function () {
    var postData = {
    };
    invokeAPI($SiteDomain_API + "Common/ServerTime", postData, {
        successCallback: function (res) {
            if (res != null && res.d != null) {
                var data = res.d;
                var begin = tuanStartTime;
                var end = tuanEndTime;
                var correct = res.d - Math.round(new Date() / 1000);

                if (data < tuanStartTime) {
                    if (applied) {
                        $('#btngopay').text("取消提醒");
                        $('#btngopay').css("background-color", "#f4f4f4 !important");
                        $('#btngopay').css('color', '#ff8500');
                    } else {
                        $('#btngopay').text("提醒我");
                    }
                    $('#btngopay').attr("onclick", detail.applyMsg);
                    countdown(begin, 1, tuanType, correct);
                }
                if (data >= tuanEndTime) {
                    $('#btngopay').text("已结束");
                    $('#btngopay').css("background-color", "#cccccc !important");
                    $('#btngopay').attr("onclick", "");
                    $('#lasttime').html("").hide();
                    if (tuanType == 3) {
                        $("#stock").html('');
                    }
                }
                if (data < tuanEndTime && data >= tuanStartTime) {
                    if (tuanType == 3) {
                        $('#btngopay').text("马上抢");
                    } else {
                        $('#btngopay').text("立即抢购");
                    }
                    $('#btngopay').removeAttr("style");

                    //混支和拼团,支持分账跳转小程序
                    if ((IsAllowMixedPay || tuanType == 2 || IsEnableShareProfit) && !$('#btngopay').hasClass("navToMiniProgram")) {
                        $('#btngopay').addClass("navToMiniProgram");
                        initWeappNavi();
                    }
                    $('#btngopay').attr("onclick", "pay(" + _tid + ")");
                    countdown(end, 2, tuanType, correct);
                }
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
}

//团购时间状态处理
var handleTime = function (beginTime, endTime, type) {
    var correct = null;
    var dateNow = Math.round(new Date() / 1000);
    invokeAPI($SiteDomain_API + "Common/ServerTime", {}, {
        successCallback: function (res) {
            if (res != null && res.d != null) {
                dateNow = res.d;
                correct = res.d - Math.round(new Date() / 1000);
                var begin = beginTime;
                var end = endTime;
                if (dateNow < begin) { //团购未开始
                    countdown(begin, 1, type, correct);
                } else {
                    countdown(end, 2, type, correct);
                }
            }
        }
    });
}
//团购倒计时处理
var countdown = function (end, type, type2, correct) {//type: 1:团购未开始 2：团购已开始
    var dateNow = Math.round(new Date() / 1000);
    if (correct != null) {
        dateNow = dateNow + correct;
    }
    if (dateNow < end) {
        var leftTime = parseInt(end - dateNow);
        var day = parseInt(leftTime / 3600 / 24);
        if (day ==0) {//团购开始倒计时
            if (type2 == 3) {
                var str = '<p class="time">' + wen(leftTime) + '</p>';
                var str2 = type == 1 ? "距开始时间还有" : "距结束时间仅剩";
                var strclass = type == 1 ? '' : 'going';

                $('#lasttime').html('<div class="infor-time ' + strclass + '"><p class="tit">' + str2 + '</p>' + str + '</div>');
            } else {
                var str = '<span class="fc_default font16">' + wen(leftTime) + '</span>';
                var text = type == 1 ? "即将开始" : "距结束";
                $('#lasttime').html(text + str);
            }

            //给lasttime上面加入当前的状态，供前端使用
            if (type == 1) {//团购未开始
                $('#lasttime').removeClass("over").addClass("start");
            } else {
                $('#lasttime').removeClass("start").addClass("over");
            }

        } else {//距团购开始大于一天
            if (type2 == 3) {
                var text = type == 1 ? '<h2>还有' + day + '天开抢!</h2>' : '<h2>还有' + day + '天结束</h2>'
                var textclass = type == 1 ? '' : 'end';

                $('#lasttime').html('<div class="infor-time ' + textclass + '">' + text + '</div>');
            } else {
                var text = type == 1 ? "开始" : "结束";
                $('#lasttime').html('还有' + day + '天' + text);
            }
        }
        //混支和拼团,支持分账跳转小程序
        if ((IsAllowMixedPay || tuanType == 2 || IsEnableShareProfit) && !$('#btngopay').hasClass("navToMiniProgram")) {
            $('#btngopay').addClass("navToMiniProgram");
            initWeappNavi();
        }

        setTimeout(function () {
            countdown(end, type, type2, correct);
        }, 1000);
    } else {
        UpdateStatus(type);
    }

}

var wen = function (leftTime) {
    var s = leftTime % 60;
    var m = parseInt(leftTime / 60 % 60);
    var h = parseInt(leftTime / 3600 % 24);

    var ss = s < 10 ? ('0' + s) : s;
    var mm = m < 10 ? ('0' + m) : m;
    var hh = h < 10 ? ('0' + h) : h;

    var html = '<em id="h">' + hh + '</em>:<em id="m">' + mm + '</em>:<em id="s">' + ss + '</em>';

    return html;
}
var abc = function (s) { return document.querySelector(s) };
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
        RuleID: id
    };
    if (_this.data('open')) { return }
    _this.data('open', true)
    invokeAPI($SiteDomain_Coupon_API + "CouponRule/GetRuleTemplate", postData, {
        successCallback: function (res) {
            _this.data('open', false)
            if (res != null && res.d != null) {
                $('#bar1').html('');
                $('#bar2').html('');
                var data = res.d;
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

                $('#bar1').html('<dt>券详情</dt><dd>内容描述：' + data.Desc + '</dd><dd id="d_time">有效期: ' + data.ValidityPeriod + '</dd><dd>使用时段: ' + data.DailyPartTimeDesc + '</dd> ' + consumerHotline + '<dd>使用须知: ' + data.UseDesc + '</dd>');
                if (data.JoinShopList != null && data.JoinShopList.length > 0) {
                    var str = '<dt>适用商户</dt>';
                    for (var i in data.JoinShopList) {
                        var shops = data.JoinShopList[i];
                        str += '<dd>' + shops.Name + '</dd>';
                    }
                    $('#bar2').html(str);
                }
                //禁止阴影滚动
                $.Zebra_Dialog('', {
                    'source': { 'inline': $('#card_modal').html() },
                    'buttons': ['知道了'],
                    'custom_class': 'customer_pop gdetails_pop2',
                    'show_close_button': false,
                    'onClose': function () {
                        $('body').css({ 'position': 'static', "width": "100%" });
                    }
                });
                $('body').css({ 'position': 'fixed', "width": "100%" });
            }
        }
    });

});
var openTip = function() {
    $.Zebra_Dialog('', {
        'source': { 'inline': $('#member_Modal').html() },
        'buttons': ['确定'],
        'custom_class': 'Prem-pop',
        'show_close_button': false,
        'onClose': function () {
            $('body').css({ 'position': 'static', "width": "100%" });
        }
    });
    $('body').css({ 'position': 'fixed', "width": "100%" });
}
$(document).delegate("#divMemberCard", 'click', function () {
    openTip();
});

var openActivityTip = function () {
    $.Zebra_Dialog('', {
        'source': { 'inline': $('#activity_Modal').html() },
        'buttons': ['确定'],
        'custom_class': 'Prem-pop',
        'show_close_button': false,
        'onClose': function () {
            $('body').css({ 'position': 'static', "width": "100%" });
        }
    });
    $('body').css({ 'position': 'fixed', "width": "100%" });
}


var openBuyChanceTip = function () {
    $.Zebra_Dialog('', {
        'source': { 'inline': $('#extraChance_modal').html() },
        'buttons': ['知道了'],
        'custom_class': 'customer_pop gdetails_pop2',
        'show_close_button': false,
        'onClose': function () {
            $('body').css({ 'position': 'static', "width": "100%" });
        }
    });
    $('body').css({ 'position': 'fixed', "width": "100%" });
}





//点击参团
var pay = function (tid) {

    //如果支持混支或者拼团，支持分账则不做校验
    if (IsAllowMixedPay || tuanType == 2 || IsEnableShareProfit) {
        return false;
    }
    if (util.isNullOrEmpty($token)) {
        //禁止阴影移动
        ui_ctrl.mcConfirm("<div class='taC'>请先登录</div>", "取消", function () {
            //添加开卡来源数据
            var url = $LoginUrl+"&_ops_data=" + tid;
            app.gotoPage(url);
        }, "", function () { $('body').css({ 'position': 'static', "width": "100%" }); })
        $('body').css({ 'position': 'fixed', "width": "100%" });
    } else {
        var postData = {
            MallID: $mid,
            TuanID: tid
        };
        invokeAPI($SiteDomain_API + "Tuan/CheckMarketActivityLimit", postData, {
            successCallback: function (res) {
                if (res != null ) {
                    if (res.m == 1) {
                        if (res.d != null && res.d.IsCanBuy) {
                            checkUserMember(tid);
                        }
                    }                 
                    else if (res.m == 1631) {
                    $("#activityLimit").html(res.e);
                        openActivityTip();
                        return;
                    }                    
                }
            },
            errorCallback: function (res) {
                if (res && res.m) {
                    //营销活动限购
                    if (res.m == 1631) {
                        $("#activityLimit").html(res.e);
                        openActivityTip();
                    }
                    else if (res.m == 1633) {
                        $("#extraChanceDesc").html(res.e);
                        openBuyChanceTip();
                    }
                    else {
                        ui_ctrl.showError(res.e);
                    }
                }
 
            }
        });
    }
};


var checkUserMember = function (tid)
{
    var postData = {
        MallID: $mid,
        TuanID: tid
    };
    invokeAPI($SiteDomain_API + "Tuan/CheckUserMember", postData, {
        successCallback: function (res) {
            if (res != null && res.d != null) {
                var data = res.d;
                var isPaidMembersOnlySucces = (!paidMembersOnly || (paidMembersOnly && data.IsPaidMembersOnly));
                if (data.IsMember && data.IsMatchMallCard && isPaidMembersOnlySucces) {
                    var href = $SiteDomain + $mid + (_newPay ? '/order/create?tid=' : '/order/confirm?tid=') + tid;//参团跳转链接
                    app.gotoPage(href);
                    return;
                }
                if (!data.IsMember) {
                    lib.mcDialog("该团购需要开通会员卡后才能购买。", "立即开卡", function () {
                        var local = encodeURIComponent(window.location.href);
                        var url = $SiteDomain_UserCenter + $mid + "/obc?isGoSuccessPage=0&redirecturl=" + local + "&_ops_id=4&_ops_data=" + tid;
                        app.gotoPage(url);
                    }, "取消");
                    return;
                }

                if (!data.IsMatchMallCard || !isPaidMembersOnlySucces) {
                    //lib.mcDialog("对不起，您的会员等级不符，详情见会员专属。", "确定");
                    openTip();
                    return;
                }

            }
        }
    });
}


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
                    diag = '<br>' + res.d.replace(/(\r\n)|(\n)/g, '<br>');
                }

                $('#refundDesc').html(diag);

                $.Zebra_Dialog('', {
                    'source': { 'inline': $('#refund_modal').html() },
                    'buttons': ['知道了'],
                    'custom_class': 'customer_pop gdetails_pop2',
                    'show_close_button': false,
                    'onClose': function () {
                        $('body').css({ 'position': 'static', "width": "100%" });
                    }
                });
                $('body').css({ 'position': 'fixed', "width": "100%" });
            }
        }
    });
}
//获取分享数据
var getShare = function () {
    var postData = {
        MallID: _mid,
        TuanId: _tid
    };
    invokeAPI($SiteDomain_API + "Tuan/HFiveShare", postData, {
        successCallback: function (res) {
            if (res != null && res.d != null) {
                var data = res.d;
                if (data.Title)
                    $mcShare.Title = data.Title;
                $mcShare.Content = data.Content;
                $mcShare.Image = util.formatFullImgUrl(data.Picture, 100, 100, 1);
                //$mcShare.URL = window.location.href;
                mcShareObj.init($mcShare || {});//底部分享栏组件化
                initHeaderRightAppShareHeader();
            }
        }
    });
}