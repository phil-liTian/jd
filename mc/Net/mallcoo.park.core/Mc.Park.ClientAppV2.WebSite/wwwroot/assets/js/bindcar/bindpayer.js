var parkid = util.getQueryString('pid');
var bindpayer = {
    init: function (parkAuthConfig, agreementQuery) {
        var html = '';
        var authChannels = parkAuthConfig.d.AuthChannels;
        //车场开通支付宝
        if (authChannels == 1) {
            if (agreementQuery.d.AgreementStatus) {
                html += '<div class="nodatas uploadpg"><i class="tipsuc"></i>';
                html += '<p class="font16 tip">成功开启</p>';
                html += '<p class="font14 taC mart10 f_color666">您的爱车无需手动缴费，出场车牌识别自动从支付宝扣费</p>';
                html += '</div><div class="padlr10"><button id="btn" data-href="/BindCar/BindCarManage?pid=' + parkid + '" class="s_btn_lg font16">完成</button></div>';

                GaPageInit("Binding completed", "绑定完成");//ga插码
            } else {
                if ($IsFromAli) {
                    html += '<div class="carconfig"><div class="con mart10"><div class="bar bar1 dis_flex">';
                    html += '<i class="icon-bank item-1"></i><div class="flex_box" data-href="' + agreementQuery.d.AgreementUrl + '"><span class="font16 fc_default">开通支付宝无感停车</span>';
                    html += '<i class="arrow-r"></i></div></div></div><div class="padlr10 mart10">';
                    html += '<button style="display:none" id="btn" data-href="/BindCar/BindCarManage?pid=' + parkid + '" class="hollow_btn_lg font16">暂不开通</button></div></div>';
                } else {
                    html += '<div class="padb80"><div class="wcodebox taC">';
                    html += '<img src="' + (qrCodeUrl + "?code=" + encodeURIComponent(agreementQuery.d.AgreementUrl) + "&w=136&h=136") + '" width="136px"/>';
                    html += '<p class="font14 taC mart10 f_color666">本商场仅支持<span class="fc_default">支付宝无感停车</span>，请<span class="fc_default">截图保存</span>上方二维码后，在<span class="fc_default">支付宝扫码</span>开启无感停车</p>';
                    html += '</div><div class="stepinner padlr10"><h3 class="font16 taC marb10">开启步骤</h3><div class="steptip">步骤一</div> <img src="../../assets/images/wgtc_pic1.png" width="100%"/><div class="steptip mart10">步骤二</div>';
                    html += '<img src="../../assets/images/wgtc_pic2.png" width="100%"/></div><button id="btn" data-href="/BindCar/BindCarManage?pid=' + parkid + '" class="btn_send font16">确认</button></div></div>';
                }

                GaPageInit("Alipay boot guide", "支付宝开启引导");//ga插码
            }
        }
        //车场开通微信
        if (authChannels == 2) {

            GaPageInit("WeChat Round Code", "微信圆码");//ga插码
        }
        //车场支付宝、微信全开通
        if (authChannels.length > 1) {

        }

        //for (var i = 0; i < authChannels.length; i++) {
        //    switch (authChannels[i]) {
        //        case 0:
        //            break;
        //        case 1://支付宝
        //            if (agreementQuery.d.AgreementStatus) {
        //                html += '<div class="nodatas uploadpg"><i class="tipsuc"></i>';
        //                html += '<p class="font16 tip">成功开启</p>';
        //                html += '<p class="font14 taC mart10 f_color666">您的爱车无需手动缴费，出场车牌识别自动从支付宝扣费</p>';
        //                html += '</div><div class="padlr10"><button id="btn" data-href="/BindCar/BindCarManage?pid=' + parkid + '" class="s_btn_lg font16">完成</button></div>';
        //            } else {
        //                if ($IsFromAli) {
        //                    html += '<div class="carconfig"><div class="con mart10"><div class="bar bar1 dis_flex">';
        //                    html += '<i class="icon-bank item-1"></i><div class="flex_box" data-href="' + agreementQuery.d.AgreementUrl + '"><span class="font16 fc_default">开通支付宝无感停车</span>';
        //                    html += '<i class="arrow-r"></i></div></div></div><div class="padlr10 mart10">';
        //                    html += '<button style="display:none" id="btn" data-href="/BindCar/BindCarManage?pid=' + parkid + '" class="hollow_btn_lg font16">暂不开通</button></div></div>';
        //                } else {
        //                    html += '<div class="padb80"><div class="wcodebox taC">';
        //                    html += '<img src="' + (qrCodeUrl + "?code=" + encodeURIComponent(agreementQuery.d.AgreementUrl) + "&w=136&h=136") + '" width="136px"/>';
        //                    html += '<p class="font14 taC mart10 f_color666">本商场仅支持<span class="fc_default">支付宝无感停车</span>，请<span class="fc_default">截图保存</span>上方二维码后，在<span class="fc_default">支付宝扫码</span>开启无感停车</p>';
        //                    html += '</div><div class="stepinner padlr10"><h3 class="font16 taC marb10">开启步骤</h3><div class="steptip">步骤一</div> <img src="../../assets/images/wgtc_pic1.png" width="100%"/><div class="steptip mart10">步骤二</div>';
        //                    html += '<img src="../../assets/images/wgtc_pic2.png" width="100%"/></div><button id="btn" data-href="/BindCar/BindCarManage?pid=' + parkid + '" class="btn_send font16">确认</button></div></div>';
        //                }
        //            }
        //            break;
        //        case 2://微信
        //            break;
        //        default:
        //    }
        //}
        $(".wrap").append(html);
    }
}