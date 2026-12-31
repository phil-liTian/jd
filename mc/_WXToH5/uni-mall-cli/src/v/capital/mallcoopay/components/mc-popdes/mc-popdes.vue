<template>
  <block v-if="show">
    <view class="des-mask" @touchmove.stop.prevent="stopPageScroll"></view>
    <view class="des-dialog" @touchmove.stop.prevent="stopPageScroll">
      <view class="des-dialog-inner">
        <view class="des-dialog__header">
          <view class="des-dialog__title" v-if="title">{{ title }}</view>
          <view class="des-dialog__subtitle" v-if="subTitle">{{ subTitle }}</view>
        </view>
        <view class="des-dialog__body">
          <scroll-view :scroll-y="true" class="des-content">{{ content }}</scroll-view>
        </view>
        <view class="des-dialog__footer">
          <view class="des-bottom-btn font14" @tap="handleConfirm">{{ confirmText }}</view>
        </view>
      </view>
    </view>
  </block>
</template>

<script>
  export default {
    data() {
      return {}
    },
    props: {
      show: {
        type: Boolean,
        default: false,
      },
      title: {
        type: String,
        default: '',
      },
      subTitle: {
        type: String,
        default: '',
      },
      content: {
        type: String,
        default: '',
      },
      confirmText: {
        type: String,
        default: '确定',
      },
    },
    methods: {
      stopPageScroll() {
        return
      },

      handleConfirm() {
        this.$emit('confirm')
      },
    },
  }
</script>
<style lang="scss">
  .des-mask {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    z-index: 101;
    background: rgba(0, 0, 0, 0.5);
  }

  .des-dialog {
    position: fixed;
    width: 686rpx;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
    z-index: 102;
    overflow: hidden;
    background: #fff;
    box-shadow: 0 0 20rpx 0 rgba(204, 204, 204, 0.3);
    border-radius: 16rpx;
    &__header {
      position: relative;
      padding: 28rpx 82rpx 0;
    }
    &__title {
      font-size: 32rpx;
      color: #333;
      font-weight: 500;
      text-align: center;
    }
    &__subtitle {
      margin-top: 4rpx;
      font-size: 24rpx;
      color: #909399;
      text-align: center;
    }
    &__body {
      padding: 38rpx 44rpx 0;
      .des-content {
        font-size: 28rpx;
        color: #333333;
        min-height: 200rpx;
        max-height: 444rpx;
        line-height: 40rpx;
        word-break: break-all;
        white-space: pre-wrap;
      }
    }
    &__footer {
      padding: 29rpx 40rpx;
      .des-bottom-btn {
        border-radius: 40rpx;
        width: 100%;
        height: 80rpx;
        font-size: 28rpx;
        color: #fff;
        display: flex;
        align-items: center;
        justify-content: center;
        background: $btn-bg;
      }
    }
  }
</style>
