<template>
  <view class="wrap">
    <!-- 顶部导航 -->
    <mc-head backdelta="1" homeurl="123123" title="参与结果"></mc-head>
    <!-- 主体内容 -->
    <view class="main" :style="wrapStyle">
      <view v-if="orderStatus === 0" class="info">
        <image src="https://i1.mallcoo.cn/sp_mall/7b0dg20f-b375-4c4c-b2da-8271e5907208.png" class="info-icon"></image>
        <view class="info-text">提交处理中</view>
      </view>
      <view v-if="orderStatus === 1" class="info">
        <image src="https://i1.mallcoo.cn/sp_mall/770cg9a0-9300-455a-bf43-e3303d202ef9.png" class="info-icon"></image>
        <view class="info-text">恭喜您参与成功</view>
      </view>
      <view v-if="orderStatus === 2" class="info">
        <image src="https://i1.mallcoo.cn/sp_mall/7302g923-e5d9-4d3c-bfeb-14db6a287ac3.png" class="info-icon"></image>
        <view class="info-text">参与失败</view>
      </view>
      <view class="btn">
        <view class="btn-item cancel" :data-url="'v/incentive/receiveDetail?id=' + id" @click="gotoPage">查看赠品详情</view>
        <view class="btn-item confirm" :data-url="domain + 'a/incentive/' + mid" @click="gotoPage">查看其它满赠</view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'

  export default {
    data() {
      return {
        // 订单ID
        id: '',
        // 是否成功
        isSuccess: '',
        // 订单状态 0 处理中 1 成功 2 失败
        orderStatus: null,
      }
    },
    computed: {
      ...mapGetters(['domain', 'mid']),
    },
    async mounted() {
      const id = this.$Route.query.id
      const isSuccess = this.$Route.query.isSuccess
      this.id = id
      this.isSuccess = isSuccess
      // 订单已完全下单成功
      if (isSuccess == 1) {
        this.orderStatus = 1
      } else {
        // 获取订单状态（为了支持用户在“提交订单中”手动刷新页面时，状态会变）
        this.getOrderState()
      }
    },
    methods: {
      // 获取当前订单状态
      getOrderState() {
        const para = {
          MallID: this.mid,
          OrderID: this.id,
        }
        this.$axios({ url: `a/incentive/API/order/GetOrderStateByID?_type=3`, data: para }).then((res) => {
          if (res.d) {
            if (res.d.OrderState == 1) {
              this.orderStatus = 1
            } else if (res.d.OrderState == 2 || res.d.OrderState == 3) {
              this.orderStatus = 0
            } else if (res.d.OrderState == 4) {
              this.orderStatus = 2
            }
          }
        })
      },
      gotoPage(event) {
        const url = event.currentTarget.dataset.url
        this.$common.goRoutePage({ url })
      },
    },
  }
</script>
<style>
  page {
    min-height: 100vh;
    background-color: #eee;
  }
</style>
<style lang="scss" scoped>
  .wrap {
    .main {
      .info {
        padding: 120rpx 0 80rpx;
        text-align: center;
        .info-icon {
          display: block;
          width: 144rpx;
          height: 144rpx;
          margin: 0 auto 40rpx;
        }
        .info-text {
          font-size: 32rpx;
          color: #333;
        }
      }
      .btn {
        display: flex;
        padding: 0 20rpx;
        justify-content: space-between;
        .btn-item {
          display: flex;
          width: 344rpx;
          height: 80rpx;
          justify-content: center;
          align-items: center;
          font-size: 32rpx;
          color: #fff;
          background: $btn-bg;
          border-radius: 10rpx;
          &.cancel {
            color: #ff8500;
            background: #fff;
            border: 1px solid #ff8500;
          }
        }
      }
    }
  }
</style>
