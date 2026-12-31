
//优惠活动的排序
var promotionSort = { 1: '开始时间升序', 2: '开始时间降序', 3: '结束时间升序', 4: '结束时间降序', 5: '默认排序' };

//商户的排序
var shopSort = { 1: "默认排序", 2: "点赞最多", 3: "优惠优先", 4: "团购优先", 5: "名称A~Z", 6: "名称Z~A" }

var global = {
    //获取token（先取url中的token，再取cookie中的token）
    getToken: function () {
        return util.getQueryString($TokenName) || util.getCookie($TokenName);
    }
}

var global_rootUrl = 'a/home';

var user_global = {

    //getAvatar: function ($docName, avatar) {
    //    var bg_mg = '';
    //    if (avatar.indexOf('http://') == 0) {
    //        bg_mg = avatar.replace("http:", "");
    //        $('#' + $docName).attr('style', bg_mg);
    //        return;
    //    } else {
    //        if (avatar.indexOf('mc/56/46/5f/b0-7d5f-4940-bb9e-a09cb3002f0b.png') > -1) {
    //            $('#' + $docName).addClass('pic-default');
    //            return;
    //        }
    //        bg_mg = "background-image:url(" + util.formatImgUrl(avatar, 300, 300) + ")!important";
    //        $('#' + $docName).attr('style', bg_mg);
    //        return;
    //    }
    //},
    getAvatar: function (avatar,w,h) {
        if (!util.isNullOrEmpty(avatar)) {
            if (avatar.indexOf('http://') == 0 || avatar.indexOf('https://') == 0) {
                return avatar.replace("http:", "");
            } else {
                if (avatar.indexOf('mc/56/46/5f/b0-7d5f-4940-bb9e-a09cb3002f0b.png') > -1) {
                    return '';
                }
                return util.formatImgUrl(avatar, w, h);
            }
        } else {
            return util.formatImgUrl('mc/56/46/5f/b0-7d5f-4940-bb9e-a09cb3002f0b.png');
        }
    },
    //获取当前域名（http://user.m.mallcoo.cn  or http://m.mallcoo.cn/a/user）
    getDomain: function () {
        var domain = location.origin.toLocaleLowerCase();
        if (domain.indexOf('user') < 0) {
            domain = domain + '/' + global_rootUrl;
        }
        return domain + '/';
    }
}

//global = this;
//var isPageInit = false;
//var isReady = false;
//var app = {
//    // page init
//    _pageInit: function () {

//        if (isPageInit) {
//            return;
//        }
//        var that = this;

//        isPageInit = true;

//    },
//    readyFuncs: [],
//    onReady: function (fun) {
//        if (typeof (fun) == "function") {
//            this.readyFuncs.push(fun);
//        }
//    },
//    _ready: function () {

//        if (isReady) { return; }
//        for (var i = 0; i < app.readyFuncs.length; i++) {
//            var fun = app.readyFuncs[i];
//            fun();
//        }
//        isReady = true;
//    },
//    actionFuncs: [],
//    onAction: function (fun) {

//        if (typeof (fun) == "function") {
//            this.actionFuncs.push(fun);
//        }
//    },
//    _action: function () {

//        for (var i = 0; i < app.actionFuncs.length; i++) {
//            var fun = app.actionFuncs[i];
//            fun();
//        }
//    },
//    pageRefresh: function () {
//        window.history.go(0);
//    },
//    //页面跳转
//    gotoPage: function (url) {
//        if (url.indexOf("http://") != 0) {
//            //如果在MallID前面有“/”就将其删除
//            if (url.indexOf("/") == 0) {
//                //去掉url最前面的“/”（否则会和domain组合后多出一个来）
//                url = url.substr(1, url.length - 1);
//            }
//            url = domain + url;
//        }
//        appNative.gotoPage(url);
//    },
//    //后退
//    backPage: function () {
//        appNative.backPage();
//    },
//}

//var startapp = {
//    init: function (obj) {
//        //app.deviceInfo.uuid = app.getUuid();
//        if (typeof (obj) == "object" && Object.prototype.toString.call(obj) == "[object Object]") {
//            //uuid, pmrk, ip, mac, sv, mode, city, addr, lo, la, sw, sh, vers, vn, imei
//            //app.deviceInfo.uuid = util.isNullOrEmpty(obj.uuid) ? app.getUuid() : obj.uuid;
//            //app.setUuid(obj.uuid);
//            //app.appInfo.pmrk = obj.pmrk || "";

//            //app.deviceInfo.ip = obj.ip || "";
//            //app.deviceInfo.mac = obj.mac || "";

//            //app.deviceInfo.sv = obj.sv || "";
//            //app.deviceInfo.mode = obj.mode || "";

//            //app.deviceInfo.longitude = obj.lo || 0;
//            //app.deviceInfo.latitude = obj.la || 0;
//            //app.deviceInfo.version = obj.version || "";
//            //app.deviceInfo.versionName = obj.versionName || "";
//            //app.deviceInfo.user = window
//        }

//        app._pageInit();
//        app._ready();
//        app._action();
//    }
//};

///******************************loading begin********************************/
//var loading = null;
////显示loading
//function showLoading() {
//    if (!loading) {
//        loading = new $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
//    }
//}

//var hideLoadingFlag = true;
////隐藏loading
//function hideLoading() {
//    if (loading && hideLoadingFlag) {
//        loading.close();
//        loading = null;
//    }
//}

////消息提示
//function dialog(str, onClose) {
//    new $.Zebra_Dialog(str, {
//        'buttons': false,
//        'modal': false,
//        'auto_close': 2000,
//        'onClose': onClose || undefined
//    });
//}
///******************************loading end********************************/
