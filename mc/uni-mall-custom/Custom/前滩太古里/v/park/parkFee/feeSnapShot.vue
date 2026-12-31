<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle" :backgroundValue="headBg"></mc-head>
    <view class="park-body animated fadeIn" v-if="isNormal">
      <view class="content">
        <view class="top_tips df-ic-ai">
          <text class="uiconfont uicon-wait tips_1"></text>
          <text class="ellipsis">温馨提示：请您{{ timeStr }}内去支付，逾时将取消订单</text>
        </view>

        <view class="card_item">
          <view class="card_content">
            <view class="pn_wrap df-ic">
              <text class="pn_pre df-ic">P</text>
              <text class="pn">{{ orderInfo.parkName }}</text>
            </view>
            <view class="pay-info">
              <view>
                <text class="pay-price font32 f-bold-600">{{ orderInfo.amount }}</text>
                <text>元</text>
              </view>
              <text>待付金额</text>
            </view>
          </view>
        </view>

        <view class="info_price">
          <view class="info_item df-sc">
            <text class="tit font16">{{ orderInfo.plateNo == '' ? '小票号' : '车牌号' }}</text>
            <text class="val font16">{{ orderInfo.plateNo == '' ? orderInfo.barcode : orderInfo.plateNo }}</text>
          </view>
          <template v-if="orderInfo.PaidAmount * 1 > 0">
            <view class="info_item df-sc">
              <text class="tit font16">总停车费</text>
              <text class="val font16">{{ orderInfo.totalAmount }}元</text>
            </view>
          </template>
          <view v-if="orderInfo.discount > 0" class="info_item df-sc">
            <text class="tit font16">总优惠金额</text>
            <text class="val font16">-{{ orderInfo.discount }}元</text>
          </view>
        </view>

        <view class="info_base">
          <view class="split_line"></view>
          <view class="info_item df-sc">
            <text class="tit font14">入场时间</text>
            <text class="val font14">{{ orderInfo.enterTime }}</text>
          </view>
          <view class="info_item df-sc">
            <text class="tit font14">停车时长</text>
            <text class="val font14">{{ orderInfo.parkHours }}</text>
          </view>
          <view class="info_item df-sc">
            <text class="tit font14">订单创建时间</text>
            <text class="val font14">{{ orderInfo.createTime }}</text>
          </view>
        </view>
      </view>
      <view v-if="orderInfo.amount * 1 > 0" class="opr df-ic">
        <view class="btn cancel_btn df-ic font16" @click.stop="cancelOrderBtn"><text>取消订单</text></view>
        <view :class="'btn confirm_btn df-ic font16 ' + (isBtnDisWrapShow ? 'btn_disabled' : '')" @click.stop="payOrder">
          <view class="dis-flex">
            <view class="load-container">
              <view class="loadbtn">
                <view class="loader"></view>
              </view>
            </view>
            <text class="loadtxt">{{ isBtnDisWrapShow ? '下单中' : '立即付款' }}</text>
          </view>
        </view>
      </view>
    </view>

    <!-- 弹框 -->
    <mc-modal ref="mcModal"></mc-modal>

    <!--支付组件-->
    <mc-poppay ref="popPay"></mc-poppay>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import parkDefaultMixin from '../utils/mixin'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '停车信息',
        headBg: 'transparent url(https://i1.mallcoo.cn/sp_mall/6cuejbbe-beb3-4d47-92ca-2264fcc995f2.png) no-repeat top left',
        orderid: 0,
        freeAmount: 0,
        orderInfo: {},
        rightsModelList: [],
        isNormal: false,
        timeStr: '',
        isOprate: false,
        isBtnDisWrapShow: false,
        timeSpan: 0,
        expireDate: '',
        intervalTaskUrl: '',
        setTimeInterval: null,
        isGetData: false,
        confirmUrl: '',
        pid: '',
        barcode: '',
        parkType: 0,
        orderNo: '',
      }
    },
    onLoad() {
      const { pid, barcode, orderid, parkType, orderNo } = this.$Route.query

      this.pid = pid || 0
      this.barcode = decodeURIComponent(barcode || '')
      this.orderid = orderid || 0
      this.parkType = parkType || 0
      this.orderNo = orderNo

      // 分享地址
      if (this.parkType) {
        this.shareData = Object.assign({}, this.shareData, {
          path: this.$common.getShareUrl({
            parameter: `parkType=${this.parkType}`,
          }),
        })
      }

      this.getData()
    },
    onShow() {
      if (this.isGetData && this.setTimeInterval == null) {
        this.coutDownDiff()
      }
      this.isBtnDisWrapShow = false
    },
    onHide() {
      this.clearTimeInterval()
    },
    onUnload() {
      this.isGetData = false
      this.clearTimeInterval()
    },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '停车信息',
      }
    },
    computed: {
      ...mapGetters(['mid', 'uid', 'miniOpenId', 'lightUid', 'platform']),
    },
    methods: {
      orderTimeOut() {
        this.isShowPay = false
        this.$showModal({
          content: '订单超时，请重新下单',
          showCancel: false,
          confirmText: '确认',
          success: (res) => {
            if (res.confirm) {
              this.gotoParkHome()
            }
          },
        })
      },
      clearTimeInterval() {
        if (this.setTimeInterval) {
          clearInterval(this.setTimeInterval)
          this.setTimeInterval = null
        }
      },
      coutDownDiff() {
        const endD = +new Date(this.expireDate.replace(/-/g, '/'))
        const now = +new Date() + this.timeSpan
        let leftTime = parseInt((endD - now) / 1000)
        leftTime = leftTime <= 0 ? 0 : leftTime

        let minute = ''
        let second = ''

        if (leftTime > 0) {
          const m = parseInt((leftTime / 60) % 60)
          const s = leftTime % 60
          minute = this.$common.formatNumber(m)
          second = this.$common.formatNumber(s)
        } else {
          minute = '00'
          second = '00'
        }

        this.timeStr = `${minute}分${second}秒`

        if (leftTime <= 0) {
          this.clearTimeInterval()
          this.orderTimeOut()
          return
        }

        if (this.setTimeInterval == null) {
          this.setTimeInterval = setInterval(() => {
            this.coutDownDiff()
          }, 1000)
          this.isGetData = true
        }
      },
      async getData() {
        const res = await this.$axios({
          url: 'api/taikooli/ParkOrder/ParkOrderResult',
          data: {
            isWXApp: false,
            source: this.platform === 'mp-weixin' ? 0 : 1,
            mallID: this.mid,
            orderNo: this.orderNo,
            orderID: this.orderid,
            parkType: this.parkType,
            uuid: this.lightUid,
          },
        })

        if (res.m === 1 && res.d) {
          if (res.d.orderStatus == 1) {
            res.d.amount = +res.d.amount
            res.d.discount = +res.d.discount
            this.orderInfo = res.d
            this.isNormal = true
            if (res.d.expiredTime) {
              if (res.d.serverTime) {
                this.timeSpan = +new Date(res.d.serverTime.replace(/-/g, '/')) - +new Date()
                this.expireDate = res.d.expiredTime
                this.coutDownDiff()
              }
            }
          } else {
            this.$common.goRoutePage({
              url: `/v/park/order/payResult?orderid=${this.orderid}&pid=${this.pid}&parkType=${this.parkType}&orderNo=${this.orderNo}`,
            })
          }
        } else {
          this.$showModal({
            content: (res?.e || '请求失败') + '，请重新下单',
            showCancel: false,
            confirmText: '确认',
            success: (res) => {
              if (res.confirm) {
                this.gotoParkHome()
              }
            },
          })
        }
      },
      async cancelOrder(isTrue) {
        if (this.isOprate) return
        this.isOprate = true

        const res = await this.$axios({
          url: 'api/taikooli/ParkOrder/CancelOrder',
          data: {
            mallID: this.mid,
            orderID: this.orderid,
            uuid: this.lightUid,
            parkType: this.parkType,
            isWXApp: false,
            source: this.platform === 'mp-weixin' ? 0 : 1,
          },
        })

        this.isOprate = false

        if (res.m === 1) {
          if (isTrue) {
            if (this.orderInfo.plateNo != '') {
              this.confirmUrl = `/v/park/index/index?pid=${this.pid}&parkType=${this.parkType}`
            } else if (this.orderInfo.barcode != '') {
              this.confirmUrl = `/v/park/parkFee/payByBarcode?pid=${this.pid}&parkType=${this.parkType}`
            } else {
              this.confirmUrl = ''
            }
          } else {
            this.confirmUrl = `/v/park/parkFee/feeDetails?pid=${this.pid}&plate=${this.orderInfo.plateNo}&barcode=${this.orderInfo.barcode}&parkType=${this.parkType}`
          }

          this.$showModal({
            content: '订单取消成功',
            showCancel: false,
            confirmText: isTrue ? '返回缴费首页' : '确认',
            success: (res) => {
              if (res.confirm) {
                this.gotoParkHome()
              }
            },
          })
        } else {
          this.confirmUrl = `/v/park/order/payResult?orderid=${this.orderid}&pid=${this.pid}&orderNo=${this.orderNo}&parkType=${this.parkType}`
          this.$showModal({
            title: '订单取消失败',
            content: res?.e || '请求失败',
            showCancel: false,
            confirmText: '确认',
            success: (res) => {
              if (res.confirm) {
                this.gotoParkHome()
              }
            },
          })
        }
      },
      cancelOrderBtn() {
        this.$showModal({
          title: '确认要取消订单？',
          content: '本订单如使用的优惠内容，取消订单后将回到您的账户中',
          cancelText: '继续缴费',
          confirmText: '确认取消',
          success: (res) => {
            if (res.confirm) {
              this.cancelOrder(true)
            }
          },
        })
      },
      async payOrder() {
        if (this.isOprate || this.isBtnDisWrapShow) return

        this.isOprate = true
        this.isBtnDisWrapShow = true

        this.paytab(this.orderInfo.payOrderID)
      },
      paytab(payOrderId) {
        this.isOprate = false
        this.isBtnDisWrapShow = false
        this.$refs.popPay.accquireOrderInfo(payOrderId)
      },
      gotoParkHome() {
        this.$common.goRoutePage({ url: this.confirmUrl || `/v/park/index/index?pid=${this.pid}&parkType=${this.parkType}`, routeType: 'replace' })
      },
    },
  }
