<template>
  <view>
    <view class="mask dis_block" catchtouchmove="preventTouchMove" v-if="mc_isShow" @tap="HandleClose"></view>
    <view :class="'pop_panel ' + (mc_isShow ? 'movetop' : 'movedown')" :style="'background-color:' + mc_contentObj.backgroundcolor + ';'" v-if="mc_isShow">
      <view class="inner">
        <!--标题-->
        <view class="tit font16" v-if="!!mc_contentObj.tit && mc_contentObj.tit != ''"
          >{{ !!mc_contentObj.tit ? mc_contentObj.tit : '' }}
          <text class="closebtn" @tap="HandleClose" v-if="mc_contentObj.isShowClose"></text>
        </view>
        <view class="sub" v-if="!!mc_contentObj.subtit">{{ mc_contentObj.subtit }}</view>
        <view class="content">
          <slot></slot>
        </view>
        <view class="fixb_btn dis_flex btns" v-if="mc_contentObj.isShowBottomBtn">
          <button class="btn" @tap="HandleClose" v-if="mc_contentObj.cancleBtn != ''">{{ mc_contentObj.cancleBtn }}</button>
          <button class="btn btn_cur" @tap="handleConfirm" v-if="mc_contentObj.confirmBtn != ''">{{ mc_contentObj.confirmBtn }}</button>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        mc_contentObj: {
          tit: '',
          subtit: '',
          cancleBtn: '取消',
          //为空时候不显示
          confirmBtn: '确认',
          isShowBottomBtn: true,
          //显示底部按钮
          isShowClose: true,
          //是否展示X 关闭
          backgroundcolor: '#fff',
        },
        mc_isShow: false,
      }
    },

    components: {},
    props: {
      isShow: {
        type: Boolean,
        default: false,
      },
      content: {
        type: Object,
        default: () => {},
      },
    },
    watch: {
      isShow: {
        handler: function (newVal, oldVal) {
          this.mc_isShow = newVal
        },
        immediate: true,
      },
      content: {
        handler: function (newVal, oldVal) {
          this.mc_contentObj = newVal
        },
        immediate: true,
        deep: true,
      },
    },
    methods: {
      HandleClose() {
        this.mc_isShow = false
        this.$emit('HandleCanle')
      },

      handleConfirm() {
        this.$emit('HandleConfirm')
      },
    },
  }
</script>
<style lang="scss" scoped>
  .mask {
    z-index: 2000;
  }
  .pop_panel {
    transition: bottom 0.5s ease;
    height: calc(764rpx + var(--safe-bottom));
    border-radius: 30rpx 30rpx 0 0;
    background-color: $block-bg-white;
    position: fixed;
    bottom: 0;
    left: 0;
    right: 0;
    z-index: 2000;
    padding-bottom: var(--safe-bottom);
    &.movetop {
      animation: movetop 0.5s forwards;
    }
    &.movedown {
      animation: movedown 0.5s forwards;
    }

    .tit {
      text-align: center;
      font-size: $h3-font-size;
      line-height: 32rpx;
      color: $gray-500;
      position: relative;
      padding: 30rpx 0;
      .closebtn {
        display: block;
        position: absolute;
        top: 16rpx;
        right: 28rpx;
        width: 50rpx;
        line-height: 50rpx;
        text-align: center;
        z-index: 101;
        transform: rotate(45deg);
        &:before {
          content: '';
          display: inline-block;
          width: 40rpx;
          height: 2rpx;
          background: #333;
          vertical-align: middle;
          margin-left: -4rpx;
        }
        &:after {
          content: '';
          display: inline-block;
          width: 2rpx;
          height: 40rpx;
          background: #333;
          margin-left: -22rpx;
          vertical-align: middle;
        }
      }
    }
    .sub {
      font-size: 24rpx;
      color: #999;
      text-align: center;
    }
    .content {
      padding: 32rpx;
    }
  }
  @keyframes movetop {
    0% {
      bottom: -100%;
    }
    100% {
      bottom: 0;
    }
  }

  @keyframes movetop {
    0% {
      bottom: -100%;
    }
    100% {
      bottom: 0;
    }
  }
  .fixb_btn {
    position: absolute;
  }
  .btns {
    display: flex;
    justify-content: space-between;
    .btn {
      margin-right: 24rpx;
      line-height: 80rpx;
      background: #f9f9f9;
      border: 0 solid rgba(5, 5, 5, 0.1);
      border-radius: 48rpx;
      font-size: 28rpx;
      color: #444;
      flex: 1;
      &:last-child {
        margin-right: 0;
      }
      &_cur {
        background-image: $btn-bg;
        color: #fff;
      }
    }
  }
</style>
