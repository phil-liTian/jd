//var parkid = util.getQueryString('pid');
var channel = util.getQueryString('authChannel');//授权方
var plateNo = decodeURIComponent(util.getQueryString("plateNo") || "");
var isSupportNoPwdPay = util.getQueryString('isSupportNoPwdPay');
var weixinPath = util.getQueryString('weixinPath');
var openid = util.getQueryString('openid') || "";
var channels = [];
var wxInterval = null;
var isWXJump = false;
var wxJump = 0;
///pages/auth-creditpay/auth-creditpay?mchid=1230000100&sub_mchid=1900000109&openid=5K8264ILTKCH16CQ250&plate_number=粤B888888&plate_color=BLUE&trade_scene=PARKING
var bindcarmanageedit = {
    getInfo: function () {
        var postData = {
            MallID: $mid,
            auth: 7,
            PlateNo: plateNo,
            OpenId: util.getCookie("_wx_authid")
        };
        invokeAPI($SiteDomain_API + "BindCar/GetBindCarAuthInfo", postData, {
            showLoadingFun: function () { },
            successCallback: function (result) {
                if (result.d != null) {
                    var temp = result.d.BindCarInfo || [];
                    if (temp.length > 0) {
                        var first = temp[0]
                        if (first.AuthChannel == 7) {
                            isWXJump = false;
                            channel = '7'
                            bindcarmanageedit.init(res)
                        }
                    }
                }
                wxJump++;
            }
        });
    },
    init: function (res) {
        
        $("#plateNo").text(plateNo);
        //授权
        channels = res.d.AuthChannels || [];
        var indexof = $.inArray(parseInt(channel), channels);
        var html = '';
        if (isSupportNoPwdPay == "true") {
            var openedChannellist = channel != "" ? channel.split(',') : [] || [];
            //debugger
            //channels.push(6);
            $("#channels").html('');
            channels.forEach(function (item) {
                switch (parseInt(item)) {
                    case 1:
                        if ($.inArray("1", openedChannellist) > -1) {
                            //支付宝
                            html += '<div class="bar bar1 dis_flex"><i class="icon-bank item-1"></i>';
                            html += '<div class="taR box_flex marr5"><div class="font16 f-green state">已开启支付宝无感停车</div>';
                            html += '<div class="f_color999 font14">如需关闭，请在支付宝车主服务中设置</div></div></div>';
                        } else {
                            html += '<div class="bar bar1 dis_flex alipay"><i class="icon-bank item-1"></i>';
                            html += '<div class="taR box_flex marr5"><span class="font16 fc_default state">开通支付宝无感停车</span></div>';
                            html += '<i class="arrow-R"></i></div>';
                        }
                        break;
                    case 2:
                        //微信
                        if ($.inArray("2", openedChannellist) > -1) {
                            html += '<div class="bar bar1 dis_flex"><i class="icon-bank item-2"></i>';
                            html += '<div class="taR box_flex marr5"><div class="font16 f-green state">已开启微信无感停车</div>';
                            html += '<div class="f_color999 font14">如需关闭，请在微信服务中设置</div></div></div>';
                        } else {
                            html += '<div class="bar bar1 dis_flex weixin"><i class="icon-bank item-2"></i>';
                            html += '<div class="taR box_flex marr5"><span class="font16 fc_default state">开通微信无感停车</span></div>';
                            html += '<i class="arrow-R"></i></div>';
                        }
                        break;
                    case 7:
                        //微信支付分停车
                        if ($.inArray("7", openedChannellist) > -1) {
                            html += '<div class="bar bar1 dis_flex"><i class="icon-bank item-2"></i>';
                            html += '<div class="taR box_flex marr5"><div class="font16 f-green state">已开启微信支付分停车车</div>';
                            html += '<div class="f_color999 font14">如需关闭，请在微信服务中设置</div></div></div>';
                        } else {
                            
                            if ($IsFromMp && (window.IsWXminiprogramEnv == null || window.IsWXminiprogramEnv == false)) {
                                //var pathforlaunch = '/pages/auth-creditpay/auth-creditpay';
                                let openidPoint = util.getCookie("_wx_authid");
                                var pathforlaunch = wxPayPointPath.replace('mch_id', 'mchid').replace('sub_mch_id', 'sub_mchid') + "&openid=" + openidPoint + "&plate_number=" + plateNo + "&plate_color=" + (plateNo.length == 8 ? "GREEN" : "BLUE") + "&trade_scene=PARKING";

                                html += '<div class="bar bar1 dis_flex"><i class="icon-bank item-2"></i>';
                                html += '<div class="taR box_flex marr5" style="position:relative;"><span class="font16 fc_default state">开通微信支付分停车</span>';

                                html += '<div style="width:100%;height:84px;position:absolute;right:0;top:-36px;opacity:0;">';
                                html += '<wx-open-launch-weapp style="display:flex;" id="launch-btn" username="gh_518c42c65952" path ="' + pathforlaunch + '"><script type="text/wxtag-template"><style>.btn {width:100%;height:84px;}</style><button class="btn">开通微信支付分停车</button></script></wx-open-launch-weapp>';
                                html += '</div>';
                            } else {
                                html += '<div class="bar bar1 dis_flex weixinpoint"><i class="icon-bank item-2"></i>';
                                html += '<div class="taR box_flex marr5"><span class="font16 fc_default state">开通微信支付分停车</span>';
                            }
                            
                            html += '</div><i class="arrow-R"></i></div>';
                        }
                        break;
                    case 4:
                        //招行
                        if ($.inArray("4", openedChannellist) > -1) {
                            html += '<div class="bar bar1 dis_flex"><i class="icon-bank item-5"></i>';
                            html += '<div class="taR box_flex marr5"><div class="font16 f-green state">已开启招商银行无感停车</div>';
                            html += '<div class="f_color999 font14">如需关闭，请在招商银行服务中设置</div></div></div>';
                        } else {
                            html += '<div class="bar bar1 dis_flex alipay cmb"><i class="icon-bank item-5"></i>';
                            html += '<div class="taR box_flex marr5"><span class="font16 fc_default state">开通招商银行无感停车</span></div>';
                            html += '<i class="arrow-R"></i></div>';
                        }
                        break;
                    case 6:
                        //京东免密
                        if ($.inArray("6", openedChannellist) > -1) {
                            html += '<div class="bar bar1 dis_flex"><i class="icon-jd item-5"></i>';
                            html += '<div class="taR box_flex marr5"><div class="font16 f-green state">已开启白条无感支付</div>';
                            html += '<div class="f_color999 font14 jdpaycancel">如需关闭，请在京东服务中设置</div></div></div>';
                        } else {
                            html += '<div class="bar bar1 dis_flex alipay jdpay"><i class="icon-jd item-5"></i>';
                            html += '<div class="taR box_flex marr5"><span class="font16 fc_default state">开通白条无感支付</span></div>';
                            html += '<i class="arrow-R"></i></div>';
                        }
                        break;
                }
            });
            //switch (parseInt(channel)) {
            //    case 0://用户未开通
            //        //车场开通支付宝
            //        if ($.inArray(parseInt(1), channels) > -1) {
            //            html += '<div class="bar bar1 dis_flex alipay"><i class="icon-bank item-1"></i>';
            //            html += '<div class="taR box_flex marr5"><span class="font16 fc_default state">开通支付宝无感停车</span></div>';
            //            html += '<i class="arrow-R"></i></div>';
            //        }
            //        //车场开通微信
            //        if ($.inArray(parseInt(2), channels) > -1) {
            //            html += '<div class="bar bar1 dis_flex weixin"><i class="icon-bank item-2"></i>';
            //            html += '<div class="taR box_flex marr5"><span class="font16 fc_default state">开通微信无感停车</span></div>';
            //            html += '<i class="arrow-R"></i></div>';
            //        }
            //        //车场开通招商银行
            //        if ($.inArray(parseInt(1), channels) > -1) {
            //            html += '<div class="bar bar1 dis_flex alipay"><i class="icon-bank item-1"></i>';
            //            html += '<div class="taR box_flex marr5"><span class="font16 fc_default state">开通招商银行无感停车1</span></div>';
            //            html += '<i class="arrow-R"></i></div>';
            //        }
            //        break;
            //    case 1://用户已开通支付宝
            //        if (indexof < 0) {
            //            //此时商场开通的免密支付方式与用户不同，此时应该判断商场优先用的是哪种免密方式
            //            //车场开通支付宝
            //            if ($.inArray(parseInt(1), channels) > -1) {
            //                html += '<div class="bar bar1 dis_flex alipay"><i class="icon-bank item-1"></i>';
            //                html += '<div class="taR box_flex marr5"><span class="font16 fc_default state">开通支付宝无感停车</span></div>';
            //                html += '<i class="arrow-R"></i></div>';
            //            }
            //            //车场开通微信
            //            if ($.inArray(parseInt(2), channels) > -1) {
            //                html += '<div class="bar bar1 dis_flex weixin"><i class="icon-bank item-2"></i>';
            //                html += '<div class="taR box_flex marr5"><span class="font16 fc_default state">开通微信无感停车</span></div>';
            //                html += '<i class="arrow-R"></i></div>';
            //            }
            //            //车场开通招商银行
            //            if ($.inArray(parseInt(1), channels) > -1) {
            //                html += '<div class="bar bar1 dis_flex alipay"><i class="icon-bank item-1"></i>';
            //                html += '<div class="taR box_flex marr5"><span class="font16 fc_default state">开通招商银行无感停车2</span></div>';
            //                html += '<i class="arrow-R"></i></div>';
            //            }
            //        }
            //        else {
            //            html += '<div class="bar bar1 dis_flex"><i class="icon-bank item-1"></i>';
            //            html += '<div class="taR box_flex marr5"><div class="font16 f-green state">已开启支付宝无感停车</div>';
            //            html += '<div class="f_color999 font14">如需关闭，请在支付宝车主服务中设置</div></div></div>';
            //        }
            //        break;
            //    case 2://用户已开通微信
            //        if (indexof < 0) {
            //            //此时商场开通的免密支付方式与用户不同，此时应该判断商场优先用的是哪种免密方式
            //            //车场开通支付宝
            //            if ($.inArray(parseInt(1), channels) > -1) {
            //                html += '<div class="bar bar1 dis_flex alipay"><i class="icon-bank item-1"></i>';
            //                html += '<div class="taR box_flex marr5"><span class="font16 fc_default state">开通支付宝无感停车</span></div>';
            //                html += '<i class="arrow-R"></i></div>';
            //            }
            //            //车场开通微信
            //            if ($.inArray(parseInt(2), channels) > -1) {
            //                html += '<div class="bar bar1 dis_flex weixin"><i class="icon-bank item-2"></i>';
            //                html += '<div class="taR box_flex marr5"><span class="font16 fc_default state">开通微信无感停车</span></div>';
            //                html += '<i class="arrow-R"></i></div>';
            //            }
            //        } else {
            //            html += '<div class="bar bar1 dis_flex"><i class="icon-bank item-2"></i>';
            //            html += '<div class="taR box_flex marr5"><div class="font16 f-green state">已开启微信无感停车</div>';
            //            html += '<div class="f_color999 font14">如需关闭，请在微信服务中设置</div></div></div>';
            //        }
            //        break;
            //    default:
            //        break;
            //}
        }

        $("#channels").append(html);

        if ($.inArray(7, channels) > -1) {
            console.log('launch-btn');
            var btn = document.getElementById('launch-btn');
            btn.addEventListener('launch', function (e) {
                console.log('success');
                // 拉起
                isWXJump = true;
                wxInterval = setInterval(function () {
                    if (!isWXJump || wxJump == 60 * 5) {
                        clearInterval(wxInterval)
                    }
                    bindcarmanageedit.getInfo();
                }, 1000);
            });
            btn.addEventListener('error', function (e) {
                console.log('fail', e.detail);
            })
        }
    },
    unbindcar: function () {
        var postData = {
            mallID: $mid,
            plateNo: plateNo
        };

        invokeAPI($SiteDomain_API + "BindCar/UnBindCar", postData, {
            successCallback: function (res) {
                if (isSupportNoPwdPay == "true" && channel == 2 && $.inArray(parseInt(channel), channels) > -1 && $IsFromMp && (window.IsWXminiprogramEnv == null || window.IsWXminiprogramEnv == false)) {
                    var url_go = 'https://payapp.weixin.qq.com/vehicle/plat/indextemplate?subcribeapp=yes#wechat_redirect';
                    newGoToPage(url_go);
                } else {
                    newGoToPage(CreateWholeUrl("/BindCar/BindCarManage"));
                }
            }
        });
    }
}

