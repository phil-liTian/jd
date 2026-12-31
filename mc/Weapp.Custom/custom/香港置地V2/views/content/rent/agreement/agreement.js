// views/identity/agreement/agreement.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')

Page(master.build({
  needAuth: false,
  /**
   * 页面的初始数据
   */
  data: {
    title: '租借协议',
    content: '',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.getAgreement()
  },

  getAgreement () {
    common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/LeaseConfig`, {
      MallID: getApp().globalData.mallId,
    }, {
      successCallback: (res) => {
        if(res.m === 1 && !common.isNullOrEmpty(res.d)){
          this.setData({
            title: '租借协议',
            content: res.d.Info,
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
}))