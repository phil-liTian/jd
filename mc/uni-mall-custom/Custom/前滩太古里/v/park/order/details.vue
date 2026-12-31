<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle" :backgroundValue="headBg"></mc-head>
    <view class="page-body" v-if="orderInfo">
      <view class="content">
        <view class="park_card_item">
          <view class="card_content">
            <view class="pn_wrap df-ic">
              <text class="pn_pre df-ic">P</text>
              <text class="pn">{{ orderInfo.parkName }}</text>
            </view>
            <view class="pay-info">
              <view>
                <text class="pay-price font32 f-bold-600">{{ orderInfo.amount }}</text>
                <text class="pay-unit">元</text>
              </view>
              <view :class="className">{{ resultMessage }}</view>
            </view>
          </view>
        </view>
        <view class="info_price">
          <view class="info_item df-sc">
            <text class="tit font16">车牌号</text>
            <text class="val font16">{{ plateNo }}</text>
          </view>
          <view v-if="orderInfo.totalAmount > 0" class="info_item df-sc">
            <text class="tit font16">总停车费</text>
            <text class="val font16">{{ orderInfo.totalAmount }}元</text>
          </view>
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
          <view class="info_item df-sc">
            <text class="tit font14">支付时间</text>
            <text class="val font14">{{ !orderInfo.payTime ? '--' : orderInfo.payTime }}</text>
          </view>
          <view class="info_item df-sc">
            <text class="tit font14">缴费方式</text>
            <text class="val font14">{{ orderInfo.channelName }}</text>
          </view>
        </view>
      </view>
    </view>

    <!-- 弹框 -->
    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import parkInvoiceMixin from '../utils/invoice-mixin'
  import parkDefaultMixin from '../utils/mixin'

  export default {
    mixins: [parkDefaultMixin, parkInvoiceMixin],
    data() {
      return {
        headTitle: '订单详情',
        headBg: 'transparent url(https://i1.mallcoo.cn/sp_mall/6cuejbbe-beb3-4d47-92ca-2264fcc995f2.png) no-repeat top left',
        orderInfo: null,
        resultMessage: '',
        className: '',
        orderid: '',
        orderNo: '',
        parkType: 0,
        loading: false,
      }
    },
    onLoad() {
      const { orderid, parkType, orderNo } = this.$Route.query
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
      ...mapGetters(['mid', 'uid', 'lightUid', 'domain', 'platform']),
    },
    methods: {
      getClassNameAndResultMsg(orderStatus, payStatusStr) {
        let className = ''
        let resultMessage = ''

        switch (orderStatus) {
          case -1:
            className = 'f-red'
            resultMessage += `缴费失败(${payStatusStr})`
            break
          case 1:
            className = 'f-blue'
            resultMessage += '待支付'
            break
          case 2:
            className = 'f-green'
            resultMessage += '缴费成功'
            break
          default:
            break
        }

        return {
          className,
          resultMessage,
        }
      },
      async getOrder() {
        const res = await this.$axios({
          url: 'api/taikooli/ParkOrder/ParkOrderResult',
          data: {
            mallID: this.mid,
            parkType: this.parkType,
            uuid: this.lightUid,
            orderID: this.orderid,
            orderNo: this.orderNo,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const { resultMessage, className } = this.getClassNameAndResultMsg(res.d.orderStatus, res.d.payStatusStr)

          this.orderInfo = res.d
          this.resultMessage = resultMessage
          this.className = className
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
      background: rgba(245, 166, 35, 0.08);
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
      background-color: #fff;
      // &:nth-child(2n + 1) {
      //   background-color: #fff;
      // }
      // &:nth-child(2n + 2) {
      //   background-color: #f8f8f8;
      // }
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
