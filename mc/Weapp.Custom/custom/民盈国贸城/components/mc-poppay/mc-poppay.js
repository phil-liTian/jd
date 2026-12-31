// components/mc-poppay/mc-poppay.js

import common from '../../utils/common.js'

const $SiteDomain_API = 'api/pay/'
const $SiteDomain = 'a/pay/'

/**
 * 支付状态
 */
var payState = {
  /**
   * 待支付
   */
  Watting: 1,
  /**
   * 支付中
   */
  Paying: 2,
  /**
   * 支付成功
   */
  Success: 3,
  /**
   * 交易关闭
   */
  Closed: 4,
  /**
   * 免密扣款失败
   */
  NoSecFail: 6,
}
/**
 * 支付渠道
 */
var payChannel = {
  /**
   * 微信公众号
   */
  WxMpPay: 8,

  /**
   * 微信开放平台
   */
  WxOpenPay: 9,
  /**
   * 银联全渠道支付
   */
  UnionPay: 13,

  /**
   * 威富通微信支付
   */
  WftWx: 22,
  /**
   * 微信免密支付
   */
  WxNosec: 23,

  /**
   * 微信小程序
   **/
  WxMin: 25,

  /**
   * 微信付费通小程序
   **/
  WxPayNew: 33,

  /**
   * 招行无感停车
   */
  CmbNoSecPay: 29,
  /**
   * 银联商务微信小程序支付
   */
  UmsMinPay: 30,
  /**
   * 京东支付
   */
  JdPay: 32,
  /**
   * 白条无感支付
   */
  JdNoSecPay: 34,
  /**
   * 建行微信小程序支付
   */
  CCBWxMinPay: 35,
  /**
   * 京东白条支付
   */
  JdBtPay: 38,
  /**
   * 全民付小程序支付
   */
  QmfMinPay: 39,
  /**
   * 微信支付分免密支付
   */
  WxPointNoSec: 49,
  /**
   * 微信商圈收付通
   */
  WxBusinessCirclePay: 47,
  /**
   * 卓悦汇微信小程序支付
   */
  InJoyWxMinPay: 51,
}

