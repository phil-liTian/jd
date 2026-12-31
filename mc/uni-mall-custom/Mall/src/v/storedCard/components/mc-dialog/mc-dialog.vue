<template>
  <view>
    <view class="mask dis_block" catchtouchmove="preventTouchMove" v-if="isShoww" @tap="HandleClose"></view>
    <view :class="'pop_panel ' + (isShoww ? 'movetop' : 'movedown')" catchtouchmove="true" v-if="isShoww">
      <view class="inner">
        <!--标题-->
        <view class="tit font16" v-if="!!contentObj.tit && contentObj.tit != ''"
          >{{ !!contentObj.tit ? contentObj.tit : '' }}
          <text class="closebtn" @tap="HandleClose" v-if="contentObj.isShowClose"></text>
        </view>
        <view class="sub" v-if="!!contentObj.subtit">{{ contentObj.subtit }}</view>
        <view class="content">
          <slot></slot>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        contentObj: {
          tit: '',
          subtit: '',
          cancleBtn: '取消',
          //为空时候不显示
          confirmBtn: '确认',
          isShowBottomBtn: true,
          //显示底部按钮
          isShowClose: true, //是否展示X 关闭
        },
        isShoww: false,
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
        default() {
          return {}
        },
      },
    },
    watch: {
      isShow: {
        handler: function (newVal, oldVal) {
          this.isShoww = newVal
        },
        immediate: true,
      },
      content: {
        handler: function (newVal, oldVal) {
          this.contentObj = newVal
        },
        immediate: true,
        deep: true,
      },
    },
    methods: {
      HandleClose() {
        this.isShoww = false
        this.$emit('HandleCanle')
      },

      handleConfirm() {
        this.$emit('HandleConfirm')
      },
    },
  }
</script>
<style lang="scss" scoped>
  /*弹框*/
  @import '../../assets/common';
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
      color: $level1-font-color;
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
      color: $level2-font-color;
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
</style>
