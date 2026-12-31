<template>
  <view clas="mc-popgift" v-if="showPopGift" @touchmove.stop="stopPageScroll">
    <view class="popgift-mask" :hidden="hiddenMask"></view>
    <view class="popgift-content">
      <block v-if="!isCustomSlot">
        <view class="popgift-inner">
          <view class="popgift-img">
            <image :src="popgiftImgUrl"></image>
          </view>
          <view class="popgift-describe">{{ describeText }}</view>
          <button class="popgift-btn" @click="activeEvent">{{ btnText }}</button>
        </view>
      </block>
      <block v-else>
        <view class="popgift-inner">
          <slot name="popgifinner">
            <!-- 自定义结构 -->
          </slot>
        </view>
      </block>
      <view style="text-align: center">
        <view class="uiconfont uicon-close close-i" @click="closePopGift"></view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {}
    },

    components: {},
    props: {
      isCustomSlot: {
        type: Boolean,
        default: false,
      },
      popgiftImgUrl: {
        type: String,
        default: 'https://i1.mallcoo.cn/sp_mall/77ucr7bc-16f9-4742-a1a2-40b9b21445ad.png',
      },
      showPopGift: {
        //显示弹窗
        type: Boolean,
        default: false,
      },
      describeText: {
        //描述信息
        type: String,
        default: '',
      },
      hiddenMask: {
        //是否隐藏蒙层
        type: Boolean,
        default: false,
      },
      btnText: {
        //按钮文案
        type: String,
        default: '',
      },
      isCustomCloseFun: {
        type: Boolean,
        valse: false,
      },
    },
    options: {
      multipleSlots: true, // 在组件定义时的选项中启用多slot支持
    },
    methods: {
      closePopGift: function () {
        var self = this

        if (self.isCustomCloseFun) {
          self.$emit('btnCustomClose')
        } else {
          self.showPopGift = false
        }
      },
      activeEvent: function () {
        this.$emit('btnevent')
      },

      stopPageScroll() {
        return
      },
    },
  }
</script>

<style lang="scss" scoped>
  .popgift-mask {
    position: fixed;
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    background: rgba(0, 0, 0, 0.5);
    z-index: 1000;
    background-image: url('https://i1.mallcoo.cn/sp_mall/7du3r158-2165-4251-bc44-2a4f2481a6ae.png');
    background-repeat: no-repeat;
    background-size: cover;
  }

  .popgift-content {
    position: absolute;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    width: 574rpx;
    z-index: 1001;
  }

  .popgift-img {
    text-align: center;
  }

  .popgift-img image {
    width: 416rpx;
    height: 324rpx;
    max-width: 100%;
  }

  .popgift-inner {
    position: relative;
    padding: 80rpx 32rpx 48rpx;
    border-radius: 32rpx;
    background-color: $block-bg;
  }

  .popgift-btn {
    width: 232rpx;
    text-align: center;
    height: 80rpx;
    line-height: 80rpx;
    color: $white;
    border-radius: 40rpx;
    margin-top: 40rpx;
    background: $btn-bg;
    font-size: 36rpx;
    margin-left: auto;
    margin-right: auto;
  }

  .popgift-describe {
    margin-top: 48rpx;
    text-align: center;
    font-size: $h2-font-size;
    color: $theme-color;
  }

  .popgift-content .uiconfont.close-i {
    font-size: 80rpx;
    color: #fff;
    width: 80rpx;
    display: inline-block;
    margin-top: 40rpx;
  }
</style>
