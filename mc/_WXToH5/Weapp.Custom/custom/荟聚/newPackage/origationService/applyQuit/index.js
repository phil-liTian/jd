const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

Page(
  master.build({
    data: {
      mallId: getApp().globalData.mallId,
      orderId: '',
      orderInfo: {},
      len: 1,
      quitPayAmount: 0,
      orderNo: '',
      count: 1,
    },

    onLoad(options) {
      const orderId = options?.orderId
      const orderNo = options?.orderNo
      const len = options?.len
      this.setData({
        orderId,
        orderNo,
        len,
      })
      this._getOrderDetail(orderNo)
    },
    callbackA(e) {
      console.log('333', e)
      const count = e.detail.count
      this.setData({
        count,
      })
      const quitPayAmount = this.data.orderInfo.price * count
      this.setData({
        quitPayAmount,
      })
    },
    _getOrderDetail(orderNO) {
      const params = {
        MallID: getApp().globalData.mallId,
        orderNO,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/orderDetail`, params, {
        successCallback: res => {
          const orderInfo = res.d.data
          const price = orderInfo.price
          const quitPayAmount = price * 1
          this.setData({
            quitPayAmount,
            orderInfo,
          })
        },
      })
    },
    subData() {
      const params = {
        MallID: getApp().globalData.mallId,
        count: this.data.count,
        id: this.data.orderId,
      }
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/refundforService`, params, {
        successCallback: res => {
          wx.hideLoading()
          if (res.d.msg) {
            common.showToast(res.d.msg)
          } else {
            var pages = getCurrentPages()
            var beforePage = pages[pages.length - 2]
            beforePage.setData({
              statusIndex: 0,
            })
            beforePage._queryCoupons()
            wx.navigateBack({
              delta: 1,
            })
          }
        },
      })
    },
  }),
)
