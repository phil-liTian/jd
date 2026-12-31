<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="订单详情" backgroundValue="rgba(244, 244, 244, 1)"></mc-head>
    <view class="normal-body" :style="wrapStyle">
      <view class="normal-header">
        <view class="header-title">{{ orderData.Name }}</view>
      </view>
      <view class="menu-group">
        <view class="coupon-item">
          <view v-if="customQuanData">
            <mc-quan :customQuanData="customQuanData"></mc-quan>
          </view>
          <view class="loadnew loadMargin" id="loadmsg" v-else>空空如也~</view>
        </view>
        <view class="payinfo" @click="gotoPage" :data-url="orderData.paydetailUrl" v-if="orderData.PayOrderID != null">查看支付明细</view>
      </view>
      <view class="fixed-bottom">
        <view class="fixd-button" data-url="/v/coupon/mycoupon/index" @click="gotoPage">查看券包</view>
      </view>
    </view>
  </view>
</template>
<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        id: '',
        orderData: {},
        customQuanData: '', //券组件数据
      }
    },

    components: {},
    computed: {
      ...mapGetters(['mid', 'domain']),
    },
    props: {},
    onLoad(options) {
      this.options = this.$Route.query
      this.id = this.options.id
      this.getOrderDetail()
    },
    methods: {
      //处理券组件数据
      handleQuanData(BussinessID) {
        const BusinessIDList = []
        BusinessIDList.push(BussinessID)
        this.customQuanData = {
          BusinessIDList,
          showCustomCode: true,
          pageUrl: this.pageUrl,
          maxDisplay: 10,
        }
      },

      async getOrderDetail() {
        const postData = {
          ID: this.id,
          Mallid: this.mid,
        }
        const res = await this.$axios({
          url: `api/giftbag/CouponPackage/OrderDetail`,
          data: postData,
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          result.PayOrderID = res.d.PayOrderID
          result.paydetailUrl = this.domain + 'a/pay/' + this.mid + '/Pay/PayOrder?id=' + result.PayOrderID
          this.orderData = result
          const BussinessID = result.BussinessID

          this.handleQuanData(BussinessID)
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  .normal-body {
    padding-bottom: 136rpx;
  }
  .normal-header {
    .header-title {
      height: 100rpx;
      line-height: 100rpx;
      font-size: 36rpx;
      text-align: center;
      color: $theme-color;
    }
  }
  .menu-group {
    .title {
      padding: 0 24rpx 14rpx 24rpx;
      font-size: 24rpx;
      color: $level2-font-color;
    }
    .coupon-item {
      padding: 0 24rpx 48rpx 24rpx;
    }
    .minner {
      padding: 0 32rpx;
    }
    .menu-list {
      .menu-list-item {
        position: relative;
        overflow: hidden;
        background: $white;
        border-radius: 16rpx;
        margin: 0 24rpx 20rpx 24rpx;
        padding: 24rpx 32rpx;
        .item-content,
        .item-content-left {
          display: flex;
          align-items: center;
        }
        .item-content {
          justify-content: space-between;
        }
      }
      .text .time {
        color: $level2-font-color;
        margin-top: 16rpx;
      }
      .code-box {
        width: 56rpx;
        height: 56rpx;
        background: $bg-gray-color-bag;
        border-radius: 8rpx;
        display: flex;
        align-items: center;
        justify-content: center;
        .iconerweima {
          width: 26rpx;
          height: 26rpx;
          color: $level1-font-color;
        }
      }
    }
  }
  .fixed-bottom {
    width: 100%;
    padding: 24rpx 32rpx;
    padding-bottom: 26rpx;
    position: fixed;
    bottom: 0;
    z-index: 10;
    background: $white;
    box-shadow: 0 2rpx 16rpx 0 rgba(0, 0, 0, 0.08);
    border-radius: 16rpx 16rpx 0 0;
    .fixd-button {
      width: 100%;
      height: 96rpx;
      line-height: 96rpx;
      text-align: center;
      background-image: $btn-bg;
      border-radius: 48rpx;
      color: #fff;
      font-size: 36rpx;
    }
  }
  .payinfo {
    text-align: center;
    color: #5970a0;
    font-size: 26rpx;
    padding: 10rpx 0;
  }
</style>
