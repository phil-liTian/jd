var appbridge = function (){

    //打开摄像头
    //type:   1:表示需要裁减，2表示不裁减
    var openCamera = function (callbackok, callbackerr,type) {
        if (_platform == 1) {
            if (window.mallcoo && window.mallcoo.photo && window.mallcoo.photo.opendCamera) {
                var params = { APPUpLoad: "openAlbum", type: "1" }
                mallcoo.photo.opendCamera(callbackok, callbackerr, params)
            } else {
                window.callbackok = function (dataURL) { callbackok(dataURL); delete window.callbackok; }
                window.callbackerr = function (error) { callbackerr(error); delete window.callbackerr; }
                window.MallcooJavaScriptInterface.openCamera("callbackok", "callbackerr", type);
            }
        }
    }

    //打开相册
    //type:   1:表示需要裁减，2表示不裁减
    var openAlbum = function (callbackok, callbackerr, type) {
        if (_platform == 1) {
            if (window.mallcoo && window.mallcoo.photo && window.mallcoo.photo.opendCamera) {
                var params = { APPUpLoad: "openAlbum", type: "1" }
                window.mallcoo.photo.openAlbum(callbackok, callbackerr, params);
            } else {
                window.callbackok = function (dataURL) { callbackok(dataURL); delete window.callbackok; }
                window.callbackerr = function (error) { callbackerr(error); delete window.callbackerr; }
                window.MallcooJavaScriptInterface.openAlbum("callbackok", "callbackerr", type);
            }
        }
    }

    //app跳转新的页面，自动包含头部
    var openNewPage = function (url) {
        if (_platform == 1 && window.MallcooJavaScriptInterface && window.MallcooJavaScriptInterface.openPage) {
            window.MallcooJavaScriptInterface.openPage(url);
        } else if (_platform == 2 && window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.openPage) {
            var params = { url: url };
            window.webkit.messageHandlers.openPage.postMessage(params);
        }else {
            location.href = url;
        }
    }

    //点击扫码
    var scanQRCode = function (callback) {
        if (_platform == 1) {
            if (window.cloudSky && window.cloudSky.zBar) {
                var params = { text_title: "" }
                window.cloudSky.zBar.scan(callback, function (error) { alert("error = " + error); }, params);
            } else {
                window.callback = function (result) { callback(result); delete window.callback };
                window.callbackError = function (error) { console.log(error); delete window.callbackError }
                window.MallcooJavaScriptInterface.onQrScan("callback", "callbackError", "");
                return;
            }
        }
        if (_platform == 2) {
            window.callback = function (result) { callback(result); delete window.callback };
            window.webkit.messageHandlers.callQRScan.postMessage({ callbackfunction: "callback" });
            return;
        }
    }
    //跳首页
    var goBackHome = function () {
        if (_platform == 1 && window.MallcooJavaScriptInterface && window.MallcooJavaScriptInterface.goBackHome) {
            window.MallcooJavaScriptInterface.goBackHome();
        } else if (_platform == 2 && window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.goBackHome) {
            window.webkit.messageHandlers.goBackHome.postMessage();
        } else if (window.__wxjs_environment === 'miniprogram') {
            wx.miniProgram.reLaunch({ url: '/pages/home/index' });
        } else {
            location.href = $SiteDomain_MGJ_Home;
        }
    }

    //拨打电话
    var callPhone = function (phoneNumber, target, callback) {
        //处理phoneNumber是数值的时候
        if(typeof phoneNumber == "number")
        {
            phoneNumber +='';
        }
        if (window.MallcooJavaScriptInterface && window.MallcooJavaScriptInterface.callPhone) {
            window.callback = function () { callback(); delete window.callback };
            window.MallcooJavaScriptInterface.callPhone(phoneNumber, "callback");
            return;
        } else if (window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.callPhone) {
            window.callback = function () { callback(); delete window.callback };
            window.webkit.messageHandlers.callPhone.postMessage({ phoneNumber: phoneNumber, callback: "callback" });
            return;
        } else {
            $(target).attr('href', "tel:" + phoneNumber);
        }
    }
    ///获取_platform
    var getPlatform = function ()
    {
        if (window.cloudSky && window.cloudSky.zBar) {
            return 1;
        }
        else if (window.mallcoo && window.mallcoo.photo && window.mallcoo.photo.opendCamera) {//android早期版本
            return 1;
        } else if (window.MallcooJavaScriptInterface && window.MallcooJavaScriptInterface.openCamera) {//android目前新版本
            return 1;
        } else if (window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.callQRScan) {//ios版本
            return 2;
        }
    }

    return {
        openCamera: openCamera,
        openAlbum: openAlbum,
        openNewPage: openNewPage,
        scanQRCode: scanQRCode,
        goBackHome: goBackHome,
        callPhone: callPhone,
        getPlatform:getPlatform
    };
}()