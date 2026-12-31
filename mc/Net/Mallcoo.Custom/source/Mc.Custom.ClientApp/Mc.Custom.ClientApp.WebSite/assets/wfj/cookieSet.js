;
//登陆成功后保存用户cookie相关信息
function SetAuthCookie(uid, token, projectType) {
    //用户Token+ProjectType单独存储（存储方式为：Token;ProjectType（中间用分号分割））
    if (util.isNullOrEmpty(projectType) || typeof (projectType) == "undefined") {
        projectType = "";
        return false;
    }
    if (util.isNullOrEmpty(token) || typeof (token) == "undefined") {
        token = '';
        return false;
    }
    //token = encodeURIComponent(token + "," + projectType);

    token = token + "," + projectType;
    util.setCookie($TokenName, token, $CookieExpiresDays, "/", $CookieCommonDomain);
    util.setCookie($Cookie_UID, uid, $CookieExpiresDays, "/", $CookieCommonDomain);
};

var mcCookie = {
    //MallcooContext
    setMallcooContextCookie: function (value) {
        util.setCookieV2(mallCooContextCookieName, value, $CookieExpiresDays, "/", $CookieCommonDomain);
    },
    getMallcooContextCookie: function () {
        return util.getCookie(mallCooContextCookieName)
    },
    updateMallcooContextCookie: function (key, value) {
        //将用户登录信息保存在_mallcoo_context中
        var mcc = mcCookie.getMallcooContextCookie();
        var v = editCookie(mcc, key, value);

        mcCookie.setMallcooContextCookie(v);
    },
    //UserInfo
    setUserInfoCookie: function (value) {
        util.setCookieV2(userInfoCookieName, value, cookieExpiresDays, "/", $CookieCommonDomain);
    },
    getUserInfoCookie: function () {
        return util.getCookie(userInfoCookieName)
    },
    updateUserInfoCookie: function (key, value) {
        //将用户登录信息保存在_user_info中
        var mcc = mcCookie.getUserInfoCookie();
        var v = editCookie(mcc, key, value);

        mcCookie.setUserInfoCookie(v);
    },
}

function editCookie(cookieValue, key, value) {
    if (util.isNullOrEmpty(cookieValue)) {
        return;
    }
    var mccArr = cookieValue.toString().split('&');
    var _mcc = "";
    for (var i = 0; i < mccArr.length; i++) {
        var l = mccArr[i].split('=')[0];
        var r = mccArr[i].split('=')[1];
        if (l == 'mn') {
            r = escape(r);
        }
        if (cookieValue.indexOf('&' + key + '=') > 0) {
            if (l == key) {
                r = value;
            }
        }
        _mcc += l + "=" + r + (i >= 0 && i < mccArr.length - 1 ? '&' : '');
    }
    if (_mcc.indexOf('&' + key + '=') < 0) {
        _mcc += "&" + key + "=" + value;
    }
    return _mcc;
}
