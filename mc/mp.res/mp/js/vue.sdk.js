// 根据地址栏确定动态引入文件的环境
var b =
  location.href.indexOf("mp-t") > -1
    ? "//mpres-t.mallcoo.net"
    : "//mpres.mallcoo.net";

// 动态引入mpres站点下的track.js 埋点SDk
function setTrackSDK() {
  (function (e, t, n) {
    var l = "mpss-client-init";
    if (null === t.getElementById(l)) {
      var a = t.getElementsByTagName(n)[0],
        i = t.createElement(n);
      (i.async = 1),
        (i.defer = 1),
        (i.src = b + "/mp/js/track.js?t=".concat(new Date().getTime())),
        (i.id = l),
        a.parentNode.insertBefore(i, a);
    }
  })(window, document, "script");
}

// 动态引入mpres站点下的status.js 销控
function setStatusSDK() {
  (function (e, t, n) {
    var l = "status-client-init";
    if (null === t.getElementById(l)) {
      var a = t.getElementsByTagName(n)[0],
        i = t.createElement(n);
      (i.async = 1),
        (i.defer = 1),
        (i.src = b + "/mp/js/status.js?t=".concat(new Date().getTime())),
        (i.id = l),
        a.parentNode.insertBefore(i, a);
    }
  })(window, document, "script");
}

window.onload = function () {
  setTrackSDK();
  setStatusSDK();
};