Component({
  pageLifetimes: {
    hide () {
      clearInterval(this.data.setTimeInterval)
      clearInterval(this.data.orderStateGetInterval)
    },
  },
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,

      observer: function (newVal) {
        this.setData({
          _isShow: newVal,
          _bottom: (!newVal ? '-100%' : '0px'),
        })
      },
    },
    errorJump: {
      type: Boolean,
      value: true,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    _bottom: '-100%',
    _isCurI: 0,
    payTypeList: [],
    domain: '',
    expireTime: '', // 过期时间
    expireSeconds: '', // 过期剩余秒数
    timeSpan: 0,    // 系统时间和本地时间的时间差额
    setTimeInterval: '',// 定时器
    channel: 0,
    payurl: '',
    returnUrl: '',
    resultUrl: '',
    orderNo: '',
    ispopshow: true,
    showMask: true,
    isShowDiscountMcComfirm: false,
    customdata: '',
    isClick: false, // 立即支付按钮是否已经点击，用于重复点击
    isLoading: true, // 是否正在加载
    wxloading: false, // 是否正在打开微信支付弹框
    loading: false,
    confirmModalTitle: '',
    isShowChannelsConfirmModal: false,
    channelsErrMsg: '',
    planList: [],
    planSelect: null,
    loadingNum: [0, 1, 2, 3, 4, 5, 6, 7],
    amount: '',
    amount_dot: '',
    useNewExecute: false,// 是否使用新的拉起方式
    executeType: 0, // 拉起方式类型
    payOptions: null, // 如果需要使用外界传入的回掉url must true 则以传入的跳转 { callbackURL: '', routeType: '' }
  },

  /**
   * 组件的方法列表
   */
  methods: {
    // 支付成功事件
    paySuccessEvent: function () {
      try {
        this.triggerEvent('paySuccessEvent')
      } catch (error) { }
    },
    // 支付失败事件
    payFailEvent: function (err) {
      try {
        this.triggerEvent('payFailEvent', err)
      } catch (error) { }
    },
    timeInterval: function () {
      var self = this
      var seconds = self.data.expireSeconds
      var time = {}
      if (seconds <= 0) {
        time.hour = ''
        time.minute = '00'
        time.second = '00'
        time.leftTime = 0
      } else {
        var s = parseInt(seconds % 60)
        var m = parseInt(seconds / 60 % 60)
        var h = parseInt(seconds / 3600 % 24)
        time.hour = h > 0 ? self.zeroFill(h) : ''
        time.minute = self.zeroFill(m)
        time.second = self.zeroFill(s)
        time.leftTime = seconds
      }
      self.setData({
        time: time,
      })
      var setTimeInterval = setInterval(function () {
        self.countDown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },
    countDown: function () {
      let timer = this.data.timeSpan
      let end = this.data.expireTime
      var endD = +new Date(end)
      var time = {}
      // 获取此刻服务器时间
      var nowServiceTime = new Date().getTime() + timer
      // 获取过期时间与当前服务器时间的差值
      var spanMillisecond = endD - nowServiceTime
      // 剩余秒数
      var leftTime = parseInt(spanMillisecond / 1000)

      if (leftTime > 0) {
        var s = leftTime % 60
        var m = parseInt(leftTime / 60 % 60)
        var h = parseInt(leftTime / 3600 % 24)
        time.hour = h > 0 ? this.zeroFill(h) : ''
        time.minute = this.zeroFill(m)
        time.second = this.zeroFill(s)
        time.leftTime = leftTime

      } else {
        clearInterval(this.data.setTimeInterval)
        time.hour = ''
        time.minute = '00'
        time.second = '00'
        time.leftTime = 0
      }
      this.setData({
        time: time,
      })
      if (!this.data._isShow) {
        return false
      }
    },
    // 关闭弹框
    closepal () {
      clearInterval(this.data.setTimeInterval)
      clearInterval(this.data.orderStateGetInterval)
      this.setData({
        _isShow: false,
        _bottom: '-100%',
        planSelect: null,
        payTypeList: [],
      })
      this.triggerEvent('closeCB')
    },
    // 弹框中切换支付方式
    itemtap (e) {
      let { index, channel, usenewexecute, executetype } = e.currentTarget.dataset
      let { payTypeList } = this.data
      if (!payTypeList[index].IsSupport) return
      if (channel != payChannel.JdBtPay) {
        this.setData({
          planSelect: null,
        })
      }
      this.setData({
        _isCurI: index,
        channel: channel,
        useNewExecute: usenewexecute,
        executeType: executetype,
      })
    },
    stopPageScroll () {
      return
    },
    api: function () {
      var host = getApp().globalData.domain,
        index = host.replace('mallcoo.cn', '').indexOf('.m')
      if (index > -1) {
        host = host.substring(index + 1)
      }
      this.setData({
        domain: new RegExp('m-?[tp]?.mallcoo.cn').exec(host)[0],
      })
      return `https://${this.data.domain}/`
    },
    // 获取订单信息
    accquireOrderInfo: function (orderId, payOptions) {
      this.setData({
        isLoading: true,
      })
      let self = this
      var postData = {
        OrderId: orderId,
        DataSource: 10,
        MallId: getApp().globalData.mallId,
        SupportAliOpenPay: false,
      }
      // 是否需要登录
      var needLogin = common.isLogin()
      var url = needLogin == true ? 'api/pay/pay/getorderinfo' : 'api/pay/pay/GetOrderInfoWithOutLogin'
      common.invokeAPI(getApp().globalData.domain + url, postData, {
        successCallback: (res) => {
          if (res == null || res.d == null) return
          var d = res.d
          // 设置过期时间
          self.setData({
            orderNo: orderId,
          })
          // 获取支付结果页
          var returnUrl = ''
          if (payOptions?.callbackURL) {
            payOptions.callbackURL = `${payOptions.callbackURL}${payOptions.callbackURL.indexOf('?') !== -1?'&':'?'}orderNo=${d.OrderNo}`
            returnUrl = payOptions.callbackURL
          } else {
            if (d.ReturnUrl != '') {
              returnUrl = d.ReturnUrl
            } else {
              returnUrl = `${getApp().globalData.domain}a/pay/${getApp().globalData.mallId}/PayResult/Index?id =${self.data.orderNo}`
            }
          }
          // 设置金额,返回结果地址
          self.splitNumber(d.Amount.toFixed(2))
          self.setData({
            resultUrl: returnUrl,
          })
          if (payOptions) {
            self.setData({
              payOptions,
            })
          }
          if (d.State == payState.Paying || d.State == payState.Watting || d.State == payState.NoSecFail) {
            // 系统时间
            var serviceD = new Date(d.ServiceTime.replace(/-/g, '/')).getTime()
            // 获取系统时间和本地时间的差额
            var timer = serviceD - new Date().getTime()
            self.setData({
              timeSpan: timer,
              expireTime: d.ExpireTime.replace(/-/g, '/'),
              expireSeconds: d.ExpireSeconds,
            })

            if (d.SupportPayChannels && d.SupportPayChannels.length) {
              let btChannelItem = d.SupportPayChannels.find(item => item.Channel === payChannel.JdBtPay)
              // 查询白条支付渠道是否支持分期
              if (btChannelItem && btChannelItem.IsSupport) {
                self.getPlanList(d.PayOrderId, payChannel.JdBtPay, d.SupportPayChannels, (channels) => {
                  // 设置支付渠道
                  self.renderChannel(channels || [])
                  self.setData({
                    isLoading: false,
                  })
                })
              } else {
                self.setData({
                  isLoading: false,
                  planSelect: null,
                  planList: [],
                })
                self.renderChannel(d.SupportPayChannels || [])
              }
            } else {
              // 没有支付渠道重置数据
              self.setData({
                isLoading: false,
                planSelect: null,
                planList: [],
                payTypeList: [],
                channel: '',
              })
            }
            // 付款倒计时
            self.timeInterval()
          }
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
          var errMsg = res.errMsg || res.e
          self.setData({
            isLoading: true,
            channelsErrMsg: errMsg,
            isShowChannelsConfirmModal: true,
            confirmModalTitle: '获取支付渠道失败',
          })
        },
        retryCount: 3,
      })
    },
    // 设置支付渠道
    renderChannel: function (channels) {
      let listPayType = JSON.parse(JSON.stringify(channels))
      listPayType.forEach(item => {
        if (item.Description) {
          if (item.Description.length > 15) {
            item.Description = item.Description.slice(0, 15)
          }
        } else {
          item.Description = ''
        }
        item.IconUrl = common.formatImgUrl(item.IconUrl, 100, 100)
      })
      if (listPayType.length) {
        this.setData({
          payTypeList: listPayType,
          channel: listPayType[0].Channel,
          _isCurI: 0,
          executeType: listPayType[0].ExcuteType,
          useNewExecute: listPayType[0].UseNewExecute,
        })
      }
    },
    // 获取白条分期列表
    getPlanList (pid, channel, channels, cb) {
      var self = this
      var postData = {
        PayOrderId: pid,
        MallId: getApp().globalData.mallId,
        PayChannel: channel,
      }
      common.invokeAPI(`${getApp().globalData.domain + $SiteDomain_API}WithHolding/PlanCalculate`, postData, {
        successCallback: function (res) {
          if (res == null || res.d == null) return
          var d = res.d
          d.PlanBillInfo.forEach(function (item) {
            item.Title = item.PlanNum == 0 ? '不分期' : `¥${item.PerPay} x ${item.PlanNum}期`
            item.Desc = `含服务费 ¥ ${common.priceToYuan(item.PlanFee * 100)}/期${item.PlanFee != 0 ? '起' : ''}`
          })

          // 所有分期不能点击则白条功能不可用
          if (d.PlanBillInfo.every(item => !item.IsUseOrder)) {
            self.setData({
              planList: [],
            })
            // 处理10元以下不能分期
            channels.forEach(item => {
              if (item.Channel === payChannel.JdBtPay) {
                item.IsSupport = false
                item.NotSupportReason = '10元以下不能分期'
              }
            })
          } else {
            self.setData({
              planList: d.PlanBillInfo,
            })
          }
          cb(channels)
        },
        errorCallback: function (res) {
          channels.forEach(item => {
            if (item.Channel === payChannel.JdBtPay) {
              item.IsSupport = false
              item.NotSupportReason = '当前渠道不可用'
            }
          })
          cb(channels)
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
        retryCount: 3,
      })
    },
    // 选择分期
    handleClickPlanItem (e) {
      const { plannum, disabled } = e.currentTarget.dataset
      if (disabled) return
      this.setData({
        planSelect: +plannum,
      })
    },
    // 拆分金额
    splitNumber (s) {
      if (s !== '' && s !== null) {
        let n = (`${s}`).split('.')
        if (n.length === 2) {
          this.setData({
            amount: n[0],
            amount_dot: `.${n[1]}`,
          })
        } else {
          this.setData({
            amout: n[0],
          })
        }
      }
    },
    // 订单轮训查询
    startGetOrderState:function (){
      var self = this
      this.data.orderStateGetInterval = setInterval(function (){
      // 是否需要登录
        var needLogin = common.isLogin()
        var postData = {
          OrderId: self.data.orderNo,
          DataSource: 10,
          MallId: getApp().globalData.mallId,
          SupportAliOpenPay: false,
        }
        var url = needLogin == true ? 'api/pay/pay/getorderinfo' : 'api/pay/pay/GetOrderInfoWithOutLogin'
        common.invokeAPI(self.api() + url, postData, {
          successCallback: (res) => {
            if (res == null || res.d == null) return
            var d = res.d
            if(d.State == 3 || d.State == 4){
              clearInterval(self.data.orderStateGetInterval)
              self.setData({
                isClick: false,
                wxloading: false,
              })
              setTimeout(function () {
                self.paySuccessEvent()
                self.gotoPayResult({
                  url: self.data.resultUrl,
                  routeType: 'reLaunch',
                })
              }, 200)
              self.onUploadPayParamsResult({
                errorMsg: JSON.stringify(res),
                payStatus: 1,
                payOrderFlowId: PayOrderFlowId,
              })
            }
          }})
      },1000)
    },

    paymentOrder: function () {
      if (this.data.isClick || this.data.wxloading) return
      this.setData({
        isClick: true,
      })
      var channel = this.data.channel
      var id = this.data.orderNo
      // 这个逻辑后面改成标准渠道支持，通过渠道属性支持
      if(channel == 62){
        this.startGetOrderState(id)
      }
      // 如果使用新版本的支付方式
      if (this.data.useNewExecute) {
        switch (this.data.executeType) {
        case 1:
          this.redirectPayType(id, channel)
          break
        case 2:
          this.submitHtmlPayType(id, channel)
          break
        case 3:
          this.wxJdkPayType(id, channel)
          break
        default:
          // 页面跳转到对应的的功能中转页去使用
        }
        return false
      }

      switch (channel) {
      case payChannel.WxNosec:
      case payChannel.CmbNoSecPay:
      case payChannel.JdNoSecPay:
      case payChannel.WxPointNoSec:
        this.nosecpay(id, channel)
        break
      case payChannel.WxMpPay:
      case payChannel.WftWx:
        this.mppay(id, channel)
        break
      case payChannel.WxOpenPay:
        this.wxOpenPay(id, channel)
        break
      case payChannel.UnionPay:
        this.unpay(id)
        break
      case payChannel.WxMin:
      case payChannel.UmsMinPay:
      case payChannel.WxPayNew:
      case payChannel.CCBWxMinPay:
      case payChannel.QmfMinPay:
      case payChannel.WxBusinessCirclePay:
      case payChannel.InJoyWxMinPay:
        this.minpay(id, channel)
        break
      case payChannel.JdBtPay:
        this.jdbtpay(id, channel)
        break
      case payChannel.JdPay:
        this.jdpay(id, channel)
        break
      }
    },

    submitHtmlPayType: function (id, channel) {
      let self = this
      var returnUrl = encodeURIComponent(self.data.resultUrl)
      var strUrl = `${getApp().globalData.domain + $SiteDomain + getApp().globalData.mallId}/Execute/Submit?id=${id}&returnUrl=${returnUrl}&channelId=${channel}`
      common.goRoutePage(strUrl)
      return false
    },

    wxJdkPayType: function (id, channel) {
      let self = this
      var resultUrl = encodeURIComponent(self.data.resultUrl)
      var strUrl = encodeURIComponent(`${getApp().globalData.domain}api/pay/Pay/GetPaySign?MallId=${getApp().globalData.mallId}&Id=${id}&Channel=${channel}&ResultUrl=${resultUrl}`)
      self.setData({
        payurl: strUrl,
        returnUrl: resultUrl,
      })
      // 判断是否登录，然后支付
      this.getUserOpenCode(function (code) {
        self.requestWxJdkPaymentPayType(code)
      })
      return false
    },

    // 新版微信点击支付
    requestWxJdkPaymentPayType: function (code) {
      this.setData({
        loading: true,
        wxloading: true,
      })

      let self = this
      // 整理参数
      let { channel, payurl, returnUrl } = this.data
      let payurlStr = decodeURIComponent(payurl)
      // 一般来说这边都能去得到小程序openid，如果取不到，尝试从提供code，让后台进行交换
      var mnpOpenId = common.getCookie('_mnp_openid') || ''// 后台代码中排除undefined
      // 小程序增加code参数
      payurlStr += `&code=${code}&OpenId=${mnpOpenId}&LiteAppId=${getApp().globalData.appId}`
      var posturl = payurlStr.split('?')[0]
      var postData = common.queryStringToObj(payurlStr.split('?')[1])

      common.invokeAPI(posturl, postData, {
        successCallback: function (res) {
          self.setData({
            loading: false,
          })
          if (res == null || res.d == null) return
          console.log(res)
          if (res.m != 1) {
            self.setData({
              isShowDiscountMcComfirm: true,
              customdata: res.e,
              resultUrl: postData.ResultUrl,
              isClick: false,
              wxloading: false,
            })
            return false
          }
          let { timeStamp, nonceStr, packageValue, signType, sign, OrderResultUrl, JdaPayUrl, PayOrderFlowId } = res.d
          wx.requestPayment({
            timeStamp: timeStamp,
            nonceStr: nonceStr,
            package: packageValue,
            signType: signType,
            paySign: sign,
            success: function (res) {
              self.setData({
                isClick: false,
                wxloading: false,
              })
              setTimeout(function () {
                self.paySuccessEvent()
                self.gotoPayResult({
                  url: OrderResultUrl,
                  routeType: 'reLaunch',
                })
              }, 200)
              self.onUploadPayParamsResult({
                errorMsg: JSON.stringify(res),
                payStatus: 1,
                payOrderFlowId: PayOrderFlowId,
              })
            },
            fail: function (err) {
              self.payFailEvent(err)
              self.setData({
                isClick: false,
                wxloading: false,
              })
              if (err.errMsg != 'requestPayment:fail cancel') {
                setTimeout(function () {
                  self.gotoPayResult({
                    url: OrderResultUrl,
                    routeType: 'reLaunch',
                  })
                }, 200)
              }
              self.onUploadPayParamsResult({
                errorMsg: JSON.stringify(err),
                payStatus: 2,
                payOrderFlowId: PayOrderFlowId,
              })
              return false
            },
          })
        },
        errorCallback: function (res) {
          var errMsg = res.errMsg || res.e
          console.log(`errorCallback = ${JSON.stringify(res)}`)
          errMsg = errMsg == 'request:fail timeout' ? '请求超时,请重试' : (`${errMsg},请联系商场服务人员`)
          self.setData({
            isClick: false,
            wxloading: false,
            loading: false,
            isShowDiscountMcComfirm: true,
            showMask: false,
            customdata: errMsg,
          })
        },
      })
    },

    /**
     * redirect类型支付
     * @param {} id 订单号
     * @param {} channel 支付方式
     */
    redirectPayType: function (id, channel) {
      // 整理参数
      let self = this
      var resultUrl = encodeURIComponent(self.data.resultUrl)
      var strUrl = encodeURIComponent(`${getApp().globalData.domain}api/pay/Pay/GetPaySign?MallId=${getApp().globalData.mallId}&Id=${id}&Channel=${channel}&ResultUrl=${resultUrl}`)
      self.setData({
        payurl: strUrl,
        returnUrl: self.data.resultUrl,
      })
      // 调用新版支付接口
      self.newExecuteRequestPayment()
    },
    // 执行新版点击支付
    newExecuteRequestPayment: function () {
      this.setData({
        loading: true,
        wxloading: true,
      })
      let self = this
      // 整理参数
      let { channel, payurl, returnUrl } = this.data
      let payurlStr = decodeURIComponent(payurl)
      var posturl = payurlStr.split('?')[0]
      var postData = common.queryStringToObj(payurlStr.split('?')[1])
      // 调用支付接口
      common.invokeAPI(posturl, postData, {
        successCallback: function (res) {
          self.setData({
            loading: false,
            isClick: false,
            wxloading: false,
          })
          if (res == null || res.d == null) return
          console.log(res)
          if (res.m != 1) {
            self.setData({
              isShowDiscountMcComfirm: true,
              customdata: res.e,
              resultUrl: postData.ResultUrl,
            })
            return false
          }
          let { ExecuteType, PayRedirectUrl } = res.d
          if (PayRedirectUrl) {
            self.gotoPayResult({
              url: PayRedirectUrl,
            })
          } else {
            self.gotoPayResult({
              url: returnUrl,
              routeType: 'reLaunch',
            })
          }
        },
        errorCallback: function (res) {
          var errMsg = res.errMsg || res.e
          console.log(`errorCallback = ${JSON.stringify(res)}`)
          errMsg = errMsg == 'request:fail timeout' ? '请求超时,请重试' : (`${errMsg},请联系商场服务人员`)
          self.setData({
            isClick: false,
            wxloading: false,
            loading: false,
            isShowDiscountMcComfirm: true,
            showMask: false,
            customdata: errMsg,
          })
        },
      })
    },

    /**
     * 微信公众号支付
     * @param {} id 订单号
     * @param {} returnUrl 支付完成时返回的URL
     */

    mppay: function (id, channel) {
      let self = this
      // 获取当前页面路径
      var pages = getCurrentPages()
      var currentPage = pages[pages.length - 1]
      var url = currentPage.route
      var strUrl = `${getApp().globalData.domain + $SiteDomain}mppay?mallId=${getApp().globalData.mallId}&id=${id}&resultUrl=${ 
        encodeURIComponent(self.data.resultUrl)}&returnUrl=${encodeURIComponent(url)}&channel=${self.data.channel}`
      common.goRoutePage(strUrl)
      return false
    },

    /**
     * 微信开放平台支付
     * @param {} id 订单号
     * @param {} channel 支付方式
     */
    wxOpenPay: function (id, channel) {
      let self = this
      var resultUrl = encodeURIComponent(self.data.resultUrl)
      var strUrl = encodeURIComponent(`${getApp().globalData.domain + $SiteDomain_API}Pay/GetPaySign?MallId=${getApp().globalData.mallId}&Id=${ 
        id}&Channel=${self.data.channel}&ResultUrl=${resultUrl}`)
      self.setData({
        payurl: strUrl,
        returnUrl: self.data.resultUrl,
      })
      // 调用支付接口
      self.requestPayment()
      return false
    },
    /**
     * 银联支付
     * @param {} id 订单号
     */
    unpay: function (id) {
      let self = this
      var strUrl = `${getApp().globalData.domain + $SiteDomain + getApp().globalData.mallId}/unionpay?mallId=${getApp().globalData.mallId}&id=${id}&returnUrl=${ 
        encodeURIComponent(self.data.resultUrl)}`
      common.goRoutePage(strUrl)
      return false
    },

    // 免密支付
    nosecpay: function (id, channel) {
      let self = this
      var resultUrl = encodeURIComponent(self.data.resultUrl)
      var strUrl = encodeURIComponent(`${getApp().globalData.domain}api/pay/Pay/GetPaySign?MallId=${getApp().globalData.mallId}&Id=${id}&Channel=${channel}&ResultUrl=${resultUrl}`)
      self.setData({
        payurl: strUrl,
        returnUrl: self.data.resultUrl,
      })
      // 调用支付接口
      self.requestPayment()
      return false
    },

    // 微信公小程序支付
    minpay: function (id, channel) {
      let self = this
      var resultUrl = encodeURIComponent(self.data.resultUrl)
      var strUrl = encodeURIComponent(`${getApp().globalData.domain}api/pay/Pay/GetPaySign?MallId=${getApp().globalData.mallId}&Id=${id}&Channel=${channel}&ResultUrl=${resultUrl}`)
      self.setData({
        payurl: strUrl,
        returnUrl: resultUrl,
      })
      // 判断是否登录，然后支付
      this.getUserOpenCode(function (code) {
        self.requestPayment(code)
      })
      return false
    },

    // 京东白条支付
    jdbtpay: function (id, channel) {
      let { planSelect } = this.data
      if (planSelect === null) return
      let resultUrl = encodeURIComponent(this.data.resultUrl)
      let strUrl = encodeURIComponent(`${getApp().globalData.domain}api/pay/Pay/GetPaySign?MallId=${getApp().globalData.mallId}&Id=${id}&Channel=${channel}&ResultUrl=${resultUrl}&PlanSelect=${planSelect}`)
      this.setData({
        payurl: strUrl,
        returnUrl: resultUrl,
      })
      // 调用支付接口
      this.requestPayment()
      return false
    },
    jdpay: function (id, channel) {
      let self = this
      // 获取当前页面路径
      var pages = getCurrentPages()
      var currentPage = pages[pages.length - 1]
      var url = currentPage.route
      var strUrl = `${getApp().globalData.domain + $SiteDomain + getApp().globalData.mallId}/jdpay?id=${id}&returnUrl=${encodeURIComponent(url)}`
      common.goRoutePage(strUrl)
      return false
    },

    // 点击支付
    requestPayment: function (code) {
      this.setData({
        loading: true,
        wxloading: true,
      })

      let self = this
      // 整理参数
      let { channel, payurl, returnUrl } = this.data
      let payurlStr = decodeURIComponent(payurl)

      // 小程序增加code参数

      if (channel == payChannel.WxMin || channel == payChannel.UmsMinPay || channel == payChannel.CCBWxMinPay) {
        payurlStr += `&code=${code}&LiteAppId=${getApp().globalData.appId}`
      } else if (channel == payChannel.WxPayNew) {// 这边方法进行修改
        // 一般来说这边都能去得到小程序openid，如果取不到，尝试从提供code，让后台进行交换
        var mnpOpenId = common.getCookie('_mnp_openid') || ''// 后台代码中排除undefined
        payurlStr += `&code=${code}&OpenId=${mnpOpenId}&LiteAppId=${getApp().globalData.appId}`
      }
      else if (channel == payChannel.QmfMinPay) {
        var mnpOpenId = common.getCookie('_mnp_openid') || ''// 后台代码中排除undefined
        payurlStr += `&code=${code}&OpenId=${mnpOpenId}&LiteAppId=${getApp().globalData.appId}`
      }
      else if (channel == payChannel.WxBusinessCirclePay) {
        var mnpOpenId = common.getCookie('_mnp_openid') || ''// 后台代码中排除undefined
        payurlStr += `&code=${code}&OpenId=${mnpOpenId}&LiteAppId=${getApp().globalData.appId}`
      }
      else if (channel == payChannel.InJoyWxMinPay) {
        var mnpOpenId = common.getCookie('_mnp_openid') || ''// 后台代码中排除undefined
        payurlStr += `&code=${code}&OpenId=${mnpOpenId}&LiteAppId=${getApp().globalData.appId}`
      }

      var posturl = payurlStr.split('?')[0]
      var postData = common.queryStringToObj(payurlStr.split('?')[1])

      common.invokeAPI(posturl, postData, {
        successCallback: function (res) {
          self.setData({
            loading: false,
          })
          if (res == null || res.d == null) return
          console.log(res)

          if (res.m != 1) {
            self.setData({
              isShowDiscountMcComfirm: true,
              customdata: res.e,
              resultUrl: postData.ResultUrl,
              isClick: false,
              wxloading: false,
            })
            return false
          }

          let { timeStamp, nonceStr, packageValue, signType, sign, OrderResultUrl, JdaPayUrl, PayOrderFlowId } = res.d

          if (channel == payChannel.WxMin || channel == payChannel.UmsMinPay || channel == payChannel.WxPayNew || channel == payChannel.CCBWxMinPay || channel == payChannel.QmfMinPay || channel == payChannel.WxBusinessCirclePay || channel == payChannel.InJoyWxMinPay) {
            wx.requestPayment({
              timeStamp: timeStamp,
              nonceStr: nonceStr,
              package: packageValue,
              signType: signType,
              paySign: sign,
              success: function (res) {
                self.setData({
                  isClick: false,
                  wxloading: false,
                })
                setTimeout(function () {
                  self.paySuccessEvent()
                  self.gotoPayResult({
                    url: OrderResultUrl,
                    routeType: 'reLaunch',
                  })
                }, 200)
                self.onUploadPayParamsResult({
                  errorMsg: JSON.stringify(res),
                  payStatus: 1,
                  payOrderFlowId: PayOrderFlowId,
                })
              },
              fail: function (err) {
                self.payFailEvent(err)
                self.setData({
                  isClick: false,
                  wxloading: false,
                })
                if (err.errMsg != 'requestPayment:fail cancel') {
                  setTimeout(function () {
                    self.gotoPayResult({
                      url: OrderResultUrl,
                      routeType: 'reLaunch',
                    })
                  }, 200)
                }
                self.onUploadPayParamsResult({
                  errorMsg: JSON.stringify(err),
                  payStatus: 2,
                  payOrderFlowId: PayOrderFlowId,
                })
                return false
              },
            })

          } else if (
            channel == payChannel.WxNosec ||
            channel == payChannel.CmbNoSecPay ||
            channel == payChannel.JdNoSecPay || channel == payChannel.WxPointNoSec
          ) {
            if (OrderResultUrl) {
              self.gotoPayResult({
                url: OrderResultUrl,
                routeType: 'reLaunch',
              })
            } else {
              self.gotoPayResult({
                url: returnUrl,
                routeType: 'reLaunch',
              })
            }
          } else if (channel == payChannel.JdBtPay) {
            if (JdaPayUrl) {
              self.closepal()
              self.setData({
                wxloading: false,
              })
              self.gotoPayResult({
                url: JdaPayUrl,
              })
            } else {
              self.gotoPayResult({
                url: returnUrl,
                routeType: 'reLaunch',
              })
            }
          }
        },
        errorCallback: function (res) {
          var errMsg = res.errMsg || res.e
          console.log(`errorCallback = ${JSON.stringify(res)}`)
          errMsg = errMsg == 'request:fail timeout' ? '请求超时,请重试' : (`${errMsg},请联系商场服务人员`)
          self.setData({
            isClick: false,
            wxloading: false,
            loading: false,
            isShowDiscountMcComfirm: true,
            showMask: false,
            customdata: errMsg,
          })
        },
      })
    },
    // 获取code
    getUserOpenCode: function (callback) {
      var self = this
      wx.login({
        success: function (data) {
          callback(data.code)
        },
        fail: function (err) {
          console.log('wx.login 接口调用失败，将无法正常使用开放接口等服务', err)
          self.setData({
            isClick: false,
            wxloading: false,
            isShowDiscountMcComfirm: true,
            showMask: false,
            customdata: err.errMsg,
          })
          // callback(err)
        },
      })
    },
    hideDiscountMcComformModel: function () {
      this.setData({
        isShowDiscountMcComfirm: false,
        showMask: true,

      })
      if (this.data.errorJump) {
        this.gotoPayResult({ url: this.data.resultUrl })
      }
    },
    zeroFill: function (str) {
      // 补零方法，str为数字字符串 ，不够补零
      if (str < 10) {
        str = `0${str}`
      }
      return str
    },
    hideChannelsConfirmModal: function () {
      this.setData({
        isShowChannelsConfirmModal: false,
      })
    },
    onUploadPayParamsResult: function (options) {
      const { errorMsg, payStatus, payOrderFlowId } = options
      common.invokeAPI(`${getApp().globalData.domain}api/pay/Pay/UploadPayParamsResult`, {
        MallId: getApp().globalData.mallId,
        DataSource: 10,
        PayOrderFlowId: payOrderFlowId,
        ComponentErrorMsg: errorMsg,
        ComponentPayStatus: payStatus,
      }, {
        successCallback: () => {

        },
        errorCallback: () => {

        },
      })
    },
    // 跳转支付结果页
    gotoPayResult (options = {}) {
      let url = ''
      let routeType = ''
      const { payOptions } = this.data
      if (payOptions?.callbackURL) {
        url = payOptions.callbackURL
        routeType = payOptions.routeType || ''
      } else {
        url = options.url
        routeType = options.routeType || ''
      }
      if (routeType) {
        // routeType, useH5, needAuth
        common.goRoutePage(url, routeType, false, false, {
          fail: () =>{
            this.closepal()
          },
        })
      } else {
        common.goRoutePage(url, '', false, false, {
          fail: () =>{

            this.closepal()
          },
        })
      }
    },
  },
})
