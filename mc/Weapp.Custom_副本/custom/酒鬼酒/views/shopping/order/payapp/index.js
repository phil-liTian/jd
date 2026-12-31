// views/shopping/order/payapp/index.js
const common = require('../../../../utils/common.js')
const master = require('../../../../utils/app/master.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      isShow: false,
      orderNbr: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      //分销app传过来的业务订单号唤起支付组件
      const orderNbr = this.options.orderNbr
      this.setData({
        orderNbr,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      const orderNbr = this.data.orderNbr
      this.popPay = this.selectComponent('#popPay')
      this.popPay.accquireOrderInfo(orderNbr)
      this.setData({
        isShow: true,
      })
    },

    //关闭弹框
    closepal: function() {
      this.setData({
        isShow: false,
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  }),
)
