const { formatMoney } = require('../../../extra/extraUtils/money')
// views/activity/record/detail.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

const formatRecordTime = value => {
  if (!value) return ''
  const hour = Number(common.dateFormat(value, 'H'))
  const minute = Number(common.dateFormat(value, 'm'))
  if (!Number.isFinite(hour) || !Number.isFinite(minute)) return ''
  // 设计稿中 12:00 展示为下午12:00。
  const period = hour < 12 ? '上午' : '下午'
  return `${period + (hour % 12 || 12)}:${common.dateFormat(value, 'mm')}`
}

const formatRecordDate = (value, includeTime = false) => {
  if (!value) return ''
  const time = formatRecordTime(value)
  if (!time) return ''
  const date = common.dateFormat(value, 'yyyy年M月d日')
  return date + (includeTime ? time : '')
}

const formatRecordRange = (start, end) => {
  const startDate = formatRecordDate(start)
  const endDate = formatRecordDate(end)
  const startTime = formatRecordTime(start)
  const endTime = formatRecordTime(end)
  if (!startDate || !endDate) return ''
  return `${startDate + startTime} – ${startDate === endDate ? '' : endDate}${endTime}`
}

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      promotionID: -1,
      sessionID: -1,
      oid: -1,
      detail: {},
      orderStateStyle: '',
      orderStateTag: 'rcd-tag-grey', // 订单状态标签配色（Figma 标签实例 I3480:38596;3:17968;3:17465）
      orderState: '',
      isHiddenAlert: true,
      setTimeInterval: '',
      timer: 0,
      timeDiff: 0,
      payDetail: '',
      customQuanData: {}, //券组件数据
      isShowCancel: true, // 是否显示取消
      refundOrderShow: false, // 是否显示退款弹框
      activiTimeShow: false, // 活动时间全展示
      enterTimeShow: false, // 入场时间全展示
      activiTimeList: [],
      enterTimeList: [],
      refundBtnStr: '取消报名',
      refundDialogStr: '确定取消活动并申请退款吗？',
      refundBtnStyle: '',
      subtotal: '', //小计
      total: '', //合计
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
    },

    cancelOrder: function () {
      let that = this
      this.setData({
        cancelOrderShow: false,
      })
      let postData = {
        MallID: getApp().globalData.mallId,
        ActivityID: this.data.promotionID,
        OrderID: this.data.oid,
        CancelType: this.data.detail.PayType != 0 && this.data.detail.OrderStatus == 2 ? 1 : 2,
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

    cancelOrderCancel: function () {
      this.setData({
        cancelOrderShow: false,
      })
    },

    preventCancelModalMove: function () {},

    getActivitySignDetail: function () {
      let detail = this.data.detail
      let orderState = this.data.orderState
      let orderStateStyle = this.data.orderStateStyle
      let orderStateTag = this.data.orderStateTag
      let refundBtnStr = this.data.refundBtnStr
      let refundDialogStr = this.data.refundDialogStr
      let refundBtnStyle = ''
      let timeDiff = this.data.timeDiff
      let payDetail = this.data.payDetail
      payDetail = `${this.domain}a/Pay/${getApp().globalData.mallId}/Pay/PayOrder?id=`

      let that = this
      let postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: this.data.promotionID,
        SessionID: this.data.sessionID,
        OrderID: this.data.oid,
        Version: 1,
      }
      wx.showLoading({
        title: '加载中',
      })
      common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetActivitySignDetail`, postData, {
        successCallback: function (res) {
          wx.hideLoading()
          if (res && res.d) {
            detail = res.d
            let currentTime = detail.CurrentTime
            let now = Date.now()
            let couponDetailUrl = `${that.domain}a/coupon/${getApp().globalData.mallId}/MyCoupon/Details?couponID=${detail.CouponID}`
            detail.couponDetailUrl = couponDetailUrl
            timeDiff = now - +new Date(currentTime)
            payDetail += detail.OrderNo
            detail.Photo = common.formatImgUrl(detail.Photo, 70, 70, 1, 80, 'jpg')
            var activityDate = formatRecordDate(detail.ActivityDate)
            var activityStartTime = formatRecordTime(detail.SessionStartTime)
            var activityEndTime = formatRecordTime(detail.SessionEndTime)
            var consumeDate = formatRecordDate(detail.ConsumeEndTime)
            var consumeStartTime = formatRecordTime(detail.ConsumeStartTime)
            var consumeEndTime = formatRecordTime(detail.ConsumeEndTime)
            var orderTime = formatRecordDate(detail.OrderDateTime, true)
            var signUpTime = formatRecordDate(detail.SignDateTime, true)
            var vcodeUrl = detail.CodeUrl
            detail.CodeUrl = common.isNullOrEmpty(detail.CodeUrl) ? '' : detail.CodeUrl
            detail.activityDate = activityDate
            detail.activityTime = `${activityStartTime} – ${activityEndTime}`
            detail.enterDate = consumeDate
            detail.enterTime = `${consumeStartTime} – ${consumeEndTime}`
            detail.orderTime = orderTime
            detail.signUpTime = signUpTime
            const firstSession = detail.SessionComfirmList && detail.SessionComfirmList[0]
            const headStart = firstSession ? firstSession.SessionStartTime : detail.SessionStartTime
            const headEnd = firstSession ? firstSession.SessionEndTime : detail.SessionEndTime
            detail.headPeriod = headStart && headEnd
              ? `${formatRecordDate(headStart)} ${common.dateFormat(headStart, 'HH:mm')}–${common.dateFormat(headEnd, 'HH:mm')}`
              : ''
            let sessionType = res.d.SessionType
            if (sessionType == 3) {
              let start = formatRecordDate(res.d.SessionStartTime, true)
              let end = formatRecordDate(res.d.SessionEndTime, true)
              detail.activityDate = `${start} 至 ${end}`
            }
            detail.codeImg = `${that.domain}a/home/${vcodeUrl}`
            var orderStatus = res.d.OrderStatus
            if (orderStatus == 1) {
              orderState = '待审核'
              orderStateTag = 'rcd-tag-amber'
            } else if (orderStatus == 2) {
              orderState = '待支付'
              orderStateStyle = 'waitpay'
              orderStateTag = 'rcd-tag-amber'
              that.timeInterval()
            } else if (orderStatus == 3) {
              orderState = '已支付'
              orderStateTag = 'rcd-tag-green'
              refundBtnStr = res.d.PayType == 0 ? '取消报名' : '取消报名'
              refundDialogStr = res.d.PayType == 0 ? '取消报名将放弃活动参与资格，确定么？' : '确定提交取消报名吗？'
            } else if (orderStatus == 4) {
              orderState = '已退款'
              orderStateTag = 'rcd-tag-grey'
            } else if (orderStatus == 5) {
              orderState = '退款失败'
              orderStateTag = 'rcd-tag-red'
            } else if (orderStatus == 6) {
              orderState = '订单取消'
              orderStateTag = 'rcd-tag-grey'
            } else if (orderStatus == 7) {
              orderState = '已退还'
              orderStateTag = 'rcd-tag-grey'
            } else if (orderStatus == 8) {
              orderState = '退还中...'
              orderStateTag = 'rcd-tag-amber'
            } else if (orderStatus == 9) {
              orderState = '已退还'
              orderStateTag = 'rcd-tag-grey'
            } else if (orderStatus == 10) {
              orderState = '已支付'
              orderStateTag = 'rcd-tag-green'
              refundBtnStr = '取消报名'
              refundDialogStr = '确定要重新发起取消报名申请吗？'
            } else if (orderStatus == 11) {
              orderState = '已支付'
              orderStateTag = 'rcd-tag-green'
              refundBtnStr = '撤销取消报名申请'
              refundDialogStr = '确定要撤销取消报名申请吗？'
            }
            detail.vcodeState = '未使用'
            detail.vcodeStateStyle = 'notuse'
            if (detail.IsExpire) {
              detail.vcodeState = '已过期'
              detail.vcodeStateStyle = ''
            }
            if (detail.IsUseCoupon) {
              detail.vcodeState = '已使用'
              detail.vcodeStateStyle = 'hasuse'
            }
            if (!common.isNullOrEmpty(detail.CodeUrl)) {
              that.handleQuanData(detail)
            }
            let sessionComfirmList = detail.SessionComfirmList
            let activiTimeList = []
            let enterTimeList = []
            if (sessionComfirmList && sessionComfirmList.length > 0) {
              sessionComfirmList.forEach((item, index) => {
                let activi = {}
                activi.time = formatRecordRange(item.SessionStartTime, item.SessionEndTime)
                activi.date = formatRecordDate(item.SessionStartTime)
                activi.timeRange = `${formatRecordTime(item.SessionStartTime)} – ${formatRecordDate(item.SessionStartTime) === formatRecordDate(item.SessionEndTime) ? '' : formatRecordDate(item.SessionEndTime)}${formatRecordTime(item.SessionEndTime)}`
                activi.arrow = index == 0 && sessionComfirmList.length > 1 ? '' : 'noarrow'
                activi.diaplay = index == 0 ? true : false
                activi.name = item.Name
                activiTimeList.push(activi)
                let enter = {}
                enter.time = formatRecordRange(item.EnterStartTime, item.EnterEndTime)
                enter.date = formatRecordDate(item.EnterStartTime)
                enter.timeRange = `${formatRecordTime(item.EnterStartTime)} – ${formatRecordDate(item.EnterStartTime) === formatRecordDate(item.EnterEndTime) ? '' : formatRecordDate(item.EnterEndTime)}${formatRecordTime(item.EnterEndTime)}`
                enter.arrow = index == 0 && sessionComfirmList.length > 1 ? '' : 'noarrow'
                enter.diaplay = index == 0 ? true : false
                enterTimeList.push(enter)
              })
            }
            let subtotal, total
            switch (detail.PayType) {
            case 1:
              subtotal = `${detail.Bonus}${that.data.jifen}`
              break
            case 2:
              subtotal = `${formatMoney(detail.Amount)}元`
              if (detail.BenefitAmout > 0) {
                total = `${detail.Amount - detail.BenefitAmout < 0 ? 0 : (detail.Amount - detail.BenefitAmout).toFixed(2)}元`
              }
              break
            case 3:
              subtotal = `${detail.Bonus}${that.data.jifen}+${formatMoney(detail.Amount)}元`
              if (detail.BenefitAmout > 0) {
                let payAmount = detail.Amount - detail.BenefitAmout < 0 ? 0 : (detail.Amount - detail.BenefitAmout).toFixed(2)
                total = `${detail.Bonus}${that.data.jifen}+${payAmount}元`
              }
              break
            default:
              break
            }

            that.setData({
              detail: detail,
              orderState: orderState,
              orderStateStyle: orderStateStyle,
              orderStateTag: orderStateTag,
              refundBtnStr: refundBtnStr,
              refundDialogStr: refundDialogStr,
              refundBtnStyle: refundBtnStyle,
              timeDiff: timeDiff,
              payDetail: payDetail,
              activiTimeList,
              enterTimeList,
              subtotal,
              total,
            })
          }
        },
        errorCallback: function (res) {
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    //处理券组件数据
    handleQuanData: function (data) {
      var GoodsInfos = data.GoodsInfos
      var order_status = data.IsExpire || data.IsUseCoupon
      this.setData({
        customQuanData: {
          BusinessIDList: [data.OrderNo],
          showCustomCode: true,
          recordTicket: true,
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
      var nowTimw = new Date(this.data.detail.CurrentTime) //当前时间
      var expireTime = new Date(this.data.detail.OrderExpireTime) //过期时间
      var timeDifference = expireTime.getTime() - nowTimw.getTime() - timer //时间差的毫秒数
      var leave1 = timeDifference % (24 * 3600 * 1000)
      //计算相差分钟数
      var leave2 = leave1 % (3600 * 1000) //计算小时数后剩余的毫秒数
      var minutes = Math.floor(leave2 / (60 * 1000))
      //计算相差秒数
      var leave3 = leave2 % (60 * 1000) //计算分钟数后剩余的毫秒数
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
        this.setData({
          timer: 0,
        })
        clearInterval(this.data.setTimeInterval)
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
      // if (this.data.detail.OrderStatus != 10) {
        
      // }

      this.setData({
        refundOrderShow: true,
      })
    },
    refundCancel: function () {
      this.setData({
        refundOrderShow: false,
      })
    },
    refundOrder: function () {
      // 退款被拒绝后可重新提交退款申请
      // if (this.data.detail.OrderStatus == 10) {
      //   return
      // }
      let that = this
      let postData = {
        MallID: getApp().globalData.mallId,
        ActivityID: this.data.promotionID,
        OrderID: this.data.oid,
        IsCancelRefund: this.data.detail.OrderStatus == 11 ? true : false,
      }

      common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}RefundOrder`, postData, {
        successCallback: function (res) {
          that.getActivitySignDetail()
          that.setData({
            refundOrderShow: false,
          })
        },
        errorCallback: function (res) {
          common.showToast(res.e ? res.e : res.errMsg)
        },
      })
    },

    refresh: function () {
      //倒计时结束刷新页面
      this.getActivitySignDetail()
    },

    showAlert: function (e) {
      let VCode = e.currentTarget.dataset.code,
        logourl = e.currentTarget.dataset.logourl,
        name = e.currentTarget.dataset.name

      this.setData({
        customQuanData: {
          quanCode: VCode,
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

    gotoPay: function () {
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

    activiTimeTap: function () {
      let activiTimeList = this.data.activiTimeList
      let activiTimeShow = this.data.activiTimeShow
      activiTimeList.forEach((element, index) => {
        if (index == 0) {
          element.arrow = activiTimeShow ? '' : 'open'
        } else {
          element.diaplay = !element.diaplay
        }
      })
      this.setData({
        activiTimeList,
        activiTimeShow: !activiTimeShow,
      })
    },

    enterTimeTap: function () {
      let enterTimeList = this.data.enterTimeList
      let enterTimeShow = this.data.enterTimeShow
      enterTimeList.forEach((element, index) => {
        if (index == 0) {
          element.arrow = enterTimeShow ? '' : 'open'
        } else {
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
        let timeDiff = this.data.timeDiff
        let dateNow = Date.now() - timeDiff
        let currentTime =
          `${new Date(dateNow).toLocaleDateString() 
          } ${ 
            new Date(dateNow).getHours() 
          }:${ 
            new Date(dateNow).getMinutes() 
          }:${ 
            new Date(dateNow).getSeconds()}`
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
      wx.stopPullDownRefresh()
      this.getActivitySignDetail()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
  })
)
