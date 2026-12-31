const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')

Page({
  data: {
    appId: '',
    path: '',
    extraData: {},
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    icon: 'https://i1.mallcoo.cn/sp_mall/82f3y1ef-a92f-4cfa-9ca9-5c8add0fc4ef.png'
  },

  onLoad: function (options) {
    this.setData({
      appId: options.appId ? options.appId : '',
      path: options.path ? decodeURIComponent(options.path) : '',
      params: options.params ? decodeURIComponent(options.params) : ''
    })
  },

  jump: function() {
    let jsonParams = {};
    try {
      jsonParams = JSON.parse(this.data.params);
    } catch (e) { }

    wx.navigateToMiniProgram({
      appId: this.data.appId,
      path: this.data.path,
      extraData: jsonParams,
      fail: function (res) {
        console.log("跳转小程序失败！");
        console.log(res);
      },
      success: function () {
        console.log("跳转小程序成功！");
      }
    })
  },

  goback: function () {
    if (getCurrentPages().length > 1) {
      if (getCurrentPages()[getCurrentPages().length - 2].route == "pages/index/index") {
        common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch");
      } else {
        wx.navigateBack()
      }
    } else {
      common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch");
    }
  },

  onHide: function () {},

  onUnload: function () {},

  onPullDownRefresh: function () { },

  onReachBottom: function () { },
})
