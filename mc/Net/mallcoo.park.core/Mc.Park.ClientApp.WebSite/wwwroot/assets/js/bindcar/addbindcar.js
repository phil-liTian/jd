//pid 
//var parkid = util.getQueryString('pid');
var plateNo = util.getQueryString('plate') || "";
var weixinPath = '';
var formanage = util.getQueryString('formanage');
//确认
$("#confirm").click(function () {
    var $this = $(this);
    if (!$this.hasClass('active')) return;
    if ($this.hasClass("clickNow")) { return; }
    $this.addClass("clickNow");
    var plate = $.trim($.form.plate);
    if (plate == "") {
        return;
    } 
    plateNo = plate;
    var postData = {
        mallID: $mid,
        //parkID: parkid,
        OpenId: openid,
        plateNo: plate
    };
    invokeAPI($SiteDomain_API + "BindCar/BindCarV3", postData, {
        successCallback: function (res) {
            //if ($IsFromMp) { alert("IsWXminiprogramEnv:" + window.IsWXminiprogramEnv); alert("IsWXminiprogramEnv==null:" + window.IsWXminiprogramEnv == null); }
            var authChannel = res.d.AuthChannel;
            
            if ($IsFromMp) {//&& checkURL(res.d.PlateNo)
                weixinPath = res.d.PlateNo;//PlateNo临时存了微信授权地址
            }
            if (CheckUserDeductionTypes()) {
                BindUserDeductionTypes(authChannel);
            } else {

                if (authChannel != 0) {
                    newGoToPage(CreateWholeUrl("/BindCar/BindCarManage"));
                    $this.removeClass("clickNow");
                    return;
                }

                if (isSupportNoPwdPay && isSupportAuthChannel_Weixin && $IsFromMp && (window.IsWXminiprogramEnv == null || window.IsWXminiprogramEnv == false)) {
                    weixinPath = res.d.PlateNo;//PlateNo临时存了微信授权地址
                    newGoToPage(CreateWholeUrl("/BindCar/BindCarManage"));
                    //GetBidnCarWin();
                } else if (isSupportNoPwdPay && isSupportAuthChannel_WeixinPoint && $IsFromMp && (window.IsWXminiprogramEnv == null || window.IsWXminiprogramEnv == false)) {
                    newGoToPage(CreateWholeUrl("/BindCar/BindCarManageEdit?plateNo=" + plateNo + "&authChannel=&isSupportNoPwdPay=true&openid=" + util.getCookie("_wx_authid")));
                    return;
                } else if (isSupportNoPwdPay && (isSupportAuthChannel_AliPay || isSupportAuthChannel_Weixin || isSupportAuthChannel_WeixinPoint)) {
                    newGoToPage(CreateWholeUrl("/BindCar/BindPayer?plateno=" + plateNo));
                    $this.removeClass("clickNow");
                    return;
                }
                else if (isSupportNoPwdPay && (isSupportAuthChannel_CMB)) {
                    newGoToPage(CreateWholeUrl("/BindCar/BindPayer?plateno=" + plateNo +"&authorDefault=4"));
                    $this.removeClass("clickNow");
                    return;
                }
                else if (isSupportNoPwdPay && (isSupportAuthChannel_JDPAY)) {
                    newGoToPage(CreateWholeUrl("/BindCar/BindPayer?plateno=" + plateNo +"&authorDefault=6"));
                    $this.removeClass("clickNow");
                    return;
                }else {
                    newGoToPage(CreateWholeUrl("/BindCar/BindCarManage"));
                    $this.removeClass("clickNow");
                    return;
                }
                $this.removeClass("clickNow");
                //var authChannel = res.d.AuthChannel;
                //if (config.d.IsSupportRightsPay && config.d.IsSupportNoPwdPay && offlineDeductionTypes != null && offlineDeductionTypes.length > 0) {
                //    newGoToPage(CreateWholeUrl("/BindCar/UserDeductionTypes?plateno=" + plate + "&formanage=false&path=" + encodeURIComponent(res.d.PlateNo)));
                //    return;
                //}
                //else if (!config.d.IsSupportRightsPay && config.d.IsSupportNoPwdPay && authChannel == 0) {
                //    if ($IsFromMp) {//&& checkURL(res.d.PlateNo)
                //        weixinPath = res.d.PlateNo;//PlateNo临时存了微信授权地址
                //        GetBidnCarWin();
                //    } else {
                //        newGoToPage(CreateWholeUrl("/BindCar/BindPayer?plateNo=" + plate));
                //        return;
                //    }
                //}
                //else {
                //    newGoToPage(CreateWholeUrl("/BindCar/BindCarManage"));
                //    return;
                //}
            }
            $this.removeClass("clickNow");
        },
        errorCallback: function (res) {
            if (res.m == 1155) {
                ui_ctrl.mcDialog("该车牌已被绑定。如有疑问请前往商场服务台咨询", "确定", function () {
                    newGoToPage(CreateWholeUrl("/BindCar/BindCarManage"));
                    $this.removeClass("clickNow");
                    return;
                });
            }
            else if (res.m == 1162) {
                ui_ctrl.mcDialog("您本月绑定车辆次数已达上限。请下月再绑定", "确定", function () {
                    newGoToPage(CreateWholeUrl("/BindCar/BindCarManage"));
                    $this.removeClass("clickNow");
                    return;
                });
            }
            else if (res.m == 1156) {
                newGoToPage(CreateWholeUrl("/Error/Error?msg=" + "抱歉，您绑定的车牌已达到上限。返回后请在车辆管理中管理您的车牌")); //res.e
                $this.removeClass("clickNow");
                return;
            } else {
                newGoToPage(CreateWholeUrl("/Error/Error?msg=" + (res.e || "抱歉，绑定车辆失败。返回后请在车辆管理中管理您的车牌"))); //res.e
                $this.removeClass("clickNow");
                return;
            }

        }
    });
});

