// pages/Loading/Loading.js
Page({
  data: {
    gotoUrl: ""
  },

  onLoad: function(options) {
    //3*5菜单跳转
    console.log(options);
    if (options && options.goto) {
      this.setData({
        gotoUrl: options.goto
      });
      //设置mallid
      if (options.mallid) {
        getApp().setMallId(options.mallid, getApp().globalData.domain);
      }
    }
  },

  onShow: function(options) {
    let globalData = getApp().globalData;
    let callbackurl1 = encodeURIComponent(globalData.callbackurl1);
    let callbackUrl2 = encodeURIComponent(globalData.callbackurl2);
    let homeUrl = encodeURIComponent(globalData.homePageUrl);
    if (this.data.gotoUrl) {
      callbackurl1 = this.data.gotoUrl;
      this.data.gotoUrl="";//同时将值清掉，第二次打开不会将进入原来的页面
    }
    globalData.processLoading = true;
    if (globalData.needExit) {
      globalData.needExit = false;
      wx.navigateBack({
        delta: 1,
      })
      return false;
    } else {
      var query = "callbackurl1=" + callbackurl1 + "&callbackUrl2=" + callbackUrl2 + "&mng_homeUrl=" + homeUrl;
      console.log("default:" + callbackurl1);
      wx.navigateTo({
        url: '../index/index?' + query
      });
    }
  },
})