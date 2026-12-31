//var parkid = util.getQueryString('pid');//改为页面上取数据了
var htmlequity = "";
var htmlcar = "";
var bindCarNumber = 1;
var numberLimited = 0;
var surplusTimesOfMonth = 0;
var bindCarInfo = null;
var bindCarInfoLength = 0;
var isSupportNoPwdPay = false;
var isSupportRightsPay = false;
var weixinPath = '';
                                                                        
var bindcarmanage = {
    init: function () {
        if (!bindcarmanage.verify()) {
            return;
        }
        //bindcarmanage.parkDetail();
        menu.parkDetail(parkid, 54);
        //openid = "oMSSxt3djSzk0zH-akl7LmDx-cVY";
        //console.log(openid);
        openid = (openid || util.getCookie("MCOpendID"));

        var postData = {
            MallID: $mid,
           // ParkID: parkid,
            OpenId: openid,
            subOpenId: util.getCookie("_wx_authid")
        };
        invokeAPI($SiteDomain_API + "BindCar/GetBindCarManageInfoV3", postData, {
            successCallback: function (res) {
                ///console.log(res);
                if (res.d != null) {
                    bindcarmanage.initData(res);
                }
            }
        });
    },
    verify: function () {
        if (!$IsLogin || uid == 0) {
            if ($mid <= 10000) {
                if (_type == 1 || _type == 2) {
                    appNative.user.login(window.location.href);
                } else {
                    newGoToPage(getLoginParam("车辆管理"));
                }
            }
            else {
                newGoToPage(getLoginParam("车辆管理"));
            }
            return false;
        }
        return true;
    },
    initData: function (res) {
        console.log(res);
        if (res.d.UID == 0) {
            if ($mid <= 10000) {
                if (_type == 1 || _type == 2) {
                    appNative.user.login(window.location.href);
                } else {
                    newGoToPage(getLoginParam("车辆管理"));
                }
            }
            else {
                newGoToPage(getLoginParam("车辆管理"));
            }
            return false;
        }
        if (res.d.BindCarSetting != null) {
            bindCarNumber = res.d.BindCarSetting.BindCarNumber;
            surplusTimesOfMonth = res.d.BindCarSetting.SurplusTimesOfMonth;
            numberLimited = res.d.BindCarSetting.NumberLimited;
        }

        bindCarInfo = res.d.BindCarInfo;
        bindCarInfoLength = res.d.BindCarInfo.length;
        isSupportNoPwdPay = res.d.IsSupportNoPwdPay;
        isSupportRightsPay = res.d.IsSupportRightsPay
        weixinPath = res.d.WeixinPath;
        if (bindCarInfoLength > 0) {
            if (isSupportRightsPay) {
                htmlequity += '<div class="tip font16 taR">';
                htmlequity += '<i class="arrow-R marl5"></i></div>';
                
                $("#deductionTypes").show(); 
            }

            for (var i = 0; i < bindCarInfoLength; i++) {
                //htmlcar += '<div class="item dis_box" data-href="/BindCar/BindCarManageEdit?plateNo=' + bindCarInfo[i].PlateNo + "&pid=" + parkid + "&authChannel=" + bindCarInfo[i].AuthChannel + "&isSupportNoPwdPay=" + isSupportNoPwdPay + "&weixinPath=" + encodeURIComponent(weixinPath) + "&openid=" + openid + '"><div class="box_flex">';
                htmlcar += '<div class="item dis_box" data-href="/BindCar/BindCarManageEdit?plateNo=' + bindCarInfo[i].PlateNo + "&authChannel=" + bindCarInfo[i].AuthChannelList + "&isSupportNoPwdPay=" + isSupportNoPwdPay + "&weixinPath=" + encodeURIComponent(weixinPath) + "&openid=" + openid + '"><div class="box_flex">';
                htmlcar += '<label class="font18">' + bindCarInfo[i].PlateNo + '</label></div>';

                if (isSupportNoPwdPay) {

                    var channels = res.d.AuthChannels;
                    if (channels == null || channels == 0) {
                        htmlcar += '<div>';
                        htmlcar += '<i class="arrow-R"></i>';
                        htmlcar += '</div>';
                        //var indexof = $.inArray(parseInt(channel), channels);
                    }
                    else {
                        if (bindCarInfo[i].AuthChannelList != null && bindCarInfo[i].AuthChannelList.length > 0) {
                            var html = '';
                            bindCarInfo[i].AuthChannelList.forEach(
                                function (item) {
                                    switch (item) {
                                        case 0:
                                            break;
                                        case 1:
                                            html += '<span class="stage stage_zfb"><em>支</em>&nbsp;无感停车</span>';
                                            break;
                                        case 2:
                                        case 7:
                                            html += '<span class="stage stage_wx"><em>微</em>&nbsp;无感停车</span>';
                                            break;
                                        case 4:
                                            html += '<span class="stage stage_zs"><em>招</em>&nbsp;无感停车</span>';
                                            break;
                                        case 6:
                                            html += '<span class="stage stage_jd"><em>白</em>&nbsp;无感停车</span>';
                                            break;
                                    }
                                }
                            );
                            if (html == '') {
                                htmlcar += '<div>';
                                htmlcar += '<span class="fc_default font16">去开启无感停车</span>';
                                htmlcar += '<i class="arrow-R"></i>';
                                htmlcar += '</div>';
                            }
                            else {
                                htmlcar += '<div>';
                                htmlcar += html;
                                htmlcar += '<i class="arrow-R"></i>';
                                htmlcar += '</div>';
                            }
                        }
                        else {
                            htmlcar += '<div>';
                            htmlcar += '<span class="fc_default font16">去开启无感停车</span>';
                            htmlcar += '<i class="arrow-R"></i>';
                            htmlcar += '</div>';
                        }
                        //if (bindCarInfo[i].AuthChannel == 0) {
                        //    htmlcar += '<div>';
                        //    htmlcar += '<span class="fc_default font16">去开启无感停车</span>';
                        //    htmlcar += '<i class="arrow-R"></i>';
                        //    htmlcar += '</div>';
                        //}
                        //else if (bindCarInfo[i].AuthChannel == 1) {
                        //    htmlcar += '<div>';
                        //    htmlcar += '<span class="stage stage_zfb"><em>支</em>&nbsp;无感停车</span>';
                        //    htmlcar += '<i class="arrow-R"></i>';
                        //    htmlcar += '</div>';
                        //}
                        //else if (bindCarInfo[i].AuthChannel == 2) {
                        //    htmlcar += '<div>';
                        //    htmlcar += '<span class="stage stage_wx"><em>微</em>&nbsp;无感停车</span>';
                        //    htmlcar += '<i class="arrow-R"></i>';
                        //    htmlcar += '</div>';
                        //}
                    }
                    //htmlcar += parseInt(bindCarInfo[i].AuthChannel) == 0 ? ('<div><i class="arrow-R"></i></div>') : (parseInt(bindCarInfo[i].AuthChannel) == 1 ? ('<div><span class="stage stage_zfb"><em>支</em>&nbsp;无感停车</span><i class="arrow-R"></i></div>') : ('<div><span class="stage stage_wx"><em>微</em>&nbsp;无感停车</span><i class="arrow-R"></i></div>'));
                }
                else {
                    htmlcar += '<div>';
                    htmlcar += '<i class="arrow-R"></i>';
                    htmlcar += '</div>';
                }
                htmlcar += '</div>';
            }
        }
        else {
            htmlequity = '<p class="font14 f_color999 mart2">请先添加车辆</p>';
            htmlcar += '<div class="nocars">';
            htmlcar += '<div class="taC">';
            htmlcar += '<img src="https://res.mallcoo.net/mobile/css/1.0.0/images/dn-data.png" width="203px">';
            htmlcar += '<p class="mart10 font16 f_color999">您还没绑定车辆</p>';
            htmlcar += '</div>';
            htmlcar += '</div>';
        }
        if (numberLimited > 0) {
            $(".bindLimitOfMonth").text('您本月还可添加' + surplusTimesOfMonth + '次');
            if (surplusTimesOfMonth <= 0) {
                $(".addcar").addClass("disabled");
            }
            else {
                $('.addcar').removeClass("disabled").attr('data-href', "/BindCar/AddBindCar");
            }
        }
        else {
            if (bindCarInfoLength >= bindCarNumber) {
                $(".addcar").addClass("disabled");
            }
            else {
                $('.addcar').removeClass("disabled").attr('data-href', "/BindCar/AddBindCar");
            }
        }
        $("#boundNum").text('（' + bindCarInfoLength + '/' + bindCarNumber + '）');
        //权益
        $(".flex_box").html(htmlequity); 
        //车辆
        $("#mycar").html("");
        $("#mycar").html(htmlcar);
        //用户权益管理
        $("#deductionTypes").click(function () {
            newGoToPage(CreateWholeUrl("/BindCar/UserDeductionTypes?formanage=true"));
        });
    },
}