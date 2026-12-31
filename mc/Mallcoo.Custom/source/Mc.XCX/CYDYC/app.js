
App({
  onLaunch: function () {
    var isLogin = wx.getStorageSync(this.globalData.cache_isLogin);
    if (isLogin == 1) {
      wx.redirectTo({
        url: 'pages/emptypage/emptypage?openUrl=' + this.globalData.custom_URL + this.globalData.mallID +"/cydyc/membercenter",
      });
    } 
  },
  globalData: {
    mallID: 10025,
    cache_isLogin: "login_cache_key_cydyccenter",
    open_URL: "https://m.mallcoo.cn/a/open/",
    custom_URL: "https://m.mallcoo.cn/a/custom/",
    custom_API: "https://m.mallcoo.cn/api/custom/"
  }
})