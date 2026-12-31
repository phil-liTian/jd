// views/activity/record/result.js
const master = require("../../utils/app/master.js");
const common = require("../../utils/common.js");
const api = require('../../utils/config/api.js');
const app = getApp();
Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    orderId:""
  },
   
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
   if (options.id) {
     const orderId = options.id;
     this.setData({
      orderId
     })
   }
  },
  gotoDetail () {
    const orderId = this.data.orderId;
    const url = `${this.domain}a/custom/${getApp().globalData.mallId}/ydg/orderDetail/?id=${orderId}`
    common.goRoutePage(url,'redirectTo')
  },
  gotoHire () {
    const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/ydg/hireCar`;
    common.goRoutePage(url,'redirectTo')
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function() {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function() {
    //clearInterval(this.data.setTimeInterval);
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function() {
    //clearInterval(this.data.setTimeInterval);
  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function() {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function() {

  },

}))