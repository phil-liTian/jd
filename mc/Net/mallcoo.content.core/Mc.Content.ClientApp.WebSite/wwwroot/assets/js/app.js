function delQueStr(url, ref) //删除参数值
{
    var str = "";

    if (url.indexOf('?') != -1)
        str = url.substr(url.indexOf('?') + 1);
    else
        return url;
    var arr = "";
    var returnurl = "";
    var setparam = "";
    if (str.indexOf('&') != -1) {
        arr = str.split('&');
        for (i in arr) {
            if (arr[i].split('=')[0] != ref) {
                returnurl = returnurl + arr[i].split('=')[0] + "=" + arr[i].split('=')[1] + "&";
            }
        }
        return url.substr(0, url.indexOf('?')) + "?" + returnurl.substr(0, returnurl.length - 1);
    }
    else {
        arr = str.split('=');
        if (arr[0] == ref)
            return url.substr(0, url.indexOf('?'));
        else
            return url;
    }
}

//添加评论或回复
function addComment(data, success, error) {
    data.c = data.c.replace(/</g, "&lt;").replace(/>/g, "&gt;");
    invokeAPI($SiteDomain_API + "comment/AddComment", data, {
        successCallback: function (res) {
            if (typeof success == "function") {
                success(res);
            }
        },
        errorCallback: function (res) {
            if (res.Code == 320) { app.gotoPage($login_url); return false; }
            if (typeof error == "function") {
                error(res);
            }
        },
        showLoadingFun: function () {
            lib.showLoading();
        },
        hideLoadingFun: function () {
            lib.hideLoading();
        }
    }, 1);
}

//回复时间
function revertTime(time) {
    var seconds = (new Date().getTime() - new Date(time.replace(/-/g, "/")).getTime()) / 1000;
    if (seconds < 60) {
        return "刚刚";
    }
    if (seconds > 60 && seconds <= 3600) {
        return parseInt(seconds / 60) + "分钟前";
    }
    if (seconds > 3600 && seconds <= 864e2) {
        return parseInt(seconds / 3600) + "小时前";
    }
    if (seconds > 864e2 && seconds <= 2592e3) {
        return parseInt(seconds / 864e2) + "天前";
    }
    if (seconds > 2592e3 && seconds <= 31104e4) {
        return parseInt(seconds / 2592e3) + "个月前";
    }

    return "N年前";
}


//添加评论或回复
function commentLike(data, obj, uid) {
    if ($(obj).hasClass("cur"))
        return false;
    invokeAPI($SiteDomain_API + "comment/like", data, {
        successCallback: function (res) {
            var lc = parseInt($(obj).text()) + 1;
            $(obj).addClass("cur").html('<i class="Sicon-assist"></i>' + lc);

            //写localstorage
            util.setLocalData(data.id + "_CO" + "_" + uid, 1);
        },
        errorCallback: function (res) {
            if (res.Code == 320) { app.gotoPage($login_url); return false; }
            lib.showTip(res.e);
        },
        showLoadingFun: function () {
            lib.showLoading();
        },
        hideLoadingFun: function () {
            lib.hideLoading();
        }
    }, 1);
}


(function pageView() {
    var prv = util.getLocalData("_cur");
    if ((prv || "") == "")
        prv = "";

    window._PrePage = prv;
    util.setLocalData("_cur", location.href.toLowerCase());
})();