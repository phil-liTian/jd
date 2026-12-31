
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

const app = getApp();

Page(master.build({
  data: {

  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.gettext()
  },

  // 用户使用协议
  gettext () {
    let postData = {
      MallID: getApp().globalData.mallId,
      type: 1,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/ShoppingCardConfig`, postData, {
      successCallback: res => {
        if (res.d.bizCode == 1) {
          let result = res.d.data
          this.setData({
            richtext: result,
          })
        }
      },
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
    let shareUrl = this.shareUrl;
    return {
      path: shareUrl
    }
  },
  onShareTimeline: function () {
    return {
      title: '用户使用协议',
    }
  },

}))

