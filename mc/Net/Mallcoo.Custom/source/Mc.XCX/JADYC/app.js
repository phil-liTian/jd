//app.js
App({
  onLaunch: function () {
    // 强制版本升级
    const updateManager = wx.getUpdateManager();
    updateManager.onCheckForUpdate(function (res) {
      // 请求完新版本信息的回调
      if (res.hasUpdate)
      {
        updateManager.onUpdateReady(function () {
          wx.showModal({
            title: '',
            showCancel:false,
            content: '静安大悦城小程序需要重启以使用最新功能',
            confirmText:'我知道了',
            success: function (res) {
              if (res.confirm) {
                // 更新应用新版本并重启
                updateManager.applyUpdate()
              }
            }
          })
        })
      }
    })
  },
  globalData: {
    mallID:10008,
    cache_isLogin:"login_cache_key_jadyc",
    open_URL: "https://m-t.mallcoo.cn/a/open/",
    custom_URL:"https://m-t.mallcoo.cn/a/custom/",
    custom_API: "https://m-t.mallcoo.cn/api/custom/",
    user_URL: "https://m-t.mallcoo.cn/a/user/",
    // 车场小程序
    parkAppID:"wxd36642ac8c291590"
  }
})