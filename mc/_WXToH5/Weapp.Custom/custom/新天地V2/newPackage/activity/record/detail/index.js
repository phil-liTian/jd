// views/activity/record/detail.js
import { getAmountExchangeRule } from '../../../../extra/apis/greenEnergy/greenEnergy'
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: app.globalData.statusBarHeight + 44,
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
      subtotal: '', //小计
      total: '', //合计
      proportion: -1,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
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
      })
      this.getAmountExchangeRule()
    },

    async getAmountExchangeRule() {
      await getAmountExchangeRule({
        MallID: getApp().globalData.mallId,
      })
        .then(res => {
          if (res.m == 1 && res.d.bizCode == 1) {
            this.setData({
              proportion: res.d.data.Proportion,
            })
          }
          this.getActivitySignDetail()
        })
        .catch(err => {
          this.getActivitySignDetail()
        })
    },

    getActivitySignDetail: function() {
      let detail = this.data.detail
      let orderState = this.data.orderState
      let orderStateStyle = this.data.orderStateStyle
      let timeDiff = this.data.timeDiff
      let payDetail = this.data.payDetail
      payDetail = this.domain + 'a/Pay/' + app.globalData.mallId + '/Pay/PayOrder?id='

      let that = this
      let postData = {
        MallID: app.globalData.mallId,
        PromotionID: this.data.promotionID,
        SessionID: this.data.sessionID,
        OrderID: this.data.oid,
      }
      common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Activity/GetActivitySignDetail', postData, {
        successCallback: function(res) {
          if (res && res.d) {
            detail = res.d
            let currentTime = detail.CurrentTime
            let now = Date.now()
            let couponDetailUrl = that.domain + 'a/coupon/' + app.globalData.mallId + '/MyCoupon/Details?couponID=' + detail.CouponID
            detail.couponDetailUrl = couponDetailUrl
            timeDiff = now - +new Date(currentTime)
            payDetail += detail.OrderNo
            detail.Photo = common.formatImgUrl(detail.Photo, 70, 70, 1, 100, '_raw')
            var activityDate = common.dateFormat(detail.ActivityDate, 'yyyy.MM.dd')
            var activityStartTime = common.dateFormat(detail.SessionStartTime, 'HH:mm')
            var activityEndTime = common.dateFormat(detail.SessionEndTime, 'HH:mm')
            var consumeDate = common.dateFormat(detail.ConsumeEndTime, 'yyyy.MM.dd')
            var consumeStartTime = common.dateFormat(detail.ConsumeStartTime, 'HH:mm')
            var consumeEndTime = common.dateFormat(detail.ConsumeEndTime, 'HH:mm')
            var orderTime = common.dateFormat(detail.OrderDateTime, 'yyyy.MM.dd HH:mm:ss')
            var signUpTime = common.dateFormat(detail.SignDateTime, 'yyyy.MM.dd HH:mm:ss')
            var vcodeUrl = detail.CodeUrl
            detail.activityDate = activityDate
            detail.activityTime = activityStartTime + '-' + activityEndTime
            detail.enterDate = consumeDate
            detail.enterTime = consumeStartTime + '-' + consumeEndTime
            detail.orderTime = orderTime
            detail.signUpTime = signUpTime
            let sessionType = res.d.SessionType
            if (sessionType == 3) {
              let start = common.dateFormat(res.d.SessionStartTime, 'yyyy.MM.dd HH:mm')
              let end = common.dateFormat(res.d.SessionEndTime, 'yyyy.MM.dd HH:mm')
              detail.activityDate = start + ' 至 ' + end
            } else {
              detail.activityDate = activityDate + ' ' + detail.activityTime
            }
            detail.codeImg = that.domain + 'a/home/' + vcodeUrl
            var orderStatus = res.d.OrderStatus
            if (orderStatus == 1) {
              orderState = '待审核'
            } else if (orderStatus == 2) {
              orderState = '待支付'
              orderStateStyle = 'waitpay'
              that.timeInterval()
            } else if (orderStatus == 3) {
              orderState = '已支付'
            } else if (orderStatus == 4) {
              orderState = '已退款'
            } else if (orderStatus == 5) {
              orderState = '退款失败'
            } else if (orderStatus == 6) {
              orderState = '订单关闭'
            } else if (orderStatus == 7) {
              orderState = '已退还'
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
            let subtotal, total
            switch (detail.PayType) {
              case 1:
                subtotal = `${detail.Bonus}${that.data.jifen}`
                break
              case 2:
                subtotal = that.data.proportion > 0 ? `${(detail.Amount * 1000 * that.data.proportion) / 1000}绿心` : `${detail.Amount}元`
                if (detail.BenefitAmout > 0) {
                  let result = detail.Amount - detail.BenefitAmout < 0 ? 0 : (detail.Amount - detail.BenefitAmout).toFixed(2)
                  total = that.data.proportion > 0 ? (result * 1000 * that.data.proportion) / 1000 + '绿心' : result + '元'
                }
                break
              case 3:
                subtotal = `${detail.Bonus}${that.data.jifen}+${
                  that.data.proportion > 0 ? (that.data.proportion * (detail.Amount * 1000)) / 1000 + '绿心' : detail.Amount + '元'
                }`
                if (detail.BenefitAmout > 0) {
                  let payAmount = detail.Amount - detail.BenefitAmout < 0 ? 0 : (detail.Amount - detail.BenefitAmout).toFixed(2)
                  total = `${detail.Bonus}${that.data.jifen}+${
                    that.data.proportion > 0 ? (that.data.proportion * (payAmount * 1000)) / 1000 + '绿心' : payAmount + '元'
                  }`
                }
                break
              default:
                break
            }
            that.setData({
              detail: detail,
              orderState: orderState,
              orderStateStyle: orderStateStyle,
              timeDiff: timeDiff,
              payDetail: payDetail,
              subtotal,
              total,
            })
          }
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    timeInterval: function() {
      var self = this
      var setTimeInterval = setInterval(function() {
        self.countDown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },

    countDown: function() {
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
      let times = '请在' + minutes + '分' + seconds + '秒内完成支付，超时将取消订单'
      this.setData({
        timer: timer,
        times: times,
      })
      if (minutes == 0 && seconds == 0) {
        let self = this
        this.setData({
          timer: 0,
        })
        clearInterval(this.data.setTimeInterval)
        setTimeout(function() {
          self.refresh()
        }, 1000)
      }
    },

    refresh: function() {
      console.log('倒计时结束刷新页面')
      //倒计时结束刷新页面
      this.getActivitySignDetail()
    },

    showAlert: function() {
      this.setData({
        isHiddenAlert: false,
      })
    },

    closeAlert: function() {
      this.setData({
        isHiddenAlert: true,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.popPay = this.selectComponent('#popPay')
    },

    gotoPay: function() {
      console.log(JSON.stringify(this.data.detail))
      let payUrl = this.data.detail.PayUrl
      let id = this.getQueryString(payUrl, 'id')
      this.popPay.accquireOrderInfo(id)
      this.setData({
        isShow: true,
      })
    },

    getQueryString: function(payUrl, name) {
      var reg = new RegExp('(^|&)' + name + '=([^&]*)(&|$)', 'i')
      var num = payUrl.indexOf('?')
      payUrl = payUrl.substr(num + 1).match(reg)
      if (payUrl != null) return unescape(payUrl[2])
      return null
    },

    closepal: function() {
      this.setData({
        isShow: false,
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      let detail = this.data.detail
      if (detail.CurrentTime) {
        console.log('onShow')
        let timeDiff = this.data.timeDiff
        let dateNow = Date.now() - timeDiff
        let currentTime =
          new Date(dateNow).toLocaleDateString() +
          ' ' +
          new Date(dateNow).getHours() +
          ':' +
          new Date(dateNow).getMinutes() +
          ':' +
          new Date(dateNow).getSeconds()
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
    onHide: function() {
      this.setData({
        timer: 0,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.setData({
        timer: 0,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  }),
)
