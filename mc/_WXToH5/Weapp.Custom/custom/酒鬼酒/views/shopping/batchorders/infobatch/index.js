const master = require('../../../../utils/app/master.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      goOrderURL: '',
    },
    showairLine() {
      this.modal.showModal({
        isShowWxQR: true,
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      this.setData({
        goOrderURL: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/shopping/batchorders/ordersgoods`,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      this.modal = this.selectComponent('#showImage')
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage() {},
  }),
)
