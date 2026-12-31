// views/mallcoopay/index/index.js
import WxCountUp from "../utils/WxCountUp.js"

const common = require('../../../utils/common.js');
const master = require("../../../utils/app/master.js")
const api = require('../../../utils/config/api.js')
const util = require('../utils/util.js')

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    url: '',
    mallID: 0,
    ShopID: 0,
    BuyType: 4,
    btnType: 2,
    swiperIdx: 0,
    PaymentPrice: 0,
    NotPartInPrice: 0,
    ActualPaymentPrice: 0,
    isClose: false,
    showBg: false,
    isLogin: false,
    isPayShow: false,
    keyboardStyle: '',
    extraData: {},
    refreshData: {},
    userData: {},
    shopData: {},
    mallData: {},
    bannerUrl: '',
    rightsModelList: [],
    waitPayOrderList: [],
    SystemError: false,
    mcConfirmName: '',
    isShow: false,
    mcConfirmTitle: '提示',
    mcConfirmContent: '',
    selectOrderID: 0,
    selectOrderIndex: 0,
    pagescrolltop: 0,
    hideNotPartInPriceLabel: true,
    isBtnDisabled: false,
    isShowCompensation: false,
    showDiscountModal: false,
    FreeAmount: 0,
    interval: 1000,
    localStartTime: 0,
    count: 0,
    keyBoardReadOnly: false,
    isDisabled: false,
    MPAccountName: '',
    MPAccountUserId: 0,
    Avatar: '',
    NickName: '',
    preUserOrderId: '',
    isSupportJdBt: false,
    jdBtUrl: '',
    showDesc: false,
    payDesc: '',
    cdid: '',
    dcTopHeight: 0,
    payOrderUrl: '',
    firstLoad: true,
    useRichText: false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.popPay = this.selectComponent('#popPay')
    this.countUp = new WxCountUp('ActualPaymentPrice', 0, { decimalPlaces: 2, duration: 0.5 }, this)
    const { bt, mid, sid, payment_price, notpartin_price, mp_accountname, mp_userId, IsSignUp, actStatus, cdid } = options
    this.setData({
      mallID: getApp().globalData.mallId || mid,
      ShopID: sid,
      PaymentPrice: payment_price || 0,
      NotPartInPrice: notpartin_price || 0,
      BuyType: bt || 4,
      isLogin: common.isLogin(),
      MPAccountName: mp_accountname || '',
      MPAccountUserId: mp_userId || 0,
      payOrderUrl: `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/orderList`
    })
    const { PaymentPrice, NotPartInPrice, BuyType } = this.data
    if (BuyType == 3) {
      this.setData({
        keyBoardReadOnly: payment_price > 0
      })
    }
    if (NotPartInPrice > 0) {
      this.setData({
        hideNotPartInPriceLabel: false
      })
    }
    if (IsSignUp || actStatus == 1) {
      this.addMXFQUserInfo()
    }
    if (cdid) {
      this.setData({
        cdid
      })
      this.getDesc()
    } else {
      this.setData({
        cdid: ''
      })
    }
    let scrollType = PaymentPrice > 0 ? 'scroll' : 'notscroll'
    this.calcPay(scrollType)

    this.updateTopHeightLayout = () => {
      this.setData({
        dcTopHeight: common.isLogin() ? this.calcTopHeight(600) : 0,
      })
    }

    wx.onWindowResize(this.updateTopHeightLayout)
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    let { showDiscountModal, rightsModelList, BuyType, isAddCache, MPAccountName } = this.data
    this.getStatus()
    this.getShopDetail()
    this.getMallDetail()
    Promise.all([this.getUserInfo(), this.getUUID()]).then(() => {
      if ((BuyType == 2 || BuyType == 3) && MPAccountName && !isAddCache) {
        this.createPreOrderCache()
      }
    })
    if (!showDiscountModal && rightsModelList.length) {
      this.setData({
        rightsModelList: []
      })
    }
    this.setData({
      mallID: getApp().globalData.mallId,
    })
    this.updateTopHeightLayout()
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
    const { preUserOrderId } = this.data
    if (preUserOrderId) {
      this.handleOutPreOrderCache()
    }
    this.destoryCountDown()
    this.updateTopHeightLayout && wx.offWindowResize(this.updateTopHeightLayout)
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
  onShareAppMessage: function () {
    return {
      title: '优惠买单',
      path: common.getShareUrl(this.data.url),
    }
  },

  calcTopHeight(w) {
    const res = wx.getSystemInfoSync()
    const rpxValue = w * (res.windowWidth / 750)
    const totalHeight = rpxValue + this.getHeadHeight()
    return totalHeight
  },

  getHeadHeight() {
    let headHeight = 44 + getApp().globalData.statusBarHeight
    if (wx.getMenuButtonBoundingClientRect) {
      const info = wx.getMenuButtonBoundingClientRect()
      if (info) {
        headHeight = info.bottom + info.top - getApp().globalData.statusBarHeight
      }
    }
    return headHeight
  },

  handleGoLogin() {
    common.goAuthPage(this.data.url);
  },

  confirmCallBack(e) {
    let name = e.currentTarget.dataset.name
    if (name == 'orderCancel') {
      let { selectOrderID, selectOrderIndex } = this.data

      wx.showLoading({
        mask: true,
        title: '正在取消订单...',
      })

      const postData = {
        OrderID: selectOrderID,
        UUID: common.getLigthUID(),
      }

      common.invokeAPI(
        api.ApiRoutUrl_MallcooPay + 'MallPay/CancelOrder',
        postData,
        {
          successCallback: (res) => {
            wx.hideLoading()
            if (res.m == 1) {
              this.setData({
                ['waitPayOrderList[' + selectOrderIndex + '].isShow']: false
              })
            }
          },
          errorCallback: (res) => {
            wx.hideLoading()
            if (res.m == 1132) {
              wx.showToast({
                icon: 'none',
                duration: 2000,
                mask: true,
                title: "操作异常，该订单已取消，请勿重复操作！",
              });
              setTimeout(() => {
                this.getWaitPayOrderList()
              }, 2000)
            } else if (res.m == 1135) {
              this.setData({
                isShow: true,
                mcConfirmName: 'cancelOrderErrorTip',
                mcConfirmTitle: '提订单取消失败示',
                mcConfirmContent: '订单中选用的权益可能未被退回，请重试或联系商场服务人员',
                btnType: 1,
              })
            }
          }
        }
      )
    } else if (name == 'normalTip') {
      this.setData({
        useRichText: false,
      })
      common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch")
    } else if (name == 'cancelOrderErrorTip') {

    }
  },

  addUuidInfo() {
    const postData = {
      MallID: getApp().globalData.mallId,
      UUID: common.getLigthUID(),
      UID: common.isLogin() ? common.getCookie('_uid') : 0
    }
    common.invokeAPI(
      api.ApiRoutUrl_MallcooPay + 'MallPay/AddUuidInfo',
      postData,
      {
        successCallback: (res) => {

        },
      }
    )
  },

  handleOutPreOrderCache() {
    const { preUserOrderId } = this.data
    const postData = {
      MallID: getApp().globalData.mallId,
      PreUserOrderId: preUserOrderId,
    }
    common.invokeAPI(
      api.ApiRoutUrl_MallcooPay + 'MallPay/OutPreOrderCache',
      postData,
      {
        successCallback: (res) => {

        },
        errorCallback: (res) => {

        }
      }
    )
  },

  addMXFQUserInfo() {
    const postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(
      api.ApiRoutUrl_MallcooPay + 'MallPay/AddMXFQUserInfo',
      postData,
      {
        successCallback: (res) => {

        },
        errorCallback: (res) => {

        }
      }
    )
  },

  getStatus() {
    if (this.data.firstLoad) {
      wx.showLoading({
        mask: true,
        title: '',
      })
    }

    const postData = {
      MallID: getApp().globalData.mallId,
      ShopID: this.data.ShopID,
      CBUrl: this.data.url
    }
    common.invokeAPI(
      api.ApiRoutUrl_MallcooPay + 'MallPay/GetStatus',
      postData,
      {
        successCallback: (res) => {
          if (!common.isNullOrEmpty(res.d)) {
            let errMsg = ''
            if (!res.d.IsNormal && !res.d.IsAlipaySCF) {
              errMsg = `当前商户尚未支持扫码买单，敬请期待`
            } else if (res.d.IsAlipaySCF && !res.d.IsNormal) {
              errMsg = `当前商户买单请使用<div style="display:inline-block;vertical-align:middel;width:20px;height:20px;"><img src="https://i1.mallcoo.cn/sp_mall/79d0l971-b35f-4cee-9d6d-c4bcf5612358.png" style="width: 100%;height: 100%;" /></div>支付宝扫码打开`
            }
            if (errMsg) {
              this.setData({
                isShow: true,
                mcConfirmName: 'normalTip',
                mcConfirmTitle: '提示',
                mcConfirmContent: errMsg,
                btnType: 1,
                useRichText: true,
              })
            } else {
              this.setData({
                isSupportJdBt: res.d.IsSupportMXFQJD,
                jdBtUrl: res.d.MXFQJDUrl
              })
            }
          }
          if (this.data.firstLoad) {
            wx.hideLoading()
          }
          this.data.firstLoad = false
        },
        errorCallback: (res) => {
          if (this.data.firstLoad) {
            wx.hideLoading()
          }
          this.data.firstLoad = false
        }
      }
    )
  },

  getWaitPayOrderList() {
    const postData = {
      MallID: getApp().globalData.mallId,
      ShopID: this.data.ShopID,
      OrderStatus: 1,
      UUID: common.getLigthUID()
    }

    common.invokeAPI(
      api.ApiRoutUrl_MallcooPay + 'MallPay/GetOrderList',
      postData,
      {
        successCallback: (res) => {
          if (!common.isNullOrEmpty(res.d)) {
            let result = res.d
            let waitPayOrderList = result.map((item) => {
              const orderSnapshot = `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/orderSnapshot?orderid=${item.OrderID}&sid=${item.ShopID}`
              const orderDetail = `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/orderDetail?orderid=${item.OrderID}&sid=${item.ShopID}`
              const CountTime = new Date(item.ExpireDate.replace(/\./g, '/')).getTime() - new Date(item.NowDate.replace(/\./g, '/')).getTime()
              let ItemUrl = item.PaymentOrderStatus === 1 ? orderSnapshot : orderDetail
              let ShopLogo = ''
              if (!common.isNullOrEmpty(item.ShopLogo)) {
                ShopLogo = common.formatImgUrl(item.ShopLogo, 72, 72, 1, 100, '_raw')
              } else {
                ShopLogo = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
              }

              return {
                CountTime,
                ItemUrl,
                ShopLogo,
                OrderID: item.OrderID,
                PayOrderID: item.PayOrderID,
                PaymentOrderStatus: item.PaymentOrderStatus,
                PaymentAmount: util.priceToYuan(item.PaymentAmount),
                TotalFreeAmount: util.priceToYuan(item.TotalFreeAmount),
                OrderPrice: util.priceToYuan(item.OrderPrice),
                IsAliSCF: item.IsAliSCF,
                isShow: true
              }
            })
            this.setData({
              waitPayOrderList,
              localStartTime: new Date().getTime()
            })
            this.data.count = 0
            this.calcTime()
          } else {
            this.setData({
              waitPayOrderList: []
            })
          }
        },
      }
    )
  },

  onPageScroll(e) {
    this.setData({
      pagescrolltop: e.scrollTop
    })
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

  showPopPay(PayOrderID) {
    this.setData({
      isPayShow: true,
    })
    this.popPay.accquireOrderInfo(PayOrderID)
  },

  handleCreateOrder: common.throttle(function () {
    this.setData({
      isBtnDisabled: true
    })

    const { PaymentPrice, NotPartInPrice, FreeAmount, ShopID, mallData, BuyType, rightsModelList, MPAccountName, MPAccountUserId, preUserOrderId, cdid } = this.data
    const postData = {
      MallID: getApp().globalData.mallId,
      ShopID,
      BuyType, //（买单方式 1|线下物料码，2|猫管家商户码，3|猫管家指定金额, 4|应用内链接进入）
      PaymentPrice: util.signFigures(PaymentPrice * 100),
      NotPartInPrice: util.signFigures(NotPartInPrice * 100),
      FreeAmount: util.signFigures(FreeAmount * 100),
      RightsModelList: rightsModelList,
      MallName: mallData.Name,
      UUID: common.getLigthUID(),
      WxOpenID: common.getWxOpenId(),
      MPAccountName,
      MPAccountUserId,
      PreUserOrderId: preUserOrderId,
      CDescriptionID: cdid || '',
      CurrentSource: 0,
    }

    common.invokeAPI(
      api.ApiRoutUrl_MallcooPay + 'MallPay/CreateOrder',
      postData,
      {
        successCallback: (res) => {
          if (!common.isNullOrEmpty(res.d)) {
            let result = res.d
            this.setData({
              preUserOrderId: '',
            })
            if (result.PayOrderID) {
              this.showPopPay(result.PayOrderID)
            } else {
              if (result.OrderID) {
                let orderResultUrl = `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/paymentResult?orid=${result.OrderID}`
                common.goRoutePage(orderResultUrl, 'reLaunch')
              } else {
                common.showToast(res.e)
              }
            }
          }
        },
        errorCallback: (res) => {
          if (res.d && res.d.OrderID) {
            let orderResultUrl = `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/paymentResult?orid=${res.d.OrderID}&error=${encodeURIComponent(res.e || '')}&sid=${ShopID}`
            common.goRoutePage(orderResultUrl, 'reLaunch')
          } else {
            let orderErrorUrl = `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/error?sid=${ShopID}&error=${res.e || ''}`
            common.goRoutePage(orderErrorUrl)
          }
        }
      }
    )
  }),

  handleSwiperChage(e) {
    this.setData({
      swiperIdx: e.detail.current,
    })
  },

  handleCloseKeyBoard() {
    this.selectComponent('#PaymentPrice').handleConfirm()
    this.selectComponent('#NotPartInPrice').handleConfirm()
  },

  handleKeyBoardInput(e) {
    const { name, value } = e.detail
    const { showDiscountModal } = this.data
    this.setData({
      [name]: value,
    })
    if (showDiscountModal) {
      this.resetDiscount()
      this.setData({
        showDiscountModal: false,
      })
    }
  },

  handleKeyBoardFocus(e) {
    const { name } = e.detail
    if (name == 'PaymentPrice') {
      this.selectComponent('#NotPartInPrice').handleConfirm()
    } else if (name == 'NotPartInPrice') {
      this.selectComponent('#PaymentPrice').handleConfirm()
    }
    this.setData({
      isDisabled: true,
    })
  },

  handleKeyBoardConfirm(e) {
    const { name, value } = e.detail
    this.setData({
      [name]: value,
      isDisabled: false
    })
    const { PaymentPrice } = this.data
    let scrollType = PaymentPrice > 0 ? 'scroll' : 'notscroll'
    this.calcPay(scrollType)
  },

  handleKeyboardShow(e) {
    let { PaymentPrice } = this.data
    let name = e.currentTarget.dataset.name
    if (name == 'NotPartInPrice') {
      this.setData({
        hideNotPartInPriceLabel: false,
      })
    }
    this.setData({
      keyboardStyle: `${e.detail.keyboardStyle}`, //min-height: 100vh;box-sizing: content-box;
    })
    wx.pageScrollTo({
      scrollTop: PaymentPrice > 0 ? 0 : e.detail.scrollTop
    })
  },

  handleKeyboardHide(e) {
    let name = e.currentTarget.dataset.name
    if (name == 'NotPartInPrice') {
      if (this.data[name] == 0) {
        this.setData({
          hideNotPartInPriceLabel: true,
        })
      }
    }
    this.setData({
      keyboardStyle: '',
    })
  },

  calcPay(scroll = '') {
    let { PaymentPrice, NotPartInPrice, ShopID, BuyType, isClose, showDiscountModal, MPAccountName, MPAccountUserId } = this.data
    let payBaseUrl = ''

    if (BuyType == 2 || BuyType == 3) {
      payBaseUrl = `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/index?bt=${BuyType}&mid=${getApp().globalData.mallId}&sid=${ShopID}&mp_accountname=${MPAccountName}&mp_userId=${MPAccountUserId}`
    } else {
      payBaseUrl = `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/index?bt=${BuyType}&mid=${getApp().globalData.mallId}&sid=${ShopID}`
    }

    if (scroll === 'scroll' && !isClose) {
      wx.pageScrollTo({
        scrollTop: 0,
      })
      this.setData({
        isClose: true,
      })
    } else if (scroll === 'notscroll' && isClose) {
      this.setData({
        isClose: false,
      })
    }

    if (PaymentPrice > 0 && +NotPartInPrice > +PaymentPrice) {
      this.setData({
        NotPartInPrice: PaymentPrice
      })
    }

    if (PaymentPrice > 0 && !showDiscountModal) {
      let { NotPartInPrice } = this.data
      let NeedPayAmount = util.signFigures(PaymentPrice * 100) - util.signFigures(NotPartInPrice * 100)
      let ActualPaymentPrice = util.priceToYuan(util.signFigures(PaymentPrice * 100))
      if (NeedPayAmount > 0) {
        this.setData({
          extraData: {
            MallID: getApp().globalData.mallId,
            BusiID: '',
            NeedPayAmount,
            canUse: true,
            mType: 0,
            ExtendFields: JSON.stringify({
              ShopID,
              UUID: common.getLigthUID()
            }),
            timetip: (new Date().valueOf())
          },
          refreshData: {},
        })
        this.setData({
          showDiscountModal: true,
        }, () => {
          this.discountModal = this.selectComponent('#discountModal')
          this.discountModal.getRightsModelList()
        })
      }
      this.setActualPaymentPrice(ActualPaymentPrice)
      this.setData({
        url: `${payBaseUrl}&payment_price=${PaymentPrice}&notpartin_price=${NotPartInPrice}`
      })
    } else {
      this.setData({
        url: `${payBaseUrl}&payment_price=${PaymentPrice}&notpartin_price=${NotPartInPrice}`
      })
    }
  },

  resetDiscount() {
    this.setData({
      FreeAmount: 0,
      isShowCompensation: false,
      rightsModelList: [],
    })
  },

  setActualPaymentPrice(num) {
    if (getApp().globalData.isIos) {
      this.countUp.update(num)
    } else {
      setTimeout(() => {
        this.countUp.update(num)
      }, 200)
    }
  },

  getShopDetail() {
    const postData = {
      ID: this.data.ShopID,
      MallID: getApp().globalData.mallId
    }
    common.invokeAPI(api.ApiRootUrl_Home + 'shop/get', postData, {
      successCallback: (res) => {
        if (!common.isNullOrEmpty(res.d)) {
          let result = res.d

          if (!common.isNullOrEmpty(result.Logo)) {
            result.Logo = common.formatImgUrl(result.Logo, 160, 160)
          } else {
            result.Logo = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
          }

          if (!common.isNullOrEmpty(result.Photo)) {
            this.setData({
              bannerUrl: common.formatImgUrl(result.Photo, 638, 240, 1, 100, '_raw'),
            })
          }

          this.setData({
            shopData: result
          })
        }
      },
      errorCallback: function (res) {
        console.log("errorCallback = " + JSON.stringify(res))
      }
    });
  },

  getMallDetail() {
    const postData = {
      ID: getApp().globalData.mallId,
    }
    common.invokeAPI(
      api.ApiRootUrl_Home + 'Mall/Get',
      postData,
      {
        successCallback: (res) => {
          if (!common.isNullOrEmpty(res.d)) {
            let result = res.d
            if (result.Logo) {
              result.Logo = common.formatImgUrl(result.Logo, 80, 80)
            }
            this.setData({
              mallData: result
            })
          }
        },
        errorCallback: function (res) {

        }
      }
    )
  },

  createPreOrderCache() {
    const { ShopID, MPAccountName, Avatar, NickName } = this.data
    const postData = {
      ShopID,
      MPAccountName,
      UUID: common.getLigthUID(),
      NickName,
      Avatar,
    }
    common.invokeAPI(
      api.ApiRoutUrl_MallcooPay + 'MallPay/CreatePreOrderCache',
      postData,
      {
        successCallback: (res) => {
          if (res.m == 1) {
            this.setData({
              preUserOrderId: res.d.PreUserOrderId,
              isAddCache: true
            })
          }
        },
      }
    )
  },

  getUUID() {
    return new Promise((resolve, reject) => {
      common.getLigthUID(() => {
        this.addUuidInfo()
        this.getWaitPayOrderList()
        resolve()
      })
    })
  },

  getUserInfo() {
    return new Promise((resolve, reject) => {
      common.invokeAPI(
        api.ApiRoutUrl_MallcooPay + 'MallPay/GetUserInfo',
        {
          MallID: getApp().globalData.mallId
        },
        {
          successCallback: (res) => {
            if (res.m == 1) {
              if (!common.isNullOrEmpty(res.d)) {
                let result = res.d
                if (result.Bonus > 9999) {
                  if (result.Bonus > 1000000) {
                    result.Bonus = '100w+'
                  } else {
                    result.Bonus = (parseInt((result.Bonus / 10000) * 10) / 10) + 'w'
                  }
                }
                this.setData({
                  Avatar: result.Avatar,
                  NickName: result.NickName
                })
                if (!common.isNullOrEmpty(result.Avatar)) {
                  result.Avatar = "background-image:url(" + common.formatImgUrl(result.Avatar, 130, 130, 1, 100, '_raw'); + ")"
                } else {
                  result.Avatar = "background-image:url(" + getApp().globalData.defaultImgUrl + ")"
                }
                this.setData({
                  userData: result
                })
                resolve()
              }
            }
          },
        }
      )
    })
  },

  discountRefresh(e) {
    const { PaymentPrice, NotPartInPrice } = this.data
    const { Amount, AllowanceAmount } = e.detail.data

    let rightsModelList = this.discountModal.getRightsModelList().list
    let PartInDiscountAmount = util.signFigures(PaymentPrice * 100) - util.signFigures(NotPartInPrice * 100)
    let ActualPaymentPrice = 0

    this.setData({
      rightsModelList: JSON.parse(JSON.stringify(rightsModelList)),
    })
    if (+Amount >= +PartInDiscountAmount) {
      if (AllowanceAmount > 0) {
        ActualPaymentPrice = util.priceToYuan(util.signFigures(NotPartInPrice * 100) + 1)
        this.setData({
          isShowCompensation: NotPartInPrice > 0 ? false : true,
          FreeAmount: util.priceToYuan(PartInDiscountAmount),
        })
      } else {
        ActualPaymentPrice = NotPartInPrice
        this.setData({
          isShowCompensation: false,
          FreeAmount: util.priceToYuan(PartInDiscountAmount),
        })
      }
    } else {
      ActualPaymentPrice = util.priceToYuan(util.signFigures(PaymentPrice * 100) - Amount)
      this.setData({
        isShowCompensation: false,
        FreeAmount: util.priceToYuan(Amount),
      })
    }

    this.setActualPaymentPrice(ActualPaymentPrice)

    // 触发0元限制
    this.setData({
      refreshData: {
        needFresh: true,
        data: ActualPaymentPrice * 100,
        timetip: (new Date().valueOf())
      }
    })
  },

  handleCancelOrder(e) {
    if (this.data.isDisabled) return
    let { orderid, index } = e.currentTarget.dataset
    this.setData({
      isShow: true,
      selectOrderID: orderid,
      selectOrderIndex: index,
      mcConfirmName: 'orderCancel',
      mcConfirmTitle: '提示',
      mcConfirmContent: '是否确认取消订单？',
      btnType: 2,
    })
  },

  handlePay(e) {
    if (this.data.isDisabled) return
    const { payorderid } = e.currentTarget.dataset
    this.showPopPay(payorderid)
  },

  closepay() {
    let { ShopID } = this.data
    this.getWaitPayOrderList()
    this.setActualPaymentPrice(0)
    this.setData({
      url: `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/index?bt=4&mid=${getApp().globalData.mallId}&sid=${ShopID}&payment_price=0&notpartin_price=0`,
      MPAccountName: '',
      MPAccountUserId: 0,
      BuyType: 4,
      FreeAmount: 0,
      PaymentPrice: 0,
      NotPartInPrice: 0,
      isClose: false,
      isPayShow: false,
      showDiscountModal: false,
      keyBoardReadOnly: false,
      hideNotPartInPriceLabel: true,
      isBtnDisabled: false,
      rightsModelList: [],
      cdid: '',
      payDesc: '',
    })
  },

  startCountDown(i) {
    let { interval, waitPayOrderList } = this.data
    const t = waitPayOrderList[i].CountTime
    if (t < 0) {
      this.setData({
        ['waitPayOrderList[' + i + '].CountDownText']: '',
        ['waitPayOrderList[' + i + '].isShow']: false,
      })
    } else {
      this.setData({
        ['waitPayOrderList[' + i + '].CountDownText']: util.formatDuring(t),
        ['waitPayOrderList[' + i + '].CountTime']: t - interval,
      })
    }
  },

  calcTime() {
    this.setCountTime()
    let { count, localStartTime, interval } = this.data
    let offset = new Date().getTime() - (localStartTime + count * interval)
    let nextTime = interval - offset
    if (nextTime < 0) { nextTime = 0 }
    this.data.count += 1
    if (!this.data.waitPayOrderList.some(item => item.isShow)) {
      this.destoryCountDown()
    } else {
      this.timer = setTimeout(() => {
        this.calcTime()
      }, nextTime)
    }
  },

  setCountTime() {
    this.data.waitPayOrderList.forEach((item, index) => {
      if (item.isShow) {
        this.startCountDown(index)
      }
    })
  },

  handleGotoJDBt() {
    let { jdBtUrl } = this.data
    if (jdBtUrl) {
      common.goRoutePage(jdBtUrl, '', true)
    }
  },

  getDesc() {
    // 商户说明
    common.invokeAPI(
      api.ApiRoutUrl_MallcooPay + 'MallPay/GetShopDesc',
      {
        ID: this.data.cdid,
      },
      {
        successCallback: (res) => {
          if (res.m == 1) {
            if (!common.isNullOrEmpty(res.d)) {
              this.setData({
                payDesc: res.d.Desc
              })
            }
          }
        },
      }
    )
  },

  confirmDescCallBack() {
    this.setData({
      showDesc: false,
    })
  },

  handleShowDescModal() {
    this.setData({
      showDesc: true,
    })
  },

  destoryCountDown() {
    if (this.timer) {
      clearTimeout(this.timer)
      this.timer = null
      this.data.count = 0
    }
  }
}))
