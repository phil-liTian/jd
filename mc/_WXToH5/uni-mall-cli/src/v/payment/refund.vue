<template>
  <view class="payment-page" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>
    <view class="payment-body" v-if="showRefund">
      <view class="apay-tit taC">
        <view class="count"
          ><text class="num">-{{ refundAmount }}</text> 元</view
        >
        <view class="f_color999">退款金额</view>
      </view>
      <view class="apay-detail">
        <view class="list" v-for="(item, index) in paylist" :key="index">
          <view class="bar">
            <text class="name">{{ item.name }}</text>
            <view class="con fr">{{ item.con }}</view>
          </view>
        </view>
        <!--退款进度-->
        <view class="refcontent">
          <view class="tit">退款进度</view>
          <view class="ref-schd">
            <view :class="'item' + (index === 0 ? ' act fc_default' : '')" v-for="(item, index) in refundList" :key="index">
              <view class="ref-schd-tit font14">{{ item.name }}</view>
              <view class="ref-schd-time">{{ item.time }}</view>
            </view>
          </view>
        </view>
        <view v-if="mallTel != ''" class="custel">
          <view class="custel-inner" @click="callPhone" :data-tel="mallTel"><text class="uiconfont uicon-linetel"></text>客服电话</view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'

  export default {
    data() {
      return {
        headTitle: '退款明细',
        orderId: '',
        paylist: [],
        refundList: [],
        showRefund: false,
        refundAmount: 0,
        mallTel: '',
      }
    },
    onLoad() {
      const { id } = this.$Route.query
      this.orderId = id
      this.getOrderLog()
    },
    computed: {
      ...mapGetters(['mid']),
    },
    methods: {
      processOrderNo(orderno) {
        if (orderno.length <= 28) return orderno
        orderno = orderno.substring(0, 12) + '....' + orderno.substring(orderno.length - 12, orderno.length)
        return orderno
      },
      async getOrderLog() {
        const res = await this.$axios({
          url: `api/pay/pay/GetOrderLog`,
          data: {
            OrderNo: this.orderId,
            MallId: this.mid,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          this.paylist = [
            {
              name: '退款单号',
              con: this.processOrderNo(result.RefundId),
            },
            {
              name: '退款原因',
              con: result.RefundReson,
            },
            {
              name: '退款途径',
              con: result.Channel,
            },
          ]
          this.refundAmount = +result.Amount
          this.mallTel = result.MallTel || ''
          if (result.Logs?.length) {
            this.refundList = result.Logs.map((item) => {
              return {
                name: item.Remark,
                time: item.EventTime,
              }
            })
          }
          this.showRefund = true
        }
      },
      callPhone(e) {
        uni.makePhoneCall({
          phoneNumber: e.currentTarget.dataset.tel,
        })
      },
    },
  }
</script>

<style lang="scss">
  page {
    background: $block-bg-white;
    min-height: 100vh;
  }
</style>

<style lang="scss" scoped>
  .apay-tit {
    font-size: $h4-font-size;
    color: $gray-300;
    padding: 68rpx 0;
    .count {
      margin: 40rpx 0 20rpx;
      .num {
        font-size: 64rpx;
        color: $gray-500;
        font-weight: bold;
      }
    }
  }
  .apay-detail {
    .list {
      padding: 0 $padlr_normal;
      .bar {
        border-bottom: 1rpx $border-gray-color solid;
        padding: 32rpx 0;
        font-size: $h3-font-size;
        display: flex;
        justify-content: space-between;
        .name {
          color: $gray-300;
        }
        .con {
          color: $gray-500;
          width: 60%;
          word-break: break-all;
          text-align: right;
        }
      }
    }
  }
  .refcontent .tit {
    font-size: $h3-font-size;
    color: $gray-300;
    padding: 32rpx;
  }
  .ref-schd {
    background-color: $block-bg-white;
    .item {
      position: relative;
      padding: 0 30rpx 0 80rpx;
      color: $gray-300;
      &:last-child:after {
        height: 60%;
      }
      &:before {
        content: '';
        position: absolute;
        top: 28rpx;
        left: 34rpx;
        width: 16rpx;
        height: 16rpx;
        background-color: $gray-200;
        border-radius: 100%;
        z-index: 1;
      }
      &:after {
        content: '';
        position: absolute;
        top: 28rpx;
        left: 42rpx;
        width: 1px;
        height: 100%;
        border-left: 1px dashed #e9e9e9;
      }
    }
    .act:before {
      content: '';
      top: 20rpx;
      left: 28rpx;
      width: 20rpx;
      height: 20rpx;
      background-color: $theme-color;
      border: 4rpx solid #f3d6b6;
    }
    .act:first-child .ref-schd-tit {
      border: 0;
    }
    .ref-schd-tit {
      padding-top: 16rpx;
      border-top: 1rpx solid #e9e9e9;
    }
    .ref-schd-time {
      font-size: $h5-font-size;
      padding: 10rpx 0 14rpx;
    }
  }
  .custel {
    text-align: center;
    padding: 66rpx 0;
    .custel-inner {
      display: inline-block;
      vertical-align: middle;
      font-size: 26rpx;
      color: #5970a0;
    }
    .uicon-linetel {
      font-size: $h5-font-size;
      &:before {
        display: inline-block;
        vertical-align: middle;
        margin-right: 10rpx;
      }
    }
  }
</style>
