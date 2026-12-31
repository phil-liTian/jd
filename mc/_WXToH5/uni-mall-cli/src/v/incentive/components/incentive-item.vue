<template>
  <view class="incentive" :data-url="href + incentiveInfo.ID" @click="gotoPage">
    <view class="incentive-main">
      <image :src="incentiveInfo.coverUrl" class="main-cover"></image>
      <view class="main-info">
        <view class="info-title">{{ incentiveInfo.Name }}</view>
        <view class="info-sub">活动时间：{{ incentiveInfo.beginTime }}-{{ incentiveInfo.endTime }}</view>
      </view>
    </view>
    <view v-if="incentiveInfo.IsOver" class="incentive-stutus">已结束</view>
  </view>
</template>

<script>
  export default {
    props: {
      // 满赠信息
      incentiveInfo: {
        type: Object,
        required: true,
      },
    },

    data() {
      return {
        href: `${this.$store.getters.domain}a/incentive/${this.$store.getters.mid}/IncentiveInfo/detail?ibrID=`,
      }
    },

    methods: {
      gotoPage(e) {
        this.$common.goRoutePage({ url: e.currentTarget.dataset.url })
      },
    },
  }
</script>

<style lang="scss" scoped>
  .incentive {
    background: #fff;
    position: relative;
    .incentive-main {
      .main-cover {
        display: block;
        width: 100%;
        height: 340rpx;
      }
      .main-info {
        padding: 20rpx;
        .info-title {
          font-size: 32rpx;
          color: #333;
          @extend %ellipsis;
        }
        .info-sub {
          font-size: 24rpx;
          color: #333;
          margin-top: 20rpx;
        }
      }
    }
    .incentive-stutus {
      padding: 4rpx;
      font-size: 24rpx;
      color: #fff;
      background-color: #999;
      position: absolute;
      top: 0;
      left: 0;
    }
  }
</style>
