<template>
  <view
    class="mcpay-collapse-container"
    :class="{
      'mcpay-collapse-container--in': isShow,
    }"
  >
    <view class="mcpay-collapse-wrapper">
      <view class="mcpay-collapse-wrapper-inner">
        <view class="mcpay-ani-wrapper" v-if="showConfetti">
          <view class="mcpay-confetti" v-for="(item, index) in list" :key="index" :class="item.eleClass" :style="item.eleStyle"></view>
        </view>
        <view class="mcapy-collaspe-content">
          <view class="mcpay-collaspe-title">已选优惠金额</view>
          <view class="mcpay-collaspe-price">
            <text class="mcpay-collaspe-symbol">￥</text>
            <text class="mcpay-collaspe-num">{{ currentPrice }}</text>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import WxCountUp from '@/libs/utils/extra_library/countup.js'

  export default {
    props: {},
    data() {
      return {
        list: [],
        speed: 40,
        duration: 1600,
        showConfetti: true,
        confettiInterval: null,
        delayInterval: null,
        currentPrice: 0,
        confettiColors: ['#fce18a', '#ff726d', '#b48def', '#f4306d'],
        confettiAnimations: ['slow', 'medium', 'fast'],
        isShow: false,
      }
    },
    beforeDestroy() {
      this.clearRenderInterval()
      this.clearDelayInterval()
    },
    methods: {
      render({ value, isShow }) {
        this.clearRenderInterval()
        this.clearDelayInterval()
        let delay = 0
        if (!this.isShow) {
          delay = 300
        }
        this.isShow = isShow
        this.delayInterval = setTimeout(() => {
          this.countUp = new WxCountUp(
            'currentPrice',
            0,
            {
              decimalPlaces: 2,
              duration: 2,
            },
            this
          )
          this.countUp.update(value)
          this.renderConfetti()
        }, delay)
      },
      renderConfetti() {
        let time = 0
        const delaytime = 1800
        this.confettiInterval = setInterval(() => {
          if (time <= this.duration) {
            const width = Math.floor(Math.random() * 3) + 6 + 'px'
            const left = Math.floor(Math.random() * 100) + '%'
            const bgColor = this.confettiColors[Math.floor(Math.random() * this.confettiColors.length)]
            const name = this.confettiAnimations[Math.floor(Math.random() * this.confettiAnimations.length)]
            const eleClass = 'mcpay-confetti--animation-' + name
            const eleStyle = {
              left,
              width,
              height: width,
              backgroundColor: bgColor,
            }
            this.list.push({
              eleClass,
              eleStyle,
            })
          }
          // 记时，清除
          time += this.speed
          if (time >= this.duration + delaytime) {
            this.clearRenderInterval()
          }
        }, this.speed)
      },
      clearRenderInterval() {
        if (this.confettiInterval) {
          clearInterval(this.confettiInterval)
          this.confettiInterval = null
        }
        this.list = []
      },
      clearDelayInterval() {
        if (this.delayInterval) {
          clearInterval(this.delayInterval)
          this.delayInterval = null
        }
      },
    },
  }
</script>

<style lang="scss" scoped>
  .mcpay-collapse-container {
    max-height: 0;
    overflow: hidden;
    visibility: hidden;
    transition: max-height 0.3s ease-in-out;
    &--in {
      max-height: 175rpx;
      overflow: initial;
      visibility: visible;
    }
  }
  .mcpay-collapse-wrapper {
    position: relative;
    border-radius: 16rpx 16rpx 0 0;
    width: 100%;
    &:before {
      content: '';
      position: absolute;
      left: -2rpx;
      right: -2rpx;
      top: -2rpx;
      height: 110%;
      background: $theme-color linear-gradient(180deg, rgba(#fff, 0) 3%, rgba(#fff, 0.85) 89%);
      border-radius: 16rpx 16rpx 0 0;
      opacity: 0.65;
    }
    .mcpay-collapse-wrapper-inner {
      position: relative;
      height: 175rpx;
      overflow: hidden;
      border-radius: 16rpx 16rpx 0 0;
      background: #fff;
      &::before {
        content: '';
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        background: $theme-color linear-gradient(180deg, rgba(#fff, 0.1) 3%, rgba(#fff, 0.85) 89%);
        opacity: 0.3;
      }
      &::after {
        content: '';
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        background-image: url('https://i1.mallcoo.cn/sp_mall/7fd3abf8-81fe-41bd-be84-63745ee6d87a.png');
        background-size: cover;
        background-repeat: no-repeat;
      }
    }
    .mcpay-ani-wrapper {
      position: absolute;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      z-index: 2;
    }
    .mcapy-collaspe-content {
      position: relative;
      width: 100%;
      height: 100%;
      z-index: 3;
      .mcpay-collaspe-title {
        position: absolute;
        width: 224rpx;
        height: 47rpx;
        line-height: 47rpx;
        text-align: center;
        top: 0;
        left: 50%;
        transform: translateX(-50%);
        font-size: 30rpx;
        color: #fff;
        background: $btn-bg;
        border-radius: 0 0 24rpx 24rpx;
        // &::before,
        // &::after {
        //   content: '';
        //   position: absolute;
        //   top: 0;
        //   height: 20rpx;
        //   width: 20rpx;
        //   z-index: 1;
        // }
        // &::before {
        //   left: calc(-1 * 20rpx);
        //   background: radial-gradient(20rpx at 0px 0px, transparent 20rpx, #f5a623 20rpx);
        //   transform: scaleY(-1);
        // }
        // &::after {
        //   right: calc(-1 * 20rpx);
        //   background: radial-gradient(20rpx at 20rpx 0px, transparent 20rpx, #f5a623 20rpx);
        //   transform: scaleY(-1);
        // }
      }
      .mcpay-collaspe-price {
        position: absolute;
        left: 50%;
        top: 71rpx;
        transform: translateX(-50%);
        white-space: nowrap;
        font-weight: 700;
        color: $theme-color;
        .mcpay-collaspe-symbol {
          font-size: 36rpx;
          vertical-align: top;
        }
        .mcpay-collaspe-num {
          font-size: 64rpx;
        }
      }
    }
  }

  @keyframes confetti-slow {
    0% {
      transform: translate3d(0, 0, 0) rotateX(0) rotateY(0);
    }

    100% {
      transform: translate3d(25px, 250rpx, 0) rotateX(360deg) rotateY(180deg);
    }
  }

  @keyframes confetti-medium {
    0% {
      transform: translate3d(0, 0, 0) rotateX(0) rotateY(0);
    }

    100% {
      transform: translate3d(100px, 250rpx, 0) rotateX(100deg) rotateY(360deg);
    }
  }

  @keyframes confetti-fast {
    0% {
      transform: translate3d(0, 0, 0) rotateX(0) rotateY(0);
    }

    100% {
      transform: translate3d(-50px, 250rpx, 0) rotateX(10deg) rotateY(250deg);
    }
  }

  .mcpay-confetti {
    position: absolute;
    z-index: 1;
    top: -10px;
    border-radius: 0;

    &--animation-slow {
      animation: confetti-slow 2.05s linear 1 forwards;
    }

    &--animation-medium {
      animation: confetti-medium 1.55s linear 1 forwards;
    }

    &--animation-fast {
      animation: confetti-fast 1.05s linear 1 forwards;
    }
  }
</style>
