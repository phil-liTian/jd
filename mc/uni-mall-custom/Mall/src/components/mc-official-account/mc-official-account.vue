<template>
  <view class="mc-official-account" v-if="isShow">
    <!-- #ifdef MP-WEIXIN -->
    <official-account></official-account>
    <!-- #endif -->

    <!-- #ifndef MP-WEIXIN -->
    <!-- <view>当前为非微信小程序环境，不支持公众号关注组件，请自行调整当前弹窗内容！</view> -->
    <!-- #endif -->

    <view class="mc-closebtn" @click="closeOfficialAccount">关闭</view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        isShow: true,
      }
    },
    methods: {
      closeOfficialAccount() {
        this.isShow = false
      },
    },
  }
</script>

<style lang="scss">
  .mc-official-account {
    position: fixed;
    left: 0;
    bottom: 0;
    z-index: 1000;
    width: 100%;
  }

  .mc-closebtn {
    position: absolute;
    right: 0;
    top: 0;
    padding: 15rpx 32rpx;
    color: $gray-200;
    font-size: $h4-font-size;
    z-index: 2;
  }
</style>
