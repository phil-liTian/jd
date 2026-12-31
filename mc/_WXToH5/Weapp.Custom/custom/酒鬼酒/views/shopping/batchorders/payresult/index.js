const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      _oid: '',
      resultData: {},
    },
    showairLine() {
      this.modal.showModal({
        isShowWxQR: true,
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.setData({
        _oid: options.shoppingTradeNo,
        goOrderURL: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/shopping/batchorders/batchlist`,
      })
      this.getdata()
    },
    getdata: function() {
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      let _this = this
      var url = api.ApiRootUrl_Shopping + 'BatchCustom/Order/GetPayResult?_mid=' + getApp().globalData.mallId + '&tradeNo=' + _this.data._oid
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            wx.hideLoading()
            let payOrder = res.d
            let payStatus = payOrder.PayOrderState
            let resultData = payOrder
            if (payStatus == 3) {
              let statusText = ''
              if (payOrder.OrderType == 1) {
                statusText = '支付成功'
              } else if (payOrder.OrderType == 2) {
                if (payOrder.JoinType == 1) {
                  //开团的时候
                  statusText = '支付成功'
                } else if (payOrder.JoinType == 2 && payOrder.GroupOrderDetail.RemainCount > 0) {
                  statusText = '支付成功'
                } else if (payOrder.JoinType == 2 && payOrder.GroupOrderDetail.RemainCount <= 0) {
                  statusText = '拼单成功'
                }
              } else {
                statusText = '支付成功'
              }
              resultData.statusText = statusText
              resultData.defaultBtnText = '返回商城'
              resultData.primaryBtnText = '查看订单'
              resultData.binddefaultevent = 'returnIndex'
              resultData.bindprimaryevent = 'showOrder'
              resultData.iconurl = 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlesuc-v3.png'
            } else {
              let statusText = ''
              if (payOrder.OrderType == 1) {
                statusText = '支付失败'
              } else if (payOrder.OrderType == 2) {
                if (payOrder.JoinType == 1) {
                  //开团的时候
                  statusText = '支付失败'
                } else if (payOrder.JoinType == 2) {
                  statusText = '拼单失败'
                }
              } else {
                statusText = '支付失败'
              }
              resultData.statusText = statusText
              resultData.defaultBtnText = '返回商城'
              resultData.primaryBtnText = '重新支付'
              resultData.binddefaultevent = 'returnIndex'
              resultData.bindprimaryevent = 'rePay'
              resultData.iconurl = 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlefail-v3.png'
            }

            _this.setData({
              resultData: resultData,
              payOrder: payOrder,
            })
          },
          errorCallback: function(res) {
            wx.hideLoading()
            if (res.m == 320) {
              let pageUrl = this.pageUrl
              common.goAuthPage(pageUrl)
            } else {
              common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
            }
          },
        },
        1,
      )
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
