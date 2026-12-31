;
(function () {
    _isAppNative = function () {
        return _type == 1 || _type == 2;
    }

    _isWeixin = function () {
        return _type == 5;
    }

    function AppNative() {
        this.isAppNative = _isAppNative;
        this.isWeixin = _isWeixin;
    }

    //#region 页面跳转

    //页面跳转
    AppNative.prototype.gotoPage = function (url) {
        url = url.replace(/\s+/g, "");

        if (_isAppNative()) {
            window.location.href = "mallcooapp://webview/openpage?url=" + encodeURIComponent(url);
        }
        else {
            window.location.href = url;
        }
    }

    //后退
    AppNative.prototype.backPage = function () {
        if (_isAppNative()) {
            window.location.href = "mallcooapp://webview/exit";
        }
        else {
            history.go(-1);
        }
    }

    //#endregion

    //#region 支付

    //支付
    AppNative.prototype.pay = {
            //微信支付
            weixinpay: function (payurl, redirecturl) {
                if (_isAppNative()) {
                    window.location.href = "mallcooapp://pay/weixinpay?payurl=" + payurl + "&redirecturl=" +redirecturl;
                }
                else {
                    alert("暂不支持")
                }
            },
            //支付宝支付
            alipay: function (payurl, redirecturl) {
            if (_isAppNative()) {
                window.location.href = "mallcooapp://pay/alipay?payurl=" + payurl + "&redirecturl=" + redirecturl;
            }
            else {
                alert("暂不支持")
            }
        }
    };

    //#endregion

    //#region 设备接口

    //设备接口
    AppNative.prototype.device = {
        //注册摇一摇事件
        shake: function (readycallback, shakecallback) {
            if (_isAppNative()) {
                window.location.href = "mallcooapp://device/shake?readycallback=" + readycallback + "&shakecallback=" + shakecallback;
            }
            else {
                alert("暂不支持")
            }
        },
        //停止摇一摇
        stopshake: function () {

            if (_isAppNative()) {
                window.location.href = "mallcooapp://device/stopshake";
            }
            else {
                alert("暂不支持")
            }
        },
        //重启摇一摇
        restartshake: function () {

            if (_isAppNative()) {
                window.location.href = "mallcooapp://device/restartshake";
            }
            else {
                alert("暂不支持")
            }
        },

        //打电话
        phoneCall: function (number) {

            if (_isAppNative()) {
                window.location.href = "mallcooapp://device/call?number=" + number;
            }
            else {
                alert("暂不支持")
            }
        }
    };


    //#endregion

    //#region 用户

    AppNative.prototype.user = {
        //登录
        login: function (url) {

            url = url.replace(/\s+/g, "");
            if (_isAppNative()) {
                window.location.href = "mallcooapp://user/login?redirecturl=" + encodeURIComponent(url);
            }
        },
        //注册
        register: function (url) {
            url = url.replace(/\s+/g, "");
            if (_isAppNative()) {
                window.location.href = "mallcooapp://user/register?redirecturl=" + encodeURIComponent(url);
            }
        }
    };

    //#endregion

    //#region 游戏

    AppNative.prototype.game = {
        //奖品券列表
        prizelist: function () {
            if (_isAppNative()) {
                window.location.href = "mallcooapp://game/prizelist";
            }
        },
        //奖品券详情
        prizedetails: function (aid) {
            if (_isAppNative()) {
                window.location.href = "mallcooapp://game/prizedetails?aid=" + aid;
            }
        }
    };

    //#endregion

    //#region 活动

    AppNative.prototype.activity = {
        //活动券列表
        activityticketlist: function () {
            if (_isAppNative()) {
                window.location.href = "mallcooapp://activity/activityticketlist";
            }
        },
        //活动券详情
        activityticketdetails: function (cid) {
            if (_isAppNative()) {
                window.location.href = "mallcooapp://activity/activityticketdetails?cid=" + cid;
            }
        }
    };

    //#endregion

    //#region 会员卡

    AppNative.prototype.vipcard = {
        //积分查询
        point: function () {
            if (_isAppNative()) {
                window.location.href = "mallcooapp://vipcard/point";
            }
        }
    };

    //#endregion

    //#region Header与app对接
    AppNative.prototype.initHeader = {
        right: function (title, btnTxt, btnImg, isLine, callBack) {
            title = title || "";
            btnTxt = btnTxt || "";
            btnImg = btnImg || "";
            isLine = isLine || "";
            callBack = callBack || "";
            //if (typeof (callBack) != "undefined" && Object.prototype.toString.call(callBack) == "[object Function]") {
            //    callBack = callBack;
            //}
            if (_isAppNative()) {
                window.location.href = "mallcooApp://webview/initHeader?title=" + encodeURIComponent(title)
                    + "&rightBtnTxt=" + encodeURIComponent(btnTxt) + "&rightBtnImg=" + encodeURIComponent(btnImg)
                    + "&haveLine=" + encodeURIComponent(isLine) + "&rightBtnCallback=" + callBack;
            }
        }
    }
    //#endregion

    //#region 分享

    AppNative.prototype.webview = {
        //分享（sr:新浪微博转发内容,wr:微信转发内容,wu|微信转发链接,au|app下载地址）
        share: function (sr, wr, wu, au, imgUrl) {
            imgUrl = imgUrl || "";
            sr = sr || "";
            wr = wr || "";
            wu = wu || "";
            au = au || "";
            if (_isAppNative()) {
                window.location.href = "mallcooapp://webview/share?sr=" + encodeURIComponent(sr)
                    + "&wr=" + encodeURIComponent(wr)
                    + "&wu=" + encodeURIComponent(wu)
                    + "&au=" + encodeURIComponent(au)
                    + "&imgUrl=" + encodeURIComponent(imgUrl);
            }
            else {
                // 分享弹出框
                $.Zebra_Dialog($("#sharebox").html(), { 'buttons': false });
                $('.sharebox').show();
                $('.showbox_mask').hide();
                $('#commShowBox').hide();
            }
        }
    };

    //#endregion

    //#region 首页搜索头部

    //APP接口说明
    //function initHomeSearchCallBack() {
    //    alert("initHomeSearchCallBack");
    //    MallcooJavaScriptInterface.initHomeSearchCallBack("homeSuggestjavascript", 'homeSearchjavascript', 'homeRightJavaScript');
    //}
    //function homeSuggestjavascript(suggestStr) {
    //    alert("suggestjavascript:" + suggestStr);
    //}

    //function homeSearchjavascript(searchStr) {
    //    alert("searchjavascript:" + searchStr);
    //}
    //function homeRightJavaScript() {
    //    alert("homeRightJavaScript:");
    //}

    // homeSuggestjavascript suggest回调
    // homeSearchjavascript search回调
    // homeRightJavaScript 右上角按钮回调
    AppNative.prototype.initHomeSearchCallBack = function (homeSuggestjavascript, homeSearchjavascript, homeRightJavaScript) {
        if (_isAppNative() && MallcooJavaScriptInterface && MallcooJavaScriptInterface.initHomeSearchCallBack) {
            try {
                MallcooJavaScriptInterface.initHomeSearchCallBack(homeSuggestjavascript, homeSearchjavascript, homeRightJavaScript);
            }
            catch (ex) {
                alert(ex);
            }
        }
    };

    //#endregion

    window.appNative = new AppNative();

})();