//全局引入埋点
/**
   * 时间格式化
   * @param {Date} date 日期
   * @param {String} format 格式：yyMMddmmHHss
   * @returns 
   */
function dateFormat(date, format) {
    if (!(date instanceof Date)) {
        date = date.replace(/-/g, '/').replace('T', ' ')
        date = new Date(date)
    }
    var o = {
        'y+': date.getYear() + 1,
        //year
        'M+': date.getMonth() + 1,
        //month
        'd+': date.getDate(),
        //day
        'H+': date.getHours(),
        //hour
        'm+': date.getMinutes(),
        //minute
        's+': date.getSeconds(),
        //second
        'q+': Math.floor((date.getMonth() + 3) / 3),
        //quarter
        S: date.getMilliseconds(), //millisecond
    }
    if (/(y+)/.test(format)) {
        format = format.replace(RegExp.$1, (date.getFullYear() + '').substr(4 - RegExp.$1.length))
    }
    for (var k in o) {
        if (new RegExp('(' + k + ')').test(format)) {
            format = format.replace(RegExp.$1, RegExp.$1.length === 1 ? o[k] : ('00' + o[k]).substr(('' + o[k]).length))
        }
    }
    return format
}

// 动态引入mpres站点下的track.js 埋点SDk
function setTrackSDK() {
    (function (e, t, n) { var b = location.href.indexOf("mp-t") > -1 ? "//mpres-t.mallcoo.net" : "//mpres.mallcoo.net"; var l = "mpss-client-init"; if (null === t.getElementById(l)) { var a = t.getElementsByTagName(n)[0], i = t.createElement(n); (i.async = 1), (i.defer = 1), (i.src = b + "/mp/js/track.js?t=".concat(new Date().getTime())), (i.id = l), (i.onload = function () { if (null != e && e.MpStatistics) { e.currEntryTime = dateFormat(new Date(), "yyyy-MM-dd HH:mm:ss"); e.addEventListener("unload", function () { var uid = MPUID; if (uid) { MpStatistics.trackView({ uid: uid, url: location.href, vt: e.currEntryTime, lt: dateFormat(new Date(), "yyyy-MM-dd HH:mm:ss"), }) } }, false) } else { var l, a; null == e || null === (l = e.console) || void 0 === l || null === (a = l.log) || void 0 === a || a.call(l, "track SDK Fail to load") } }), a.parentNode.insertBefore(i, a) } })(window, document, "script");
}

$(document).ready(function () {
    setTrackSDK();
})
