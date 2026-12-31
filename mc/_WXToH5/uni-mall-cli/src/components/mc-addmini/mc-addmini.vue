<template>
  <view v-if="show" :class="'add_mini ' + (fadeOut ? 'add_mini--fadeout' : 'add_mini--fadein')" :style="'top:' + (top + 44) + 'px;'">
    <view class="arrow_tip_add_mini"></view>
    <view class="tip_add_mini"> 点此【添加到我的小程序】 </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        top: this.$store.getters.systemInfo.statusBarHeight,
        fadeOut: false,
      }
    },

    components: {},
    props: {
      show: {
        type: Boolean,
        default: false,
      },
    },
    watch: {
      show: {
        handler: function (val) {
          if (val) {
            setTimeout(() => {
              this.fadeOut = true
              setTimeout(() => {
                this.$emit('closecallback')
              }, 1500)
            }, 5000)
          }
        },
        immediate: true,
      },
    },

    mounted() {
      //5s后自动关闭
    },

    methods: {},
  }
</script>

<style lang="scss" scoped>
  .add_mini {
    position: fixed;
    right: 0;
    z-index: 6000;

    &--fadein {
      animation: 2s fadeIn;
    }

    &--fadeout {
      animation: 2s fadeOut;
    }
  }

  .tip_add_mini {
    position: relative;
    top: 12px;
    right: 36px;
    background: $block-bg-white;
    border-radius: 14rpx;
    padding: 20rpx 27rpx;
    font-size: 26rpx;
    color: $level1-font-color;
    line-height: 1.4;
    box-shadow: 0 4rpx 8rpx 0 rgba(192, 184, 184, 0.5);
  }

  .arrow_tip_add_mini {
    position: absolute;
    width: 30rpx;
    height: 30rpx;
    top: 8px;
    right: 67px;
    transform: rotate(-45deg);
    background: $block-bg-white;
    box-shadow: 0 4rpx 8rpx 0 rgba(192, 184, 184, 0.5);
  }

  @keyframes fadeIn {
    from {
      opacity: 0;
    }

    to {
      opacity: 1;
    }
  }

  @keyframes fadeOut {
    from {
      opacity: 1;
    }

    to {
      opacity: 0;
    }
  }
</style>
