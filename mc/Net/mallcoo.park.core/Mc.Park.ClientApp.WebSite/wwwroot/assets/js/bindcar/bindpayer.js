//var parkid = util.getQueryString('pid');
var authorDefault = util.getQueryString('authorDefault') || "";//1支付宝，2微信,4招商银行
var bindpayer = {
    initDefalut: function (authChannels) {
        if (authorDefault != "") {
            return;
        }
        if (authChannels.length > 1) {
            if ($.inArray(parseInt(2), authChannels) > -1 && $IsFromMp) {
                authorDefault = "2";
            } else if ($.inArray(7, authChannels) > -1 && $IsFromMp) {
                authorDefault = "7";
            }else if ($.inArray(1, authChannels) > -1 && $IsFromAli) {
                authorDefault = "1";
            }else {
                authorDefault = authChannels[0];
            }
        } else if (authChannels.length == 1){
            authorDefault = authChannels[0];
        }
        
    },
    init: function (parkAuthConfig, agreementQuery) {
        
        var html = '';
        var authChannels = parkAuthConfig.d.AuthChannels;
        //authChannels.push(6)
        bindpayer.initDefalut(authChannels);
        //authChannels = 2;
        //车场开通支付宝
        if ($.inArray(parseInt(1), authChannels) > -1 && authorDefault == "1") {
            if (agreementQuery.d.AgreementStatus) {
                html += '<div class="nodatas uploadpg"><i class="tipsuc"></i>';
                html += '<p class="font16 tip">成功开启</p>';
                html += '<p class="font14 taC mart10 f_color666">您的爱车无需手动缴费，出场车牌识别自动从支付宝扣费</p>';
                html += '</div><div class="padlr10"><button id="btn" data-href="/BindCar/BindCarManage" class="s_btn_lg font16">完成</button></div>';

                GaPageInit("Binding completed", "绑定完成");//ga插码
            } else {
                if ($IsFromAli) {
                    window.location.href = agreementQuery.d.AgreementUrl;
                    //html += '<div class="carconfig"><div class="con mart10"><div class="bar bar1 dis_flex">';
                    //html += '<i class="icon-bank item-1"></i><div class="flex_box" data-href="' + agreementQuery.d.AgreementUrl + '"><span class="font16 fc_default">开通支付宝无感停车</span>';
                    //html += '<i class="arrow-r"></i></div></div></div><div class="padlr10 mart10">';
                    //html += '<button style="display:none" id="btn" data-href="/BindCar/BindCarManage" class="hollow_btn_lg font16">暂不开通</button></div></div>';
                } else {
                    html += '<div class="padb60"><div class="wcodebox taC">';
                    html += '<p class="font16 marb10">请去支付宝开启无感停车</p><img src="' + (qrCodeUrl + "?code=" + encodeURIComponent(agreementQuery.d.AgreementUrl) + "&w=160&h=160") + '" width="160px"/>';
                    html += '<p class="font14 taC mart10 f_color666">本商场支持<span class="fc_default">支付宝无感停车</span>，请<span class="fc_default">截图保存</span>上方二维码后，在<span class="fc_default">支付宝扫码</span>开启无感停车</p>';
                    html += '</div><div class="stepinner padlr10"><h3 class="font16 taC marb10">开启步骤</h3><div class="steptip">步骤一</div> <img src="' + $SiteDomain+'assets/images/wgtc_pic2.png" width="100%"/><div class="steptip mart10">步骤二</div>';
                    html += '<img src="' + $SiteDomain + 'assets/images/wgtc_pic1.png" width="100%"/></div></div></div><button id="btn" data-href="/BindCar/BindCarManage" class="btn_send font16">确认</button>';

                    GaPageInit("Alipay boot guide", "支付宝开启引导");//ga插码
                }
            }
        }
        //车场开通微信
        if ($.inArray(parseInt(2), authChannels) > -1 && authorDefault == "2") {
            //if (!$IsFromMp || window.IsWXminiprogramEnv) {//只要车场开通了微信无感支付，只要进到这个页面，都用这个提示
                //html += '<div class="wcodebox taC">';
                //html += '<div class="wx_wgicon"><img src="' + $SiteDomain + 'assets/images/wxcx.jpg" width="130"></div>';
                //html += '<p class="font18 tip">请长按识别上方小程序码</p>';
                //html += '<p class="font14 taC f_color666 word">在微信官方车主平台中绑定车辆，完成后即可直接开车离场的同时享受商场权益</p>';
                //html += '</div>';

                //GaPageInit("WeChat Round Code", "微信圆码");//ga插码
            //}
            //else {
                //html += '<div class="padb80">';
                html += '<div class="padb60"><div class="wcodebox taC">';
                html += '<p class="font16 marb10">请去微信开启无感停车</p>';
                //html += '<img src="' + $SiteDomain + 'assets/images/wxcx.jpg" width="136px">'; + "|" + parkid
                html += '<img src="' + (qrCodeUrl + "?code=" + encodeURIComponent("https:" + $SiteDomain + $mid + "/BindCar/WeiXinNoSec?plateNoAndPid=" + encodeURIComponent(plateno) + "&fromurl=" + encodeURIComponent(location.href)) ) + "&w=180&h=180" + '" width="160px"/>';
                html += '<p class="font14 taC mart10 f_color666">本商场支持<span class="fc_default">微信无感停车</span>，请<span class="fc_default">截图保存</span>上方二维码后，在<span class="fc_default">微信扫码</span>开启</p>';
                html += '</div>';
                html += '<div class="stepinner padlr10">';
                html += '<h3 class="font16 taC marb10">开启步骤</h3>';
                html += '<div class="steptip">步骤一</div>';
                html += '<img src="' + $SiteDomain + 'assets/images/wgtc_pic_wx1.png" width="100%"/>';
                html += '<div class="steptip mart10">步骤二</div>';
                html += '<img src="' + $SiteDomain + 'assets/images/wgtc_pic_wx2.png" width="100%"/>';
                html += '</div></div>';
                //html += '<button class="btn_send font16" data-href="/BindCar/BindCarManage?pid=' + parkid + '" >确认</button>';
                html += '<button class="btn_send font16" data-href="/BindCar/BindCarManage" >确认</button>';
                //html += '</div>';

                GaPageInit("Wechat boot guide", "微信开启引导");//ga插码
            //}
        }

        //车场开通微信支付分
        if ($.inArray(parseInt(7), authChannels) > -1 && authorDefault == "7") {
            html += '<div class="padb60"><div class="wcodebox taC">';
            html += '<p class="font16 marb10">请去微信开启微信支付分停车</p>';
            html += '<img src="' + (qrCodeUrl + "?code=" + encodeURIComponent("https:" + $SiteDomain + $mid + "/BindCar/WeiXinNoSec?plateNoAndPid=" + encodeURIComponent(plateno) + "&fromurl=" + encodeURIComponent(location.href))) + "&w=180&h=180" + '" width="160px"/>';
            html += '<p class="font14 taC mart10 f_color666">本商场支持<span class="fc_default">微信支付分停车</span>，请<span class="fc_default">截图保存</span>上方二维码后，在<span class="fc_default">微信扫码</span>开启</p>';
            html += '</div>';
            html += '<div class="stepinner padlr10">';
            html += '<h3 class="font16 taC marb10">开启步骤</h3>';
            html += '<div class="steptip">步骤一</div>';
            html += '<img src="' + $SiteDomain + 'assets/images/wgtc_pic_wx1.png" width="100%"/>';
            html += '<div class="steptip mart10">步骤二</div>';
            html += '<img src="' + $SiteDomain + 'assets/images/wgtc_pic_wx2.png" width="100%"/>';
            html += '</div></div>';
            html += '<button class="btn_send font16" data-href="/BindCar/BindCarManage" >确认</button>';

            GaPageInit("Wechat boot guide", "微信支付分开启引导");//ga插码
        }

        //车场支付宝、微信全开通
        if (authChannels.length > 1) {

        }

        if ($.inArray(parseInt(4), authChannels) > -1 && authorDefault == "4") {
            var noticePara = $mid + "|" + uid + "|" + plateno;
            //招商银行
            var postData = {
                MallID: $mid,
                UID: uid,
                ReturnUrl: $SiteDomain + $mid + "/BindCar/BindCarManageCMB",
                NoticeUrl: $SiteDomain.indexOf("http") >= 0 ? $SiteDomain : ((location.href.indexOf("https") >= 0 ? "https:" : "http:") + $SiteDomain) + $mid + "/bindcar/CMBCallBack",
                NoticePara: noticePara
            };
            console.log(postData);
            invokeAPI($SiteDomain_API + "BindCar/GetCMBNetPayment", postData, {
                successCallback: function (res) {
                    if (res.m == 1) {
                        $("#cmbForm").attr("action",res.d.url);
                        $("input[name=jsonRequestData]").val(res.d.jsondata);
                        var form = document.getElementById('cmbForm'); 
                        form.submit();
                    }
                }
            });
        }

        if ($.inArray(parseInt(6), authChannels) > -1 && authorDefault == "6") {
            debugger
            var retrunParams = $mid + "|" + uid + "|" + plateno;
            //
            var postData = {
                MallID: $mid,
                UID: uid,
                ReturnUrl: $SiteDomain + $mid + "/BindCar/BindCarManageCMB",
                NoticeUrl: ($SiteDomain_API.indexOf("http") >= 0 ? $SiteDomain_API : (location.href.indexOf("https") >= 0 ? "https:" : "http:") + $SiteDomain_API) + "BindCar/JDNetPaymentCallBack",
                //NoticeUrl: $SiteDomain_API + "BindCar/JDNetPaymentCallBack",
                NoticePara: retrunParams
            };
            console.log(postData);
            invokeAPI($SiteDomain_API + "BindCar/GetJDNetPayment", postData, {
                successCallback: function (res) {
                    console.log(res)
                    if (res.m == 1) {
                        //alert(res.d.url)
                        location.replace(res.d.url);
                        //$("#cmbForm").attr("action", res.d.url);
                        //$("input[name=jsonRequestData]").val(res.d.jsondata);
                        //var form = document.getElementById('cmbForm');
                        //form.submit();
                    }
                }
            });
        }

        $(".wrap").append(html);
    }
}