function CheckUserDeductionTypes() {
    var $feebar = $(".feebar");
    if (isSupportNoPwdPay && isSupportAuthChannel && IsSupportRightsPay && $feebar.find(".item_wrap").length > 0) {
        return true;
    }
    return false;
}

function BindUserDeductionTypes(authParam) {
    var deductionTypes = [], $feebar = $(".feebar");

    //if (CheckUserDeductionTypes()) {
    $(".cur").each(function () {
        deductionTypes.push($(this).attr("data-value"));
    });
    //} 

    var postData = {
        MallID: $mid,
        AllowDeductionTypes: JSON.stringify(deductionTypes)
    };
    invokeAPI($SiteDomain_API + "BindCar/BindUserDeductionTypesV3", postData, {
        successCallback: function (res) {
            if (authParam != 0) {
                newGoToPage(CreateWholeUrl("/BindCar/BindCarManage"));
                $this.removeClass("clickNow");
                return;
            }
            //if ($IsFromMp) { alert("IsWXminiprogramEnv:" + window.IsWXminiprogramEnv); alert("IsWXminiprogramEnv==null:" + window.IsWXminiprogramEnv == null); }
            if ($IsFromMp && isSupportAuthChannel_Weixin && (window.IsWXminiprogramEnv == null || window.IsWXminiprogramEnv == false)) {
                newGoToPage(CreateWholeUrl("/BindCar/BindCarManage"));
                //GetBidnCarWin();
                //if (weixinPath != null && weixinPath != "" && weixinPath.indexOf("weixin") >= 0) {//说明该车牌没有开通微信免密
                //    GetBidnCarWin();
                //}
                //else {
                //    newGoToPage(CreateWholeUrl("/BindCar/BindCarManage"));
                //}
            }
            else if ($IsFromMp && isSupportAuthChannel_WeixinPoint && (window.IsWXminiprogramEnv == null || window.IsWXminiprogramEnv == false)) {
                newGoToPage(CreateWholeUrl("/BindCar/BindCarManageEdit?plateNo=" + plateNo + "&authChannel=&isSupportNoPwdPay=true&openid=" + util.getCookie("_wx_authid")));
                return;
            }
            else {
                if (formanage == "true") {
                    newGoToPage(CreateWholeUrl("/BindCar/BindCarManage"));
                    return;
                } else {
                    if (config.d.IsSupportNoPwdPay && (isSupportAuthChannel_AliPay || isSupportAuthChannel_Weixin || isSupportAuthChannel_WeixinPoint)) {
                        newGoToPage(CreateWholeUrl("/BindCar/BindPayer?plateno=" + plateNo));
                        return;
                    }
                    else if (config.d.IsSupportNoPwdPay && (isSupportAuthChannel_CMB)) {
                        newGoToPage(CreateWholeUrl("/BindCar/BindPayer?plateno=" + plateNo + "&authorDefault=4"));
                        $this.removeClass("clickNow");
                        return;
                    }
                    else if (config.d.IsSupportNoPwdPay && (isSupportAuthChannel_JDPAY)) {
                        newGoToPage(CreateWholeUrl("/BindCar/BindPayer?plateno=" + plateNo + "&authorDefault=6"));
                        $this.removeClass("clickNow");
                        return;
                    }
                    else {
                        newGoToPage(CreateWholeUrl("/BindCar/BindCarManage"));
                        return;
                    }
                }
            }
        }
    });
};

