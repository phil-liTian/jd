<template>
  <view v-if="isShow" class="fixedbill" @click.stop="btnTap">
    <view>申请</view>
    <view>发票</view>
  </view>
</template>

<script>
  export default {
    props: {
      isShow: {
        type: Boolean,
        default: false,
      },
    },
    data() {
      return {}
    },
    methods: {
      btnTap() {
        this.$emit('confirm')
      },
    },
  }
</script>
<style lang="scss" scoped>
  .fixedbill {
    position: fixed;
    left: 24rpx;
    bottom: calc(40rpx + var(--safe-bottom));
    z-index: 2;
    width: 112rpx;
    height: 112rpx;
    padding-top: 20rpx;
    border: 1px $theme-color solid;
    border-radius: 50%;
    color: $theme-color;
    background-color: #fff;
    box-shadow: 0 8rpx 12rpx 0 rgba(0, 0, 0, 0.1);
    text-align: center;
    line-height: 32rpx;
  }
</style>
