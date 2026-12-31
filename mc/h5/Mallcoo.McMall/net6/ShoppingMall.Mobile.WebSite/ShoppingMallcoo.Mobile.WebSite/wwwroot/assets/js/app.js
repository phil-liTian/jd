/* 长宽占位 rem算法, 根据root的rem来计算各元素相对rem, 默认html 750/10 = 75px */
updataHtml();
function updataHtml() {
    var w = document.documentElement.offsetWidth;
    //document.documentElement.style.fontSize = w / fontUpdate + 'px';
    document.documentElement.style.fontSize = w / 20 + 'px';
}
window.onresize = function () {
    updataHtml();
}

/*************************************app begin*****************************************/
global = this;
var isPageInit = false;
var isReady = false;
var app = {
    // page init
    _pageInit: function () {

        if (isPageInit) {
            return;
        }
        var that = this;

        isPageInit = true;

    },
    readyFuncs: [],
    onReady: function (fun) {
        if (typeof (fun) == "function") {
            this.readyFuncs.push(fun);
        }
    },
    _ready: function () {

        if (isReady) { return; }
        for (var i = 0; i < app.readyFuncs.length; i++) {
            var fun = app.readyFuncs[i];
            fun();
        }
        isReady = true;
    },
    actionFuncs: [],
    onAction: function (fun) {

        if (typeof (fun) == "function") {
            this.actionFuncs.push(fun);
        }
    },
    _action: function () {

        for (var i = 0; i < app.actionFuncs.length; i++) {
            var fun = app.actionFuncs[i];
            fun();
        }
    },
    pageRefresh: function () {
        window.history.go(0);
    },
    //页面跳转
    gotoPage: function (url) {
        if (url.toLowerCase().indexOf('mallcooapp') == 0) {
            location.href = url;
            return false;
        }
        if (url.toLowerCase().indexOf('alipays') == 0) {

        } else {
            url = app.formatUrl(url);
        }
        appNative.gotoPage(url);
    },
    //转换URL，使URL能兼容APP，兼容HTTP及HTTPS
    formatUrl: function (url) {
        if (url.indexOf("//") == 0) {
            url = window.location.protocol + url;
        }
        else if (url.indexOf("http") != 0 && url.indexOf("https") != 0) {
            //如果在MallID前面有“/”就将其删除
            if (url.indexOf("/") != 0) {
                //去掉url最前面的“/”（否则会和domain组合后多出一个来）
                url = "/" + url
            }
            url = window.location.protocol + "//" + window.location.host + url;
        }
        return url;
    },
    //后退
    backPage: function () {
        if (IsFromApp) {
            appNative.backPage();
        }
        else {
            var homeUrl = domain + mallId;
            ui_ctrl.showLoading("页面跳转中...");
            if (document.referrer == '' && history.length == 1) {
                window.location.href = homeUrl;
                return;
            }
            history.go(-1);
            setTimeout(function () {
                window.location.href = homeUrl;
                return;
            }, 500);
        }
    },

    getUuid: function () {
        var uuid = util.getCookie("_uuid");

        if (util.isNullOrEmpty(uuid)) {
            uuid = Guid.newGuid().toString("N");
            this.setUuid(uuid);
        }
        return uuid;
    },
    setUuid: function (uuid) {

        //var exp = new Date();
        //exp.setYear(exp.getYear() + 50 + 1900);
        //util.setCookie("_uuid", uuid, exp, "/", "");
    },
    //设备信息
    deviceInfo: {
        uuid: "",
        ip: "",
        mac: "",
        sv: "",
        mode: "",
        longitude: 0,
        latitude: 0,
        screenWidth: screen.width,
        screenHeight: screen.height,
        version: "",
        versionName: ""
    },
    appInfo: {
        city: "",
        addr: "",
        pmrk: ""
    }
}

var startapp = {
    init: function (obj) {
        app.deviceInfo.uuid = app.getUuid();
        if (typeof (obj) == "object" && Object.prototype.toString.call(obj) == "[object Object]") {
            //uuid, pmrk, ip, mac, sv, mode, city, addr, lo, la, sw, sh, vers, vn, imei
            app.deviceInfo.uuid = util.isNullOrEmpty(obj.uuid) ? app.getUuid() : obj.uuid;
            app.setUuid(obj.uuid);
            app.appInfo.pmrk = obj.pmrk || "";

            app.deviceInfo.ip = obj.ip || "";
            app.deviceInfo.mac = obj.mac || "";

            app.deviceInfo.sv = obj.sv || "";
            app.deviceInfo.mode = obj.mode || "";

            app.deviceInfo.longitude = obj.lo || 0;
            app.deviceInfo.latitude = obj.la || 0;
            app.deviceInfo.version = obj.version || "";
            app.deviceInfo.versionName = obj.versionName || "";
            app.deviceInfo.user = window
        }

        app._pageInit();
        app._ready();
        app._action();
    }
};
/*************************************app end*****************************************/


