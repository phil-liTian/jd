<template>
  <view class="g-appcamera" v-if="isShow" @touchmove.stop.prevent>
    <view class="mask" style="display: block"></view>
    <view class="g-appcamera-pop">
      <view class="g-appcamera-ul">
        <view class="g-appcamera-li" data-type="camera" @click.stop="handleClickItem">拍照</view>
        <view class="g-appcamera-li" data-type="album" @click.stop="handleClickItem">相册</view>
      </view>
      <view class="g-appcamera-exit" @click="handleCancel">取消</view>
    </view>
  </view>
</template>

<script>
  const modalOptions = {
    success: () => {},
  }

  export default {
    data() {
      return {
        isShow: false,
        defaultOptions: { ...modalOptions },
      }
    },
    methods: {
      showModal(options) {
        this.defaultOptions = { ...this.defaultOptions, ...options }
        this.isShow = true
      },
      hideModal() {
        this.isShow = false
        this.defaultOptions = { ...modalOptions }
      },
      handleCancel() {
        this.hideModal()
      },
      handleClickItem(e) {
        const type = e.currentTarget.dataset.type
        this.defaultOptions.success({ type })
        this.hideModal()
      },
    },
  }
</script>

<style lang="scss" scopd>
  .g-appcamera {
    position: fixed;
    bottom: 0;
    left: 0;
    width: 100%;
    z-index: 901;
  }
  .g-appcamera-pop {
    position: relative;
    padding: 0 20rpx;
    z-index: 100;
    .g-appcamera-ul {
      background-color: #f4f4f4;
      border-radius: 20rpx;
      .g-appcamera-li {
        height: 116rpx;
        font-size: 32rpx;
        color: #333;
        @include flexform();
        &:not(:first-child) {
          border-top: 1px solid #d3d3d3;
        }
      }
    }
    .g-appcamera-exit {
      margin: 16rpx 0;
      height: 116rpx;
      border-radius: 20rpx;
      font-size: 32rpx;
      color: #0076ff;
      @include flexform();
      background-color: #fff;
    }
  }
</style>
