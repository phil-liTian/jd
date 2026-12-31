<template>
  <view>
    <!-- views/activity/record/detail.wxml -->
    <mc-head title="报名详情"></mc-head>
    <view class="wrap" :style="wrapStyle">
      <view class="recordDetail pagebottom190">
        <view class="recordMain">
          <view class="record-item">
            <view class="record-item-m">
              <image :src="detail.Photo"></image>
              <view class="record-item-m-r">
                <view class="record-item-tit">{{ detail.Name }}</view>
                <view class="record-item-point">
                  <template v-if="detail.PayType == 0">
                    <text>免费参与</text>
                  </template>
                  <template v-else-if="detail.PayType == 1">
                    <text>{{ detail.Bonus }}</text> {{ jifen }}
                  </template>
                  <template v-else-if="detail.PayType == 2">
                    <text>{{ detail.Amount }}</text> 元
                  </template>
                  <template v-else-if="detail.PayType == 3">
                    <text>{{ detail.Bonus }}</text> {{ jifen }}+ <text>{{ detail.Amount }}</text> 元
                  </template>
                </view>
              </view>
            </view>
          </view>
          <view class="order-item" v-if="detail.CodeUrl != ''">
            <view class="order-item-h3">活动入场券</view>
            <mc-quan ref="mcquan" :customQuanData="customQuanData"></mc-quan>
          </view>
          <!-- 活动明细 -->
          <view class="order-item">
            <view class="order-item-h3">活动明细</view>
            <view class="order-box">
              <view class="order-box-item clearfix">
                <view class="order-box-label fl">报名提交时间</view>
                <view class="order-box-r fr">{{ detail.signUpTime }}</view>
              </view>
              <view class="order-box-item clearfix" v-if="detail.SignStatus != 2 && detail.OrderStatus != 6">
                <view class="order-box-label fl">活动时间</view>
                <view class="order-box-r-list fr" v-if="detail.SessionComfirmList && detail.SessionComfirmList.length > 0">
                  <template v-for="(item, index) in activiTimeList">
                    <text :key="index" v-if="item.diaplay" :class="'item ' + item.arrow" @tap="activiTimeTap" data-index="index">{{ item.time }}</text>
                  </template>
                </view>
                <view class="order-box-r fr" v-if="!detail.SessionComfirmList">
                  <text class="datatime">{{ detail.activityDate }}</text>
                  <text v-if="detail.SessionType != 3">{{ detail.activityTime }}</text>
                </view>
              </view>
              <view class="order-box-item clearfix" v-if="detail.SignStatus != 2 && detail.OrderStatus != 6 && detail.SessionType != 3">
                <view class="order-box-label fl">入场时间</view>
                <view class="order-box-r-list fr" v-if="detail.SessionComfirmList && detail.SessionComfirmList.length > 0">
                  <template v-for="(item, index) in enterTimeList">
                    <text :key="index" v-if="item.diaplay" :class="'item ' + item.arrow" @tap="enterTimeTap" data-index="index">{{ item.time }}</text>
                  </template>
                </view>
                <view class="order-box-r fr" v-if="!detail.SessionComfirmList">
                  <text class="datatime">{{ detail.enterDate }}</text>
                  <text>{{ detail.enterTime }}</text>
                </view>
              </view>
              <view class="order-box-item clearfix" v-if="detail.OrderStatus != 2 && detail.OrderStatus != 6">
                <view class="order-box-label fl">状态</view>
                <template v-if="detail.PayType == 0 && detail.OrderStatus == 8">
                  <view class="order-box-r fr">处理中</view>
                </template>
                <template v-else-if="detail.SignStatus == 1">
                  <view class="order-box-r fr">已报名</view>
                </template>
                <template v-else-if="detail.SignStatus == 2">
                  <view class="order-box-r fr">已取消</view>
                </template>
                <template v-else-if="detail.SignStatus == 3">
                  <view class="order-box-r waitexam fr">待审核</view>
                </template>
                <template v-else-if="detail.SignStatus == 4">
                  <view class="order-box-r fr">报名审核驳回</view>
                </template>
                <template v-else-if="detail.SignStatus == 5">
                  <view class="order-box-r fr">退款审核中</view>
                </template>
                <template v-else-if="detail.SignStatus == 6">
                  <view class="order-box-r fr">退款审核驳回</view>
                </template>
              </view>
              <view class="order-box-item clearfix" v-if="detail.AuditRefundRemark">
                <view class="order-box-label fl">审核驳回原因</view>
                <view class="order-box-r fr">{{ detail.AuditRefundRemark }}</view>
              </view>
            </view>
          </view>
          <!-- 订单详情 -->
          <view class="order-item" v-if="detail.PayType != 0">
            <view class="order-item-h3">订单详情</view>
            <view class="order-box">
              <view class="order-box-item clearfix">
                <view class="order-box-label fl">订单号</view>
                <view class="order-box-r fr">{{ detail.OrderNo }}</view>
              </view>
              <view class="order-box-item clearfix">
                <view class="order-box-label fl">下单时间</view>
                <view class="order-box-r fr">{{ detail.orderTime }}</view>
              </view>
              <view class="order-box-item clearfix">
                <view class="order-box-label fl">类型</view>
                <view class="order-box-r fr">{{ detail.OrderTypeName }}</view>
              </view>
              <view class="order-box-item clearfix" v-if="detail.ChoiseSessionCount > 0">
                <view class="order-box-label fl">报名总人次数</view>
                <view class="order-box-r fr">{{ detail.ChoiseSessionCount }}</view>
              </view>
              <view class="order-box-item clearfix">
                <view class="order-box-label fl">小计</view>
                <view class="order-box-r fr">{{ subtotal }}</view>
              </view>
              <view class="order-box-item clearfix" v-if="detail.BenefitAmout > 0">
                <view class="order-box-label fl">优惠券优惠</view>
                <view class="order-box-r fr">-￥{{ detail.BenefitAmout }}</view>
              </view>
              <view class="order-box-item clearfix" v-if="detail.BenefitAmout > 0">
                <view class="order-box-label fl">合计</view>
                <view class="order-box-r fr">{{ total }}</view>
              </view>
              <view class="order-box-item clearfix">
                <view class="order-box-label fl">状态</view>
                <view :class="'order-box-r ' + orderStateStyle + ' fr'">{{ orderState }}</view>
                <!-- <view class="order-box-r waitpay fr">待支付</view> -->
              </view>
              <view class="order-box-item clearfix" v-if="detail.OrderStatus == 10">
                <view class="order-box-label fl">退款驳回理由</view>
                <view class="order-box-r fr">{{ detail.RefundReason }}</view>
              </view>
            </view>
          </view>
          <view class="lookorder dis_none" v-if="detail.PayType != 0 && detail.PayType != 1 && detail.OrderStatus != 2 && detail.ActualPayAmount > 0 && !detail.IsNotPayToCancel" :data-url="payDetail" @tap="gotoPage"> 查看付款明细 </view>
          <view :class="'refund ' + refundBtnStyle" @tap="refund" v-if="detail.IsShowRefundBtn">{{ refundBtnStr }}</view>
          <view class="refund-tips" v-if="detail.IsShowRefundTips">友情提示：场次结束前{{ detail.CountDownHour }}小时内不再支持退款</view>
        </view>
        <!-- 去支付 -->
        <view class="flm-footer" v-if="(detail.PayType != 0 && detail.OrderStatus == 2) || (isShowCancel && detail.IsCanCancelOrder)">
          <template v-if="detail.PayType != 0 && detail.OrderStatus == 2">
            <view class="cancel-small" v-if="detail.IsCanCancelOrder">{{ showtimes }}后关闭订单<text @tap="cancel"> 取消订单</text></view>
            <view class="paybtn" @tap="gotoPay">去支付</view>
          </template>
          <template v-else>
            <view class="cancel-big" v-if="detail.IsCanCancelOrder" @tap="cancel">取消报名</view>
          </template>
        </view>
      </view>
    </view>
    <!-- 取消订单弹窗 -->
    <mc-modal ref="cancleModal"></mc-modal>
    <!-- 退款弹窗 -->
    <mc-modal ref="refundModal"></mc-modal>
    <!-- mc-poppay组件 -->
    <mc-poppay ref="popPay"></mc-poppay>
  </view>
