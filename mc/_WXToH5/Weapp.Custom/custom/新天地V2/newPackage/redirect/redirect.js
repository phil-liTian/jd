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
      console.log(res);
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

  onLoad: function(_options) {
    if (_options && _options.appId) {
      var options = _options;  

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

        // this.setData({
        //   naviShow: true
        // });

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