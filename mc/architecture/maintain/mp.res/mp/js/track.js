/**
 * 猫酷MP后台统计数据埋点上报
 * 业务侧一般实现方式：自动监听页面加载与卸载，在加载时记录页面进入时间，在卸载时记录页面关闭时间并上报给数据接口
 */

// 猫酷MP后台统计数据对象
var MpStatistics = {
  // 接口请求黑名单,黑名单中域名下的站点不进行埋点接口请求
  blackList: [
    '.wstag.com',
    '.shshkpmall.com.cn',
    '.parccentral.com.cn',
    '.spl-bi.com'
  ],

  // 埋点接口请求地址域名
  // 生产环境考虑本地化项目（香港）
  serverUrl: location.href.includes('mallcoo.net') ? "https://track.mallcoo.net" : "https://track.mallcoo.cn",

  // 根据URL确定埋点接口请求地址域名
  hostHandle: function () {
    var hostname = location.hostname;
    if (hostname.indexOf("-t") > -1) {
      this.serverUrl = "https://track-t.mallcoo.cn";
    } else if (hostname.indexOf("-p") > -1) {
      this.serverUrl = "https://track-p.mallcoo.cn";
    }
  },

  // 对象转a=1&b=2字符串格式
  objectToParams: function (obj) {
    // 判断传入类型非对象({})直接返回原始数据
    if (Object.prototype.toString.call(obj) !== "[object Object]") {
      return obj;
    }
    var result = [];
    // 遍历传入数据
    for (var key in obj) {
      if (obj.hasOwnProperty(key)) {
        result.push(
          encodeURIComponent(key) + "=" + encodeURIComponent(obj[key])
        );
      }
    }
    return result.join("&");
  },

  /**
   * sendBeacon请求，并作向下兼容处理
   * ajax兼容方案暂固定只支持POST请求（因为sendBeacon只支持POST）
   */
  sendBeacon: function (url, data) {
    var datastr = data ? JSON.stringify(data) : "";

    if (typeof navigator !== "undefined" && navigator.sendBeacon) {
      navigator.sendBeacon(url, datastr);
    } else {
      var xhr = new window.XMLHttpRequest();
      xhr.open("POST", url, false);
      xhr.setRequestHeader("Content-Type", "application/json; charset=UTF-8");
      xhr.send(datastr);
    }
  },

  // 页面埋点
  trackView: function (opts) {
    // 拦截黑名单中的站点
    var hostname = location.hostname;
    for (var i = 0; i < this.blackList.length; i++) {
      if (hostname.indexOf(this.blackList[i]) > -1) {
        return false;
      }
    }
    var { serverUrl, sendBeacon, objectToParams } = this;
    var { uid = "", url = "", vt = "", lt = "" } = opts;
    var data = {
      uid,
      url,
      vt,
      lt,
    };
    sendBeacon(
      `${serverUrl}/api/track/pageVisit?${objectToParams(data)}`
    );
  },
};

window.MpStatistics = MpStatistics;
MpStatistics.hostHandle();
