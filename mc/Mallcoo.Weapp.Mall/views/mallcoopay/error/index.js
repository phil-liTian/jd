// views/mallcoopay/error/index.js
const common = require('../../../utils/common.js');
const master = require("../../../utils/app/master.js");

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    errorText: '',
    backurl: '',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      errorText: options.error || '下单失败',
      backurl: `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/index?bt=4&mid=${getApp().globalData.mallId}&sid=${options.sid}&payment_price=0&notpartin_price=0`,
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {

  },

  handleGoBack() {
    common.goRoutePage(this.data.backurl, 'reLaunch')
  },
}))