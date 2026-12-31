<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle"></mc-head>
    <view class="park-body">
      <mc-richtext :text="payDesc"></mc-richtext>
      <view class="fixb_btn">
        <button class="btn1" @click="goBack">返 回</button>
      </view>
    </view>
  </view>
</template>

<script>
  import parkDefaultMixin from '../utils/mixin'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '缴费说明',
        pid: '',
        payDesc: '',
      }
    },
    onLoad() {
      const { pid } = this.$Route.query
      this.pid = pid || 0
      this.getParkBaseInfo()
    },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '缴费说明',
      }
    },
    methods: {
      async getParkBaseInfo() {
        const res = await this.$axios({
          url: 'api/park/Park/ParkBaseInfo',
          data: {
            ParkID: this.pid,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.PayDesc) {
            this.payDesc = res.d.PayDesc
          } else {
            this.payDesc = ''
          }
        }
      },
    },
  }
</script>

<style>
  page {
    min-height: 100vh;
    background-color: #fff;
  }
</style>

<style lang="scss" scoped>
  @import '../assets/css/reset';
  .park-body {
    padding: 41rpx $padlr_normal calc(var(--safe-bottom) + 116rpx);
  }
</style>
