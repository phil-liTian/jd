const master = require("../../utils/app/master.js");
const common = require("../../utils/common.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {

  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {

  },

  //去分享
  gotoshare:function(){
    wx.navigateBack({
      delta: 1
    })
  },
  //去邀新
  gotoinvite:function(){
    var Url =
      this.domain + 'a/custom/' + getApp().globalData.mallId + '/invite/index'
    common.goRoutePage(Url)
  },
  //去消费
  gotoconsume:function(){
    var Url =
      this.domain + 'a/custom/' + getApp().globalData.mallId + '/wdjn/payPoster/index'
    common.goRoutePage(Url)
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

  }
})
)