/******************************提取获取列表方法 begin********************************/
var pi = 0;
var ps = 10;
var pc = 1;
var isLoading = false;
function getlist(data, callback, type, apiurl) {
    var showloading;
    var hideloading;
    if (type == 1) {
        showloading = function () { };
        hideloading = function () { };
    }
    else {
        showloading = null;
        hideloading = null;
    }
    invokeAPIAsync(apiurl, data, true
        , function (res) {
            if (res.m == 1) {
                callback(res);
            }
            else {
                dialog(res.e);
            }
        }, null, showloading, hideloading);
}
/******************************提取获取列表方法 end********************************/


/******************************invokeAPI begin********************************/
//异步调用服务器接口
//因为商品详情页有微信分享功能，所以在最后面加参数增加可设置为ajax同步执行（async）
//async：是否要同步执行ajax（true：需要同步执行，默认 false）
//isAllow：是否要跨域访问（true：需要跨域访问，默认 false）
function invokeAPIAsync(url, data, isApi, method, successCallback, errorCallback, showLoadingFun, hideLoadingFun, async, isAllow) {
    var _data = {};
    if (data) {
        for (var i in data) {
            if (data[i] != undefined) {
                _data[i] = data[i];
            }
        }
    }
    var contentType = "application/x-www-form-urlencoded";
    isApi = isApi || false;
    method = method || "post";
    isAllow = isAllow || false;
    if (!isApi) {
        if (!isAllow) {
            url = domain + mallId + url;
        }
        else {
            _data = JSON.stringify(_data);
            contentType = "text/plain";
        }
    }
    else {
        _data._url = url;
        _data._method = method;
        url = domain + mallId + "/Service/GetApi";
    }

    if (_type == 5) {
        _data.__v = Math.random();
    }
    if (typeof (showLoadingFun) == "function") {
        showLoadingFun();
    } else {
        showLoading();
    }
    async = async || true;
    $.ajax({
        url: url,
        type: 'post',
        data: _data,
        headers: {
            Accept: "application/json; charset=utf-8",
        },
        contentType: contentType,
        dataType: "json",
        async: async,
        success: function (res) {
            if (typeof (hideLoadingFun) == "function") {
                hideLoadingFun();
            } else {
                hideLoading();
            }

            switch (res.m) {
                case 1:
                    successCallback(res);
                    break;
                case 311: //身份验证失效或还未登陆
                case 320: //身份验证失效或还未登陆
                case 6001://身份验证失效或还未登陆

                    util.delCookie('_token', '', $CookieCommonDomain)
                    util.delCookie('_uid', '', $CookieCommonDomain)
                    util.delCookie('_wx_authid', '', $CookieCommonDomain)
                    util.delCookie('_userInfo', '', $CookieCommonDomain)

                    var loginUrl = res.d + encodeURIComponent(location.href);
                    app.gotoPage(loginUrl);
                    break;
                case 403: //未开通会员卡
                    var obcUrl = "";
                    if (isSPMall) {
                        obcUrl = domain_user + mallId + "/obc?callbackUrl=" + encodeURIComponent(location.href);
                    }
                    else {
                        obcUrl = domain_lapp + "member/user/register?_mid=" + mallId + "&url=" + encodeURIComponent(location.href);
                    }
                    $mcConfirm(res.e, "会员卡", function () {
                        app.gotoPage(obcUrl);
                    }, "去开通会员卡", null, "取消");
                    break;
                default:
                    if (typeof (errorCallback) == "function") {
                        errorCallback(res);
                        return;
                    }
                    dialog(errMsg(res));
                    break;
            }
        },
        error: function (err) {
            if (typeof (hideLoadingFun) == "function") {
                hideLoadingFun();
            } else {
                hideLoading();
            }

            if (typeof (errorCallback) == "function") {
                errorCallback(err);
            }
            else {
                dialog("加载失败，请重试");
            }
        }
    });
}

function errMsg(res) {
    var msg = "加载失败，请稍后重试";
    if (res) {
        if (res.e) {
            msg = res.e;
        }
        else {
            msg = "加载失败，请稍后重试";
        }

        if (res.m) {
            msg += "(code:" + res.m + ")";
        }
    }
    return msg;
}

/******************************invokeAPI end********************************/


/******************************loading begin********************************/
var loading = null;
//显示loading
function showLoading() {
    if (!loading) {
        loading = new $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, overlay_opacity: 0, custom_class: 'ZebraDialog_loading' });
    }
}

var hideLoadingFlag = true;
//隐藏loading
function hideLoading() {
    if (loading && hideLoadingFlag) {
        loading.close();
        loading = null;
    }
}

//消息提示
function dialog(str, onClose) {
    new $.Zebra_Dialog(str, {
        'buttons': false,
        'modal': false,
        'auto_close': 2000,
        'onClose': onClose || undefined
    });
}
/******************************loading end********************************/


