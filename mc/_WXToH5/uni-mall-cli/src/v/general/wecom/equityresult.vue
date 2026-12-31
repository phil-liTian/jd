<template>
  <view>
    <mc-head :title="headTitle"></mc-head>
    <view class="wrap" :style="wrapStyle">
      <mc-resulttip
        :statusText="detailData.statusText"
        :iconType="detailData.iconType"
        :iconColor="detailData.iconColor"
        :btnCount="detailData.btnCount"
        :describeText="detailData.describeText"
        :primaryBtnText="detailData.primaryBtnText"
        @primaryevent="handlePageBack"
      >
      </mc-resulttip>

      <view v-if="text" class="link-bar" @click="gotoLinkPage">
        <text class="title">{{ text }}</text>
        <view class="arrow-r"></view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'

  export default {
    data() {
      return {
        headTitle: '领取结果',
        detailData: {
          btnCount: 0,
          statusText: '',
          iconType: '',
          iconColor: '',
          describeText: '',
          primaryBtnText: '',
        },
        sendJobId: 0,
        url: '',
        text: '',
      }
    },

    computed: {
      ...mapGetters(['mid']),
    },

    onLoad() {
      const { sendJobId, status, message } = this.$Route.query
      this.sendJobId = sendJobId || 0

      this.detailData = {
        btnCount: status === '1' ? 0 : 1,
        statusText: status === '1' ? '发放成功' : '领取失败',
        iconType: status === '1' ? 'success' : 'warn',
        iconColor: status === '1' ? '#45bb44' : '#fd6a5f',
        describeText: status === '1' ? '' : decodeURIComponent(decodeURIComponent(message || '') || ''),
        primaryBtnText: status === '1' ? '' : '返回',
      }

      if (status === '1') {
        this.getDetail()
      }
    },

    methods: {
      handlePageBack() {
        this.$common.goBack()
      },

      async getDetail() {
        const res = await this.$axios({
          url: 'api/enterprisewx/equity/detail',
          data: {
            id: this.sendJobId,
          },
        })

        if (res?.m === 1 && res.d?.bizCode === 1) {
          const result = res.d.data || {}

          if (result.equityType === 1) {
            this.url = `/v/coupon/mycoupon/index`
            this.text = '前往券包'
          } else if (result.equityType === 2) {
            this.url = `/v/home/user/index`
            this.text = '前往会员中心'
          } else if (result.equityType === 3) {
            this.url = result.lotteryInfo?.url || ''
            this.text = '前往游戏'
          }
        }
      },

      gotoLinkPage() {
        if (this.url) {
          this.$common.goRoutePage({
            url: this.url,
          })
        }
      },
    },
  }
</script>

<style>
  page {
    background: #fff;
  }
</style>

<style lang="scss" scoped>
  .link-bar {
    display: flex;
    align-items: center;
    padding: 38rpx 24rpx 37rpx;
    margin: 54rpx 32rpx 0;
    box-shadow: 0px 0px 20rpx 0px rgba(204, 204, 204, 0.3);
    border-radius: 16rpx;
    background: #fff;

    .title {
      flex: 1;
      font-size: 32rpx;
      color: #444;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }

    .arrow-r {
      width: 14rpx;
      height: 14rpx;
      border-color: #444;
      margin-left: auto;
    }
  }
</style>
