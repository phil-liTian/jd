<template>
  <view>
    <mc-head :backurl="backurl" backgroundValue="transparent" title="买单结果"></mc-head>
    <view class="wrap">
      <view class="bill-top-tips" :style="wrapStyle">
        <view class="tips-inner">
          <view class="tips-inner-content">
            <block v-if="orderInfo.PaymentOrderStatus === 3">
              <view class="title">
                <text class="uiconfont uicon-suc"></text>
                <text class="text">买单成功</text>
              </view>
              <view class="desc">
                <block v-if="orderInfo.ShowPaymentAmount"
                  ><text>买单金额</text><text class="bill-amount">￥{{ orderInfo.PaymentAmount }}</text
                  ><text class="s-line"></text></block
                ><text>实付金额</text><text class="bill-amount">￥{{ orderInfo.OrderPrice }}</text>
              </view>
            </block>
            <block v-else-if="orderInfo.PaymentOrderStatus === 4">
              <view class="title">
                <text class="uiconfont uicon-fail"></text>
                <text class="text">买单失败</text>
              </view>
              <view class="desc" v-if="orderInfo.RefundReason">
                {{ orderInfo.RefundReason }}
              </view>
            </block>
            <block v-else>
              <view class="title">
                <view class="loading-icons">
                  <view class="loading-icon" v-for="(item, index) in [0, 1, 2, 3, 4, 5, 6, 7]" :key="index">
                    <view class="loading-icon-inner"></view>
                  </view>
                </view>
                <text class="text">支付结果查询中…</text>
              </view>
              <view class="desc" v-if="orderInfo.OrderPrice">
                <block v-if="orderInfo.ShowPaymentAmount"
                  ><text>买单金额</text><text class="bill-amount">￥{{ orderInfo.PaymentAmount }}</text
                  ><text class="s-line"></text></block
                ><text>实付金额</text><text class="bill-amount">￥{{ orderInfo.OrderPrice }}</text>
              </view>
              <view class="desc" v-else><text>实付金额</text><text class="bill-amount">--</text> </view>
            </block>
          </view>
        </view>
      </view>

      <view class="bill-wrap">
        <view class="bill-ad-block">
          <template v-if="orderInfo.ShopUrl">
            <view class="bill-ad-headerlink" :data-url="orderInfo.ShopUrl" @tap="gotoPage">
              <image class="img" :src="orderInfo.ShopLogo"></image>
              <text class="title">{{ orderInfo.ShopName }}</text>
              <view class="arrow-r"></view>
            </view>
          </template>
          <view class="bill-hr-line" v-if="orderInfo.ShopUrl && orderInfo.OrderDetailUrl"></view>
          <template v-if="orderInfo.OrderDetailUrl">
            <view class="bill-ad-footerlink" :data-url="orderInfo.OrderDetailUrl" @tap="gotoPage">
              <view class="title">订单详情</view>
              <view class="arrow-r"></view>
            </view>
          </template>
          <view class="bill-hr-line" v-if="(orderInfo.ShopUrl || orderInfo.OrderDetailUrl) && orderInfo.IsSupportMXFQG"></view>
          <template v-if="orderInfo.IsSupportMXFQG">
            <view class="bill-ad-footerlink" @tap="handleGotoJDBt">
              <view class="title">我的分期账单</view>
              <image class="bt-icon-img" src="https://i1.mallcoo.cn/sp_mall/6aq6b8af-f0ec-49da-b60d-8fb53a85f008.png" mode="widthFix"></image>
              <view class="arrow-r"></view>
            </view>
          </template>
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
        orderid: '',
        orderInfo: {},
        backurl: '',
        stateInterval: null,
        stateSearchLoading: false,
      }
    },
    computed: {
      ...mapGetters(['mid', 'lightUid']),
    },
    onLoad() {
      const { orid, error, sid } = this.$Route.query
      this.orderid = orid
      if (error) {
        this.getShopDetail({ error, sid })
      } else {
        this.getOrderInfo()
      }
    },
    onShow() {
      if (this.stateInterval && !this.stateSearchLoading) {
        this.startSearchState()
      }
    },
    onHide() {
      this.stopSearchState()
    },
    onUnload() {
      this.stopSearchState()
    },
    methods: {
      async getShopDetail({ error, sid }) {
        const res = await this.$axios({
          url: 'api/home/shop/get',
          data: {
            ID: sid,
            MallID: this.mid,
          },
        })
        if (res.m === 1 && res.d) {
          if (this.$common.isNullOrEmpty(res.d.Logo)) {
            res.d.Logo = 'https://i1.mallcoo.cn/sp_mall/77u6lae2-598b-474c-87f5-e85cc08cbe2f.png'
          } else {
            res.d.Logo = this.$common.formatImgUrl(res.d.Logo, 40, 40)
          }
          this.orderInfo = {
            PaymentOrderStatus: 4,
            RefundReason: decodeURIComponent(error),
            ShopUrl: `/v/shop/detail/detail?id=${sid}`,
            ShopLogo: res.d.Logo,
            ShopName: res.d.Name,
            OrderDetailUrl: `/v/capital/mallcoopay/orderDetail?orderid=${this.orderid}`,
          }
        }
      },
      async getOrderInfo() {
        const res = await this.$axios({
          url: 'api/mallcoopay/MallPay/GetOrderInfo',
          data: {
            OrderID: this.orderid,
            UUID: this.lightUid,
          },
        })

        if (!this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          result.ShowPaymentAmount = result.PaymentAmount - result.OrderPrice > 0
          result.PaymentAmount = this.$common.priceToYuan(result.PaymentAmount)
          result.OrderPrice = this.$common.priceToYuan(result.OrderPrice)
          result.ShopUrl = '/v/shop/detail/detail?id=' + result.ShopID

          if (this.$common.isNullOrEmpty(result.ShopLogo)) {
            result.ShopLogo = 'https://i1.mallcoo.cn/sp_mall/77u6lae2-598b-474c-87f5-e85cc08cbe2f.png'
          } else {
            result.ShopLogo = this.$common.formatImgUrl(result.ShopLogo, 40, 40)
          }

          result.OrderDetailUrl = `/v/capital/mallcoopay/orderDetail?orderid=${result.OrderID}`

          this.orderInfo = result
          this.backurl = `/v/capital/mallcoopay/index?bt=4&mid=${this.mid}&sid=${result.ShopID}&payment_price=0&notpartin_price=0`

          if (result.PaymentOrderStatus !== 3 && result.PaymentOrderStatus !== 4) {
            this.getOrderStateInfo()
          }
        }

        if (res.m === 1124) {
          this.$common.showToast(res.e)
        }
      },

      startSearchState() {
        this.getOrderStateInfoAgain()
        this.stateInterval = setInterval(() => {
          if (this.stateSearchLoading) return
          this.getOrderStateInfoAgain()
        }, 3000)
      },

      stopSearchState() {
        clearInterval(this.stateInterval)
      },

      endSearchState() {
        clearInterval(this.stateInterval)
        this.stateInterval = null
      },

      async getOrderStateInfo() {
        uni.showLoading({
          mask: true,
          title: '查询中',
        })

        const res = await this.$axios({
          url: 'api/mallcoopay/MallPay/GetOrderStateInfo',
          data: {
            OrderID: this.orderid,
            UUID: this.lightUid,
          },
        })

        uni.hideLoading()

        if (!this.$common.isNullOrEmpty(res.d)) {
          if (res.d.PaymentOrderStatus !== 3 && res.d.PaymentOrderStatus !== 4) {
            this.startSearchState()
          } else {
            this.orderInfo.PaymentOrderStatus = res.d.PaymentOrderStatus
          }
        }
      },
      async getOrderStateInfoAgain() {
        uni.showLoading({
          mask: true,
          title: '查询中',
        })

        this.stateSearchLoading = true

        const res = await this.$axios({
          url: 'api/mallcoopay/MallPay/GetOrderStateInfoOnce',
          data: {
            OrderID: this.orderid,
            UUID: this.lightUid,
          },
        })

        uni.hideLoading()

        if (!this.$common.isNullOrEmpty(res.d)) {
          if (res.d.PaymentOrderStatus === 3 || res.d.PaymentOrderStatus === 4) {
            this.orderInfo.PaymentOrderStatus = res.d.PaymentOrderStatus
            this.endSearchState()
          }
        }

        this.stateSearchLoading = false
      },
      handleGotoJDBt() {
        if (this.orderInfo.MXFQGUrl) {
          const url = this.orderInfo.MXFQGUrl
          this.$common.goRoutePage({ url, isH5: true })
        }
      },
    },
  }
