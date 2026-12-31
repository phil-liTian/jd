const common = require("../../utils/common.js");
const siteCommon = require('../../utils/config/site.js')

//此页面只做第三方小程序跳转
var showError = function(str, callback) {
  wx.showModal({
    title: '提示',
    content: str,
    showCancel: false,
    confirmText: '确认',
    complete: function(res) {
      callback && callback(res)
    },
  });
};

var redirect = function(options) {
  //跳转第三方小程序
  wx.navigateToMiniProgram({
    appId: options.appId,
    path: decodeURIComponent(options.path) || "",
    extraData: decodeURIComponent(options.params) || {},
    fail: function(res) {
      console.log("跳转小程序失败=" + res);
      showError("跳转小程序失败", function() {
        wx.navigateBack({
          delta: 1
        });
      });
    },
    success: function() {
      wx.navigateBack({
        delta: 1
      });
    }
  })
};

var showNavigator = function(page, options) {
  page.setData({
    appId: options.appId, //"wxdce05c1655ba15bd"
    path: options.path || "", //""
    params: options.params || {}, //{}
  });
};

const navigateToMiniProgram = "navigateToMiniProgram";
const app = getApp();
Page({
  data: {
    appId: "",
    path: "",
    extraData: "",
    envVersion: "",
    naviShow: true,
    wrapStyle: 'padding-top:'+ (app.globalData.statusBarHeight + 44) +'px;',
  },

  encodeMobile: function (str) {  //加密字符串
    //定义密钥，36个字母和数字
    var key = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    var keyLength = key.length;  //获取密钥的长度
    var a = key.split("");  //把密钥字符串转换为字符数组
    var s = "", b, b1, b2, b3;  //定义临时变量
    for (var i = 0; i < str.length; i++) {  //遍历字符串
      b = str.charCodeAt(i);  //逐个提取每个字符，并获取Unicode编码值
      b1 = b % keyLength;  //求Unicode编码值得余数
      b = (b - b1) / keyLength;  //求最大倍数
      b2 = b % keyLength;  //求最大倍数的于是
      b = (b - b2) / keyLength;  //求最大倍数
      b3 = b % keyLength;  //求最大倍数的余数
      s += a[b3] + a[b2] + a[b1];  //根据余数值映射到密钥中对应下标位置的字符
    }
    return s;  //返回这些映射的字符
  },
  decodeMobile: function (str) {
    //定义密钥，36个字母和数字
    var key = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    var keyLength = key.length;  //获取密钥的长度
    var b, b1, b2, b3, d = 0, s, m;  //定义临时变量
    s = new Array(Math.floor(str.length / 3));  //计算加密字符串包含的字符数，并定义数组
    b = s.length;  //获取数组的长度
    for (var i = 0; i < b; i++) {  //以数组的长度循环次数，遍历加密字符串
      b1 = key.indexOf(str.charAt(d));  //截取周期内第一个字符串，计算在密钥中的下标值
      d++;
      b2 = key.indexOf(str.charAt(d));  //截取周期内第二个字符串，计算在密钥中的下标值
      d++;
      b3 = key.indexOf(str.charAt(d));  //截取周期内第三个字符串，计算在密钥中的下标值
      d++;
      m = b1 * keyLength * keyLength + b2 * keyLength + b3;  //利用下标值，反推被加密字符的Unicode编码值
      s[i] = String.fromCharCode(m);//用fromCharCode()算出字符串
    }
    b = s.join('');
    return b;  //返回被解密的字符串
  },

  onLoad: function(_options) {
    if (_options && _options.appId) {
      var options = _options;  

      var isLogin = common.isLogin();
      if(!isLogin ){
        var pageUrl = decodeURIComponent(options.pageUrl)
        common.goAuthPage(pageUrl);   
        return;
      }

      if(!common.isNullOrEmpty(options.path)){
        var isMobile = !common.isNullOrEmpty(common.getCookie(siteCommon.Cookie_Mobile)) && common.getCookie(siteCommon.Cookie_Mobile) != 'null' ? true : false;
        if(!isMobile){
          var pageUrl = decodeURIComponent(options.pageUrl)
          common.goAuthPage(pageUrl);   
          return;
        }
        var mobileCode = this.encodeMobile(common.getCookie(siteCommon.Cookie_Mobile));
        var path = decodeURIComponent(options.path);
        if (path.indexOf('?') > 0) {
          path += '&userId=' + mobileCode;
        }else{
          path += '?userId=' + mobileCode;
        }
        options.path = encodeURIComponent(path);
      }
      debugger;

      showNavigator(this, options); //显示页面按钮
      //如果可以使用navigateToMiniProgram
      if (wx.canIUse(navigateToMiniProgram)) {
        redirect(options);
      } else {
        //提示title
        wx.setNavigationBarTitle({
          title: '提示',
        });

        wx.setNavigationBarColor({
          frontColor: '#ffffff',
          backgroundColor: '#000000',
        });
      }
    }else{
      if (!options.appId) {
        showError("参数不正确", function () {
          wx.navigateBack({})
        });
        return false;
      }
    }
  },

})