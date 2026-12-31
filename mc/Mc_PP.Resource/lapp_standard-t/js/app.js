;
/* 长宽占位 rem算法, 根据root的rem来计算各元素相对rem, 默认html 320/20 = 16px */
adaptiveFontSize();
function adaptiveFontSize() {
    var w = document.documentElement.offsetWidth;
    document.documentElement.style.fontSize = w / 20 + 'px';
}
window.onresize = function () {
    adaptiveFontSize();
}

var app = {
    readyFuncs: [],
    onReady: function (fun) {
        if (typeof (fun) == "function") {
            this.readyFuncs.push(fun);
        }
    },
    actionFuncs: [],
    onAction: function (fun) {
        if (typeof (fun) == "function") {
            this.actionFuncs.push(fun);
        }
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
}

var rpcID = 1;

function initHeader() {
    var header = {
        //Token: util.getCookie(tokenName) ? util.getCookie(tokenName) : ""
        "TrackID": window.trackID || "",
        "RpcID": rpcID++
    };
    return header;
}

/******************************调用本地接口option begin********************************/
function invokeAPI(url, data, option) {
    option = option || {};
    data = data || {};
    if (_type == 5) {
        url = util.addUrlParams(url, { __v: Math.random() })
        //data.__v = Math.random();
    }

    var _option = {
        dataType: option.dataType || "json",
        method: option.method || "POST",
        contentType: option.contentType || "application/json",
        successCallback: option.successCallback,
        errorCallback: option.errorCallback,
        showLoadingFun: option.showLoadingFun,
        hideLoadingFun: option.hideLoadingFun
    };
     
    if (!(new RegExp("http://").test(url))) {
        //url = domain_usercenter_api + url;
    }
    if (typeof (showLoadingFun) == "function") {
        showLoadingFun();
    } else {
        showLoading();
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
            if (typeof (res) == "object" && res != "null") {
                try {
                    //res = JSON.parse(res);
                }
                catch (e) {
                    console.log(e);
                }
            }

            if (typeof (_option.hideLoadingFun) == "function") {
                _option.hideLoadingFun();
            } else {
                hideLoading && hideLoading();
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
                    dialog(res.e || "加载失败，请重试");
                }
            }
        },
        error: function (err) {
            if (typeof (_option.hideLoadingFun) == "function") {
                _option.hideLoadingFun();
            } else {
                hideLoading && hideLoading();
            }

            if (typeof (_option.errorCallback) == "function") {
                _option.errorCallback(err);
            }
            else {
                dialog("加载失败，请重试");
            }
            dialog(err.e);
        }
    });
}
/******************************调用本地接口option end********************************/


/******************************loading begin********************************/
var Zebra_loading = null;
//显示loading
function showLoading() {
    if (!Zebra_loading) {
        Zebra_loading = new $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
    }
}

var hideLoadingFlag = true;
//隐藏loading
function hideLoading() {
    if (Zebra_loading && hideLoadingFlag) {
        Zebra_loading.close();
        Zebra_loading = null;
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