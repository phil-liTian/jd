<template>
  <view v-if="showHeader" :class="navBarOpacity >= 1 ? 'navbar navbarchange' : 'navbar'" :style="headStyle" @touchmove.stop.prevent="preventTouchMove">
    <view :style="'height: ' + statusBarHeight + 'px'"></view>
    <view class="title-container">
      <!-- 只有返回键 -->
      <view class="capsule-single" v-if="showBack && !showHome">
        <view class="capsule-inner" @click.stop="back">
          <text class="uiconfont uicon-arrow"></text>
        </view>
      </view>
      <!-- 只有主页键 -->
      <view class="capsule-single" v-if="showHome && !showBack">
        <view class="capsule-home capsule-inner" @click.stop="backHome">
          <text class="uiconfont uicon-home"></text>
        </view>
      </view>
      <!-- 返回键和主页键都有 -->
      <view v-if="showHome && showBack" :class="'capsule ' + (capsuletype ? 'capsule-' + capsuletype : '')">
        <view class="capsule-inner" @click.stop="back">
          <text class="uiconfont uicon-arrow"></text>
        </view>
        <view class="capsule-inner" @click.stop="backHome">
          <text class="uiconfont uicon-home"></text>
        </view>
      </view>
      <!-- 标题 -->
      <view class="mc-head-title" v-if="title">{{ title }}</view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'

  export default {
    data() {
      return {
        navBarOpacity: 0,
      }
    },
    props: {
      // 页面标题
      title: {
        type: String,
        default: '',
      },
      // 导航栏背景
      backgroundValue: {
        type: String,
        default: 'rgba(255,255,255,1)',
      },
      //当显示返回键和主页键时背景颜色
      capsuletype: {
        type: String,
        default: 'dark',
      },
      //设置返回delta，默认返回上一页，当触发自定义回退事件时，需将此值设置为-1
      backdelta: {
        type: [Number, String],
        default: 1,
      },
      //自定义首页地址
      homeurl: {
        type: String,
        default: '',
      },
      //自定义返回链接
      backurl: {
        type: String,
        default: '',
      },
      // 显示首页icon
      showHome: {
        type: Boolean,
        default: true,
      },
      // 显示回退icon
      showBack: {
        type: Boolean,
        default: true,
      },
    },
    watch: {
      backgroundValue: {
        handler: function (value) {
          const navBarOpacity = value.match(/(\d\.\d+)/)
          this.navBarOpacity = navBarOpacity && navBarOpacity[0]
        },
        immediate: true,
      },
    },
    computed: {
      ...mapGetters(['platform']),
      showHeader() {
        return this.platform === 'mp-weixin'
      },
      headStyle() {
        return `height:${this.navigationBarHeight}px;background:${this.backgroundValue};`
      },
    },
    methods: {
      backHome() {
        if (this.homeurl) {
          this.$common.goRoutePage({
            url: this.homeurl,
            routeType: 'replaceAll',
          })
        } else {
          this.$common.goHomePage()
        }
      },
      back() {
        if (this.backurl) {
          this.$common.goRoutePage({ url: this.backurl, routeType: 'replaceAll' })
          return
        }
        if (parseInt(this.backdelta) === -1) {
          this.$emit('goBack') // 触发自定义回退事件
        } else {
          if (getCurrentPages().length === 1) {
            this.$common.goHomePage()
          } else {
            this.goBack(this.backdelta)
          }
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  .navbar {
    position: fixed;
    top: 0;
    left: 0;
    z-index: 2000;
    width: 100%;
    background-color: $block-bg-white;
    box-sizing: border-box;
  }

  .title-container {
    position: relative;
    height: 44px;
    display: flex;
    align-items: center;
  }

  .capsule {
    position: relative;
    display: flex;
    align-items: center;
    border-radius: 16px;
    box-shadow: 0 0 2rpx rgba(#000, 0.3);
    box-sizing: border-box;
  }
  .capsule-tint {
    background: rgba(255, 255, 255, 0.6);
    border-color: rgba(0, 0, 0, 0.1);
  }
  .capsule-dark {
    background: rgba(#fff, 0.5);
  }

  .capsule,
  .capsule-single {
    height: 32px;
    margin-left: 10px;
  }

  .capsule .capsule-inner,
  .capsule-single .capsule-inner {
    display: flex;
    align-items: center;
    justify-content: center;
    position: relative;
    width: 44px;
    height: 100%;
    .uiconfont {
      color: #000;
      font-size: 45rpx;
    }
    .uicon-home {
      font-size: 37rpx;
      font-weight: bold;
    }
  }

  .capsule .img,
  .capsule-single .img {
    position: absolute;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
    width: 18px;
    height: 18px;
  }

  .capsule .capsule-inner:nth-child(2)::before {
    content: '';
    position: absolute;
    left: 0;
    top: 22%;
    bottom: 20%;
    height: 60%;
    width: 1px;
    background-color: rgba(#000, 0.2);
  }

  .mc-head-title {
    position: absolute;
    top: 50%;
    transform: translateY(-50%);
    color: $black;
    left: 230rpx;
    right: 220rpx;
    font-size: 18px;
    text-align: center;
    @extend %ellipsis;
    z-index: -1;
  }

  .navbarchange .mc-head-title {
    color: #333;
  }

  .navbarchange .capsule .capsule-inner,
  .navbarchange .capsule-single .capsule-inner {
    .uiconfont {
      color: #333;
    }
  }
</style>
