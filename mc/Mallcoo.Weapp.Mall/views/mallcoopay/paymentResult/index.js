// views/mallcoopay/PaymentResult/index.js
const common = require('../../../utils/common.js')
const master = require("../../../utils/app/master.js")
const api = require('../../../utils/config/api.js')
const util = require('../utils/util.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    orderid: '',
    orderInfo: {},
    recommendData: {},
    backurl: '',
    stateInterval: null,
    stateSearchLoading: false,
    count: 0,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      orderid: options.orid,
    })
    if (!options.error) {
      common.getLigthUID(() => {
        this.getOrderInfo()
      })
      // this.getRecommend()
    } else {
      this.getShopDetail(options)
    }
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    if (this.data.stateInterval && !this.data.stateSearchLoading) {
      this.startSearchState()
    }
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    this.stopSearchState()
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    this.stopSearchState()
  },

  getShopDetail(options) {
    common.invokeAPI(api.ApiRootUrl_Home + "shop/get", {
      ID: options.sid,
      MallID: getApp().globalData.mallId,
    }, {
      successCallback: (res) => {
        if(res.m === 1 && res.d) {
          if (common.isNullOrEmpty(res.d.Logo)) {
            res.d.Logo = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
          } else {
            res.d.Logo = common.formatImgUrl(res.d.Logo, 40, 40)
          }
          this.setData({
            orderInfo: {
              PaymentOrderStatus: 4,
              RefundReason:  decodeURIComponent(options.error),
              ShopUrl: this.domain + 'a/home/' + getApp().globalData.mallId + '/shop/detail?id=' + options.sid,
              ShopLogo: res.d.Logo,
              ShopName: res.d.Name,
              OrderDetailUrl: `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/orderDetail?orderid=${this.data.orderid}`,
            },
            backurl: `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/index?bt=4&mid=${getApp().globalData.mallId}&sid=${options.sid}&payment_price=0&notpartin_price=0`
          })
        }
      },
      errorCallback: function(res) {}
    });
  },

  //获取商场推荐位
  getRecommend: function () {
    var postData = {
      MallID: getApp().globalData.mallId,
      ModuleID: 1,
      RefID: '',
      SubModuleID: 12,
      photoWidth: 686,
      photoHeight: 244,
       AppId: getApp().globalData.appId
    }
    common.invokeAPI(
      api.ApiRootUrl_Content + 'Recommend/GetRecommend',
      postData,
      {
        successCallback: (res) => {
          if (!common.isNullOrEmpty(res.d)) {
            let result = res.d
            result.Photo = common.formatImgUrl(
              result.Photo,
              686,
              244,
              1,
              100,
              '_raw'
            )
            if (common.isNullOrEmpty(result.ResUrl)) {
              result.ResUrl = ''
            }
            this.setData({
              recommendData: result,
            })
          }
        },
      }
    )
  },

  getOrderInfo() {
    const postData = {
      OrderID: this.data.orderid,
      UUID: common.getLigthUID(),
    }

    common.invokeAPI(
      api.ApiRoutUrl_MallcooPay + 'MallPay/GetOrderInfo',
      postData,
      {
        successCallback: (res) => {
          if (!common.isNullOrEmpty(res.d)) {
            let result = res.d
            result.ShowPaymentAmount = result.PaymentAmount - result.OrderPrice > 0
            result.PaymentAmount = util.priceToYuan(result.PaymentAmount)
            result.OrderPrice = util.priceToYuan(result.OrderPrice)

            result.ShopUrl = this.domain + 'a/home/' + getApp().globalData.mallId + '/shop/detail?id=' + result.ShopID

            if (common.isNullOrEmpty(result.ShopLogo)) {
              result.ShopLogo = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
            } else {
              result.ShopLogo = common.formatImgUrl(result.ShopLogo, 40, 40)
            }

            result.OrderDetailUrl = `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/orderDetail?orderid=${result.OrderID}`

            this.setData({
              orderInfo: result,
              backurl: `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/index?bt=4&mid=${getApp().globalData.mallId}&sid=${result.ShopID}&payment_price=0&notpartin_price=0`
            })

            if (result.PaymentOrderStatus !== 3 && result.PaymentOrderStatus !== 4) {
              this.getOrderStateInfo()
            }
          }
        },
        errorCallback: (res) => {
          if (res.m == 1124) {
            common.showToast(res.e)
          }
        }
      }
    )
  },

  startSearchState() {
    this.getOrderStateInfoAgain()
    this.data.stateInterval = setInterval(() => {
      if (this.data.stateSearchLoading) return
      this.getOrderStateInfoAgain()
    }, 3000)
  },

  stopSearchState() {
    clearInterval(this.data.stateInterval)
  },

  endSearchState() {
    clearInterval(this.data.stateInterval)
    this.data.stateInterval = null
  },

  getOrderStateInfo() {
    const postData = {
      OrderID: this.data.orderid,
      UUID: common.getLigthUID(),
    }

    wx.showLoading({
      mask: true,
      title: '查询中'
    })

    common.invokeAPI(
      api.ApiRoutUrl_MallcooPay + 'MallPay/GetOrderStateInfo',
      postData,
      {
        successCallback: (res) => {
          if (!common.isNullOrEmpty(res.d)) {
            let result = res.d
            if (result.PaymentOrderStatus !== 3 && result.PaymentOrderStatus !== 4) {
              this.startSearchState()
            } else {
              wx.hideLoading()
              this.setData({
                ['orderInfo.PaymentOrderStatus']: result.PaymentOrderStatus,
              })
            }
          }
        },
        errorCallback: function () {
          this.startSearchState()
        }
      }
    )
  },

  getOrderStateInfoAgain() {
    const postData = {
      OrderID: this.data.orderid,
      UUID: common.getLigthUID(),
    }

    wx.showLoading({
      mask: true,
      title: '查询中'
    })

    this.data.stateSearchLoading = true

    common.invokeAPI(
      api.ApiRoutUrl_MallcooPay + 'MallPay/GetOrderStateInfoOnce',
      postData,
      {
        successCallback: (res) => {
          if (!common.isNullOrEmpty(res.d)) {
            let result = res.d
            if (result.PaymentOrderStatus === 3 || result.PaymentOrderStatus === 4) {
              wx.hideLoading()
              this.setData({
                ['orderInfo.PaymentOrderStatus']: result.PaymentOrderStatus,
              })
              this.endSearchState()
            }
          }
          this.data.stateSearchLoading = false
        },
        errorCallback: function () {
          this.data.stateSearchLoading = false
        }
      }
    )
  },

  handleGotoJDBt() {
    if (this.data.orderInfo.MXFQGUrl) {
      common.goRoutePage(this.data.orderInfo.MXFQGUrl, '', true)
    }
  },
}))