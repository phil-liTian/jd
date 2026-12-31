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
    path: options.path || "",
    extraData: options.params || {},
    envVersion: 'develop',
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
    envVersion: 'develop',
  });
};

const navigateToMiniProgram = "navigateToMiniProgram";

Page({
  data: {
    appId: "",
    path: "",
    extraData: "",
    envVersion: "",
    naviShow: false
  },

  onLoad: function(_options) {
    if (_options && _options.q) {
      var options = JSON.parse(_options.q)

      // options = {
      //   appId: "wxdce05c1655ba15bd",
      //   path: "",
      //   params: {}
      // };

      if (!options.appId) {
        showError("参数不正确", function() {
          wx.navigateBack({})
        });
        return false;
      }

      showNavigator(this, options); //显示页面按钮
      //如果可以使用navigateToMiniProgram
      //if (wx.canIUse(navigateToMiniProgram)) {
        //redirect(options);
      //} else {
        //提示title
        wx.setNavigationBarTitle({
          title: '提示',
        });

        wx.setNavigationBarColor({
          frontColor: '#ffffff',
          backgroundColor: '#000000',
        });

        this.setData({
          naviShow: true
        });

     // }
    }
  },

})