</script>
<style>
  page {
    background-color: #fff;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  %box {
    border-radius: 16rpx;
    background: $block-bg-white;
    box-shadow: 0 0 20rpx 0 rgba(#ccc, 0.3);
  }

  @keyframes load {
    0% {
      opacity: 0;
    }
    100% {
      opacity: 1;
    }
  }

  .loading-icons {
    display: inline-block;
    position: relative;
    width: 42rpx;
    height: 42rpx;
    margin-right: 8rpx;
    transform: rotate(90deg);
    .loading-icon {
      position: absolute;
      left: 0;
      top: 14rpx;
      width: 42rpx;
      height: 14rpx;
      &-inner {
        position: absolute;
        right: 0;
        top: 50%;
        transform: translateY(-50%);
        border-radius: 50%;
        background: #fff;
      }
      @each $i in (1, 2, 3, 4, 5, 6, 7, 8) {
        &:nth-child(#{$i}) {
          transform: rotate(#{($i - 1) * (360 / 8)}deg);
        }
        &:nth-child(#{$i}) {
          .loading-icon-inner {
            animation: load 1.05s linear #{($i - 1) * 0.15 + 's'} infinite;
            @if $i < 6 {
              width: 8rpx;
              height: 8rpx;
            } @else {
              width: #{0.95 * $i + 'rpx'};
              height: #{0.95 * $i + 'rpx'};
            }
          }
        }
      }
    }
  }

  /deep/ .navbar {
    .mc-head-title {
      color: $white !important;
    }
  }

  .bill-wrap {
    position: relative;
    margin-top: -108rpx;
    padding: 0 $padlr_normal;
  }

  .bill-top-tips {
    position: relative;
    background: $btn-bg;

    .tips-inner {
      padding-top: 48rpx;
      padding-bottom: 158rpx;
      // position: absolute;
      // left: 0;
      // bottom: 0;
      // width: 100%;
    }
    .tips-inner-content {
      .title {
        display: flex;
        align-items: center;
        justify-content: center;
        .uiconfont {
          font-size: 42rpx;
          color: $white;
          margin-right: 8rpx;
        }
        .text {
          font-size: 42rpx;
          color: $white;
          font-weight: bold;
        }
      }
      .desc {
        margin-top: 20rpx;
        font-size: $h5-font-size;
        color: $white;
        text-align: center;
        white-space: pre-wrap;
      }
      .s-line {
        position: relative;
        margin: 0 23rpx;
        width: 1px;
        &::after {
          content: '';
          position: absolute;
          top: 50%;
          left: 50%;
          transform: translate(-50%, -50%);
          width: 1px;
          height: 33rpx;
          background: $block-bg-white;
        }
      }
    }
  }

  .bill-ad-block {
    background: $block-bg-white;
    border-radius: 16rpx;
    overflow: hidden;
    @extend %box;
    .bill-ad-headerlink {
      display: flex;
      align-items: center;
      padding: 28rpx 24rpx 37rpx;
      .img {
        width: 40rpx;
        height: 40rpx;
        margin-right: 16rpx;
      }
      .title {
        flex: 1;
        font-size: 30rpx;
        @extend %ellipsis;
      }
      .arrow-r {
        width: 14rpx;
        height: 14rpx;
        border-color: #ddd;
        margin-left: auto;
      }
    }
    .bill-hr-line {
      position: relative;
      width: 100%;
      &::after {
        content: '';
        position: absolute;
        top: 0;
        left: 24rpx;
        right: 24rpx;
        height: 1px;
        background-color: #eee;
        transform: scaleY(0.5);
        transform-origin: 0 0;
      }
    }
    .bill-ad-bodylink {
      .img {
        width: 100%;
        height: 0;
      }
    }
    .bill-ad-footerlink {
      display: flex;
      align-items: center;
      padding: 36rpx 24rpx;
      .title {
        flex: 1;
        font-size: 30rpx;
      }
      .bt-icon-img {
        width: 36rpx;
        height: auto;
        margin-right: 10rpx;
      }
      .arrow-r {
        width: 14rpx;
        height: 14rpx;
        border-color: #ddd;
        margin-left: auto;
      }
    }
  }
</style>
