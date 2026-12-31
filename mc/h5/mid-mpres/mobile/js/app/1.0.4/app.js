/*更新内容：
1、backPage 添加除app端的跳转
2、刷新界面
3、转换URL，使URL能兼容APP，兼容HTTP及HTTPS
4、当接口返回311时，清除所有cookie
5、兼容IOS12.1以上的fixed CSS属性
*/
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

//兼容IOS12.1以上的fixed CSS属性
function compatible_fiexd() {
    if (RegExp("iphone", "i").test(navigator.userAgent)) {
        // document.body.addEventListener('focusout', function () { //软键盘关闭事件
        // 	//滚动到底部
        // 	window.scrollTo(0, document.documentElement.clientHeight);
        // })
        document.body.addEventListener('focusin', function () {  //软键盘弹起事件 
            console.log("键盘弹起")
        })
        document.body.addEventListener('focusout', function () { //软键盘关闭事件
            console.log("键盘收起")
            var minus_hclient = document.documentElement.clientHeight - window.innerHeight;
            $('body').height($('body')[0].clientHeight + minus_hclient);
        })
    }
}

//根据页面url地址生成class加在body上用来写定制css
function BodyCssGetStr() {
    var pre = "dz_";
    var test = window.location.pathname;
    var regexp = /\/[0-9]{5}\/{0,1}/g;
    var temp = test.match(regexp);
    var te = null, res = "";
    temp != null && temp.length > 0 && (te = test.split(temp[0])) && te != null && te.length > 1 && (res = te[1]);
    var addname = (res == "" ? "" : pre) + res.replace("/", "_").split("/")[0];
    addname != "" && (addname.lastIndexOf("_") == addname.length - 1) && (addname = addname.substring(0, addname.length - 1));
    document.getElementsByTagName('body')[0].className += ' ' + addname.toLowerCase();
}
function ready(fn) {
    if (document.addEventListener) {
        //标准浏览器  
        document.addEventListener('DOMContentLoaded', function () {
            //注销事件，避免反复触发  
            document.removeEventListener('DOMContentLoaded', arguments.callee, false);
            //执行函数   
            BodyCssGetStr();
        }, false);
    } else if (document.attachEvent) {
        //IE浏览器  
        document.attachEvent('onreadystatechange', function () {
            if (document.readyState == 'complete') {
                document.detachEvent('onreadystatechange', arguments.callee);
                //执行函数   
                BodyCssGetStr();
            }
        });
    }
}
ready();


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

        } else if (window.IsWXminiprogramEnv && wx.miniProgram) {
            //小程序环境，将会执行特殊的跳转逻辑
            var version = util.getLocalData('MNP_' + $mid + '_version');
            //早期版本直接进入h5打开
            if (!version) {
                /*empty*/
            } else if (version && version >= 1.0) {
                wx.miniProgram.navigateTo({
                    url: "/pages/index/index?url=" + encodeURIComponent(url)
                });
                return;
            }
        } else if (window.IsAliminiprogramEnv) { // 支付宝小程序环境
            my.navigateTo({
                url: "/v/index/index?url=" + encodeURIComponent(url)
            });
            return;
        } else {
            url = app.formatUrl(url);
        }
        //		if (url.indexOf("//") == 0){
        //			url = window.location.protocol + url;
        //		}	
        //        else if(url.indexOf("http") != 0 && url.indexOf("https") != 0) {
        //            //如果在MallID前面有“/”就将其删除
        //            if (url.indexOf("/") != 0) {
        //                //去掉url最前面的“/”（否则会和domain组合后多出一个来）
        //                url = "/" + url
        //            }
        //            url = window.location.protocol + "//" + window.location.host + url;
        //        }
        appNative.gotoPage(url);
    },
    //刷新页面
    appPageRefresh: function (url) {
        url = app.formatUrl(url);
        appNative.pageRefresh(url);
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
        if ($IsFromApp) {
            appNative.backPage();
        }
        else if (window.IsWXminiprogramEnv && wx.miniProgram) {
            window.wx.miniProgram.navigateBack({
                delta: 1
            })
        } else if (window.IsAliminiprogramEnv) { // 支付宝小程序环境
            my.navigateBack({
                delta: 1
            })
        } else {
            //ui_ctrl.showLoading("页面跳转中...")
            //if (document.referrer == '') {
            if (document.referrer == '' && history.length == 1) {
                window.location.href = $HomeUrl;
                return;
            }
            history.go(-1);
            setTimeout(function () {
                window.location.href = $HomeUrl;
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

        var exp = new Date();
        exp.setYear(exp.getYear() + 50 + 1900);
        util.setCookie("_uuid", uuid, exp, "/", $CookieCommonDomain);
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
    isFromWeiXin: function () {
        return new RegExp("micromessenger", "i").test(navigator.userAgent);
    },
    // 是否是支付宝小程序环境
    isFromAli: function (func) {
        if (window.my) {
            my.getEnv(function (res) {
                if (res.miniprogram || res.miniProgram) {
                    if (func) {
                        func()
                    }
                }
            });
        }
    }
}

var startapp = {
    init: function (obj) {
        if (app.isFromWeiXin() && (!window.WeixinJSBridge || !WeixinJSBridge.invoke || (window.WeixinJSBridge && typeof window.WeixinJSBridge._hasInit == 'boolean'))) {
            //微信环境
            if (typeof WeixinJSBridge == "undefined" || (window.WeixinJSBridge && typeof window.WeixinJSBridge._hasInit == 'boolean')) {
                if (document.addEventListener) {
                    document.addEventListener('WeixinJSBridgeReady', startapp.wx_miniprogram_ready, false);
                } else if (document.attachEvent) {
                    document.attachEvent('WeixinJSBridgeReady', startapp.wx_miniprogram_ready);
                    document.attachEvent('onWeixinJSBridgeReady', startapp.wx_miniprogram_ready);
                }
            } else {
                startapp._ready(obj);
            }
            return;
        }
        // 支付宝小程序环境
        app.isFromAli(function () {
            window.IsAliminiprogramEnv = true;
        });
        startapp._ready(obj);
    },
    _ready: function (obj) {
        app.deviceInfo.uuid = app.getUuid();
        if (typeof (obj) == "object" && Object.prototype.toString.call(obj) == "[object Object]") {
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
    },
    wx_miniprogram_ready: function (obj) {
        if (window.__wxjs_environment === 'miniprogram') {
            window.IsWXminiprogramEnv = true;
            // //小程序首页地址记录
            // var mnp_homeurl = '';
            // if(!!util.getQueryString('__mnp_homeurl')){
            // mnp_homeurl=decodeURIComponent(util.getQueryString('__mnp_homeurl'));
            // }else if(!!util.getQueryString('mng_homeUrl')){
            // mnp_homeurl=decodeURIComponent(util.getQueryString('mng_homeUrl'));
            // }

            // if(!!mnp_homeurl){
            // util.setLocalData('MNP_'+$mid+'_homeurl',encodeURIComponent(mnp_homeurl));
            // }else{
            // mnp_homeurl=util.getLocalData('MNP_'+$mid+'_homeurl');
            // }

            //小程序版本记录
            var mnp_version = util.getQueryString('__mnp_version') || "";
            if (!!mnp_version) {
                util.setLocalData('MNP_' + $mid + '_version', mnp_version);
            }
        }

        startapp._ready();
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

//异步调用服务器接口option
function invokeAPI(url, data, option) {
    option = option || {};
    data = data || {};
    var _option = {
        dataType: option.dataType || "json",
        method: option.method || "POST",
        contentType: option.contentType || "text/plain",//"application/json",//
        timeout: option.timeout || 15000,//超时时间，默认15秒
        async: (typeof (option.async) != 'undefined' ? option.async : true),//默认设置下，所有请求均为异步请求。如果需要发送同步请求，请将此选项设置为 false
        successCallback: option.successCallback,
        errorCallback: option.errorCallback,
        showLoadingFun: option.showLoadingFun,
        hideLoadingFun: option.hideLoadingFun
    };

    var urlParams = { _type: $type };
    if ($type == 5) {
        urlParams.__v = (Math.random().toString()).substr(2);
        //url = util.addUrlParams(url, { __v: (Math.random().toString()).substr(2) })
    }
    url = util.addUrlParams(url, urlParams);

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
        ui_ctrl.showLoading();
    }
    //token
    data.Header = initHeader();
    $.ajax({
        url: url,
        async: _option.async,
        timeout: _option.timeout,
        data: JSON.stringify(data),
        headers: {
            Accept: "application/json; charset=utf-8",

        },
        type: _option.method,
        contentType: _option.contentType,
        dataType: _option.dataType,
        success: function (res) {

            if (typeof (_option.hideLoadingFun) == "function") {
                _option.hideLoadingFun();
            } else {
                ui_ctrl.hideLoading && ui_ctrl.hideLoading();
            }

            if (typeof (res) != "object" && res != null && res != "") {
                try {
                    res = JSON.parse(res);
                }
                catch (e) {
                    console.log(e);
                }
            }

            if (!res) {
                if (typeof (_option.errorCallback) == "function") {
                    _option.errorCallback(res);
                }
                else {
                    ui_ctrl.showError(errMsg(res));
                }
            }

            switch (res.m) {
                case 1:
                    if (typeof (_option.successCallback) == "function") {
                        _option.successCallback(res);
                    }
                    break;

                case 320://代表 token不正确
                case 311://代表 redis存在的token 对应的UID DB里面不存在
                    util.delCookie('_token', '', $CookieCommonDomain)
                    util.delCookie('_uid', '', $CookieCommonDomain)
                    util.delCookie('_wx_authid', '', $CookieCommonDomain)
                    util.delCookie('_userInfo', '', $CookieCommonDomain)

                    if (typeof (AcceptTokenFun) == "function") {
                        AcceptTokenFun();
                    } else {
                        app.gotoPage($AcceptTokenUrl);
                    }
                    //如果是在微信端，则跳转至usercenter重新获取
                    // if(app.isFromWeiXin()){
                    // }
                    // else{//否则，则直接跳转至登陆页
                    // location.href=$LoginUrl;
                    // }
                    break;
                default:
                    if (typeof (_option.errorCallback) == "function") {
                        _option.errorCallback(res);
                    }
                    else {
                        ui_ctrl.showError(errMsg(res));
                    }
                    break;
            }

        },
        error: function (err) {
            if (typeof (_option.hideLoadingFun) == "function") {
                _option.hideLoadingFun();
            } else {
                ui_ctrl.hideLoading && ui_ctrl.hideLoading();
            }

            if (typeof (_option.errorCallback) == "function") {
                _option.errorCallback(err);
            }
            else {
                ui_ctrl.showError("加载失败，请稍后重试");
            }
            //ui_ctrl.showError(err.e);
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
    scanQRCodeSuccess: function (qrResult) {
        if (qrResult.indexOf('http://') >= 0 || qrResult.indexOf('https://') >= 0) {
            //location.href=qrResult;
            app.gotoPage(qrResult);
        } else {
            $SiteDomain_Custom_API = typeof ($SiteDomain_Custom_API) != 'undefined' ? $SiteDomain_Custom_API : '';
            if ($SiteDomain_Custom_API) {
                invokeAPI($SiteDomain_Custom_API + '/point/qrcode', { mallid: $mid, fn: qrResult }, {
                    successCallback: function (res) {
                        //location.href=res.d;
                        app.gotoPage(res.d);
                    }
                })
            }
        }
    },
    // //带蒙版的loading 显示loading (弃用)
    // showLoadingEvent: function (msg) {
    // // if (!Zebra_loading) {
    // // Zebra_loading = new $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
    // // }
    // ui_ctrl.showLoading(msg);
    // },
    //带蒙版的loading 显示loading
    showLoadingMask: function (msg) {
    },
    // //带蒙版的loading 隐藏loading (弃用)
    // hideLoadingEvent: function () {
    // // if (Zebra_loading) {
    // // Zebra_loading.close();
    // // Zebra_loading = null;
    // // }
    // ui_ctrl.hideLoading();
    // },
    //带蒙版的loading 隐藏loading
    hideLoadingMask: function () {
    },
    //显示loading
    showLoading: function (msg) {
        if (!util.isNullOrEmpty(msg)) {
            $('#loadon').show().find('span').html(msg);
        } else {
            $('#loadon').show();
        }
    },
    //隐藏loading
    hideLoading: function () {
        $('#loadon').hide();
    },
    //错误提示
    showError: function (msg) {
        $('#error').show().html(msg);
        //3秒钟后 隐藏错误提示
        setTimeout(function () {
            $('#error').hide();
        }, 3000)
    },
    showTip: function (msg) {//重命名 showError
        ui_ctrl.showError(msg);
    },
    hideError: function () {//隐藏错误提示
        $('#error').hide();
    },
    hideTip: function () {//重命名 hideError
        ui_ctrl.hideTip();
    },
    /******************************弹出层 begin********************************/
    //消息提示（简单的消息提示：一句提示，一（两）个按钮）【默认提示文案是粗体】
    mcDialog: function (message, yesButtonName, callbackYes, noButtonName, callbackNo) {
        //判断是否有确定按钮，如果有确定按钮，则显示两个（确定、取消），否则默认显示一个按钮。
        if (!yesButtonName) {
            yesButtonName = "确定";
        } else {
            yesButtonName = yesButtonName;
        }
        var buttonArr = [{ caption: yesButtonName, callback: callbackYes }];
        if (noButtonName) {
            buttonArr.push({ caption: noButtonName, callback: callbackNo });
        }

        new $.Zebra_Dialog("<p class='titword_b'>" + message + "</p>", {
            'buttons': true,//是否有button按钮
            'modal': false,
            'buttons': buttonArr,//按钮
            'custom_class': 'customer_pop',//自定义样式
            'show_close_button': false,//是否显示关闭按钮
        });

        var option = {
            noButtonName: noButtonName
        }
        ui_ctrl.dialogCommon(option);
    },
    //消息提示（简单的消息提示：一句提示，一（两）个按钮）【提示文案是正常字体】
    mcDialogNoBold: function (message, yesButtonName, callbackYes, noButtonName, callbackNo) {
        //判断是否有确定按钮，如果有确定按钮，则显示两个（确定、取消），否则默认显示一个按钮。
        if (!yesButtonName) {
            yesButtonName = "确定";
        } else {
            yesButtonName = yesButtonName;
        }
        var buttonArr = [{ caption: yesButtonName, callback: callbackYes }];

        if (noButtonName) {
            buttonArr.push({ caption: noButtonName, callback: callbackNo });
        }
        new $.Zebra_Dialog("<p class='titword_n'>" + message + "</p>", {
            'buttons': true,//是否有button按钮
            'modal': false,
            'buttons': buttonArr,//按钮
            'custom_class': 'customer_pop',//自定义样式
            'show_close_button': false,//是否显示关闭按钮
        });

        var option = {
            noButtonName: noButtonName
        }
        ui_ctrl.dialogCommon(option);
    },
    /*
    * 自定义消息提示（没有title）
    * message：自定义展示的内容
    * yesButtonName: 确定按钮name
    * callbackYes: 确定按钮回调事件
    * noButtonName：取消按钮name
    * callbackNo：取消按钮回调事件
    */
    mcDialogCustom: function (message, yesButtonName, callbackYes, noButtonName, callbackNo) {
        //判断是否有确定按钮，如果有确定按钮，则显示两个（确定、取消），否则默认显示一个按钮。
        if (!yesButtonName) {
            yesButtonName = "确定";
        } else {
            yesButtonName = yesButtonName;
        }
        var buttonArr = [{ caption: yesButtonName, callback: callbackYes }];

        if (noButtonName) {
            buttonArr.push({ caption: noButtonName, callback: callbackNo });
        }

        if (!message) {
            message = "<p class='titword_b'>请在此处编辑内容</p>";
        }
        new $.Zebra_Dialog(message, {
            'buttons': true,//是否有button按钮
            'modal': false,
            'buttons': buttonArr,//按钮
            'custom_class': 'customer_pop',//自定义样式
            'show_close_button': false,//是否显示关闭按钮
        });

        var option = {
            noButtonName: noButtonName
        }
        ui_ctrl.dialogCommon(option);
    },
    dialogCommon: function (option) {
        if (option.noButtonName) {
            $("div.ZebraDialog_Buttons").each(function () {
                $(this).find('a:first').removeClass('ZebraDialog_Button_0').addClass('ZebraDialog_Button_1').siblings().removeClass('ZebraDialog_Button_1').addClass('ZebraDialog_Button_0')
            });
            //$('.ZebraDialog_Buttons a:first').removeClass('ZebraDialog_Button_0').addClass('ZebraDialog_Button_1').siblings().removeClass('ZebraDialog_Button_1').addClass('ZebraDialog_Button_0')
        }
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
            yesButtonName = "确定";
        }
        var option = {
            title: title,
            callbackYes: callbackYes,
            buttonYes: yesButtonName,
            message: message,
        }
        ui_ctrl.alertCommon(option);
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
            yesButtonName = "确定";
        }
        else if ($.isFunction(yesButtonName)) {
            callbackNo = yesButtonName;
            yesButtonName = "确定";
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
        ui_ctrl.alertCommon(option)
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
        $('.calendar_N').mobiscroll().date({
            //theme: 'ios',     // Specify theme like: theme: 'ios' or omit setting to use default
            mode: 'mixed',       // Specify scroller mode like: mode: 'mixed' or omit setting to use default
            display: 'bottom', // Specify display mode like: display: 'bottom' or omit setting to use default
            lang: 'zh',        // Specify language like: lang: 'pl' or omit setting to use default
            'dateFormat': "yy-mm-dd",
            defaultValue: new Date(1985, 0, 1),
            maxDate: new Date()
        });
    }
}
// 页面跳转拦截
function checkPageRedirectV() {
    var getTargetUrl = function (redirectPageUrl) {
        var pathname = window.location.pathname
        var collect = pathname.match(/[\d]{5}/gi);
        var mid = collect && collect.length ? collect[0] : 0;
        if (mid) {
            var isMatchPage = false
            const startMid = +redirectPageUrl.all[1].Pages[0].replace('start_', '') || 100000
            const startMidExclude = redirectPageUrl.all[1].Mids || []
            isMatchPage = Object.keys(redirectPageUrl).some(function (key) {
                // 匹配白名单父级路径
                if (pathname.indexOf(key) === -1) {
                    return false
                }
                // 匹配mid pages组
                var whitePage = redirectPageUrl[key].filter(function (item) { return redirectPageUrl.all[0].Mids.includes(+mid) || (+mid > startMid && !startMidExclude.includes(+mid)) || !item.Exclude && item.Mids.indexOf(+mid) !== -1 || item.Exclude && item.Mids.indexOf(+mid) === -1 });
                // 组内page匹配
                return whitePage.some(function (item) {
                    return item.Pages.some(function (sub_item) {
                        var oldH5Url = '/a/' + key + '/' + sub_item.replace('${mid}', mid);
                        return oldH5Url.toLocaleLowerCase() === pathname.replace(/\/$/, '').toLocaleLowerCase();
                    });
                });
            });

            if (isMatchPage) {
                return window.location.origin + '/v/index/index?url=' + encodeURIComponent(window.location.href) + '&mid=' + mid;
            }
        }
        return '';
    };

    var invokeAPI_New = function (url, data, option) {
        option = option || {};
        data = data || {};
        var _option = {
            dataType: option.dataType || "json",
            method: option.method || "POST",
            contentType: option.contentType || "text/plain",
            timeout: option.timeout || 15000,
            async: (typeof (option.async) != 'undefined' ? option.async : true),
            successCallback: option.successCallback,
            errorCallback: option.errorCallback,
            showLoadingFun: option.showLoadingFun,
            hideLoadingFun: option.hideLoadingFun
        };

        if (typeof (_option.showLoadingFun) == "function") {
            _option.showLoadingFun();
        }

        $.ajax({
            url: url,
            async: _option.async,
            timeout: _option.timeout,
            data: JSON.stringify(data),
            headers: {
                Accept: "application/json; charset=utf-8",
            },
            type: _option.method,
            contentType: _option.contentType,
            dataType: _option.dataType,
            success: function (res) {

                if (typeof (_option.hideLoadingFun) == "function") {
                    _option.hideLoadingFun();
                }

                if (typeof (res) != "object" && res != null && res != "") {
                    try {
                        res = JSON.parse(res);
                    }
                    catch (e) {
                        console.log(e);
                    }
                }

                if (!res) {
                    if (typeof (_option.errorCallback) == "function") {
                        _option.errorCallback(res);
                    }
                }

                switch (res.m) {
                    case 1:
                        if (typeof (_option.successCallback) == "function") {
                            _option.successCallback(res);
                        }
                        break;
                    default:
                        if (typeof (_option.errorCallback) == "function") {
                            _option.errorCallback(res);
                        }
                        break;
                }

            },
            error: function (err) {
                if (typeof (_option.hideLoadingFun) == "function") {
                    _option.hideLoadingFun();
                }

                if (typeof (_option.errorCallback) == "function") {
                    _option.errorCallback(err);
                }
            }
        });
    };

    var isNullOrEmpty_New = function (value) {
        if (value == null || String.prototype.trim.call(value) === "") {
            return true;
        }
        else {
            return false;
        }
    };

    function handleLocalStorage(method, key, value, exp) {
        switch (method) {
            case 'get': {
                var temp = window.localStorage.getItem(key);

                if (temp) {
                    var obj = temp.split('|')
                    var t = Number(obj[1])
                    if (!isNaN(t) && t !== 0 && Date.now() > t) {
                        window.localStorage.removeItem(key);
                        return null
                    } else {
                        return obj[0] && decodeURI(obj[0])
                    }
                } else {
                    return null
                }
            }
            case 'set': {
                if (exp) {
                    exp = new Date().getTime() + exp
                } else {
                    exp = 0
                }
                window.localStorage.setItem(key, encodeURI(value) + '|' + exp);
                break
            }
        }
    }

    var getDefaultConfig = function () {
        var v_redirectPageUrl = handleLocalStorage('get', '_v_redirectPageUrl');
        if (!isNullOrEmpty_New(v_redirectPageUrl)) {
            var redirectPageUrl = JSON.parse(v_redirectPageUrl);
            try {
                var targetUrl = getTargetUrl(redirectPageUrl);
                if (targetUrl) {
                    window.location.replace(targetUrl);
                }
            } catch (e) { }
        } else {
            var api = window.location.origin + '/api/home';
            invokeAPI_New(api + '/PageSetting/GetDefaultConfig', { APPID: '' }, {
                async: false,
                successCallback: function (res) {
                    if (res.m === 1 && res.d) {
                        var redirectPageUrl = res.d;
                        handleLocalStorage('set', '_v_redirectPageUrl', JSON.stringify(redirectPageUrl), 10000); // 存10s
                        var targetUrl = getTargetUrl(redirectPageUrl);
                        if (targetUrl) {
                            window.location.replace(targetUrl);
                        }
                    }
                },
                errorCallback: function () { },
                timeout: 3000
            });
        }
    };

    getDefaultConfig();
}

checkPageRedirectV();
