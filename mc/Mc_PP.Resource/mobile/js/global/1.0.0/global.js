;
/* 长宽占位 rem算法, 根据root的rem来计算各元素相对rem, 默认html 750/10 = 75px */
updataHtml();
function updataHtml() {
    var w = document.documentElement.offsetWidth;
    document.documentElement.style.fontSize = w / 10 + 'px';
}
window.onresize = function () {
    updataHtml();
}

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
        if (url.indexOf("http://") != 0) {
            //如果在MallID前面有“/”就将其删除
            if (url.indexOf("/") == 0) {
                //去掉url最前面的“/”（否则会和domain组合后多出一个来）
                url = url.substr(1, url.length - 1);
            }
            url = domain + url;
        }
        appNative.gotoPage(url);
    },
    //后退
    backPage: function () {
        appNative.backPage();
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

        var exp = new Date();
        exp.setYear(exp.getYear() + 50 + 1900);
        util.setCookie("_uuid", uuid, exp, "/", "");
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
    },
    //返回跳转页，如果没有，默认跳转应用端首页
    redirectUrl: function (url) {
        if (!util.isNullOrEmpty(url)) {
            location.href = url;
        }
        else {
            location.href = $SiteDomain_ClientApp_WebSite + _mid + "/home/index";
        }
    },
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


/******************************invokeAPI begin********************************/
var rpcID = 1;
function initHeader() {
    
	var _token;
	_token = util.getQueryString($TokenName) || util.getCookie($TokenName);
	
    var header = {
        Token: _token
    };
    return header;
}

//异步调用服务器接口option
function invokeAPI(url, data, option) {
    option = option || {};
    data = data || {};
    var _option = {
        dataType: option.dataType || "json",
        method: option.method || "POST",
        contentType: option.contentType || "text/plain",//"application/json",//
        successCallback: option.successCallback,
        errorCallback: option.errorCallback,
        showLoadingFun: option.showLoadingFun,
        hideLoadingFun: option.hideLoadingFun
    };

    if ($type == 5) {
        url = util.addUrlParams(url, { __v: (Math.random().toString()).substr(2) })
    }

    //if (!(new RegExp("http://").test(url))) {
    //if (t == 1) {
    //    url = $SiteDomain_API + url;
    //}
    //else if (t == 2) {
    //    url = $SiteDomain + $mid + "/" + url;//当前站点 + mid + url
    //}
    if (typeof (_option.showLoadingFun) == "function") {
        _option.showLoadingFun();
    } else {
        lib.showLoading();
    }
    //token
    data.Header = initHeader();
    $.ajax({
        url: url,
        data: JSON.stringify(data),
        headers: {
            Accept: "application/json; charset=utf-8",

        },
        type: _option.method,
        contentType: _option.contentType,
        dataType: _option.dataType,
        success: function (res) {
            lib.hideLoading();
            if (typeof (res) == "object" && res != null) {
                try {
                    //res = JSON.parse(res);
                }
                catch (e) {
                    console.log(e);
                }
            }
            else {
                lib.showError("加载失败，请重试");
                return false;
            }

            if (typeof (_option.hideLoadingFun) == "function") {
                _option.hideLoadingFun();
            } else {
                lib.hideLoading && lib.hideLoading();
            }

            if (res.m == 1) {
                if (typeof (_option.successCallback) == "function") {
                    _option.successCallback(res);
                }
            }
            else {
                if (typeof (_option.errorCallback) == "function") {
                    _option.errorCallback(res);
                }
                else {
                    lib.showError(res.e || "加载失败，请重试");
                }
            }
        },
        error: function (err) {
            if (typeof (_option.hideLoadingFun) == "function") {
                _option.hideLoadingFun();
            } else {
                lib.hideLoading && lib.hideLoading();
            }

            if (typeof (_option.errorCallback) == "function") {
                _option.errorCallback(err);
            }
            else {
                lib.showError(res.e || "加载失败，请重试");
            }
            //lib.showError(err.e);
        }
    });
}
/******************************invokeAPI end********************************/

 

/******************************弹出层 样式********************************/
var alertBox_str = '<div id="mcDialog" class=\"ZebraDialogOverlay alertBoxMask\"></div>'
        + '<div class=\"ZebraDialog customer_pop alertBoxPop\">'
       + '<h3 class=\"ZebraDialog_Title\">'
     + '</h3><div class=\"ZebraDialog_BodyOuter\">'
            + '<div class=\"ZebraDialog_Body ZebraDialog_Icon ZebraDialog_Information\">'
                 + '<div class=\"conbox\">'
                      + '<div class=\"con\">'
                        + '</div>'
                        + '</div>'
                   + '</div>'
      + '</div><div class=\"ZebraDialog_ButtonsOuter\"><div class=\"ZebraDialog_Buttons\"><a href=\"javascript:void(0)\" class=\"ZebraDialog_Button_1\">取消</a>'
      + '<a href=\"javascript:void(0)\" class=\"ZebraDialog_Button_0\">确定</a></div></div>'
    + '</div>';