</template>

<script>
  // views/activity/record/detail.js
  export default {
    data() {
      return {
        promotionID: -1,
        sessionID: -1,
        oid: -1,
        detail: {
          Photo: '',
          Name: '',
          PayType: 0,
          Bonus: '',
          Amount: '',
          CodeUrl: '',
          signUpTime: '',
          SessionComfirmList: false,
          activityDate: '',
          activityTime: '',
          SessionType: 0,
          SignStatus: 0,
          OrderStatus: 0,
          enterDate: '',
          enterTime: '',
          OrderNo: '',
          orderTime: '',
          OrderTypeName: '',
          ChoiseSessionCount: '',
          IsNotPayToCancel: false,
          IsCanCancelOrder: false,
        },
        orderStateStyle: '',
        orderState: '',
        isHiddenAlert: true,
        setTimeInterval: '',
        timer: 0,
        timeDiff: 0,
        payDetail: '',
        customQuanData: {},
        //券组件数据
        isShowCancel: true,
        // 是否显示取消
        activiTimeShow: false,
        refundOrderShow: false, // 是否显示退款弹框
        // 活动时间全展示
        enterTimeShow: false,
        // 入场时间全展示
        activiTimeList: [],
        enterTimeList: [],
        refundBtnStr: '申请退款',
        refundDialogStr: '确定取消活动并申请退款吗？',
        refundBtnStyle: '',
        subtotal: '',
        total: '',
        jifen: '',
        showtimes: '',
        times: '',
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.promotionID = this.options.id || -1
      this.sessionID = this.options.sessionid || ''
      this.oid = this.options.oid || -1
      this.jifen = this.$store.getters.ext.jifen
      this.getActivitySignDetail()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      const detail = this.detail

      if (detail.CurrentTime) {
        const dateNow = Date.now() - this.timeDiff
        const currentTime = new Date(dateNow).toLocaleDateString() + ' ' + new Date(dateNow).getHours() + ':' + new Date(dateNow).getMinutes() + ':' + new Date(dateNow).getSeconds()
        detail.CurrentTime = currentTime
        this.detail = detail
        this.timeInterval()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.timer = 0
      clearInterval(this.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.timer = 0
      clearInterval(this.setTimeInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {
      uni.stopPullDownRefresh()
      this.getActivitySignDetail()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
    methods: {
      async cancelOrder() {
        const that = this
        const postData = {
          MallID: this.$store.getters.mid,
          ActivityID: this.promotionID,
          OrderID: this.oid,
          CancelType: this.detail.PayType != 0 && this.detail.OrderStatus == 2 ? 1 : 2,
        }
        const res = await this.$axios({ url: `api/hui/Activity/CancelOrder`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          that.$common.showToast('取消成功')
          that.getActivitySignDetail()
          that.isShowCancel = false
        } else {
          that.$common.showToast(res.e ? res.e : res.errMsg)
        }
      },
      async getActivitySignDetail() {
        let detail = this.detail
        let orderState = this.orderState
        let orderStateStyle = this.orderStateStyle
        let refundBtnStr = this.refundBtnStr
        let refundDialogStr = this.refundDialogStr
        let refundBtnStyle = this.refundBtnStyle
        let timeDiff = this.timeDiff
        let payDetail = this.payDetail
        payDetail = `v/payment/detail?id=`
        const that = this
        const postData = {
          MallID: this.$store.getters.mid,
          PromotionID: this.promotionID,
          SessionID: this.sessionID,
          OrderID: this.oid,
          Version: 1,
        }
        uni.showLoading({
          mask: true,
        })
        const res = await this.$axios({ url: `api/hui/Activity/GetActivitySignDetail`, data: postData })
        uni.hideLoading()
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          detail = res.d
          this.Sa = {
            ...this.Sa,
            id: detail.PromotionID,
            tit: detail.Name,
          }
          const currentTime = detail.CurrentTime
          const now = Date.now()
          const couponDetailUrl = `v/mycoupon/details?couponID=${detail.CouponID}`
          detail.couponDetailUrl = couponDetailUrl
          timeDiff = now - +new Date(currentTime)
          payDetail += detail.OrderNo
          detail.Photo = that.$common.formatImgUrl(detail.Photo, 70, 70, 1, 100, '_raw')
          var activityDate = that.$common.dateFormat(detail.ActivityDate, 'yyyy年MM月dd日')
          var activityStartTime = that.$common.dateFormat(detail.SessionStartTime, 'HH:mm')
          var activityEndTime = that.$common.dateFormat(detail.SessionEndTime, 'HH:mm')
          var consumeDate = that.$common.dateFormat(detail.ConsumeEndTime, 'yyyy年MM月dd日')
          var consumeStartTime = that.$common.dateFormat(detail.ConsumeStartTime, 'HH:mm')
          var consumeEndTime = that.$common.dateFormat(detail.ConsumeEndTime, 'HH:mm')
          var orderTime = that.$common.dateFormat(detail.OrderDateTime, 'yyyy-MM-dd HH:mm:ss')
          var signUpTime = that.$common.dateFormat(detail.SignDateTime, 'yyyy-MM-dd HH:mm:ss')
          var vcodeUrl = detail.CodeUrl
          detail.CodeUrl = that.$common.isNullOrEmpty(detail.CodeUrl) ? '' : detail.CodeUrl
          detail.activityDate = activityDate
          detail.activityTime = activityStartTime + '-' + activityEndTime
          detail.enterDate = consumeDate
          detail.enterTime = consumeStartTime + '-' + consumeEndTime
          detail.orderTime = orderTime
          detail.signUpTime = signUpTime
          const sessionType = res.d.SessionType

          if (sessionType == 3) {
            const start = that.$common.dateFormat(res.d.SessionStartTime, 'yyyy-MM-dd HH:mm')
            const end = that.$common.dateFormat(res.d.SessionEndTime, 'yyyy-MM-dd HH:mm')
            detail.activityDate = start + ' 至 ' + end
          }

          detail.codeImg = that.$store.getters.domain + 'a/home/' + vcodeUrl
          const orderStatus = res.d.OrderStatus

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
            orderState = '已退还...'
          } else if (orderStatus == 8) {
            orderState = '退还中'
          } else if (orderStatus == 9) {
            orderState = '已退还'
          } else if (orderStatus == 10) {
            orderState = '已支付'
            refundBtnStr = '退款审核驳回'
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

          if (!that.$common.isNullOrEmpty(detail.CodeUrl)) {
            that.handleQuanData(detail)
          }

          const sessionComfirmList = detail.SessionComfirmList
          const activiTimeList = []
          const enterTimeList = []

          if (sessionComfirmList && sessionComfirmList.length > 0) {
            sessionComfirmList.forEach((item, index) => {
              const activi = {}
              activi.time = that.$common.dateFormat(item.SessionStartTime, 'yyyy年MM月dd日 HH:mm') + '-' + that.$common.dateFormat(item.SessionEndTime, 'HH:mm')
              activi.arrow = index == 0 ? '' : 'noarrow'
              activi.diaplay = index == 0
              activiTimeList.push(activi)
              const enter = {}
              enter.time = that.$common.dateFormat(item.EnterStartTime, 'yyyy年MM月dd日 HH:mm') + '-' + that.$common.dateFormat(item.EnterEndTime, 'HH:mm')
              enter.arrow = index == 0 ? '' : 'noarrow'
              enter.diaplay = index == 0
              enterTimeList.push(enter)
            })
          }
          let subtotal = ''
          let total = ''
          switch (detail.PayType) {
            case 1:
              subtotal = `${detail.Bonus}${that.jifen}`
              break
            case 2:
              subtotal = `${detail.Amount}元`
              if (detail.BenefitAmout > 0) {
                total = `${detail.Amount - detail.BenefitAmout < 0 ? 0 : (detail.Amount - detail.BenefitAmout).toFixed(2)}元`
              }
              break
            case 3:
              subtotal = `${detail.Bonus}${that.jifen}+${detail.Amount}元`
              if (detail.BenefitAmout > 0) {
                const payAmount = detail.Amount - detail.BenefitAmout < 0 ? 0 : (detail.Amount - detail.BenefitAmout).toFixed(2)
                total = `${detail.Bonus}${that.jifen}+${payAmount}元`
              }
              break
            default:
              break
          }
          that.subtotal = subtotal
          that.total = total
          that.detail = detail
          that.orderState = orderState
          that.orderStateStyle = orderStateStyle
          that.refundBtnStr = refundBtnStr
          that.refundDialogStr = refundDialogStr
          that.refundBtnStyle = refundBtnStyle
          that.timeDiff = timeDiff
          that.payDetail = payDetail
          that.activiTimeList = activiTimeList
          that.enterTimeList = enterTimeList
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },
      //处理券组件数据
      handleQuanData: function (data) {
        //var GoodsInfos = data.GoodsInfos
        //var order_status = data.IsExpire || data.IsUseCoupon
        this.customQuanData = {
          BusinessIDList: [data.OrderNo],
          showCustomCode: true,
          //pageRef: this,
          pageUrl: this.pageUrl,
          maxDisplay: 2,
        }
      },
      timeInterval: function () {
        var self = this
        this.setTimeInterval = setInterval(function () {
          self.countDown()
        }, 1000)
      },
      countDown: function () {
        let timer = this.timer
        var nowTimw = new Date(this.detail.CurrentTime) //当前时间

        var expireTime = new Date(this.detail.OrderExpireTime) //过期时间

        var timeDifference = expireTime.getTime() - nowTimw.getTime() - timer //时间差的毫秒数

        var leave1 = timeDifference % (24 * 3600 * 1000) //计算相差分钟数

        var leave2 = leave1 % (3600 * 1000) //计算小时数后剩余的毫秒数

        var minutes = Math.floor(leave2 / (60 * 1000)) //计算相差秒数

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
        const times = '请在' + minutes + '分' + seconds + '秒内完成支付，超时将取消订单'
        const showtimes = minutes + '分' + seconds + '秒'
        this.timer = timer
        this.times = times
        this.showtimes = showtimes

        if (minutes == 0 && seconds == 0) {
          const self = this
          setTimeout(function () {
            self.refresh()
          }, 1000)
        }
      },
      cancel: function () {
        this.$showModal({
          name: 'cancleModal',
          title: '提示',
          content: '确定取消订单？',
          cancelText: '取消',
          confirmText: '确定',
          success: (res) => {
            if (res.confirm) {
              this.cancelOrder()
            }
          },
        })
      },
      refund: function () {
        this.$showModal({
          name: 'refundModal',
          title: '提示',
          content: this.refundDialogStr,
          cancelText: '再想想',
          confirmText: '确定',
          success: (res) => {
            if (res.confirm) {
              this.refundOrder()
            }
          },
        })
      },
      async refundOrder() {
        const postData = {
          MallID: this.$store.getters.mid,
          ActivityID: this.promotionID,
          OrderID: this.oid,
          IsCancelRefund: this.detail.OrderStatus == 11,
        }
        const res = await this.$axios({ url: `api/hui/Activity/RefundOrder`, data: postData })
        if (res.m === 1) {
          this.getActivitySignDetail()
        } else {
          this.$common.showToast(res.e ? res.e : res.errMsg)
        }
      },

      refresh: function () {
        this.timer = 0
        clearInterval(this.setTimeInterval)
        this.getActivitySignDetail()
      },
      showAlert: function (e) {
        const VCode = e.currentTarget.dataset.code
        // logourl = e.currentTarget.dataset.logourl,
        // name = e.currentTarget.dataset.name
        this.customQuanData = {
          quanCode: VCode, // quanCode: VCode{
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
        }
      },
      gotoPay: function () {
        const payUrl = this.detail.PayUrl
        const id = this.getQueryString(payUrl, 'id')
        this.$refs.popPay.accquireOrderInfo(id)
      },
      getQueryString: function (payUrl, name) {
        var reg = new RegExp('(^|&)' + name + '=([^&]*)(&|$)', 'i')
        var num = payUrl.indexOf('?')
        payUrl = payUrl.substr(num + 1).match(reg)
        if (payUrl != null) return unescape(payUrl[2])
        return null
      },
      activiTimeTap: function () {
        const activiTimeList = this.activiTimeList
        const activiTimeShow = this.activiTimeShow
        activiTimeList.forEach((element, index) => {
          if (index == 0) {
            element.arrow = activiTimeShow ? '' : 'open'
          } else {
            element.diaplay = !element.diaplay
          }
        })
        this.activiTimeList = activiTimeList
        this.activiTimeShow = !activiTimeShow
      },
      enterTimeTap: function () {
        const enterTimeList = this.enterTimeList
        const enterTimeShow = this.enterTimeShow
        enterTimeList.forEach((element, index) => {
          if (index == 0) {
            element.arrow = enterTimeShow ? '' : 'open'
          } else {
            element.diaplay = !element.diaplay
          }
        })
        this.enterTimeList = enterTimeList
        this.enterTimeShow = !enterTimeShow
      },
    },
  }
</script>
<style lang="scss" scoped>
  page {
    background: $bg-gray-color;
  }
  .recordDetail {
    padding-bottom: 140rpx;
    position: relative;
    .warmtips {
      height: 80rpx;
      background: $theme-color;
      line-height: 80rpx;
      padding: 0 32rpx;
      opacity: 0.8;
      .warmtips-icon {
        float: left;
        width: 30rpx;
        height: 30rpx;
        margin-top: 27rpx;
        margin-right: 10rpx;
        border: 1rpx solid $white;
        border-radius: 20rpx;
        position: relative;
        &:after {
          display: block;
          content: '';
          width: 12rpx;
          height: 8rpx;
          position: absolute;
          top: 6rpx;
          left: 10rpx;
          border-color: $white;
          border-width: 0 1rpx 1rpx 0;
          border-style: solid;
          transform: rotate(90deg);
        }
      }
      text {
        font-size: $h4-font-size;
        color: $white;
      }
    }
    .recordMain {
      .record-item {
        padding: 0 32rpx;
        background: $white;
        margin-bottom: 16rpx;
        .record-item-m {
          overflow: hidden;
          padding: 30rpx 0;
          border-bottom: 1rpx solid $bg-gray-color;
          image {
            width: 160rpx;
            height: 160rpx;
            float: left;
            border-radius: 16rpx;
          }
          .record-item-m-r {
            float: left;
            width: calc(100% - 180rpx);
            height: 160rpx;
            margin-left: 20rpx;
            position: relative;
            .record-item-tit {
              font-size: $h3-font-size;
              color: $gray-500;
              max-width: 420rpx;
              line-height: 44rpx;
              word-break: break-all;
              overflow: hidden;
              text-overflow: ellipsis;
              display: -webkit-box;
              -webkit-box-orient: vertical;
              -webkit-line-clamp: 2;
            }
            .record-item-point {
              position: absolute;
              left: 0;
              bottom: 5rpx;
              color: $gray-300;
              text {
                color: $theme-color;
                font-size: $h1-font-size;
                margin-right: 5rpx;
                margin-left: 8rpx;
              }
            }
          }
        }
      }
      .cuponcode {
        line-height: 100rpx;
        padding: 0 32rpx;
        background: $white;
        margin-bottom: 16rpx;
        .cuponcode-num {
          font-size: $h4-font-size;
          .cuponcode-num-text {
            color: $theme-color;
            font-size: $h3-font-size;
            margin-left: 10rpx;
          }
        }
        .cuponcode-ewm {
          font-size: $h4-font-size;
          box-align: center;
          -webkit-box-align: center;
          .notuse {
            color: #4a90e2;
          }
          .hasuse {
            color: green;
          }
          image {
            width: 40rpx;
            height: 40rpx;
            margin-top: 30rpx;
            margin-left: 20rpx;
          }
        }
      }
      .order-item {
        margin-bottom: 22rpx;
        .order-item-h3 {
          line-height: 50rpx;
          padding-left: 32rpx;
          color: $gray-300;
          font-size: $h4-font-size;
          margin-bottom: 16rpx;
        }
        .order-box {
          background: $white;
          padding: 10rpx 32rpx;
          .order-box-item {
            margin: 20rpx 0;
            .order-box-label {
              color: $gray-300;
              font-size: $h4-font-size;
            }
            .order-box-r {
              font-size: $h4-font-size;
              color: $gray-500;
              line-height: 36rpx;
              text-align: right;
              &.waitexam,
              &.waitpay {
                color: #4a90e2;
              }
              .datatime {
                display: block;
              }
            }
            .order-box-r-list {
              display: flex;
              flex-direction: column;
              .item {
                font-size: $h4-font-size;
                color: $gray-500;
                line-height: 36rpx;
                display: block;
                margin-top: 10rpx;
                &.noarrow {
                  &::after {
                    display: none;
                  }
                }
                &.open {
                  &::after {
                    transform: rotate(-45deg);
                    margin-bottom: 0;
                  }
                }
                &::after {
                  display: inline-block;
                  content: '';
                  width: 12rpx;
                  height: 12rpx;
                  border: #c0c4cc solid;
                  border-width: 1rpx 1rpx 0 0;
                  transform: rotate(135deg);
                  margin-left: 10rpx;
                  margin-bottom: 8rpx;
                }
              }
            }
          }
        }
      }
      .lookorder {
        line-height: 100rpx;
        padding: 0 32rpx;
        margin-top: 16rpx;
        background: $white;
        font-size: $h4-font-size;
        &:after {
          display: block;
          float: right;
          margin-top: 40rpx;
          content: '';
          width: 15rpx;
          height: 15rpx;
          border-color: #555;
          border-width: 0 1rpx 1rpx 0;
          border-style: solid;
          transform: rotate(-45deg);
        }
      }
      .refund {
        width: 90%;
        margin: 24rpx 5% 15rpx;
        background: #ffffff;
        border-radius: 44px;
        padding: 24rpx 0;
        font-size: 32rpx;
        color: $theme-color;
        text-align: center;
        font-weight: 400;
        &.reject {
          color: #f56c6c;
        }
      }
      .refund-tips {
        font-size: 20rpx;
        color: $gray-300;
        text-align: center;
        line-height: 32rpx;
        font-weight: 400;
      }
    }
    .flm-footer {
      display: flex;
      flex-direction: row;
      justify-content: space-between;
      width: 100%;
      padding: 20rpx 32rpx;
      padding-bottom: calc(20rpx + var(--safe-bottom));
      position: fixed;
      left: 0;
      bottom: 0;
      align-items: center;
      background: $block-bg-white;
      .cancel-small {
        font-size: 24rpx;
        color: $gray-400;
        letter-spacing: 0;
        text-align: center;
        text {
          color: #4a90e2;
        }
      }
      .paybtn {
        position: relative;
        right: 0;
        width: 240rpx;
        height: 80rpx;
        line-height: 80rpx;
        text-align: center;
        font-size: $h3-font-size;
        border-radius: 40rpx;
        color: $white;
        background: $btn-bg;
        &.disabled {
          background: linear-gradient(0, $gray-100 0%, $gray-100 100%);
        }
        .Sicon-code:before {
          font-size: 30rpx;
          color: $block-bg-white;
          margin-right: 5rpx;
        }
      }
      .cancel-big {
        width: 100%;
        font-size: 32rpx;
        color: #ffffff;
        letter-spacing: 0;
        text-align: center;
        line-height: 32rpx;
        padding: 24rpx 24rpx;
        border-radius: 45rpx;
        background: $btn-bg;
      }
    }
  }
</style>
