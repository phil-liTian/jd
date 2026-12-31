// views/activity/record/detail.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
import {getActivityOrderInfo, getActivitySignDetail,cancelBindActivityTicketID} from '../../../extra/apis/activity'
const app = getApp()

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    promotionID: -1,
    sessionID: -1,
    oid: -1,
    detail: {},
    orderStateStyle: '',
    orderState: '',
    isHiddenAlert: true,
    setTimeInterval: '',
    timer: 0,
    timeDiff: 0,
    payDetail: '',
    customQuanData: {}, // 券组件数据
    isShowCancel: true, // 是否显示取消
    refundOrderShow: false, // 是否显示退款弹框
    activiTimeShow: false,// 活动时间全展示
    enterTimeShow: false, // 入场时间全展示
    activiTimeList: [],
    enterTimeList: [],
    refundBtnStr: '申请退款',
    refundDialogStr: '确定取消活动并申请退款吗？',
    refundBtnStyle: '',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let promotionID = options.id
    let sessionID = ''
    if (options.sessionid) {
      sessionID = options.sessionid
    }
    let oid = options.oid
    this.setData({
      promotionID: promotionID,
      sessionID: sessionID,
      oid: oid,
      jifen: getApp().globalData.jifen,
    })
    this.getActivitySignDetail()
    this.getSignList()
    this.getConfig()
  },
  getConfig () {
    const {promotionID, oid} = this.data
    getActivityOrderInfo({
      orderID: oid,
      promotionID: promotionID,
    }).then(res => {
      if(res.d.bizCode === 1){
        const {signOrderID,ticketOrderID,signID,signPromotionID,type} = res.d.data
        if(!signPromotionID) {
          return
        }
        this.setData({
          signOrderID,
          signPromotionID,
          bookingsId: signPromotionID,
          isBooked: signOrderID && ticketOrderID,
          customOrderType: +oid === +signOrderID || type ===2? 'sign': +oid === +ticketOrderID? 'buy':'',
        })
        if(this.data.isBooked){
          this.getBookingsOrder(signOrderID,signID,signPromotionID)
        }
      }

    })
  },
  getBookingsOrder (OrderID,SessionID,PromotionID){
    getActivitySignDetail({
      OrderID,
      SessionID,
      PromotionID,
    }).then(res => {
      if(res.d){
        this.setData({
          bookingsStartTime: common.dateFormat(res.d.SessionStartTime, 'yyyy年MM月dd日 HH:mm'),
          bookingsEndTime: common.dateFormat(res.d.SessionEndTime, 'HH:mm'),
          bookingsCanCancel: res.d.IsShowRefundBtn,
        })
      }
    })
  },
  getSignList (){
    var postData = {
      MallID: getApp().globalData.mallId,
      PageIndex: 1,
      PageSize: 1,
      Version: 1,
    }
    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetSignListV2`, postData, {
      successCallback:  (res)=> {
        if (res.d) {
          this.setData({
            isSupportBilling: res.d.IsSupportBilling,
          })
        }
      },
    })
  },

  cancelOrder: function () {
    let that = this
    let postData = {
      MallID: getApp().globalData.mallId,
      ActivityID: this.data.promotionID,
      OrderID: this.data.oid,
      CancelType: this.data.detail.PayType!=0 && this.data.detail.OrderStatus==2 ? 1 : 2,
    }

    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}CancelOrder`, postData, {
      successCallback: function (res) {
        if (res && res.d) {
          common.showToast('取消成功')
          that.getActivitySignDetail()
          that.setData({
            isShowCancel: false,
          })
        }
      },
      errorCallback: function (res) {
        common.showToast(res.e ? res.e : res.errMsg)
      },
    })
  },

  getActivitySignDetail: function () {
    let detail = this.data.detail
    let orderState = this.data.orderState
    let orderStateStyle = this.data.orderStateStyle
    let refundBtnStr = this.data.refundBtnStr
    let refundDialogStr = this.data.refundDialogStr
    let refundBtnStyle = this.data.refundBtnStyle
    let timeDiff = this.data.timeDiff
    let payDetail = this.data.payDetail
    payDetail = `${this.domain}a/Pay/${getApp().globalData.mallId}/Pay/PayOrder?id=`
    
    let that = this
    let postData = {
      MallID: getApp().globalData.mallId,
      PromotionID: this.data.promotionID,
      SessionID: this.data.sessionID,
      OrderID: this.data.oid,
    }
    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetActivitySignDetail`, postData, {
      successCallback: function (res) {
        if (res && res.d) {
          detail = res.d
          let currentTime = detail.CurrentTime
          let now = Date.now()
          let couponDetailUrl = `${that.domain}a/coupon/${getApp().globalData.mallId}/MyCoupon/Details?couponID=${detail.CouponID}`
          detail.couponDetailUrl = couponDetailUrl
          timeDiff = now - (+new Date(currentTime))     
          payDetail += detail.OrderNo
          detail.Photo = common.formatImgUrl(detail.Photo, 160, 200, 1, 100, '_raw')
          var activityDate = common.dateFormat(detail.ActivityDate, 'yyyy年MM月dd日')
          var activityStartTime = common.dateFormat(detail.SessionStartTime, 'HH:mm')
          var activityEndTime = common.dateFormat(detail.SessionEndTime, 'HH:mm')
          var consumeDate = common.dateFormat(detail.ConsumeEndTime, 'yyyy年MM月dd日')
          var consumeStartTime = common.dateFormat(detail.ConsumeStartTime, 'HH:mm')
          var consumeEndTime = common.dateFormat(detail.ConsumeEndTime, 'HH:mm')
          var orderTime = common.dateFormat(detail.OrderDateTime, 'yyyy-MM-dd HH:mm:ss')
          var signUpTime = common.dateFormat(detail.SignDateTime, 'yyyy-MM-dd HH:mm:ss')
          var vcodeUrl = detail.CodeUrl
					detail.CodeUrl = common.isNullOrEmpty(detail.CodeUrl) ? '' : detail.CodeUrl
          detail.activityDate = activityDate
          detail.activityTime = `${activityStartTime}-${activityEndTime}`
          detail.enterDate = consumeDate
          detail.enterTime = `${consumeStartTime}-${consumeEndTime}`
          detail.orderTime = orderTime
          detail.signUpTime = signUpTime
          let sessionType = res.d.SessionType
          if (sessionType == 3) {
            let start = common.dateFormat(res.d.SessionStartTime, 'yyyy-MM-dd HH:mm')
            let end = common.dateFormat(res.d.SessionEndTime, 'yyyy-MM-dd HH:mm')
            detail.activityDate = `${start} 至 ${end}`
          }
          detail.codeImg = `${that.domain}a/home/${vcodeUrl}`
          var orderStatus = res.d.OrderStatus
          if (orderStatus == 1) {
            orderState = '待审核'
          } else if (orderStatus == 2) {
            orderState = '待支付'
            orderStateStyle = 'waitpay'
            that.timeInterval()
          } else if (orderStatus == 3) {
            orderState = '已支付'
            refundBtnStr = '申请退款'
          } else if (orderStatus == 4) {
            orderState = '已退款'
          } else if (orderStatus == 5) {
            orderState = '退款失败'
          } else if (orderStatus == 6) {
            orderState = '订单关闭'
          } else if (orderStatus == 7) {
            orderState = '已退还'
          } else if (orderStatus == 8) {
            orderState = '退还中...'
          } else if (orderStatus == 9) {
            orderState = '已退还'
          } else if (orderStatus == 10) {
            orderState = '已支付'
            refundBtnStr = '退款审核被驳回'
            refundBtnStyle = 'reject'
          } else if (orderStatus == 11) {
            orderState = '已支付'
            refundBtnStr = '退款审核中...撤销退款申请'
            refundDialogStr = '确定要取消退款申请吗？'
          }
          detail.vcodeState = '未使用'
          detail.vcodeStateStyle = 'notuse'
          if (detail.IsExpire){
            detail.vcodeState = '已过期'
            detail.vcodeStateStyle = ''
          }
          if (detail.IsUseCoupon) {
            detail.vcodeState = '已使用'
            detail.vcodeStateStyle = 'hasuse'
          }
					if (!common.isNullOrEmpty(detail.CodeUrl)){
						 that.handleQuanData(detail)
					}
          let sessionComfirmList = detail.SessionComfirmList
          let activiTimeList = []
          let enterTimeList = []
          if(sessionComfirmList && sessionComfirmList.length > 0) {
            sessionComfirmList.forEach((item,index) => {
              let activi = {}
              activi.time = `${common.dateFormat(item.SessionStartTime, 'yyyy年MM月dd日 HH:mm')}-${common.dateFormat(item.SessionEndTime, 'HH:mm')}`
              activi.arrow = index == 0 ? '' : 'noarrow'
              activi.diaplay = index == 0 ? true : false
              activiTimeList.push(activi)
              let enter = {}
              enter.time = `${common.dateFormat(item.EnterStartTime, 'yyyy年MM月dd日 HH:mm')}-${common.dateFormat(item.EnterEndTime, 'HH:mm')}`
              enter.arrow = index == 0 ? '' : 'noarrow'
              enter.diaplay = index == 0 ? true : false
              enterTimeList.push(enter)
            })
          }
					
          that.setData({
            detail: detail,
            orderState: orderState,
            orderStateStyle: orderStateStyle,
            refundBtnStr: refundBtnStr,
            refundDialogStr: refundDialogStr,
            refundBtnStyle: refundBtnStyle,
            timeDiff: timeDiff,
            payDetail: payDetail,
            activiTimeList,
            enterTimeList,
          })
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
	// 处理券组件数据
	handleQuanData:function (data) {
		var GoodsInfos = data.GoodsInfos
		var order_status = data.IsExpire || data.IsUseCoupon
		this.setData({
      customQuanData: {
        BusinessIDList: [data.OrderNo],
        showCustomCode: true,
        pageRef: this,
        pageUrl: this.pageUrl,
        maxDisplay: 2,
      },
		})
	},
  timeInterval: function () {
    var self = this
    var setTimeInterval = setInterval(function () {
      self.countDown()
    }, 1000)
    self.setData({
      setTimeInterval: setTimeInterval,
    })
  },

  countDown: function () {
    let timer = this.data.timer
    var nowTimw = new Date(this.data.detail.CurrentTime)// 当前时间
    var expireTime = new Date(this.data.detail.OrderExpireTime)// 过期时间
    var timeDifference = expireTime.getTime() - nowTimw.getTime() - timer  // 时间差的毫秒数
    var leave1 = timeDifference % (24 * 3600 * 1000)
    // 计算相差分钟数
    var leave2 = leave1 % (3600 * 1000)        // 计算小时数后剩余的毫秒数
    var minutes = Math.floor(leave2 / (60 * 1000))
    // 计算相差秒数
    var leave3 = leave2 % (60 * 1000)      // 计算分钟数后剩余的毫秒数
    var seconds = Math.round(leave3 / 1000)
    if (minutes <= 0) {
      minutes = 0
    }
    if (seconds == 60) {
      minutes += 1
      seconds = 0
    }
    if (minutes == 0 && seconds <= 0) {
      seconds = 0
    }
    timer += 1000
    let times = `请在${minutes}分${seconds}秒内完成支付，超时将取消订单`
    let showtimes = `${minutes}分${seconds}秒`
    this.setData({
      timer: timer,
      times: times,
      showtimes: showtimes,
    })
    if (minutes == 0 && seconds == 0) {
      let self = this
      setTimeout(function () {
        self.refresh()
      }, 1000)
    }
  },

  cancel: function () {
    this.setData({
      cancelOrderShow: true,
    })
  },

  refund: function () {
    if(this.data.detail.OrderStatus != 10) {
      this.setData({
        refundOrderShow: true,
      })
    }
  },
  refundCancel: function () {
    this.setData({
      refundOrderShow: false,
    })
  },
  refundOrder: function (e,oid,promotionID) {
    if(this.data.detail.OrderStatus == 10) { return }
    let that = this
    let postData = {
      MallID: getApp().globalData.mallId,
      ActivityID: promotionID || this.data.promotionID,
      OrderID: oid || this.data.oid,
      IsCancelRefund: this.data.detail.OrderStatus == 11 ? true : false,
    }

    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}RefundOrder`, postData, {
      successCallback: function (res) {
        that.getActivitySignDetail()
        if(!oid) {
          that.setData({
            refundOrderShow: false,
          })
        }
      },
      errorCallback: function (res) {
        common.showToast(res.e ? res.e : res.errMsg)
      },
    })
  },

  refresh: function () {
    console.log('倒计时结束刷新页面')
    // 倒计时结束刷新页面
    this.setData({
      timer: 0,
    })
    clearInterval(this.data.setTimeInterval)
    this.getActivitySignDetail()
  },

  showAlert: function (e) {
    let VCode = e.currentTarget.dataset.code,
    logourl = e.currentTarget.dataset.logourl,
    name = e.currentTarget.dataset.name
    
    this.setData({
      customQuanData: {
				quanCode:VCode,
				// quanCode: VCode{
				// 	VCode
        //   // isDefaultPics: true,
        //   // LogoList: [logourl],
        //   // Name: name,
        //   // Subtitle: '',
        //   // // ShowType: 1,
        //   // GetInfoGroupCouponList: [{
        //   //   VCode: VCode,
        //   //   // IsPwdForVerify: false,
        //   //   // UseState: 3,
        //   //   // State: 3,
        //   // }]
        // }
      },
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    this.popPay = this.selectComponent('#popPay')
  },

  gotoPay: function (){
    console.log(JSON.stringify(this.data.detail))
    let payUrl = this.data.detail.PayUrl
    let id = this.getQueryString(payUrl, 'id')
    this.popPay.accquireOrderInfo(id)
    this.setData({
      isShow: true,
    })
  },

  getQueryString: function (payUrl, name) {
    var reg = new RegExp(`(^|&)${name}=([^&]*)(&|$)`, 'i')
    var num = payUrl.indexOf('?')
    payUrl = payUrl.substr(num + 1).match(reg)
    if (payUrl != null) return unescape(payUrl[2])
    return null
  },

  closepal: function () {
    this.setData({
      isShow: false,
    })
  },

  activiTimeTap:function () {
    let activiTimeList = this.data.activiTimeList
    let activiTimeShow = this.data.activiTimeShow
    activiTimeList.forEach((element,index) => {
      if(index == 0) {
        element.arrow = activiTimeShow ? '' : 'open'
      }else {
        element.diaplay = !element.diaplay
      }
    })
    this.setData({
      activiTimeList,
      activiTimeShow: !activiTimeShow,
    })
  },

  enterTimeTap:function () {
    let enterTimeList = this.data.enterTimeList
    let enterTimeShow = this.data.enterTimeShow
    enterTimeList.forEach((element,index) => {
      if(index == 0) {
        element.arrow = enterTimeShow ? '' : 'open'
      }else {
        element.diaplay = !element.diaplay
      }
    })
    this.setData({
      enterTimeList,
      enterTimeShow: !enterTimeShow,
    })
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    let detail = this.data.detail
    if (detail.CurrentTime) {
      console.log('onShow')
      let timeDiff = this.data.timeDiff
      let dateNow = Date.now() - timeDiff
      let currentTime = `${new Date(dateNow).toLocaleDateString()} ${new Date(dateNow).getHours()}:${new Date(dateNow).getMinutes()}:${new Date(dateNow).getSeconds()}`
      detail.CurrentTime = currentTime
      this.setData({
        detail: detail,
      })
      this.timeInterval()
    }
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    this.setData({
      timer: 0,
    })
    clearInterval(this.data.setTimeInterval)
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    this.setData({
      timer: 0,
    })
    clearInterval(this.data.setTimeInterval)
  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },
  invoice: function () {
    let myActivity = `${this.domain}a/hui/${getApp().globalData.mallId}/activity/invoice`
    common.goRoutePage(myActivity)
  },
  invoiceRecord: function () {
    let myActivity = `${this.domain}a/invoicecenter/${getApp().globalData.mallId}/invoice/list/index`
    common.goRoutePage(myActivity)
  },
  bookingsHandler () {
    const {domain,mallId} = getApp().globalData
    const {bookingsId, oid,sessionID,promotionID} = this.data
    common.goRoutePage(`${domain}a/hui/${mallId}/activity/detailV2?id=${bookingsId}&buyIds=${JSON.stringify([oid])}&buySessionId=${JSON.stringify([sessionID])}&buyActivityId=${promotionID}`)
  },
  cancelOrderHandler () {
    cancelBindActivityTicketID({
      ticketOrderID: this.data.oid,
    }).then(res => {
      if(res.d.bizCode === 1){
        common.showToast('取消成功')
        this.getConfig()
        this.refundOrder({},this.data.signOrderID, this.data.signPromotionID)
      }
    })
  },
}))