</script>

<style lang="scss">
  page {
    background-color: $bg-gray-color;
  }
</style>

<style lang="scss" scoped>
  @import '../assets/css/reset';

  /deep/ .poppay_panel {
    .closebtn {
      left: 16rpx;
      right: auto;
    }
    .inner {
      &::before {
        content: '';
        width: 304rpx;
        height: 232rpx;
        background: transparent url(https://i1.mallcoo.cn/sp_mall/65u2e4eb-e2d4-4910-943d-eaaa73767ed1.png) no-repeat;
        background-size: cover;
        position: absolute;
        right: 0;
        top: -96rpx;
      }
    }
  }

  /deep/ .poppay_mask {
    background: rgba(var(--theme-color-rgb), 0.8);
  }

  .animated {
    animation-duration: 2s;
  }
  .content {
    font-size: 28rpx;
    color: $level2-font-color;
  }
  .top_tips {
    opacity: 0.8;
    background: $park-top-color;
    box-shadow: 0 2px 32px 0 rgba(0, 0, 0, 0.04);
    padding: 0 24rpx;
    height: 80rpx;
    line-height: 80rpx;
    color: #fff;
    font-size: 28rpx;
  }

  .tips_1 {
    font-size: 32rpx;
    color: #fff;
    margin-right: 11rpx;
  }

  .card_item {
    background-color: #fff;
  }

  .card_content {
    padding: 54rpx 0 0 0;
  }

  .pn_pre {
    background: rgba(245, 166, 35, 0.08);
    border-radius: 50%;
    width: 40rpx;
    height: 40rpx;
    margin-right: 16rpx;
    color: $theme-color;
  }

  .pay-info {
    margin-top: 38rpx;
    padding-bottom: 80rpx;
    text-align: center;
  }

  .pay-price {
    color: $level1-font-color;
  }

  .info_price {
    .info_item {
      padding: 24rpx 32rpx;
      background-color: #fff;
      &:nth-child(2n) {
        background-color: #f8f8f8;
      }
    }
    .tit {
      color: $level1-font-color;
      line-height: 32rpx;
    }
    .val {
      color: $level2-font-color;
      line-height: 32rpx;
    }
  }
  .split_line {
    width: 100%;
    padding-top: 48rpx;
    border-top: 2rpx solid $border-gray-color;
  }

  .info_base {
    padding: 0 32rpx 48rpx 32rpx;
    background-color: #fff;
    .info_item {
      margin-bottom: 32rpx;
      &:last-child {
        margin-bottom: 0;
      }
    }
    .tit {
      color: $level2-font-color;
      line-height: 28rpx;
    }
    .val {
      color: $level1-font-color;
      line-height: 28rpx;
    }
  }

  .opr {
    position: fixed;
    bottom: 0;
    left: 0;
    width: 100%;
    background: #fff;
    box-shadow: 0 -2rpx 0 0 $border-gray-color;
    height: calc(112rpx + var(--safe-bottom));
    padding-bottom: var(--safe-bottom);
    .btn {
      border-radius: 48rpx;
      line-height: 48rpx;
      padding: 16rpx 0;
      width: 328rpx;
      &.cancel_btn {
        background: #f9f9f9;
        border: 2rpx solid rgba(5, 5, 5, 0.1);
        color: $level1-font-color;
        margin-right: 32rpx;
      }
      &.confirm_btn {
        background-image: $btn-bg;
        color: #fff;
      }
    }
  }
</style>
