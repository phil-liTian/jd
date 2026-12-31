<template>
  <view :hidden="!mc_show" :class="'mc-loading' + 'mc-loading-' + mc_mode"></view>
</template>
<script>
  export default {
    data() {
      return {
        mc_show: true,
        mc_mode: 'circle',
      }
    },
    props: {
      // 是否显示
      show: {
        type: Boolean,
        value: true,
      },
      // 动画类型
      mode: {
        type: String,
        value: 'circle',
      },
    },
    watch: {
      show: {
        handler: function (newVal, oldVal) {
          this.mc_show = newVal
        },
        immediate: true,
      },
      mode: {
        handler: function (newVal, oldVal) {
          this.mc_mode = newVal || 'circle'
        },
        immediate: true,
      },
    },
  }
</script>
<style lang="scss" scoped>
  .mc-loading-circle {
    display: inline-flex;
    vertical-align: middle;
    width: 24rpx;
    height: 24rpx;
    background: 0 0;
    border-radius: 50%;
    border: 4rpx solid;
    border-color: #e5e5e5 #e5e5e5 #e5e5e5 #8f8d8e;
    animation: mc-loading-circle-animation 1s linear infinite;
  }
  @keyframes mc-loading-circle-animation {
    0% {
      transform: rotate(0);
    }
    100% {
      transform: rotate(1turn);
    }
  }
</style>
