
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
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

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.getMallCard()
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
  //展示二维码、条形码
  getMallCard: function () {
    let self = this;
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(self.domain + 'api/user/MallCard/Get', postData, {
      successCallback: function (res) {
        debugger
        if (res && res.d && res.d.CardNo && !common.isNullOrEmpty(res.d.CardNo)) {
          common.goAuthPage(`${getApp().globalData.domain}a/parking/${getApp().globalData.mallId}`, "redirectTo")
        } else {
          common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(self.pageUrl)}`, "redirectTo")
        }
      },
      errorCallback: function (res) {
        console.log(res)
      }
    });
  },


}))