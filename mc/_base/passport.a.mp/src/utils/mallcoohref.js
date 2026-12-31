import Vue from "vue";

export default function mallcoohref(url) {
  if (url.indexOf("mallcoo.cn") >= 0) {
    location.href = url;
  } else {
    var domain = document.domain;
    var env = "";
    if (domain.indexOf("mp-t.mallcoo.cn") >= 0) {
      env = "-t";
    } else if (domain.indexOf("mp-p.mallcoo.cn") >= 0) {
      env = "-p";
    }
    location.href = "https://mp" + env + ".mallcoo.cn/a/commpage/nosafe?callbackurl=" + encodeURIComponent(url);
  }
}

Vue.prototype.mallcoohref = mallcoohref;
