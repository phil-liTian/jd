<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>
    <view class="park-body">
      <image class="warm-img" src="https://i1.mallcoo.cn/mc/677cy495-18ac-4496-ab32-35bb1da0bb3f.png"></image>
      <view class="warm-text font16">{{ msg }}</view>
      <view class="btn_back btnHG font18 df-ic" @click="goBackPark">返 回</view>
    </view>
    <view class="phone" v-if="phone">
      <view class="phone-inner" @click="handleShowPhoneModal"><text class="uiconfont uicon-linetel"></text>客服电话</view>
    </view>
    <mc-phonemodal :isShow.sync="isShowPhone" :phone="phone"></mc-phonemodal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import parkDefaultMixin from '../utils/mixin'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '',
        msg: '',
        phone: '',
        isShowPhone: false,
        pid: '',
      }
    },
    onLoad() {
      const { msg, pid } = this.$Route.query
      this.msg = this.$common.deepDecodeURIComponent2(msg || '')
      this.pid = pid && parseInt(pid) !== 0 ? pid : this.pidD
      this.getParkTel()
    },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '错误信息',
      }
    },
    computed: {
      ...mapGetters(['mid']),
    },
    methods: {
      async getParkTel() {
        const res = await this.$axios({
          url: 'api/park/Park/GetParkTel',
          data: {
            MallID: this.mid,
            ParkID: this.pid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.Tel) {
            this.phone = res.d.Tel
          } else {
            this.phone = ''
          }
        }
      },
      handleShowPhoneModal() {
        this.isShowPhone = true
      },
      goBackPark() {
        // 先判断上一个页面是不是车场首页，如果是车场首页直接返回，如果不是，跳转车场首页
        const pages = getCurrentPages()
        if (pages.length > 1) {
          const beforePage = pages[pages.length - 2]
          if (beforePage && beforePage.$page.fullPath.includes('/v/park/index/index')) {
            this.$common.goBack()
            return
          }
        }
        this.$common.goRoutePage({
          url: `/v/park/index/index?pid=${this.pid}`,
          routeType: 'replace',
        })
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
