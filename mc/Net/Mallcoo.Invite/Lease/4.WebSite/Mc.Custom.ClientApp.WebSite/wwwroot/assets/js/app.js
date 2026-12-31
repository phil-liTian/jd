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

function fixCookie() {
    try {
        var cookies = document.cookie.split(";");
        for (var i = 0; i < cookies.length; i++) {
            var cookiePair = cookies[i].split("=");
            util.delCookie(cookiePair[0].trim(), '')
        }
    }
    catch { }
}

(function pageView() {
    var prv = util.getLocalData("_cur");
    if ((prv || "") == "")
        prv = "";

    window._PrePage = prv;
    util.setLocalData("_cur", location.href.toLowerCase());
})();


$.fn.serializeObject = function () {
    var o = {};
    var a = this.serializeArray();
    $.each(a, function () {
        if (o[this.name]) {
            if (!o[this.name].push) {
                o[this.name] = [o[this.name]];
            }
            o[this.name] += (',' + ($.trim(this.value) || ''));
        } else {
            o[this.name] = $.trim(this.value) || '';
        }
    });
    return o;
}


Date.prototype.DateAdd = function (strInterval, Number) {
    var dtTmp = this;
    switch (strInterval) {
        case 's': return new Date(Date.parse(dtTmp) + (1000 * Number));
        case 'n': return new Date(Date.parse(dtTmp) + (60000 * Number));
        case 'h': return new Date(Date.parse(dtTmp) + (3600000 * Number));
        case 'd': return new Date(Date.parse(dtTmp) + (86400000 * Number));
        case 'w': return new Date(Date.parse(dtTmp) + ((86400000 * 7) * Number));
        case 'q': return new Date(dtTmp.getFullYear(), (dtTmp.getMonth()) + Number * 3, dtTmp.getDate(), dtTmp.getHours(), dtTmp.getMinutes(), dtTmp.getSeconds());
        case 'm': return new Date(dtTmp.getFullYear(), (dtTmp.getMonth()) + Number, dtTmp.getDate(), dtTmp.getHours(), dtTmp.getMinutes(), dtTmp.getSeconds());
        case 'y': return new Date((dtTmp.getFullYear() + Number), dtTmp.getMonth(), dtTmp.getDate(), dtTmp.getHours(), dtTmp.getMinutes(), dtTmp.getSeconds());
    }
}

function number_format(number, decimals, dec_point, thousands_sep) {
    /*
    * 参数说明：
    * number：要格式化的数字
    * decimals：保留几位小数
    * dec_point：小数点符号
    * thousands_sep：千分位符号
    * */
    number = (number + '').replace(/[^0-9+-Ee.]/g, '');
    var n = !isFinite(+number) ? 0 : +number,
        prec = !isFinite(+decimals) ? 0 : Math.abs(decimals),
        sep = (typeof thousands_sep === 'undefined') ? ',' : thousands_sep,
        dec = (typeof dec_point === 'undefined') ? '.' : dec_point,
        s = '',
        toFixedFix = function (n, prec) {
            var k = Math.pow(10, prec);
            return '' + Math.ceil(n * k) / k;
        };
    s = (prec ? toFixedFix(n, prec) : '' + Math.round(n)).split('.');
    var re = /(-?\d+)(\d{3})/;
    while (re.test(s[0])) {
        s[0] = s[0].replace(re, "$1" + sep + "$2");
    }

    if ((s[1] || '').length < prec) {
        s[1] = s[1] || '';
        s[1] += new Array(prec - s[1].length + 1).join('0');
    }
    return s.join(dec);
}