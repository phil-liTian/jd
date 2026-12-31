<template>
  <view class="page-container" :style="wrapStyle">
    <mc-head :title="headTitle" :backgroundValue="headBg"></mc-head>
    <view class="status-image">
      <image class="image" v-if="status === 'success'" src="https://i1.mallcoo.cn/sp_mall/7eb8v7aa-85c3-4bbb-8d06-f39d4d12c36b.png" />
      <image class="image" v-if="status === 'error'" src="https://i1.mallcoo.cn/sp_mall/7abcv970-cbcb-4fd3-8bca-ad6addff4f71.png" />
    </view>
    <view class="status-text">
      <text v-if="status === 'success'">入场成功</text>
      <text v-if="status === 'error'">{{ errorMsg || '无车辆绑定信息\n请使用入场扫码一致的设备和渠道\n（支付宝）进行缴费' }}</text>
    </view>
    <view class="blank"></view>
    <view v-if="status === 'success'" class="tips">温馨提醒：出场时请用支付宝扫闸机的出场二维码</view>
    <view class="btn" @click="goBack"> 返回首页 </view>
    <view class="right-bg-bottom"></view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        errorMsg: '',
        status: '',
        currentPage: '',
        headTitle: '缴费结果',
        headBg: 'transparent url(https://i1.mallcoo.cn/sp_mall/6cuejbbe-beb3-4d47-92ca-2264fcc995f2.png) no-repeat top left',
      }
    },
    computed: {
      ruleStyle() {
        return 'height: calc(100vh - ' + this.navigationBarHeight + 'px - 220rpx)'
      },
      containerStyle() {
        return this.wrapStyle + ';background-position:0 ' + this.navigationBarHeight + 'px'
      },
      ...mapGetters(['mid', 'domain', 'lightUid']),
    },
    onLoad() {
      const { type } = this.$Route.query
      this.currentPage = type === 'enter' ? '9e7233' : 'ef6b61'
      if (type === 'out') {
        this.outHandler()
      }
      if (type === 'enter') {
        this.enterHandler()
      }
    },
    onReachBottom() {},
    methods: {
      goBack() {
        this.$common.goHomePage()
      },
      /* 出场 */
      outHandler() {
        const { parkType, pid, channel } = this.$Route.query
        this.$axios({
          url: 'api/taikooli/UnlicensedCar/Exit',
          data: {
            MallId: this.mid,
            uuid: this.lightUid,
            parkType: parkType || 0,
            parkID: pid,
            channel: channel,
            source: 0,
          },
        })
          .then((res) => {
            this.$common.goRoutePage({
              url: `/v/park/parkFee/feeDetails?parkType=${parkType || ''}&pid=${pid}&plate=${encodeURIComponent(res.d)}&barcode=`,
              routeType: 'replace',
            })
          })
          .catch((res) => {

            this.status = 'error'
          })
      },
      /* 入场 */
      enterHandler() {
        const { parkType, pid, channel } = this.$Route.query
        this.$axios({
          url: 'api/taikooli/UnlicensedCar/Enter',
          data: {
            MallId: this.mid,
            uuid: this.lightUid,
            parkType: parkType || 0,
            parkID: pid,
            channel: channel,
            source: 0,
          },
        })
          .then((res) => {
            if (res.e) {
              this.status = 'error'
              this.errorMsg = res.e
              return
            }
            this.status = 'success'
          })
          .catch(() => {
            this.status = 'error'
          })
      },
    },
  }
</script>

<style lang="scss" scoped>
  .page-container {
    background: #fff;
    min-height: 100vh;
    font-weight: 400;
  }
  .right-bg-bottom {
    width: 340rpx;
    height: 230rpx;
    background: url(https://i1.mallcoo.cn/sp_mall/6bubc78d-ce5f-4a97-bff2-ed5c89dfb258.png) no-repeat;
    background-size: cover;
    position: fixed;
    right: 0;
    bottom: 0;
    z-index: 100;
  }

  .status-image {
    padding-top: 80rpx;
    margin: 0 auto 32rpx;
    border-radius: 50%;
    overflow: hidden;
    display: flex;
    justify-content: center;
    .image {
      width: 128rpx;
      height: 128rpx;
    }
  }
  .status-text {
    font-size: 32rpx;
    line-height: 40rpx;
    text-align: center;
    color: #292825;
    margin-bottom: 48rpx;
  }
  .tips {
    font-family: PingFangSC-Semibold;
    height: 64rpx;
    padding: 0 34rpx;
    width: fit-content;
    line-height: 64rpx;
    font-size: 24rpx;
    color: #a2927a;
    letter-spacing: 0;
    background: rgba(162, 146, 122, 0.16);
    border-radius: 16rpx;
    margin: auto;
    font-weight: 400;
  }

  .btn {
    border-radius: 40rpx;
    margin: 48rpx auto 0;
    width: 360rpx;
    height: 80rpx;
    display: flex;
    align-items: center;
    justify-content: center;
    font-family: PingFangSC-Regular;
    font-size: 32rpx;
    color: #252627;
    letter-spacing: 0;
    font-weight: 400;
    background: url(https://i1.mallcoo.cn/sp_mall/67uak064-2504-4055-b68d-644d71cba516.jpg) no-repeat center center/100% 100%;
  }
  .blank {
    width: 100%;
    height: 1rpx;
  }
</style>
