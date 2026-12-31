<template>
  <view :class="hasPageFixed ? 'mc-page-fixed' : ''" @touchmove.stop.prevent="stopPageScroll">
    <view :class="'mc-block-list' + (hasTouch ? ' active' : '')" :style="'left: ' + dLeft + 'px;top: ' + dTop + 'px'" @touchstart="blockTouchStart" @touchmove="blockTouchMove" @touchend="blockTouchEnd">
      <view class="mc-block-item" v-if="hasShowGohome" @click.stop="goHomePage"><view class="iconfont iconhome sicon-icon"></view></view>
      <view class="mc-block-item" v-if="hasShowRefresh" @click.stop="refreshPage"><view class="iconfont iconspinner sicon-icon"></view></view>
      <view class="mc-block-item" v-if="hasShowGotop" @click.stop="scrollToTop" :hidden="hasHiddenGotop"><view class="iconfont icontotop sicon-icon"></view> </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        dWidth: 0,
        //滑块宽度
        dHeight: 0,
        //滑块高度
        dSide: 5,
        //滑块距离窗口边框的边距
        dBottom: 128,
        //滑块距离底部的初始距离
        dLeft: 0,
        //滑块距离屏幕左侧的位置
        dTop: 0,
        //滑块距离屏幕顶部的位置
        dX: 0,
        //滑块内部点击时的x坐标
        dY: 0,
        //滑块内部点击时的y坐标
        hasTouch: false,
        //是否在触摸滑块
        hasPageFixed: false,
        //页面是否固定,
        hasHiddenGotop: true, //是否显示返回顶部按钮,
      }
    },

    components: {},
    props: {
      hasShowGohome: {
        //是否存在首页按钮
        type: Boolean,
        default: false,
      },
      hasShowRefresh: {
        //是否存在刷新按钮
        type: Boolean,
        default: false,
      },
      hasShowGotop: {
        //是否存在返回顶部按钮
        type: Boolean,
        default: true,
      },
    },

    /**
     * 在组件在视图层布局完成后执行
     */
    mounted() {
      //设置初始位置
      this.blockInit()
    },
    onReady() {
      this.blockInit()
    },

    methods: {
      //滑块设置初始值
      blockInit() {
        uni
          .createSelectorQuery()
          .in(this)
          .select('.mc-block-list')
          .boundingClientRect((rect) => {
            var left = uni.getSystemInfoSync().windowWidth - rect.width - this.dSide
            var top = uni.getSystemInfoSync().windowHeight - rect.height - this.dBottom
            this.dWidth = rect.width
            this.dHeight = rect.height
            this.dLeft = left
            this.dTop = top
          })
          .exec()
      },

      //监控页面滚动高度
      pageScrollListen() {
        uni
          .createSelectorQuery()
          .selectViewport()
          .scrollOffset((res) => {
            if (res.scrollTop >= 200) {
              this.hasHiddenGotop = false
            } else {
              this.hasHiddenGotop = true
            } //更新高度

            uni
              .createSelectorQuery()
              .in(this)
              .select('.mc-block-list')
              .boundingClientRect((rect) => {
                this.dWidth = rect.width
                this.dHeight = rect.height
              })
              .exec() //滑块贴底

            if (
              this.dTop + this.dHeight + this.dSide >= uni.getSystemInfoSync().windowHeight ||
              (this.dTop + this.dHeight + this.dSide + 50 == uni.getSystemInfoSync().windowHeight && this.dLeft != this.dSide && this.dLeft != uni.getSystemInfoSync().windowWidth - this.dSide - this.dWidth)
            ) {
              this.dTop = uni.getSystemInfoSync().windowHeight - this.dHeight - this.dSide
            }
          })
          .exec()
      },

      //返回刷新页面
      refreshPage() {},

      //返回顶部
      scrollToTop() {
        uni.pageScrollTo({
          scrollTop: 0,
          duration: 0,
        })
      },

      stopPageScroll() {
        return
      },

      blockTouchStart(e) {
        this.hasTouch = true
        this.dX = e.changedTouches[0].clientX - e.currentTarget.offsetLeft
        this.dY = e.changedTouches[0].clientY - e.currentTarget.offsetTop
      },

      blockTouchMove(e) {
        var x, y
        var cX = e.changedTouches[0].clientX
        var cY = e.changedTouches[0].clientY

        if (cX >= uni.getSystemInfoSync().windowWidth - this.dWidth - this.dSide) {
          x = uni.getSystemInfoSync().windowWidth - this.dWidth - this.dSide
        } else if (cX <= this.dSide + this.dX) {
          x = this.dSide
        } else {
          x = cX - this.dX
        }

        if (cY >= uni.getSystemInfoSync().windowHeight - this.dHeight - this.dSide) {
          y = uni.getSystemInfoSync().windowHeight - this.dHeight - this.dSide
        } else if (cY <= this.dSide + this.dY) {
          y = this.dSide
        } else {
          y = cY - this.dY
        }

        this.hasPageFixed = true
        this.dLeft = x
        this.dTop = y
      },

      blockTouchEnd(e) {
        //初始默认值
        var x = this.dLeft
        var y = this.dTop //中线x坐标

        var o = this.dLeft + this.dWidth / 2 //上下左右吸附阈值

        var t = this.dHeight / 2 + this.dSide
        var b = uni.getSystemInfoSync().windowHeight - this.dHeight * 1.5 - this.dSide
        var l = this.dWidth / 2 + this.dSide
        var r = uni.getSystemInfoSync().windowWidth - this.dWidth / 2 - this.dSide

        if (this.dLeft <= l) {
          x = this.dSide
        } else if (this.dLeft + this.dWidth >= r) {
          x = uni.getSystemInfoSync().windowWidth - this.dWidth - this.dSide
        } else {
          if (this.dTop < t) {
            y = this.dSide
          } else if (this.dTop >= b) {
            y = uni.getSystemInfoSync().windowHeight - this.dHeight - this.dSide
          } else {
            //非阈值区域只考虑左右吸附
            if (o <= uni.getSystemInfoSync().windowWidth / 2) {
              x = this.dSide
            } else {
              x = uni.getSystemInfoSync().windowWidth - this.dWidth - this.dSide
            }
          }
        }

        this.hasTouch = false
        this.hasPageFixed = false
        this.dLeft = x
        this.dTop = y
      },
    },
  }
</script>

<style lang="scss" scoped>
  .mc-block-list {
    position: fixed;
    width: 50px;
    border: 1rpx solid transparent;
    padding: 8rpx;
    border-radius: 50px;
    box-sizing: border-box;
    z-index: 9999;
  }

  .mc-block-list.active {
    border-color: #dadada;
  }

  .mc-block-item {
    position: relative;
    width: 40px;
    height: 40px;
    line-height: 40px;
    text-align: center;
    border-radius: 50%;
    background-color: $block-bg-white;
    box-shadow: 0 0 16px 0px #dcd9d9;
    margin-top: 10px;
  }

  .mc-block-list .mc-block-item:first-child {
    margin-top: 0;
  }

  .mc-block-list .mc-block-item .sicon-icon:before {
    color: #818181;
    font-size: $h2-font-size;
  }

  .mc-page-fixed {
    position: fixed;
    left: 0;
    right: 0;
    top: 0;
    bottom: 0;
    overflow: hidden;
    z-index: 9999;
  }
</style>
