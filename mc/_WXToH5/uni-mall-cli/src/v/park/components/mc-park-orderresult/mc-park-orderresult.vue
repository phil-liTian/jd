<template>
  <view class="modal" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true" v-if="isShow">
    <view class="modal-dialog">
      <view class="modal-con df-col">
        <image
          class="modal-con-img shake animated infinite"
          mode="aspectFill"
          src="data:image/png;base64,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"
        ></image>
        <view class="p_probarbox">
          <view class="p_probar">
            <view :class="'inner ' + (move ? 'move' : '')"></view>
          </view>
          <view class="p_info font16 f-bold-600">{{ msg }}</view>
        </view>
      </view>
      <view class="p_tip">{{ tip }}</view>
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
      minu: {
        type: Number,
        default: 15,
      },
      move: {
        type: Boolean,
        default: false,
      },
    },
    data() {
      return {
        msg: '正在获取支付结果',
        tip: '提示：关闭页面后可在缴费中查看结果',
      }
    },
    watch: {
      move: {
        handler(newVal) {
          if (newVal) {
            this.moveStart()
          }
        },
        immediate: true,
      },
    },
    methods: {
      moveStart() {
        setTimeout(() => {
          this.msg = '正在获取支付结果'
          this.tip = '提示：请在缴费后' + this.minu + '分钟内离场'
        }, 3000)
        setTimeout(() => {
          this.msg = '正在完成缴费'
          this.tip = '提示：请在缴费后' + this.minu + '分钟内离场'
        }, 5000)
        setTimeout(() => {
          this.msg = '正在通知停车场结果'
          this.tip = '提示：请在缴费后' + this.minu + '分钟内离场'
        }, 8000)
      },
    },
  }
</script>
<style lang="scss" scoped>
  @keyframes loadMove {
    0% {
      width: 0;
    }
    30% {
      width: 30%;
    }
    100% {
      width: 95%;
    }
  }

  .modal {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    display: flex;
    justify-content: center;
    align-items: center;
    background-color: rgba(#000, 0.4);
    z-index: 900;
    .modal-dialog {
      width: 590rpx;
      background-color: #fff;
      border-radius: 16rpx;
      padding: 64rpx 32rpx 48rpx;
      .modal-con {
        padding: 0 36rpx;
        .modal-con-img {
          animation-duration: 3s;
          width: 64rpx;
          height: 64rpx;
          margin-bottom: 50rpx;
        }
      }
    }
  }

  .p_tip {
    padding: 0 20rpx;
    margin-top: 80rpx;
    font-size: 28rpx;
    text-align: center;
  }
  .p_probarbox {
    margin-top: 0;
    width: 100%;
    text-align: center;
  }
  .p_probar {
    border-radius: 4rpx;
    background-color: #eee;
    height: 8rpx;
    .inner {
      background: $btn-bg;
      height: 8rpx;
      border-radius: 4rpx;
      width: 0;
    }
  }
  .p_info {
    margin-top: 20rpx;
  }
  .move {
    animation: loadMove 10s ease-in-out;
    animation-fill-mode: forwards;
  }
</style>