function GetBidnCarWin() {
    var postData = {
        MallID: $mid,
        //ParkID: parkid,
        OpenId: openid,
        PlateNo: decodeURIComponent(plateNo)
    };
    invokeAPI($SiteDomain_API + "BindCar/GetBindCarWeixin", postData, {
        successCallback: function (res) {
            if (res.d != null) {
                if (weixinPath == "" || weixinPath == null || weixinPath == "null") {
                    weixinPath = "https://act.weixin.qq.com/vehicleplat/index.html";
                }
                var url = decodeURIComponent(weixinPath) + "?" + res.d.WeixinPath + "#wechat_redirect";
                newGoToPage(url);
                return;
            }
        }
    });
}

//清空车牌号
$(document).on("click", ".phistory .del", function () {
    $(".phistory").empty();
    var postData = {
        MallID: $mid,
        // ParkID: parkid,
        OpenId: openid,
    };
    invokeAPI($SiteDomain_API + "ParkFee/DelCommonPlateList", postData, {
        successCallback: function (res) {
            if (res != null && res.d != null) {

            }
        },
        errorCallback: function (res) {

        }
    }, 1);
});

$(document).on("click", ".wrap", function () {
    platenum = "";
    var isDisabled = false;
    $(".weui-flex__item").each(function (index, obj) {
        platenum += $(obj).html();
        if ($(obj).html() == "" && index < 7) {
            isDisabled = true;
        }
    });
    if (isDisabled) {
        $("#paybtn").addClass("disabled");
        return;
    }
    if (platenum.length == 7 || platenum.length == 8) {
        $("#confirm").removeClass("disabled");
        PlateNoCall();
    } else {
        $("#confirm").addClass("disabled");
    }
});

function PlateNoCall() {
    var plate = $.trim($.form.plate);
    if (plate.length == 7 || plate.length == 8) {
        $("#confirm").removeClass("disabled");
    } else {
        $("#confirm").addClass("disabled");
    }
    var $jsItem = $(".js_item");
    if ($("#confirm").hasClass("disabled") || $jsItem.eq(0).css("display") != "none") { return; }
    var $feebar = $(".feebar");
    if (CheckUserDeductionTypes()) {
        $jsItem.show();
    }
}

$(document).on("click", ".phistory .plateNos", function () {
    var txt = $(this).html().replace(" ", "");
    setCarParkPlateNo(txt);
    PlateNoCall();
});

var addbindcar = {
    init: function (res) {
        console.log(config, offlineDeductionTypes, res);
        openid = (openid || util.getCookie("_wx_authid"));
        if (res != null && res.d != null) {
            //历史车牌
            var html = "";
            for (var i = 0; i < res.d.PlateNoList.length && i<3; i++) {
                html += '<span class="plateNos">' + res.d.PlateNoList[i] + '</span>';
            }
            if (res.d.PlateNoList.length > 0) {
                html += '<span class="del"><i class="Sicon-recycle"></i></span>';
                $(".phistory").html(html);
            }
            if (res.d.DefaultPlateNo != "" || plateNo != "") {
                setCarParkPlateNo((res.d.DefaultPlateNo || decodeURIComponent(plateNo)));
                PlateNoCall();
            } else if (res.d.DefaultProvince != "") {
                $("#plate-input div:first").text(res.d.DefaultProvince);
                $.form.checkFirst(res.d.DefaultProvince)
            }

            //if (res.d.Ad.length > 0) {
            //    var adArr = res.d.Ad.split(',');
            //    $('.parkingActivity .slider-title').html('<a data-href="' + adArr[1] + '">' + adArr[0] + '<i class="icon-goInPage"></i></a>');
            //    $('.parkingActivity').show();
            //}
            //if (res.d.PayDesc.length > 0) {
            //    $(".paydesc").html(res.d.PayDesc.replace(/\r\n/g, "</br>"));
            //    $(".paydesc").parents(".carPark-sliderBox").show();
            //}
            //$(document).on("click", ".feebar .item", function () {
            //    $(this).toggleClass("cur");
            //});

            $(document).on("click", ".feebar .js_item_w", function () {
                $(this).toggleClass("cur");
            });
        }
        else {
            var str = "数据加载失败，请刷新页面";
            ui_ctrl.mcConfirm(str, "系统提示", function () { location.reload(); });
        }
    },
    verify: function () {
        if (!$IsLogin || uid == 0) {
            if ($mid <= 10000) {
                if (_type == 1 || _type == 2) {
                    appNative.user.login(window.location.href);
                } else {
                    newGoToPage(getLoginParam("新增绑定车辆"));
                }
            }
            else {
                newGoToPage(getLoginParam("新增绑定车辆"));
            }
            return false;
        }
        return true;
    },
}