$(document).ready(function () {
  if ($(".navToMiniProgram").length > 0) {
    if ($(".navToMiniProgram").css('position') == "static") {
      $(".navToMiniProgram").css('position', 'relative')
    }
    getBasicAppMessage()
  }
});
//动态加载navToMiniProgram元素的话需要手动调用
function initWeappNavi() {
  if ($(".navToMiniProgram").css('position') == "static") {
    $(".navToMiniProgram").css('position', 'relative')
  }
  getBasicAppMessage()
}
//获取当前mall的appid跟username
function getBasicAppMessage() {
  var postData = {};
  postData.MallId = getMid()
  invokeAPI(`${getApi()}WxMiniAppCode/GetBasicAppMessageRequest`, postData, {
    contentType: "application/json",
    successCallback: function (res) {
      if (res.m == 1) {
        initNaviBt(res.d.AppId, res.d.UserName)
      }
    },
    errorCallback: function (res) {
      console.log(res)
    }
  });
}

function initNaviBt(appid, userName) {
  if (isFromWX()) {
    //微信环境
    var urlObject = urlToObject(window.location.href)
    var path = "pages/index/index?q=" + encodeURIComponent(getNaviUrl())
    if (appid === urlObject.appId) {
      path = decodeURIComponent(urlObject.path)
    }
    var html = '<wx-open-launch-weapp style="position:absolute;top:0;left:0;right:0;bottom:0;" id="launch-btn" username="' + userName + '" path="' + path + '"><template><div style="position:absolute;left:0;top:0;width:100%;height:100%;"></div></template></wx-open-launch-weapp>'
    $(".navToMiniProgram").append(html)
    var launchbtn = document.getElementById('launch-btn');
    launchbtn.addEventListener('launch', function (e) {
      console.log('success');
    });
    launchbtn.addEventListener('error', function (e) {
      console.log('fail', e.detail);
    });
  } else {
    //非微信环境
    this.getScheme(appid)
  }
}

//获取scheme码
function getScheme(appid) {
  var urlObject = urlToObject(window.location.href)
  var day = new Date();
  var nextDay = `${day.getFullYear()}/${day.getMonth() + 1}/${day.getDate() + 1} ${day.getHours()}:${day.getMinutes()}:${day.getSeconds()}`
  var postData = {};
  postData.AppId = appid;
  postData.MallId = getMid();
  postData.IsExpire = true;
  postData.Url = appid === urlObject.appId ? decodeURIComponent(urlObject.path) : getNaviUrl();
  postData.ExpireTime = nextDay;
  invokeAPI(`${getApi()}WxMiniAppCode/GenerateSchemeRequest`, postData, {
    contentType: "application/json",
    successCallback: function (res) {
      console.log(res)
      if (res.m == 1) {
        var schemaUrl = res.d.SchemaUrl
        $(".navToMiniProgram").show();
        $(".navToMiniProgram").click(function () {
          location.href = schemaUrl
        });
      }
    },
    errorCallback: function (res) {
      console.log(res)

    }
  });
}

function getApi() {
  return window.location.origin + '/a/liteapp/api/';
}
function getMid() {
  var urlRegex = /\/([\d]{5})[^?]*(\?(.*))?/;
  var collect = window.location.href.match(urlRegex);
  return collect && collect.length > 2 ? parseInt(collect[1]) : 0;
}

function getNaviUrl() {
  var urlObject = urlToObject(window.location.href)
  return urlObject.hasOwnProperty('redirectUrl') ? urlObject.redirectUrl : window.location.href
}

function urlToObject(url) {
  var urlObject = {};
  if (/\?/.test(url)) {
    var urlString = url.substring(url.indexOf("?") + 1);
    var urlArray = urlString.split("&");
    for (var i = 0, len = urlArray.length; i < len; i++) {
      var urlItem = urlArray[i];
      var item = urlItem.split("=");
      urlObject[item[0]] = item[1];
    }
    return urlObject;
  }
  return urlObject;
}

function isFromWX() {
  var ua = window.navigator.userAgent.toLowerCase();
  return ua.match(/MicroMessenger/i) == 'micromessenger'
}