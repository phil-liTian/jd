var MpGoHandle = {
  // 生产环境考虑本地化项目（香港）
  host: location.href.includes('mallcoo.net') ? "https://mp.mallcoo.net" : "https://mp.mallcoo.cn",
  url: {
    nopurchased: "/a/commpage/nopurchased",
    noauth: "/a/commpage/noauth",
    nonet: "/a/commpage/nonet",
    offline: "/a/commpage/offline",
    systempro: "/a/commpage/systempro",
    abnormal: "/a/commpage/abnormal",
    gologin: "/a/commpage/gologin",
    emergency: "/a/pms/emergency",
  },
  hostHandle: function () {
    var hostname = location.hostname;
    if (hostname.indexOf("-t") > -1) {
      this.host = "https://mp-t.mallcoo.cn";
    } else if (hostname.indexOf("-p") > -1) {
      this.host = "https://mp-p.mallcoo.cn";
    }
  },
  init: function (res) {
    var code = res.m;
    var way = res.way;
    var id = res.d;
    var msg = res.e;
    var url = "";

    switch (code) {
      case 21000:
      case 21001:
      case 21002:
      case 21003:
      case 21010:
      case 21011:
      case 21012:
      case 21013:
      //1字开头的，以下是mp后台迁移首页跳转的权限、异常页面跳转
      case 1004:
      case 1005:
      case 1006:
      case 1007:
      case 1008:
        url = this.host + this.url.abnormal + "?msg=" + msg;
        this.go(url, way);
        break;
      case 1009:
        url = this.host + this.url.noauth + "?msg=" + msg;
        this.go(url, way);
        break;
      case 21004:
      case 21014:
        url = this.host + this.url.emergency + "?id=" + id;
        this.go(url, way);
        break;
      default:
        url = this.host + this.url.systempro + "?msg=" + msg;
        this.go(url, way);
    }
  },
  go: function (url, way) {
    way = way ? way : "replace";
    switch (way) {
      case "replace":
        location.replace(url);
      case "href":
        location.href = url;
      case "_blank":
        window.open(url);
    }
  },
};

window.MpGoHandle = MpGoHandle;
MpGoHandle.hostHandle();
