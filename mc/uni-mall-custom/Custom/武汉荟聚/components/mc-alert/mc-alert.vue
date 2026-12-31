<template>
  <view>
    <view class="modal-alert" @touchmove.stop.prevent="preventTouchMove" v-if="isShow">
      <view class="bg sclass"></view>
      <view class="content">
        <!-- 内容部分 -->
        <slot></slot>
      </view>
    </view>
    <view class="modal-toast" @touchmove.stop.prevent="preventTouchMove" v-if="isShowToast">
      <view class="content">
        {{ toastContent }}
        <slot></slot>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    props: {
      isShow: {
        type: Boolean,
        default: false,
      },
      isShowToast: {
        type: Boolean,
        default: false,
      },
      toastContent: {
        type: String,
        default: '',
      },
    },
    data() {
      return {}
    },
    methods: {},
  }
</script>

<style lang="scss" scoped>
  .modal-alert {
    width: 100%;
    height: 100%;
    position: fixed;
    top: 0;
    bottom: 0;
    left: 0;
    right: 0;
    z-index: 9999;
    .bg {
      width: 100%;
      height: 100%;
      position: absolute;
      left: 0;
      top: 0;
      background-color: rgba(0, 0, 0, 0.4);
    }
    .content {
      transform: translate(-50%, -50%);
      position: absolute;
      left: 50%;
      top: 50%;
    }
  }

  .modal-toast {
    position: fixed;
    z-index: 9999;
    top: 40%;
    border-radius: 16rpx;
    left: 20%;
    right: 20%;
    min-height: 80rpx;
    display: flex;
    align-items: center;
    background-color: rgba(0, 0, 0, 0.6);

    .content {
      left: 50%;
      top: 50%;
      font-size: 24rpx;
      color: #fff;
      padding: 16rpx 32rpx;
      width: 100%;
      word-break: break-word;
      vertical-align: middle;
      line-height: 40rpx;
      text-align: center;
    }
  }
</style>
