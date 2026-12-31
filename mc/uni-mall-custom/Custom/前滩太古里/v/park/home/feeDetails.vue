<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle" :backgroundValue="parkType === '1' ? headBg1 : headBg"></mc-head>
    <view class="park-body">
      <mc-richtext :text="payDesc"></mc-richtext>
      <view :class="'fixb_btn ' + (parkType === '1' ? 'hotel-btn' : '')">
        <button class="btn1" @click="goBack">返 回</button>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import parkDefaultMixin from '../utils/mixin'

  export default {
    mixins: [parkDefaultMixin],
    data() {
      return {
        headTitle: '缴费说明',
        pid: '',
        parkType: 0,
        payDesc: '',
        headBg: 'transparent url(https://i1.mallcoo.cn/sp_mall/6cuejbbe-beb3-4d47-92ca-2264fcc995f2.png) no-repeat top left',
        headBg1: 'url(https://i1.mallcoo.cn/sp_mall/714f22e8-e65e-4450-afa3-e4ca3da44589.png) no-repeat left top/100% 100%',
      }
    },
    computed: {
      ...mapGetters(['mid', 'lightUid']),
    },
    onLoad() {
      const { pid, parkType } = this.$Route.query
      this.pid = pid || 0
      this.parkType = parkType || 0
      // 分享地址
      if (this.parkType) {
        this.shareData = Object.assign({}, this.shareData, {
          path: this.$common.getShareUrl({
            parameter: `parkType=${this.parkType}`,
          }),
        })
      }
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
          url: 'api/taikooli/Park/ParkInfo',
          data: {
            mallID: this.mid,
            uuid: this.lightUid,
            parkID: this.pid,
            parkType: this.parkType,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (res.d.remark) {
            this.payDesc = res.d.remark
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

  .fixb_btn button {
    font-weight: normal;
  }

  .hotel-btn .btn1 {
    font-weight: normal;
    border-radius: 4rpx;
    background: #ffffff;
    border: 1px solid rgba(5, 5, 5, 0.1);
  }
</style>
