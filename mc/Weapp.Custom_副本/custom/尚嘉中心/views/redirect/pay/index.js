// var util = require("../../../utils/util.js");
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      if (options && options.prepayId && options.timeStamp && options.nonceStr && options.signType && options.paySign) {
        let timeStamp = options.timeStamp
        let nonceStr = options.nonceStr
        let prepayId = decodeURIComponent(options.prepayId)
        let signType = options.signType
        let paySign = decodeURIComponent(options.paySign)// options.paySign
        let paySuccessPage = options.paySuccessPage
        let payFailPage = options.payFailPage

        console.log("options = timeStamp:" + timeStamp + "&nonceStr:"+nonceStr+"&prepayId="+prepayId+"&signType="+signType+"&paySign="+paySign);

        wx.requestPayment({
          timeStamp: timeStamp,
          nonceStr: nonceStr,
          package: prepayId,
          signType: signType,
          paySign: paySign,
          success(res) {
            if (paySuccessPage) {
              var successUrl = decodeURIComponent(options.paySuccessPage)
              common.goRoutePage(successUrl, 'redirectTo')
            } else {
              wx.navigateBack({
                delta: 1,
              })
            }
          },
          fail(err) {
            if (payFailPage) {
              var failUrl = decodeURIComponent(options.payFailPage)
              common.goRoutePage(failUrl, 'redirectTo')
            } else {
              wx.navigateBack({
                delta: 1,
              })
            }
          },
        })
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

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