//***************************************** 公共方法 begin
var Zebra_loading = null;
var ui_ctrl = lib = {
    //点击事件触发  显示loading
    showLoadingEvent: function () {
        if (!Zebra_loading) {
            Zebra_loading = new $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
        }
    },
    //点击事件触发  隐藏loading
    hideLoadingEvent: function () {
        if (Zebra_loading) {
            Zebra_loading.close();
            Zebra_loading = null;
        }
    },
    //显示loading
    showLoading: function () {
        $('#loadon').show();
    },
    //隐藏loading
    hideLoading: function () {
        $('#loadon').hide();
    },
    showError: function (msg) {//错误提示
        $('#error').show().html(msg);
        //3秒钟后 隐藏错误提示
        setTimeout(function () {
            $('#error').hide();
        }, 3000)
    },
    hideError: function () {//隐藏错误提示
        $('#error').hide();
    },

    /******************************弹出层 begin********************************/
    //消息提示（简单的消息提示：一句提示，一（两）个按钮）
    mcDialog: function (message, yesButtonName, callbackYes, noButtonName, callbackNo) {
        //判断是否有确定按钮，如果有确定按钮，则显示两个（确定、取消），否则默认显示一个按钮。
        if (!yesButtonName) {
            yesButtonName = "好的";
        } else {
            yesButtonName = yesButtonName;
        }
        var buttonArr = [{ caption: "<span class='fc_default'>"+yesButtonName+"</span>", callback: callbackYes }];

        if (noButtonName) {
            buttonArr.push({ caption: "<span class='f_color333'>"+noButtonName+"</span>", callback: callbackNo });
        }
        new $.Zebra_Dialog("<p class='taC f_tipcolor' style='padding:20px 0;'>" + message + "</p>", {
            'buttons': true,//是否有button按钮
            'modal': false,
            'buttons': buttonArr,//按钮
            'custom_class': 'customer_pop',//自定义样式
            'show_close_button': false,//是否显示关闭按钮
        });
    },
    //模拟带回执的Alert
    mcAlert: function (message, title, callbackYes, yesButtonName) {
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
        lib.alertCommon(option);
    },
    //模拟带回执的Confirm
    mcConfirm: function (message, title, callbackYes, yesButtonName, callbackNo, noButtonName, closeYesButtonHideDiv) {
        if (!message) {
            message = "";
        }
        //判断是否关闭YES按钮点击后立刻隐藏DIV功能
        closeYesButtonHideDiv = (closeYesButtonHideDiv == undefined ? false : closeYesButtonHideDiv);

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
            closeYesButtonHideDiv: closeYesButtonHideDiv
        }
        lib.alertCommon(option)
    },
    alertCommon: function (option) {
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

        $(".alertBoxPop .ZebraDialog_Button_0").click(function () {
            if (!option.closeYesButtonHideDiv) {
                $(".alertBoxMask").css({ "display": "none" });
                $(".alertBoxPop").css({ "display": "none" });
            }
            if (callbackYes) {
                callbackYes();
            }
        });
        if (buttonNo) {
            $(".alertBoxPop .ZebraDialog_Button_1").html(buttonNo);
            $(".alertBoxPop .ZebraDialog_Button_1").click(function () {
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
    },
    /****************************** 弹出层 end ********************************/
    calendarInit: function () {
        $('#Birthday').mobiscroll().date({
            theme: 'ios',     // Specify theme like: theme: 'ios' or omit setting to use default
            mode: 'mixed',       // Specify scroller mode like: mode: 'mixed' or omit setting to use default
            display: 'bottom', // Specify display mode like: display: 'bottom' or omit setting to use default
            lang: 'zh',        // Specify language like: lang: 'pl' or omit setting to use default
            'dateFormat': "yy-mm-dd"
        });
    }
}


//返回顶部
$(window).bind("scroll", function () {
    var obj = $(".backtop");
    if ($(window).scrollTop() >= 200) {
        obj.show("slow");
    }
    else {
        obj.hide("slow");
    }
}).scroll();

//***************************************** 公共方法 end