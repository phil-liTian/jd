<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>
    <view class="page-body" v-if="orderInfo">
      <view class="content">
        <view class="park_card_item">
          <view class="card_content">
            <view class="pn_wrap df-ic">
              <text class="pn_pre df-ic">P</text>
              <text class="pn">{{ orderInfo.ParkName }}</text>
            </view>
            <view class="pay-info">
              <view>
                <text class="pay-price font32 f-bold-600">{{ orderInfo.OrderPrice }}</text>
                <text class="pay-unit">元</text>
              </view>
              <view :class="className">{{ resultMessage }}</view>
            </view>
          </view>
        </view>
        <view class="info_price">
          <view class="info_item df-sc">
            <text class="tit font16">{{ orderInfo.PlateNo == '' ? '小票号' : '车牌号' }}</text>
            <text class="val font16">{{ orderInfo.PlateNo == '' ? orderInfo.Barcode : orderInfo.PlateNo }}</text>
          </view>
          <view v-if="orderInfo.PaidAmount > 0" class="info_item df-sc">
            <text class="tit font16">总停车费</text>
            <text class="val font16">{{ orderInfo.ParkingTotalFee }}元</text>
          </view>
          <view v-if="orderInfo.PaidAmount > 0" class="info_item df-sc">
            <text class="tit font16">已付金额</text>
            <text class="val font16">-{{ orderInfo.PaidAmount }}元</text>
          </view>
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
            <text class="val font14">{{ orderInfo.ParkingMinutes }}</text>
          </view>
          <view v-if="orderInfo.ExitTime" class="info_item df-sc">
            <text class="tit font14">出场时间</text>
            <text class="val font14">{{ orderInfo.ExitTime }}</text>
          </view>
          <view class="info_item df-sc">
            <text class="tit font14">订单创建时间</text>
            <text class="val font14">{{ orderInfo.CreateTime }}</text>
          </view>
          <view class="info_item df-sc">
            <text class="tit font14">支付时间</text>
            <text class="val font14">{{ orderInfo.PayTime || '--' }}</text>
          </view>
          <view class="info_item df-sc">
            <text class="tit font14">缴费方式</text>
            <text class="val font14">{{ orderInfo.PayChannel }}</text>
          </view>
          <view class="info_item df-sc">
            <text class="tit font14">支付方式</text>
            <text class="val font14">{{ orderInfo.PayType }}</text>
          </view>
        </view>
      </view>
    </view>

    <!-- 弹框 -->
    <mc-modal ref="mcModal"></mc-modal>

    <!-- 定制开票 -->
    <mc-park-invoice :isShow.sync="invoiceShow" @confirm="openInvoice"></mc-park-invoice>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import parkInvoiceMixin from '../utils/invoice-mixin'
  import parkDefaultMixin from '../utils/mixin'
  import mcParkInvoice from '../components/mc-park-invoice/mc-park-invoice'

  export default {
    mixins: [parkDefaultMixin, parkInvoiceMixin],
    data() {
      return {
        headTitle: '订单详情',
        orderInfo: null,
        rightsModelList: [],
        resultMessage: '',
        className: '',
        orderid: '',
        invoiceShow: false,
        loading: false,
        pid: '',
      }
    },
    components: {
      mcParkInvoice,
    },
    onLoad() {
      const { orderid } = this.$Route.query
      this.orderid = orderid || 0
      this.getOrder()
    },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '订单详情',
      }
    },
    computed: {
      ...mapGetters(['mid', 'uid', 'domain', 'platform']),
    },
    methods: {
      getClassNameAndResultMsg(orderStatus, refundStatus) {
        let className = ''
        let resultMessage = ''

        switch (orderStatus) {
          case 1:
          case 2:
            className = 'f-blue'
            resultMessage += '待支付'
            break

          case 3:
            className = 'f-green'
            resultMessage += '缴费成功'
            break

          case 4:
            className = 'f-red'
            resultMessage += '缴费失败'

            switch (refundStatus) {
              case 0:
                //无需退款
                break

              case 1:
                //退款中
                resultMessage += '(退款中)'
                break

              case 2:
                //已退款
                resultMessage += '(已退款)'
                break

              case 3:
                //退款失败
                resultMessage += '(退款失败)'
                break

              case 5:
                //退款失败
                resultMessage += '(已申请退款)'
                break

              default:
            }

            break

          default:
        }

        return {
          className,
          resultMessage,
        }
      },
      async getOrder() {
        const res = await this.$axios({
          url: 'api/park/ParkFee/GetParkFeeOrderDetailV3',
          data: {
            MallID: this.mid,
            OrderID: this.orderid,
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          result.Deduction = this.$common.priceToYuan(result.ParkingFee - result.OrderPrice + result.ChargeAmount)
          result.OrderPrice = this.$common.priceToYuan(result.OrderPrice)
          result.ParkingFee = this.$common.priceToYuan(result.ParkingFee)
          result.PaidAmount = this.$common.priceToYuan(result.PaidAmount)
          result.ChargeAmount = this.$common.priceToYuan(result.ChargeAmount)

          if (result.ParkingTotalFeeOrigin) {
            result.ParkingTotalFee = this.$common.priceToYuan(result.ParkingTotalFeeOrigin)
          }

          let rightsModelList = []

          if (result.RightsModelList != null) {
            rightsModelList = result.RightsModelList.map((item) => {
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
                value: value,
              }
            })
          }

          const { resultMessage, className } = this.getClassNameAndResultMsg(result.ParkOrderStatus, result.ParkRefundStatus)

          this.orderInfo = result
          this.pid = result.ParkID
          this.rightsModelList = rightsModelList
          this.resultMessage = resultMessage
          this.className = className

          // 获取定制开票配置
          this.getInvoiceSetting()
        }
      },
      async gotoInvoiceCenter() {
        if (this.loading) return
        this.loading = true

        const res = await this.$axios({
          url: 'api/park/Invoice/ApplyIC',
          data: {
            UID: this.uid || 0,
            MallID: this.mid,
            OrderIDs: [this.orderid],
            ReturnUrl: `${this.domain}v/park/order/list?mid=${this.mid}&pid=${this.pid}`,
            UUID: await this.$store.dispatch('user/getLightUid'),
          },
        })

        this.loading = false

        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            const result = res.d
            if (!this.$common.isNullOrEmpty(result.ReturnUrl)) {
              this.$common.goRoutePage({ url: result.ReturnUrl })
            } else if (!this.$common.isNullOrEmpty(result.InvoiceOrderNo)) {
              this.$common.goRoutePage({
                url: `/v/invoicecenter/apply?orderno=${result.InvoiceOrderNo}`,
              })
            }
          }
        } else {
          this.$showModal({
            content: res.e || '开票失败',
            showCancel: false,
          })
        }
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

  .page-body {
    padding-bottom: calc(var(--safe-bottom) + 112rpx);
  }
  .f-green {
    color: #45bb44;
  }
  .f-blue {
    color: #2395ff;
  }
  .f-red {
    color: #f76a49;
  }

  .park_card_item {
    background-color: #fff;
  }

  .card_content {
    padding-top: 54rpx;
    .pn_pre {
      width: 40rpx;
      height: 40rpx;
      margin-right: 16rpx;
      color: $theme-color;
      background: $theme-opacity-color;
      border-radius: 50%;
    }
    .pay-info {
      margin-top: 38rpx;
      padding-bottom: 80rpx;
      text-align: center;
      .pay-unit {
        font-size: 24rpx;
        color: $level2-font-color;
      }
    }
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
    padding: 0 32rpx 48rpx;
    background-color: #fff;
    .info_item {
      margin-bottom: 32rpx;
      &:last-child {
        margin-bottom: 0;
      }
      .tit {
        color: $level2-font-color;
        line-height: 28rpx;
      }
      .val {
        line-height: 28rpx;
      }
    }
  }
</style>
