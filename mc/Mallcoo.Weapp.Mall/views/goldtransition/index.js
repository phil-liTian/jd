// views/general/comingsoon.js
const master = require("../../utils/app/master.js");
const common = require("../../utils/common.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    appid: '',
    showBt: false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      appid: getApp().globalData.domain.indexOf("m-t.") == -1 ? 'wx665a3c2f392569f0' : 'wxc228ff8641d0b392'
    })
    this.getUserAndMallCard()
  },

  gotoGold: function () {
    var url = `${this.domain}a/liteapp/${getApp().globalData.mallId}/navigateToMiniProgram?appId=${this.data.appid}&path=%2Fviews%2Fhome%2Findex%2Findex%3F_needLogin%3D1`
    common.goRoutePage(url);
  },

  //获取会员信息
  getUserAndMallCard: function () {
    let that = this
    let postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, postData, {
      successCallback: function (res) {
        if (res.d) { 
          if (res.d.SyncState != 2) {
            var obcUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(that.pageUrl)}`;
            common.goRoutePage(obcUrl);
          }else{
            that.setData({
              showBt: true
            })
            console.log(that.data.showBt)
          }
        }
      },
      errorCallback: function (res) { },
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

  }
}))