//解绑
$(".deletbtn").on("click", function () {
    ui_ctrl.mcConfirm("确定删除此车辆", "", function () {
        bindcarmanageedit.unbindcar();
    }, "确定", function () { }, "取消");
});


function GetBidnCarWin() {
    var postData = {
        MallID: $mid,
        //ParkID: parkid,
        OpenId: openid,
       // subOpenId: openid,
        PlateNo: plateNo
    };
    invokeAPI($SiteDomain_API + "BindCar/GetBindCarWeixin", postData, {
        successCallback: function (res) {
            if (res.d != null) {
                if (weixinPath == "" || weixinPath == null || weixinPath == "null") {
                    weixinPath = "https://act.weixin.qq.com/vehicleplat/index.html";
                }
                var url = decodeURIComponent(weixinPath) + "?" + res.d.WeixinPath +"#wechat_redirect";
                //location.href = url;
                //newGoToPage($SiteDomain + $mid + "/bindcar/redirect?url=" + encodeURI(url));
                newGoToPage(url);
            }
        }
    });
}

$(document).on("click", ".dis_flex.alipay", function () {
    newGoToPage(CreateWholeUrl("/BindCar/BindPayer?authorDefault=1&plateNo=" + plateNo));
});

$(document).on("click", ".dis_flex.cmb", function () {
    newGoToPage(CreateWholeUrl("/BindCar/BindPayer?authorDefault=4&plateNo=" + plateNo));
});

