// views/identity/index/index.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')

Page({
  /**
   * 页面的初始数据
   */
  data: {
    appId: '',
    path: '',
    extraData: {}
  },

  /**
   * 生命周期函数--监听页面加载
   */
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
      }else{
        wx.navigateBack()
      }
    }else{
      common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch");
    }
  },
  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {},

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {},

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () { },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () { },
})
