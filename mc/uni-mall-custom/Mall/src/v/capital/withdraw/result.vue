<template>
  <view>
    <mc-head :backgroundValue="backgroundValue"></mc-head>

    <template v-if="withdrawalOrderId">
      <view class="bill__top-tips bill__top-tips--suc" :style="wrapStyle">
        <view class="tips-inner">
          <view class="tips-inner-content box_flex taC">
            <view class="title">
              <text class="uiconfont uicon-suc"></text>
              <text class="text">提现申请成功</text>
            </view>
            <view class="desc">预计将在15分钟内完成 请在提现详情中查看</view>
          </view>
        </view>
      </view>

      <view class="bill-wrap">
        <view class="bill-pannel">
          <view class="bill-pannel-con2">
            <view class="bill-pannel-item2">
              <view class="bill-item-p">
                <view class="bill-item-p-inner">
                  <view>
                    <view class="name">提现方式</view>
                  </view>
                  <view class="content">{{ channelDescription }}</view>
                </view>
              </view>
              <view class="bill-item-p">
                <view class="bill-item-p-inner">
                  <view>
                    <view class="name">提现金额</view>
                  </view>
                  <view class="content">￥{{ totalAmount }}</view>
                </view>
              </view>
            </view>
          </view>
        </view>
      </view>

      <view class="fixb_btn">
        <button class="btn1" @click="handleBack">返回</button>
        <button class="btn2" @click="handleGoDetail">提现详情</button>
      </view>
    </template>

    <template v-else>
      <view class="bill__top-tips" :style="wrapStyle">
        <view class="tips-inner">
          <view class="tips-inner-content box_flex taC">
            <view class="title">
              <text class="uiconfont uicon-fail"></text>
              <text class="text">提现失败</text>
            </view>
            <view class="desc">失败原因：{{ error }}</view>
          </view>
        </view>
      </view>

      <view class="fixb_btn">
        <button class="btn1" @click="handleBack">返回</button>
      </view>
    </template>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        withdrawalOrderId: 0,
        tempWithOrderId: 0,
        channelDescription: '',
        totalAmount: '0.00',
        error: '',
        backgroundValue: 'rgba(255, 255, 255, 0)',
      }
    },
    computed: {
      ...mapGetters(['mid']),
    },
    onLoad: function (options) {
      const { withdrawalOrderId, tempWithOrderId, description, amount, error } = this.$Route.query

      if (withdrawalOrderId) {
        this.withdrawalOrderId = withdrawalOrderId
      }

      if (tempWithOrderId) {
        this.tempWithOrderId = tempWithOrderId
      }

      if (description) {
        this.channelDescription = description
      }

      if (amount) {
        this.totalAmount = this.$common.priceToYuan(amount)
      }

      if (error) {
        this.error = decodeURIComponent(error)
      }
    },
    methods: {
      handleBack() {
        this.$common.goBack()
      },

      handleGoDetail() {
        this.$common.goRoutePage({
          url: `/v/capital/withdraw/detail`,
          query: {
            withdrawalOrderId: this.withdrawalOrderId,
            tempWithOrderId: this.tempWithOrderId,
          },
        })
      },
    },
  }
</script>
<style lang="scss">
  page {
    background: $block-bg-white;
  }
</style>

<style lang="scss" scoped>
  ::v-deep .navbar {
    .title,
    .mc-head-title {
      color: $white;
    }
  }

  .marl7 {
    margin-left: 14rpx;
  }

  .bill-wrap {
    padding: 0 $padlr_normal;
  }

  .bill__top-tips {
    position: relative;
    &::after {
      content: '';
      position: absolute;
      top: 0;
      left: 0;
      right: 0;
      bottom: 0;
      background: $btn-bg;
      z-index: -1;
    }
    &--suc {
      &::after {
        bottom: -66rpx;
      }
    }
    .tips-inner {
      display: flex;
      align-items: center;
      padding: 28rpx 100rpx 42rpx;
    }
    .tips-inner-content {
      .title {
        .uiconfont {
          font-size: 42rpx;
          color: #fff;
          margin-right: 8rpx;
        }
        .text {
          font-size: 42rpx;
          color: #fff;
          font-weight: bold;
        }
      }
      .desc {
        margin-top: 15px;
        line-height: 1.3;
        color: #fff;
        white-space: pre-wrap;
      }
    }
  }

  .bill-pannel {
    position: relative;
    border-radius: 16rpx;
    background: #fff;
    box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.12);

    & + .bill-pannel {
      margin-top: 28rpx;
    }

    .bill-pannel-title {
      font-size: 32rpx;
      padding: 34rpx 24rpx;
    }

    .bill-pannel-con {
      padding: 0 24rpx 37rpx;
    }

    .bill-pannel-con2 {
      padding: 32rpx;
    }

    .bill-pannel-item {
      padding: 24rpx 0;
      position: relative;

      &::after {
        content: '';
        position: absolute;
        top: 0;
        left: 0;
        right: 0;
        width: 100%;
        height: 1px;
        background: #eee;
        transform: scaleY(0.5);
        transform-origin: 0 0;
      }

      .bill-item-p {
        & + .bill-item-p {
          margin-top: 28rpx;
        }
      }
    }

    .bill-pannel-item2 {
      padding: 12rpx 0;

      .bill-item-p {
        & + .bill-item-p {
          margin-top: 40rpx;
        }
      }
    }

    .bill-item-p {
      & + .bill-item-p {
        margin-top: 24rpx;
      }

      .bill-item-p-inner {
        display: flex;
        // align-items: center;
        font-size: 28rpx;
        word-break: break-all;

        .name {
          color: $gray-400;
        }

        .remark {
          color: $gray-300;
          font-size: 24rpx;
          margin-top: 4rpx;
        }

        .content {
          flex: 1;
          min-width: 0;
          text-align: right;
          margin-left: auto;
          padding-left: 20rpx;
        }

        .img {
          width: 34rpx;
          height: 34rpx;
          border-radius: 4rpx;
          display: inline-block;
          vertical-align: middle;
        }
      }
    }

    &--sm {
      .bill-item-p {
        .bill-item-p-inner {
          font-size: 26rpx;
        }
      }
    }
  }
</style>
