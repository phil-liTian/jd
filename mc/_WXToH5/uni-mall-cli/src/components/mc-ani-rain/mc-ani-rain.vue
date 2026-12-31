<template>
  <view>
    <!--components/mc-ani-rain/mc-ani-rain.wxml-->
    <!-- 雨滴 -->
    <view class="rain front-row" v-if="hasRain" :total="total" :duraction="duraction">
      <view v-for="(item, index) in raindrop" :key="index" class="drop" :style="item.dropStyle">
        <view class="stem" :style="item.stemStyle"></view>
        <view class="splat" :style="item.splatStyle"></view>
      </view>
    </view>

    <!-- 波浪 -->
    <view class="water-wrap" v-if="hasWater">
      <view class="water-group">
        <view class="water water1"></view>
        <view class="water water2"></view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        raindrop: [],
        duraction: '',
        total: '',
      }
    },

    components: {},
    props: {
      hasRain: {
        type: Boolean,
        default: true,
      },
      hasWater: {
        type: Boolean,
        default: true,
      },
      dropTotal: {
        type: Number,
        default: 150,
      },
      dropDuration: {
        type: Number,
        default: 1.4, //传浮点类型
      },
    },
    mounted: function () {
      this.startRain()
    },
    methods: {
      startRain: function () {
        let increment = 0
        const raindrop = []

        while (increment < this.dropTotal) {
          var randoHundo = Math.floor(Math.random() * (98 - 1 + 1) + 1) //random 1-98

          var randoFiver = Math.floor(Math.random() * (5 - 2 + 1) + 2) //random 2-5

          increment += randoFiver
          var dropStyle = 'left: ' + increment + '%; bottom: ' + (randoFiver + randoFiver - 1 + 100) + '%; animation-delay: 0.' + randoHundo + 's; animation-duration: ' + this.dropDuration + randoHundo + 's'
          var stemStyle = 'animation-delay: 0.' + randoHundo + 's; animation-duration: ' + this.dropDuration + randoHundo + 's'
          var splatStyle = 'animation-delay: 0.' + randoHundo + 's; animation-duration:' + this.dropDuration + randoHundo + 's'
          raindrop.push({
            dropStyle,
            stemStyle,
            splatStyle,
          })
        }

        this.raindrop = raindrop
      },
    },
  }
</script>
<style lang="scss" scoped>
  .rain {
    position: absolute;
    top: -100rpx;
    left: 0;
    width: 100%;
    height: 100%;
    transform: rotate(45deg);
  }

  .drop {
    position: absolute;
    bottom: 100%;
    width: 15px;
    height: 120px;
    pointer-events: none;
    animation: drop 0.5s linear infinite;
  }

  @keyframes drop {
    0% {
      transform: translateY(0vh);
    }
    75% {
      transform: translateY(90vh);
    }
    100% {
      transform: translateY(90vh);
    }
  }

  .stem {
    width: 1rpx;
    height: 60%;
    margin-left: 7px;
    background: linear-gradient(to bottom, rgba(255, 255, 255, 0), rgba(255, 255, 255, 0.55));
    animation: stem 0.5s linear infinite;
  }

  @keyframes stem {
    0% {
      opacity: 1;
    }
    65% {
      opacity: 1;
    }
    75% {
      opacity: 0;
    }
    100% {
      opacity: 0;
    }
  }

  /*波浪效果*/
  .water-wrap {
    position: absolute;
    bottom: 0;
    left: 0;
    width: 100%;
    z-index: 2;
  }
  .water-group {
    position: relative;
    height: 120rpx;
    width: 100%;
    overflow: hidden;
    .water {
      position: absolute;
      width: 200%;
      height: 50%;
      background-size: 50% 100%;
      background-image: url('https://i1.mallcoo.cn/sp_mall/75u0r9c1-2acf-4ed5-a707-d78c588c83b5.png');
    }
    .water1 {
      bottom: 8rpx;
      left: 0;
      opacity: 0.3;
      animation: water-left 15s infinite linear;
    }
    .water2 {
      bottom: -8rpx;
      left: -100%;
      animation: water-right 20s infinite linear;
    }
  }

  @keyframes water-right {
    0% {
      transform: translateX(0) translateZ(0) scaleY(1);
    }
    50% {
      transform: translateX(25%) translateZ(0) scaleY(0.85);
    }
    100% {
      transform: translateX(50%) translateZ(0) scaleY(1);
    }
  }
  @keyframes water-left {
    from {
      transform: translate(0%, 0px);
    }
    to {
      transform: translate(-50%, 0px);
    }
  }
</style>
