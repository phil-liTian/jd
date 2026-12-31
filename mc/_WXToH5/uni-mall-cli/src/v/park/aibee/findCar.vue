<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>
    <view></view>

    <!-- 弹框 -->
    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import parkDefaultMixin from '../utils/mixin'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '反向寻车',
      }
    },
    computed: {
      ...mapGetters(['platform']),
    },
    onLoad() {
      if (this.platform === 'mp-alipay' || this.platform === 'h5') {
        this.$nextTick(() => {
          this.$showModal({
            title: '提示',
            content: '寻车功能仅限微信小程序环境下使用，敬请谅解',
            showCancel: false,
            confirmText: '我已知晓',
          })
        })
      }
    },
    methods: {},
  }
</script>

<style lang="scss">
  page {
    background-color: $bg-gray-color;
  }
</style>

<style lang="scss" scoped>
  @import '../assets/css/reset';
  .park-page {
    position: relative;
    min-height: 100vh;
    padding-bottom: 98rpx;
    .park-body {
      padding: 100rpx 32rpx 0;
      .warm-img {
        display: block;
        width: 128rpx;
        height: 128rpx;
        margin: 0 auto;
      }

      .warm-text {
        margin: 48rpx 0 80rpx;
        text-align: center;
        word-break: break-all;
      }

      .btn_back {
        width: 100%;
        height: 96rpx;
        color: #fff;
        border-radius: 48rpx;
      }
    }
    .phone {
      position: absolute;
      bottom: 0;
      left: 50%;
      transform: translateX(-50%);
      padding: 24rpx 0 48rpx;
      text-align: center;
      .phone-inner {
        display: inline-block;
        vertical-align: middle;
        line-height: 26rpx;
        font-size: 26rpx;
        color: #5970a0;
        .uicon-linetel {
          &::before {
            font-size: 24rpx;
            margin-right: 4px;
          }
        }
      }
    }
  }
</style>
