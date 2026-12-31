<template>
  <view>
    <mc-head homeurl="123123" title="支付结果"></mc-head>
    <view class="pgresult" :style="wrapStyle">
      <view class="inner">
        <image src="https://i1.mallcoo.cn/sp_mall/7fs7jc28-12e8-4481-9cd6-805f08c861f4.png" mode="widthFix"></image>
        <view class="cor-green name">支付成功</view>
      </view>
      <view class="btns dis_flex">
        <button @click="gotoPageIndex">返回首页</button>
        <button @click="gotoPageOrder">查看订单</button>
      </view>
    </view>
  </view>
</template>
<script>
  export default {
    data() {
      return {
        options: {},
      }
    },
    onLoad(options) {
      this.options = this.$Route.query
    },
    methods: {
      gotoPageIndex() {
        this.$common.goRoutePage({ url: `/v/marketing/giftbag/index?id=${this.options.pid}` })
      },
      gotoPageOrder() {
        this.$common.goRoutePage({ url: `/v/marketing/giftbag/detail?id=${this.options.id}` })
      },
    },
  }
</script>
<style lang="scss" scoped>
  /*订单结果*/
  .pgresult {
    .inner {
      text-align: center;
      padding: 92rpx 0;
      image {
        width: 128rpx;
        height: 128rpx;
      }
      .name {
        margin-top: 32rpx;
        font-size: $h3-font-size;
      }
    }
    .btns {
      padding: 0 $padlr_normal;
      button {
        flex: 1;
        margin: 0 16rpx;
        text-align: center;
        font-size: $h2-font-size;
        border-radius: 48px;
        &:first-child {
          background-color: #f9f9f9;
          border: 1rpx solid rgba(5, 5, 5, 0.1);
          color: $level1-font-color;
          line-height: 92rpx;
        }
        &:last-child {
          background-image: $btn-bg;
          color: $white;
          line-height: 96rpx;
        }
      }
    }
  }
</style>