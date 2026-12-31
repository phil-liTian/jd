function _settimeFF() {
    var isAutoLogOut = false;
    var autoLogOutMinute = 15;
    $.ajax({
        type: "POST",
        async: false,
        url: "/AuthConfig/GetUserAuthConfig",
        success: function (res) {
            if (res && res.IsAutoLogOut && res.AutoLogOutMinute) {
                isAutoLogOut = res.IsAutoLogOut;
                autoLogOutMinute = res.AutoLogOutMinute;
            } else {
                return;
            }
        }, error: function (res) {
            console.log(res);
        }
    });
    if (!isAutoLogOut || autoLogOutMinute == 0) {
        return;
    }
    $("#notice_minute").html(autoLogOutMinute);
    ///设置初始值
    _setCookie("_Leisure", new Date().toUTCString());
    ///鼠标滑动事件 
    document.onmousemove = function () {
        if (timeFn(_getCookieVal()) > 5) {
            _setCookie("_Leisure", new Date().toUTCString());
        }
    }
    ///定时
    var interCount = setInterval(function () {
        if (timeFn(_getCookieVal()) >= parseInt(autoLogOutMinute) * 60) {
            clearInterval(interCount);
            clearCookie();
        }
    }, 1000);
    ///清除cookie
    function clearCookie() {
        localStorage.clear();
        sessionStorage.clear();
        var keys = document.cookie.match(/[^ =;]+(?=\=)/g);
        var domain = _getDome();

        if (keys) {
            for (var i = keys.length; i--;) {
                document.cookie = keys[i] + '=0;path=/;domain=' + domain + ';expires=' + new Date(0).toUTCString();
            }
        }
        ///超时提示文本
        $("#_ffConfirm").modal("show");
    }

    ///求时间差 (秒)
    function timeFn(d1) {//di作为一个变量传进来
        if (d1 == null) {
            return;
        }
        var dateBegin = new Date(d1.replace(/-/g, "/"));//将-转化为/，使用new Date
        var dateEnd = new Date();//获取当前时间
        var dateDiff = dateEnd.getTime() - dateBegin.getTime();//时间差的毫秒数
        var leave1 = dateDiff % (24 * 3600 * 1000)    //计算天数后剩余的毫秒数
        var leave2 = leave1 % (3600 * 1000)    //计算小时数后剩余的毫秒数
        //计算相差秒数
        return parseInt(leave2 / 1000);
    }
}
///获取网站domain 
function _getDome() {
    var domain = document.domain;
    if (domain.indexOf("mp") != 0) {
        var len = domain.length;
        var start = domain.indexOf(".");
        domain = domain.substr(start, len);
    }
    if (domain.indexOf(".") != 0) {
        domain = "." + domain;
    }
    return domain;

}
///获取指定cookie值
function _getCookieVal() {
    var val = document.cookie.replace(/(?:(?:^|.*;\s*)_Leisure\s*\=\s*([^;]*).*$)|^.*$/, '$1');
    return val;
}
///设置cookie值
function _setCookie(name, val) {
    document.cookie = name + "= " + val + "; path=/;domain=" + _getDome();
}