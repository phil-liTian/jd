<template>
  <view class="livingview" v-if="isShow" @tap="golivingRoom">
    <view class="loading-container">
      <span class="loading-line"></span>
      <span class="loading-line"></span>
      <span class="loading-line"></span>
    </view>
    <view class="title">直播中</view>
  </view>
</template>
<script>
  export default {
    data() {
      return {
        livingRoomUrl: '',
      }
    },

    components: {},
    props: {
      isShow: {
        type: [Boolean, String],
        default: false,
      },
      roomid: {
        type: [String, Number],
        default: '',
      },
    },
    watch: {
      roomid: {
        handler: function (value) {
          this.livingRoomUrl = `${this.$store.getters.domain}a/liteapp/${this.$store.getters.mid}/live?roomId=${value}`
        },
        immediate: true,
      },
    },
    methods: {
      golivingRoom: function () {
        this.$common.goRoutePage({ url: this.livingRoomUrl })
      },
    },
  }
</script>
<style lang="scss" scoped>
  /* components/mc-livingSymbol/mc-livingSymbol.wxss */
  .livingview {
    width: 112rpx;
    height: 112rpx;
    border-radius: 56rpx;
    opacity: 0.9;
    background-image: linear-gradient(140deg, #ff4f9b 0%, #ff3e59 100%);
    display: flex;
    align-items: center;
    z-index: 9999;
    right: 32rpx;
    top: 240rpx;
    position: fixed;
    flex-direction: column;
    .loading-container {
      display: flex;
      align-items: center;
      height: 70rpx;
    }
    .loading-line {
      background-color: #fff;
      display: inline-block;
      width: 6rpx;
      margin: 0 4rpx;
      border-radius: 6rpx;
      &:first-child {
        animation: higher 1s ease-out infinite alternate;
      }
      &:nth-child(2) {
        animation: higher 1s ease-out infinite 0.4s alternate;
      }
      &:nth-child(3) {
        animation: higher 1s ease-out infinite 0.8s alternate;
      }
    }
    .title {
      color: #fff;
      font-size: 20rpx;
      line-height: 20rpx;
      letter-spacing: 0;
      text-align: center;
      font-weight: bold;
    }
  }

  @keyframes higher {
    0% {
      height: 10rpx;
    }
    100% {
      height: 40rpx;
    }
  }
</style>