$(document).on("click", ".dis_flex.jdpay", function () {
    newGoToPage(CreateWholeUrl("/BindCar/BindPayer?authorDefault=6&plateNo=" + plateNo));
});

$(document).on("click", ".jdpaycancel", function () {
    //取消京东签约
    var postData = {
        MallID: $mid,
        UID: uid
    };
    console.log(postData);
    invokeAPI($SiteDomain_API + "BindCar/GetJDPayCancelPayment", postData, {
        successCallback: function (res) {
            console.log(res)
            //if (res.m == 1) {
            //    $("#cmbForm").attr("action", res.d.url);
            //    $("input[name=jsonRequestData]").val(res.d.jsondata);
            //    var form = document.getElementById('cmbForm');
            //    form.submit();
            //}
        }
    });
});

$(document).on("click", ".dis_flex.weixin", function () {
    var $this = $(this);
    newGoToPage(CreateWholeUrl("/BindCar/BindPayer?authorDefault=2&plateNo=" + plateNo)); // 旧版微信直接跳转提示页
    //if ($this.hasClass("weixin") && $IsFromMp && (window.IsWXminiprogramEnv == null || window.IsWXminiprogramEnv == false)) {//&& checkURL(decodeURIComponent(weixinPath))
    //    GetBidnCarWin();
    //} else {
    //    newGoToPage(CreateWholeUrl("/BindCar/BindPayer?authorDefault=2&plateNo=" + plateNo));
    //}
});

$(document).on("click", ".dis_flex.weixinpoint", function () {
    var $this = $(this);
    if ($this.hasClass("weixinpoint") && $IsFromMp && (window.IsWXminiprogramEnv == null || window.IsWXminiprogramEnv == false)) {//&& checkURL(decodeURIComponent(weixinPath))
        GetBidnCarWin();
    } else {
        newGoToPage(CreateWholeUrl("/BindCar/BindPayer?authorDefault=7&plateNo=" + plateNo));
    }
});
