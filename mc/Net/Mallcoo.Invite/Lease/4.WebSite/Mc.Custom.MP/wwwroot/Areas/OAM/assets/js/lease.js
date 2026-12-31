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
function invokeAPICors(url, data, option) {
    option = option || {};
    data = data || {} ;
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
        data:data,
        headers: {
            Accept: "application/json;charset=utf-8",

        },
        type: _option.method,
        //contentType: _option.contentType,
        dataType: _option.dataType,
        xhrFields: {
            withCredentials: true
        },
        crossDomain: true,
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