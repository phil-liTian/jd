// views/shopping/order/payapp/result/index.js
const common = require('../../../../../utils/common.js')
const master = require('../../../../../utils/app/master.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      payData: {
        iconurl: '',
        PayOrderState: '',
      },
    },

    launchAppError(e) {
      console.log(e.detail.errMsg)
    },

    launchAppSuccess(e) {
      console.log('success', e)
    },

    getResult: function() {
      let self = this
      var postData = {
        projectId: getApp().globalData.mallId,
      }
      common.invokeAPI(self.domain + 'api/distribution/distributor/apply/detail', postData, {
        successCallback: function(res) {
          if (res.d.bizCode === 1 && !common.isNullOrEmpty(res.d.data)) {
            const result = res.d.data
            let payData = self.data.payData
            if (!common.isNullOrEmpty(result.payInfo)) {
              payData.paystatus = result.payInfo.status
              console.log('paystatus', payData.paystatus)
              if (payData.paystatus == 2) {
                payData.iconurl = 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlesuc-v3.png'
                payData.PayOrderState = '支付成功'
              } else {
                payData.iconurl = 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlefail-v3.png'
                payData.PayOrderState = '支付失败'
              }
              self.setData({
                payData,
              })
            }
          }
        },
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.getResult()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.getResult()
    },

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
