// views/mallcoopay/OrderSnapshot/index.js
const common = require('../../../utils/common.js')
const master = require("../../../utils/app/master.js")
const api = require('../../../utils/config/api.js')
const util = require('../utils/util.js')

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    showBg: false,
    padBottom: '',
    isPayShow: false,
    CountDownText: "",
    CountTime: 0,
    StartTime: 0,
    interval: 1000,
    localStartTime: 0,
    count: 0,
    orderid: 0,
    ShopID: 0,
    orderInfo: {},
    mcConfirmName: '',
    isShow: false,
    mcConfirmTitle: '提示',
    mcConfirmContent: '',
    btnType: 2,
    waitPic: 'https://i1.mallcoo.cn/sp_mall/65laue57-e998-407f-8e51-b6e12e8230ec.png',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      orderid: options.orderid,
      ShopID: options.sid,
    })
    this.popPay = this.selectComponent('#popPay')
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    common.getLigthUID(()=>{
      this.getOrderSnapShot()
    })
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    this.destoryCountDown()
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    this.destoryCountDown()
  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () { },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () { },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () { },

  cancelCallBack(e){
    const { orderid, ShopID } = this.data
    let { name } = e.currentTarget.dataset
    if (name == 'cancelSuc') {
      common.goRoutePage(`${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/orderDetail?orderid=${orderid}&sid=${ShopID}`, 'redirectTo')
    }
  },

  confirmCallBack(e) {
    const { orderid, ShopID } = this.data
    let { name } = e.currentTarget.dataset

    if (name == 'orderCancel') {
      wx.showLoading({
        mask: true,
        title: '正在取消订单...',
      })

      this.handleCancel(false, (m) => {
        wx.hideLoading()
        if (m == 1) {
          this.setData({
            isShow: true,
            mcConfirmName: 'cancelSuc',
            mcConfirmTitle: '提示',
            mcConfirmContent: '订单取消成功',
            btnType: 1,
          })
        } else if (m == 1132) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            mask: true,
            title: "操作异常，该订单已取消，请勿重复操作！",
          })
          setTimeout(()=>{
            common.goRoutePage(`${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/orderDetail?orderid=${orderid}&sid=${ShopID}`, 'redirectTo')
          },2000)
        } else if (m == 1135) {
          this.setData({
            isShow: true,
            mcConfirmName: 'cancelOrderErrorTip',
            mcConfirmTitle: '提订单取消失败示',
            mcConfirmContent: '订单中选用的权益可能未被退回，请重试或联系商场服务人员',
            btnType: 1,
          })
        }
      })
    } else if (name == 'cancelSuc') {
      common.goRoutePage(`${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/orderDetail?orderid=${orderid}&sid=${ShopID}`, 'redirectTo')
    } else if (name == 'cancelOrderErrorTip') {

    }
  },

  onPageScroll(e) {
    if (e.scrollTop > getApp().globalData.statusBarHeight) {
      if (!this.data.showBg) {
        this.setData({
          showBg: true,
        })
      }
    } else {
      if (this.data.showBg) {
        this.setData({
          showBg: false,
        })
      }
    }
  },

  handlePay(e) {
    const { payorderid } = e.currentTarget.dataset
    this.setData({
      isPayShow: true,
    })
    this.popPay.accquireOrderInfo(payorderid)
  },

  handleCancel(isAuto, cb) {
    common.getLigthUID(()=>{
      const { orderid, ShopID } = this.data
      const postData = {
        isAuto,
        OrderID: orderid,
        ShopID,
        UUID: common.getLigthUID(),
      }
  
      common.invokeAPI(
        api.ApiRoutUrl_MallcooPay + 'MallPay/CancelOrder',
        postData,
        {
          successCallback: (res) => {
            if (typeof cb == 'function') {
              cb(res.m)
            }
          },
          errorCallback: (res) => {
            if (typeof cb == 'function') {
              cb(res.m)
            }
          }
        }
      )
    })
  },

  handleCancelOrder(e) {
    const { orderid } = e.currentTarget.dataset
    this.setData({
      selectOrderID: orderid,
      isShow: true,
      mcConfirmName: 'orderCancel',
      mcConfirmTitle: '提示',
      mcConfirmContent: '是否确认取消订单？',
      cancelText: '取消',
      btnType: 2,
    })
  },

  closepay() {
    this.setData({
      isPayShow: false,
    })
  },

  getOrderSnapShot() {
    const { orderid, ShopID } = this.data
    const postData = {
      OrderID: orderid,
      ShopID,
      UUID: common.getLigthUID(),
    }

    common.invokeAPI(
      api.ApiRoutUrl_MallcooPay + 'MallPay/GetOrderSnapShot',
      postData,
      {
        successCallback: (res) => {
          if (!common.isNullOrEmpty(res.d)) {
            let result = res.d
            result.ShowDiscountTip = result.TotalFreeAmount > 0.01
            result.PaymentAmount = util.priceToYuan(result.PaymentAmount)
            result.NotPartInDiscountAmount = util.priceToYuan(result.NotPartInDiscountAmount)
            result.TotalFreeAmount = util.priceToYuan(result.TotalFreeAmount)
            result.OrderPrice = util.priceToYuan(result.OrderPrice)

            result.ShopUrl = this.domain + 'a/home/' + getApp().globalData.mallId + '/shop/detail?id=' + result.ShopID

            result.DeductionDetailsModel.forEach(item => {
              item.AmountOffset = util.priceToYuan(item.AmountOffset)
            })

            if (common.isNullOrEmpty(result.ShopLogo)) {
              result.ShopLogo = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
            } else {
              result.ShopLogo = common.formatImgUrl(result.ShopLogo, 40, 40)
            }

            this.setData({
              orderInfo: result,
            })
            this.startCountDown(result.NowDate, result.ExpireDate)
          }
        },
        errorCallback: (res) => {
          if (res.m == 1124) {
            common.goRoutePage(`${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/orderDetail?orderid=${orderid}&sid=${ShopID}`, 'redirectTo')
          }
        }
      }
    )
  },

  destoryCountDown() {
    if (this.timer) {
      clearInterval(this.timer)
      this.timer = null
      this.data.count = 0
      this.setData({
        CountDownText: "00秒"
      })
    }
  },

  startCountDown(startDate, endDate) {
    const { orderid, ShopID } = this.data
    const t0 = new Date().getTime()
    const t1 = new Date(startDate.replace(/\./g, '/')).getTime()
    const t2 = new Date(endDate.replace(/\./g, '/')).getTime()
    const t = t2 - t1

    if (t > 0) {
      this.setData({
        CountTime: t,
        localStartTime: t0
      })
      this.data.count = 0
      this.calcTime()
    } else {
      this.handleCancel(true, (m) => {
        if (m == 1 || m == 1132) {
          common.goRoutePage(`${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/orderDetail?orderid=${orderid}&sid=${ShopID}`, 'redirectTo')
        }
      })
    }
  },

  countDownEnd() {
    common.getLigthUID(()=>{
      this.getOrderSnapShot()
    })
  },

  calcTime() {
    let { count, localStartTime, interval, CountTime } = this.data
    let offset = new Date().getTime() - (localStartTime + count * interval)
    let nextTime = interval - offset
    if (nextTime < 0) { nextTime = 0 }
    this.data.count += 1
    let t = CountTime - interval

    if (t < 0) {
      this.destoryCountDown()
      this.countDownEnd()
    } else {
      this.setData({
        CountDownText: util.formatDuring(t),
        CountTime: t,
      })
      this.timer = setTimeout(() => {
        this.calcTime()
      }, nextTime)
    }
  }
}))