// views/point/listdetails/index.js
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    jifen: getApp().globalData.jifen,
    transID: '',
    transType: '',
    data: {},
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      transID: options.transId,
      transType: options.transType
    })
    this.getBonusDetail()
  },

  getBonusDetail: function () {
    var requestData = { mallID: getApp().globalData.mallId, transID: this.data.transID, transType: this.data.transType };
    let that = this;
    common.invokeAPI(api.ApiRootUrl_User + "Bonus/ZsskGetHuiDouDetail", requestData, {
      successCallback: function (res) {
        if (res.d) {
          that.setData({
            data: res.d
          })
        }
      }
    });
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


}))