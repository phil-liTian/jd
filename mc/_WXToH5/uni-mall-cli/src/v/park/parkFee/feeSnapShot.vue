<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>
    <view class="park-body animated fadeIn" v-if="isNormal">
      <view class="content">
        <view v-if="orderInfo.OrderPrice > 0" class="top_tips df-ic-ai">
          <text class="uiconfont uicon-wait tips_1"></text>
          <text class="ellipsis">温馨提示：请您{{ timeStr }}内去支付，逾时将取消订单</text>
        </view>

        <view v-else class="top_tips df-ic-ai">
          <text class="uiconfont uicon-wait tips_1"></text>
          <text class="ellipsis">尚未进入计费时间范畴，请直接开车离场</text>
        </view>

        <view class="card_item">
          <view class="card_content">
            <view class="pn_wrap df-ic">
              <text class="pn_pre df-ic">P</text>
              <text class="pn">{{ orderInfo.ParkName }}</text>
            </view>
            <view class="pay-info">
              <view>
                <text class="pay-price font32 f-bold-600">{{ orderInfo.OrderPrice }}</text>
                <text>元</text>
              </view>
              <text>待付金额</text>
            </view>
          </view>
        </view>

        <view class="info_price">
          <view class="info_item df-sc">
            <text class="tit font16">{{ orderInfo.PlateNo == '' ? '小票号' : '车牌号' }}</text>
            <text class="val font16">{{ orderInfo.PlateNo == '' ? orderInfo.Barcode : orderInfo.PlateNo }}</text>
          </view>
          <template v-if="orderInfo.PaidAmount > 0">
            <view class="info_item df-sc">
              <text class="tit font16">总停车费</text>
              <text class="val font16">{{ orderInfo.ParkingFee }}元</text>
            </view>
            <view class="info_item df-sc">
              <text class="tit font16">已付金额</text>
              <text class="val font16">-{{ orderInfo.PaidAmount }}元</text>
            </view>
          </template>
          <view v-for="(item, index) in rightsModelList" :key="index" class="info_item df-sc">
            <text class="tit font16">{{ item.name }}</text>
            <text class="val font16">{{ item.value }}</text>
          </view>
          <view v-if="orderInfo.Deduction > 0" class="info_item df-sc">
            <text class="tit font16">总优惠金额</text>
            <text class="val font16">-{{ orderInfo.Deduction }}元</text>
          </view>
        </view>

        <view class="info_base">
          <view class="split_line"></view>
          <view class="info_item df-sc">
            <text class="tit font14">入场时间</text>
            <text class="val font14">{{ orderInfo.EntryTime }}</text>
          </view>
          <view class="info_item df-sc">
            <text class="tit font14">停车时长</text>
            <text class="val font14">{{ orderInfo.ParkingTimeToDay }}</text>
          </view>
          <view class="info_item df-sc">
            <text class="tit font14">订单创建时间</text>
            <text class="val font14">{{ orderInfo.CreateTime }}</text>
          </view>
        </view>
      </view>
      <view v-if="orderInfo.OrderPrice > 0" class="opr df-ic">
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
  import { executeRiskCheck } from '@/libs/utils/util/risk_helper'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '停车信息',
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
        cancel_Interval: null,
        isGetData: false,
        confirmUrl: '',
        pid: '',
      }
    },
    onLoad() {
      const { pid, orderid } = this.$Route.query

      this.pid = pid || 0
      this.orderid = parseInt(orderid || 0)

      this.changeParentData()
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
      this.clearCancelInterval()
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
      ...mapGetters(['mid', 'uid', 'miniOpenId', 'wxOpenId', 'domain']),
    },
    methods: {
      changeParentData() {
        const pages = getCurrentPages()

        if (pages.length > 1) {
          const beforePage = pages[pages.length - 2]

          if (beforePage.changeData) {
            beforePage.changeData()
          }
        }
      },
      orderTimeOut() {
        this.$refs.popPay.closepal()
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
      clearCancelInterval() {
        if (this.cancel_Interval) {
          clearInterval(this.cancel_Interval)
          this.cancel_Interval = null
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
          url: 'api/park/ParkFee/GetFeeSnapShot',
          data: {
            MallID: this.mid,
            ParkID: this.pid,
            OrderID: this.orderid,
            UID: this.uid,
          },
        })

        if (res.m != null) {
          if (res.m === 1) {
            if (res.e === '已支付') {
              this.$common.goRoutePage({
                url: `/v/park/order/payResult?orderid=${this.orderid}&pid=${this.pid}`,
              })
            } else {
              const result = res.d
              if (!this.$common.isNullOrEmpty(result)) {
                result.Deduction = this.$common.priceToYuan(result.ParkingFee - result.OrderPrice + result.ChargeAmount)
                result.OrderPrice = this.$common.priceToYuan(result.OrderPrice)
                result.ParkingFee = this.$common.priceToYuan(result.ParkingFee)
                result.PaidAmount = this.$common.priceToYuan(result.PaidAmount)
                result.CreateTime = this.$common.formatTime(new Date(result.CreateTime), '-')
                result.ParkingTimeToDay = result.ParkingSeconds ? this.$common.formatSecondsToDay(result.ParkingSeconds) : this.$common.formatMinutesToDay(result.ParkingMinutes)

                if (result.RightsModelList != null) {
                  this.rightsModelList = result.RightsModelList.map((item) => {
                    let value = ''

                    if (item.RuleShowType === 2) {
                      value += '+' + this.$common.priceToYuan(item.Amount) + '元'
                    } else {
                      if (item.Amount > 0) {
                        value += '-' + this.$common.priceToYuan(item.Amount) + '元'
                      }
                    }

                    if (item.Minutes > 0) {
                      value += (value === '' ? '' : ',') + '-' + this.$common.formatMinutesToDay(item.Minutes)
                    }

                    return {
                      name: item.RightsName,
                      value,
                    }
                  })
                }

                this.freeAmount = result.FreeAmount
                this.orderInfo = result
                this.isNormal = true

                if (result.ExpireDate) {
                  if (result.timetip) {
                    this.timeSpan = +new Date(result.timetip.replace(/-/g, '/')) - +new Date()
                    this.expireDate = result.ExpireDate
                    this.coutDownDiff()
                  }
                }
              }
            }
          } else {
            this.$showModal({
              content: res.m === 1163 ? '交易已成功' : (res.e || '请求失败') + '，请重新下单',
              showCancel: false,
              confirmText: '确认',
              success: (res) => {
                if (res.confirm) {
                  this.gotoParkHome()
                }
              },
            })
          }
        }
      },
      async cancelOrder(isTrue) {
        if (this.isOprate) return
        this.isOprate = true

        const res = await this.$axios({
          url: 'api/park/ParkFee/CancelOrderV3',
          data: {
            MallID: this.mid,
            OrderID: this.orderid,
            UID: this.uid,
          },
        })

        this.isOprate = false

        if (res.m != null) {
          if (res.m === 1) {
            if (isTrue) {
              if (this.orderInfo.PlateNo != '') {
                this.confirmUrl = `/v/park/index/index?pid=${this.pid}`
              } else if (this.orderInfo.Barcode != '') {
                this.confirmUrl = `/v/park/parkFee/payByBarcode?pid=${this.pid}`
              } else {
                this.confirmUrl = ''
              }
            } else {
              this.confirmUrl = `/v/park/parkFee/feeDetails?pid=${this.pid}&plate=${this.orderInfo.PlateNo}&barcode=${this.orderInfo.Barcode}&carInputType=${this.orderInfo.CarInputType}`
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
            if (res.m === 1132) {
              this.confirmUrl = `/v/park/order/payResult?orderid=${this.orderid}&pid=${this.pid}`
            } else {
              this.confirmUrl = `/v/park/index/index?pid=${this.pid}`
            }
            this.$showModal({
              title: res.m === 1132 ? '订单取消失败' : '',
              content: res.m === 1132 ? '该订单已取消' : (res.e || '请求失败') + '，请重新下单',
              showCancel: false,
              confirmText: '确认',
              success: (res) => {
                if (res.confirm) {
                  this.gotoParkHome()
                }
              },
            })
          }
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

        const url = 'api/park/ParkFee/PayFeeV31En' // PayFeeV31EnFK

        this.isOprate = true
        this.isBtnDisWrapShow = true
        this.intervalTaskUrl = url
        this._cancelTask()

        const res = await executeRiskCheck({
          bizType: 'PARK',
          sendRequest: (tdHeader, riskVerifyData) => {
            this.isOprate = true
            this.isBtnDisWrapShow = true
            return this.$axios({
              url,
              header: tdHeader,
              data: {
                Data: this.$common.encryptJson({
                  MallID: this.mid,
                  ParkID: this.pid,
                  UID: this.uid || 0,
                  OpenId: this.miniOpenId || this.wxOpenId,
                  MCOpenId: this.miniOpenId || this.wxOpenId,
                  PlateNo: this.orderInfo.PlateNo,
                  Barcode: this.orderInfo.Barcode,
                  OrderID: this.orderid,
                  FreeMinutes: 0,
                  FreeAmount: this.freeAmount,
                  OrderPrice: this.$common.signFigures(parseFloat(this.orderInfo.OrderPrice) * 100.0),
                  ChargeAmount: this.orderInfo.ChargeAmount,
                  RightsModelList: [],
                  ReturnUrl: `${this.domain}v/park/order/payResult?mid=${this.mid}&orderid=`,
                  ...riskVerifyData,
                }),
              },
            })
          },
        })

        this.isOprate = false

        if (res.m === 352 || res.m === 353) {
          this.isBtnDisWrapShow = false
          return
        }

        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            if (this.$common.toNullTrim(res.d.PayOrderId) == '') {
              this.$common.goRoutePage({
                url: `/v/park/order/payResult?orderid=${res.d.OrderID}&pid=${this.pid}`,
              })
              return
            } else {
              this.paytab(res.d.PayOrderId)
              return
            }
          }
        } else if (res.m === 1125) {
          this.$showModal({
            title: '停车费已变动',
            content: '抱歉，停车费已变动，请重新确认订单后尽快付款',
            showCancel: false,
            confirmText: '确认',
            success: (res) => {
              if (res.confirm) {
                this.cancelOrder(false)
              }
            },
          })
        } else {
          if (res?.errMsg?.indexOf('abort') > -1) {
            this.isBtnDisWrapShow = false
            this.$showModal({
              title: '核对停车费用失败',
              content: '向停车场核对停车费用无响应，请重试',
              showCancel: false,
              confirmText: '确认',
              success: (res) => {
                if (res.confirm) {
                  this.isOprate = false
                  this.getData()
                }
              },
            })
          } else {
            this.gotoParkErrorPage({
              pid: this.pid,
              msg: res.e || '',
            })
          }
        }
      },
      _cancelTask() {
        this.cancel_Interval = setInterval(() => {
          if (this.isOprate) {
            if (this.intervalTaskUrl != '') {
              this.$common.cancelToken({ url: this.intervalTaskUrl })
            }
            clearInterval(this.cancel_Interval)
            this.cancel_Interval = null
          }
        }, 6000)
      },
      paytab(payOrderId) {
        this.isBtnDisWrapShow = false
        this.$refs.popPay.accquireOrderInfo(payOrderId)
      },
      gotoParkHome() {
        this.$common.goRoutePage({ url: this.confirmUrl || `/v/park/index/index?pid=${this.pid}`, routeType: 'replace' })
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
    background: $theme-opacity-color;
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
      &:nth-child(2n + 1) {
        background-color: #fff;
      }
      &:nth-child(2n + 2) {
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
