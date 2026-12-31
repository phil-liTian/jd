// views/mallcoopay/OrderDetail/index.js
const common = require('../../../utils/common.js')
const master = require("../../../utils/app/master.js")
const api = require('../../../utils/config/api.js')
const util = require('../utils/util.js')

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    windowScrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
    isSuccess: false,
    orderInfo: null,
    orderid: 0,
    shopId: 0,
    sucPic: 'https://i1.mallcoo.cn/sp_mall/6cleubcf-fd9a-4074-ba99-93bfbe4bd8ac.png',
    failPic: 'https://i1.mallcoo.cn/sp_mall/68l6uc91-8853-4501-947e-1c9a50fc1f25.png',
    isCloseOrderInfo: true,
    isCloseRefundInfo: true
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.pullDownComponent = this.selectComponent('#pulldown')

    this.setData({
      orderid: options.orderid,
      shopId: options.sid
    })
    
    common.getLigthUID(() => {
      this.getOrderInfo()
    })
    if (!getApp().globalData.windowHeight || !getApp().globalData.statusBarHeight) {
      this.getSystemInfo()
    }
  },

  getSystemInfo() {
    try {
      const res = wx.getSystemInfoSync()
      this.setData({
        windowScrollHeight: res.windowHeight - res.statusBarHeight - 44,
      })
    } catch (e) {
      // Do something when catch error
    }
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () { },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () { },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () { },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () { },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () { },

  showOrderInfo() {
    this.setData({
      isCloseOrderInfo: false
    })
  },

  showRefundInfo() {
    this.setData({
      isCloseRefundInfo: false
    })
  },

  handleRefresh() {
    common.getLigthUID(() => {
      this.getOrderInfo()
    })
  },

  getOrderInfo() {
		this.pullDownComponent.loadingStatus(1)

    const { orderid, shopId } = this.data

    const postData = {
      OrderID: orderid,
      UUID: common.getLigthUID(),
      ShopID: shopId,
    }

    common.invokeAPI(
      api.ApiRoutUrl_MallcooPay + 'MallPay/GetOrderInfo',
      postData,
      {
        successCallback: (res) => {
		      this.pullDownComponent.loadingStatus(2,false)

          if (!common.isNullOrEmpty(res.d)) {
            let result = res.d
            result.PaymentAmount = util.priceToYuan(result.PaymentAmount)
            result.NotPartInDiscountAmount = util.priceToYuan(result.NotPartInDiscountAmount)
            result.TotalFreeAmount = util.priceToYuan(result.TotalFreeAmount)
            result.OrderPrice = util.priceToYuan(result.OrderPrice)
            result.RefundUserAmount = util.priceToYuan(result.RefundUserAmount)

            result.RefundOrderModelList.forEach(item => {
              item.RefundPrice = util.priceToYuan(item.RefundPrice)
              item.RefundedReceiveOrderPrice = util.priceToYuan(item.RefundedReceiveOrderPrice)
              item.RefundedAllowanceAmount = util.priceToYuan(item.RefundedAllowanceAmount)
              item.RefundedUserAmount = util.priceToYuan(item.RefundedUserAmount)
            })

            result.DeductionDetailsModel.forEach(item => {
              item.AmountOffset = util.priceToYuan(item.AmountOffset)
            })

            result.ShopUrl = this.domain + 'a/home/' + getApp().globalData.mallId + '/shop/detail?id=' + result.ShopID

            if (common.isNullOrEmpty(result.ShopLogo)) {
              result.ShopLogo = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
            } else {
              result.ShopLogo = common.formatImgUrl(result.ShopLogo, 40, 40)
            }

            this.setData({
              orderInfo: result
            })
          }
        },
        errorCallback: (res) => {
		      this.pullDownComponent.loadingStatus(-1)
        }
      }
    )
  },
}))
