// views/activity/record/detail.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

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
      refundBtnStr: '申请退款',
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
    cropImageFromUrl (imageUrl, cropBox) {
      return new Promise((resolve, reject) => {
        wx.nextTick(() => {
          const query = wx.createSelectorQuery().in(this)
          query
            .select('#cropCanvas')
            .fields({ node: true, size: true })
            .exec((res) => {
              if (!res || !res[0] || !res[0].node) {
                return reject(new Error('未找到 Canvas 元素'))
              }
              const canvas = res[0].node
              const ctx = canvas.getContext('2d')

              const dpr = wx.getSystemInfoSync().pixelRatio || 1

              // 对坐标和尺寸取整，避免小数像素产生缝隙
              const sx = Math.max(0, Math.round(cropBox.x))
              const sy = Math.max(0, Math.round(cropBox.y))
              const sWidth = Math.max(1, Math.round(cropBox.width))
              const sHeight = Math.max(1, Math.round(cropBox.height))
              // 将画布放大到物理像素尺寸，并在 context 上缩放回逻辑像素
              canvas.width = sWidth * dpr
              canvas.height = sHeight * dpr
              ctx.scale(dpr, dpr)

              const img = canvas.createImage()
              img.onload = () => {
                // 确保裁剪区域在源图内
                const srcW = Math.min(sWidth, img.width - sx)
                const srcH = Math.min(sHeight, img.height - sy)

                ctx.clearRect(0, 0, sWidth, sHeight)
                ctx.drawImage(img, sx, sy, srcW, srcH, 0, 0, sWidth, sHeight)

                // 导出时用物理像素尺寸，避免缩放引入缝隙
                wx.canvasToTempFilePath({
                  canvas,
                  destWidth: canvas.width,
                  destHeight: canvas.height,
                  success: (canvasRes) => {
                    resolve(canvasRes.tempFilePath)
                  },
                  fail: (err) => {
                    reject(err)
                  },
                }, this)
              }
              img.onerror = () => {
                reject(new Error('图片加载失败'))
              }
              img.src = imageUrl
            })
        })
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
        Version: 1,
      }
      wx.showLoading({
        title: '加载中',
      })
      common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetActivitySignDetail`, postData, {
        successCallback: async function (res) {
          wx.hideLoading()
          if (res && res.d) {
            detail = res.d
            let weekDay = ['周日', '周一', '周二', '周三', '周四', '周五', '周六']
            let sessionDate = common.dateFormat(res.d.SessionStartTime, 'yyyy.MM.dd')
            let week = new Date(Date.parse(sessionDate.replace(/-/g, '/')))
            const w = weekDay[week.getDay()] || ''
            var sessionStartTime = common.dateFormat(res.d.SessionStartTime, 'HH:mm')
            var sessionEndTime = common.dateFormat(res.d.SessionEndTime, 'HH:mm')
            detail.times = `${sessionDate} ${w} / ${sessionStartTime}-${sessionEndTime}`
            let currentTime = detail.CurrentTime
            let now = Date.now()
            let couponDetailUrl = `${that.domain}a/coupon/${getApp().globalData.mallId}/MyCoupon/Details?couponID=${detail.CouponID}`
            detail.couponDetailUrl = couponDetailUrl
            timeDiff = now - +new Date(currentTime)
            payDetail += detail.OrderNo
            detail.Photo = common.formatImgUrl(detail.Photo, 750, 1234, 0, 80, '_raw')
            // detail.Photo = await that.cropImageFromUrl(detail.Photo,{
            //   x: 0,
            //   y: 0,
            //   width: 750,
            //   height: 1080,
            // })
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
              refundBtnStr = res.d.PayType == 0 ? '取消报名' : '申请退款'
              refundDialogStr = res.d.PayType == 0 ? '取消报名将放弃活动参与资格，确定么？' : '确定提交退款申请么？'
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
              refundBtnStr = '退款审核驳回'
              // refundBtnStr = '退款审核被驳回'
              refundDialogStr = '确认重新提交退款申请？'
              refundBtnStyle = 'reject'
            } else if (orderStatus == 11) {
              orderState = '已支付'
              refundBtnStr = '退款审核中...撤销退款申请'
              refundDialogStr = '确定要取消退款申请吗？'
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
                activi.time = `${common.dateFormat(item.SessionStartTime, 'yyyy.MM.dd HH:mm')}-${common.dateFormat(item.SessionEndTime, 'HH:mm')}`
                activi.arrow = index == 0 ? '' : 'noarrow'
                activi.diaplay = index == 0 ? true : false
                activi.name = item.Name
                activiTimeList.push(activi)
                let enter = {}
                enter.time = `${common.dateFormat(item.EnterStartTime, 'yyyy.MM.dd HH:mm')}-${common.dateFormat(item.EnterEndTime, 'HH:mm')}`
                enter.arrow = index == 0 ? '' : 'noarrow'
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
              subtotal = `${detail.Amount}元`
              if (detail.BenefitAmout > 0) {
                total = `${detail.Amount - detail.BenefitAmout < 0 ? 0 : (detail.Amount - detail.BenefitAmout).toFixed(2)}元`
              }
              break
            case 3:
              subtotal = `${detail.Bonus}${that.data.jifen}+${detail.Amount}元`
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
      console.log('倒计时结束刷新页面')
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
        console.log('onShow')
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