$('a').each(function () {
    if (_type == 1) {
        var append = "";
        if (location.href.indexOf("?") > 0) {
            append = "&_targetType=1&_actType=23";
        }
        else {
            append = "?_targetType=1&_actType=23";
        }

        var url = location.href + append;
        var index = $(this).attr("href").indexOf("tel:");
        if (index == 0) {
            $(this).attr("href", url + "&value=" + $(this).attr("href").substring(4));
        }
    }
});

//弹出层
var alertBox_str = '<div id="mcDialog" class=\"ZebraDialogOverlay alertBoxMask\"></div>'
    + '<div class=\"ZebraDialog customer_pop alertBoxPop\">'
    + '<h3 class=\"ZebraDialog_Title\">'
    + '</h3><div class=\"ZebraDialog_BodyOuter\">'
    + '<div class=\"ZebraDialog_Body ZebraDialog_Icon ZebraDialog_Information\">'
    + '<div class=\"scanbox\">'
    + '<div class=\"con\">'
    + '</div>'
    + '</div>'
    + '</div>'
    + '</div><div class=\"ZebraDialog_ButtonsOuter\"><div class=\"ZebraDialog_Buttons\"><a href=\"javascript:void(0)\" class=\"ZebraDialog_Button_0\">确定</a>'
    + '<a href=\"javascript:void(0)\" class=\"ZebraDialog_Button_1\">返回</a></div></div>'
    + '</div>';

var alertCommon = function (option) {
    var title = option.title;
    var callbackYes = option.callbackYes;
    var callbackNo = option.callbackNo;
    var buttonYes = option.buttonYes;
    var buttonNo = option.buttonNo;
    var message = option.message;


    if ($('#mcDialog').length > 0) {
        $('#mcDialog').remove();
        $('.alertBoxPop').remove();
    }
    $(alertBox_str).appendTo($("body"));

    $(".alertBoxMask").css({
        "position": "fixed",
        "left": "0px",
        "top": "0px",
        "opacity": 0.9,
        "display": "block"
    });
    $(".alertBoxPop .ZebraDialog_Title").html(title);
    $(".alertBoxPop .ZebraDialog_Button_0").html(buttonYes);
    $(".alertBoxPop .con").html(message);
    $(".alertBoxPop").css({
        "position": "fixed",
        "visibility": "visible",
        "opacity": 1,
        "display": "block"
    });


    $(".alertBoxPop .ZebraDialog_Button_0").tapOne(function () {
        $(".alertBoxMask").css({ "display": "none" });
        $(".alertBoxPop").css({ "display": "none" });
        if (callbackYes) {
            callbackYes();
        }
    });
    if (buttonNo) {
        $(".alertBoxPop .ZebraDialog_Button_1").html(buttonNo);
        $(".alertBoxPop .ZebraDialog_Button_1").tapOne(function () {
            $(".alertBoxMask").css({ "display": "none" });
            $(".alertBoxPop").css({ "display": "none" });
            if (callbackNo) {
                callbackNo();
            }
        });
    }
    else {
        $(".alertBoxPop .ZebraDialog_Button_1").css('display', "none!important");
    }
}

var $mcAlert = function (message, title, callbackYes, yesButtonName) {
    if (!message) {
        message = "";
    }
    if (!title) {
        title = "提示";
    }
    else if ($.isFunction(title)) {
        if (callbackYes) {
            yesButtonName = callbackYes;
        }

        callbackYes = title;
        title = "提示";
    }
    if (!yesButtonName) {
        yesButtonName = "好的";
    }
    var option = {
        title: title,
        callbackYes: callbackYes,
        buttonYes: yesButtonName,
        message: message,
    }
    alertCommon(option)
}


var $mcConfirm = function (message, title, callbackYes, yesButtonName, callbackNo, noButtonName) {
    if (!message) {
        message = "";
    }
    if (!title) {
        title = "提示";
    }
    else if ($.isFunction(title)) {//未输入title
        if (callbackYes) {
            if ($.isFunction(callbackYes)) {
                callbackNo = callbackYes
                if (yesButtonName) {
                    noButtonName = yesButtonName;
                }
            }
            else {
                if (yesButtonName) {
                    if ($.isFunction(yesButtonName)) {
                        callbackNo = yesButtonName
                    }
                    else {
                        noButtonName = yesButtonName
                    }
                }
                yesButtonName = callbackYes;
            }
        }
        callbackYes = title;
        title = "提示";
    }

    if (!yesButtonName) {
        yesButtonName = "好的";
    }
    else if ($.isFunction(yesButtonName)) {
        callbackNo = yesButtonName;
        yesButtonName = "好的";
    }
    if (!noButtonName) {
        noButtonName = "取消";
    }

    var option = {
        title: title,
        callbackYes: callbackYes,
        callbackNo: callbackNo,
        buttonYes: yesButtonName,
        buttonNo: noButtonName,
        message: message,
    }
    alertCommon(option)
}

var ui_ctrl = lib = {
    showLoading: function (msg) {
        showLoading();
    }
}
