<template name="distributionCCode">
  <view class="disbox">
    <view class="dis">
      <view class="first">
        <view class="tit" @click="showToast">
          <view class="title">推广</view>
          <view class="iconfont icongantanhaozhong"></view>
        </view>
        <view class="tit-r" @click="gotoPage" :data-url="distributionData && distributionData.withdrawURL ? distributionData.withdrawURL : ''">提现</view>
      </view>
      <view class="mid">
        <view class="item-box" @click="gotoPage" :data-url="distributionData && distributionData.withdrawURL ? distributionData.withdrawURL : ''">
          <view class="top">累计收入(元)<view class="iconfont iconarrow-right-copy"></view></view>
          <view class="bot-light">{{ distributionData ? distributionData.RealIncome : '0' }}</view>
        </view>
        <view class="item-box" @click="gotoPage" :data-url="distributionData && distributionData.disIncomeURL ? distributionData.disIncomeURL : ''">
          <view class="top">待结算收入(元)<view class="iconfont iconarrow-right-copy"></view> </view>
          <view class="bot">{{ distributionData ? distributionData.UnSettledIncome : '0' }}</view>
        </view>
        <view class="item-box" @click="gotoPage" :data-url="distributionData && distributionData.disIncomeURL ? distributionData.disIncomeURL : ''">
          <view class="top">今日收入(元)</view>
          <view class="bot">{{ distributionData ? distributionData.TodayIncome : '0' }}</view>
        </view>
      </view>
      <view class="third">
        <view class="item-box">
          <view class="top">本月订单数 </view>
          <view class="bot">{{ distributionData ? distributionData.MonthDisOrders : '0' }}</view>
        </view>
        <view class="right">
          <view class="sub"
            >今日推广订单 <text class="bold">{{ distributionData ? distributionData.TodayDisOrders : '0' }}</text></view
          >
          <view class="sub"
            >今日推广客户 <text class="bold">{{ distributionData ? distributionData.TodayCusmter : '0' }}</text></view
          >
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mixinTemplate } from './mixin'
  import { mapGetters } from 'vuex'
  export default {
    mixins: [mixinTemplate],
    computed: {
      ...mapGetters(['distributionData']),
    },
    methods: {
      showToast() {
        uni.showToast({
          title: `累计收入仅包含已成功结算 (可提现) 的推广收入。待结算收入受到订单退款、售后因素的影响会有波动`,
        })
      },
    },
  }
</script>

<style lang="scss">
  .disbox {
    padding: 32rpx;

    .dis {
      background: $block-bg-white;
      border: 0 solid rgba(33, 40, 63, 0.16);
      box-shadow: 0 4rpx 16rpx 0 rgba(33, 40, 63, 0.08);
      border-radius: 24rpx;
      border-radius: 24rpx;
      padding: 32rpx;

      .first {
        display: flex;
        justify-content: space-between;

        .tit {
          display: flex;

          .title {
            font-size: 30rpx;
            color: $level1-font-color;
            font-weight: bold;
          }

          .iconfont {
            color: #ccc;
            font-size: 28rpx;
          }
        }

        .tit-r {
          font-size: 26rpx;
          color: #5970a0;
          line-height: 26rpx;
        }
      }

      .mid {
        display: flex;
        justify-content: space-between;
        margin-top: 32rpx;
        border-bottom: 2rpx $border-gray-color solid;
        padding-bottom: 20rpx;
      }

      .item-box {
        display: flex;
        flex-direction: column;

        .top {
          font-size: 24rpx;
          color: $level2-font-color;
          letter-spacing: 0;
          line-height: 24rpx;
          margin-bottom: 10rpx;
          display: flex;

          .iconfont {
            color: $level2-font-color;
            font-size: 20rpx;
          }
        }

        .bot {
          font-size: 48rpx;
          color: $level1-font-color;
          letter-spacing: 0;
          line-height: 48rpx;
          font-weight: bold;
        }

        .bot-light {
          font-size: 48rpx;
          color: $theme-color;
          letter-spacing: 0;
          line-height: 48rpx;
          font-weight: bold;
        }
      }

      .third {
        margin-top: 38rpx;
        display: flex;

        .right {
          font-size: 24rpx;
          color: $level2-font-color;
          letter-spacing: 0;
          line-height: 24rpx;
          margin-left: 190rpx;
          margin-bottom: 10rpx;

          .sub {
            margin-bottom: 24rpx;
          }

          .bold {
            font-weight: bold;
            font-size: 30rpx;
            color: $level1-font-color;
            letter-spacing: 0;
            line-height: 30rpx;
            margin-left: 10rpx;
          }
        }
      }
    }
  }
</style>
