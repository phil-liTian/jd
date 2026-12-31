<template>
  <div
    id="moveBtnWidgetEle"
    :class="'g-mc-movemenu' + (isMove ? ' active' : '')"
    :style="{ left: x + 'px', top: y + 'px', display: showMoveBtn ? 'block' : 'none' }"
    @touchstart.stop="handleTouchStart"
    @touchmove.stop.prevent="handleTouchMove"
    @touchend.stop="handleTouchEnd"
  >
    <div class="gohome g-mc-movemenu-btn" v-if="hasHomeBtn" @click.stop="handleClickHomeBtn">
      <i class="uiconfont uicon-home"></i>
    </div>
    <div class="gotop g-mc-movemenu-btn" v-if="hasGotoTopBtn" v-show="showGotoTopBtn" @click.stop="handleClickGotoTopBtn">
      <i class="uiconfont uicon-totop"></i>
    </div>
  </div>
</template>

<script>
  import { mapGetters } from 'vuex'
  import _baseConfig from '@/libs/utils/config/base'

  export default {
    name: 'MoveBtn',
    data() {
      return {
        p: 5, //距离窗口右侧的距离
        b: 128, //距离窗口底部距离
        x: 0, //初始x
        y: 0, //初始y
        x0: 0, //滑块内部x坐标
        y0: 0, //滑块内部y坐标
        l: 0, //左侧阀值
        r: 0, //右侧阀值
        isMove: false,
        hasHomeBtn: false,
        hasGotoTopBtn: true,
        showGotoTopBtn: false,
        scrollTop: 0,
        showMoveBtn: true,
        isLoaded: false,
      }
    },
    mounted() {
      this.handlePageScroll = () => {
        this.scrollTop = this.getScrollTop()
        this.showGotoTopBtn = this.scrollTop >= 200
        this.setYPosition()
      }
      window.addEventListener('scroll', () => {
        if (this.showMoveBtn) {
          this.handlePageScroll()
        }
      })
    },
    beforeDestroy() {
      window.removeEventListener('scroll', this.handlePageScroll)
    },
    computed: {
      ...mapGetters(['mid', 'appId']),
    },
    methods: {
      setMoveBtnData({ showMoveBtn, hasHomeBtn = true }) {
        this.showMoveBtn = showMoveBtn
        if (showMoveBtn) {
          if (hasHomeBtn && +this.mid) {
            this.getGlobalJson()
          } else {
            this.hasHomeBtn = hasHomeBtn
            this.$nextTick(() => {
              this.initMoveBtn()
            })
          }
        }
      },
      async getGlobalJson() {
        try {
          const { globalJsonDataSource } = _baseConfig.getSourceConfig()
          const res = await this.$axios({
            url: 'api/home/Mall/GetGlobalJson',
            data: {
              PageType: 1,
              AppId: this.appId,
              MallID: this.mid,
              Platform: globalJsonDataSource,
            },
          })
          if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
            const result = JSON.parse(res.d)
            let hasHomeBtn = false
            if (result.IsTurnOnHomeBtn === 0) {
              hasHomeBtn = true
            } else if (result.IsTurnOnHomeBtn === 1) {
              hasHomeBtn = false
            }
            this.hasHomeBtn = hasHomeBtn
          }
        } catch (e) {
          console.error(e)
        }

        this.$nextTick(() => {
          this.initMoveBtn()
        })
      },
      async initMoveBtn() {
        const { windowWidth, windowHeight } = uni.getSystemInfoSync()
        const { width, height } = await this.querySelector('#moveBtnWidgetEle')

        this.l = this.p + width / 2
        this.r = windowWidth - this.p - width / 2

        this.x = windowWidth - width - this.p
        this.y = windowHeight - height - this.b
      },
      handleClickHomeBtn() {
        // if (this.isWxMPH5) {
        //   window.wx.miniProgram.reLaunch({
        //     url: decodeURIComponent(Storage.getCookie(`MNP_${this.mid}_homeurl`) || '/v/index/index'),
        //   })
        // } else if (this.isAliMPH5) {
        //   window.my.reLaunch({
        //     url: '/v/index/index',
        //   })
        // } else {
        this.$common.goHomePage()
        // }
      },
      handleClickGotoTopBtn() {
        window.scroll(0, 0)
      },
      querySelector(domName) {
        return new Promise((resolve) => {
          this.$nextTick(() => {
            const ele = document.querySelector(domName)
            const rect = ele.getBoundingClientRect()
            const res = {
              top: rect.top,
              left: rect.left,
              offsetTop: ele.offsetTop + this.getScrollTop(),
              offsetLeft: ele.offsetLeft + this.getScrollLeft(),
              width: rect.width,
              height: rect.height,
            }
            resolve(res)
          })
        })
      },
      getScrollTop() {
        return document.documentElement.scrollTop || window.pageYOffset || document.body.scrollTop || 0
      },
      getScrollLeft() {
        return document.documentElement.scrollLeft || window.pageXOffset || document.body.scrollLeft || 0
      },
      async setYPosition() {
        const { windowHeight } = uni.getSystemInfoSync()
        const { offsetTop, height } = await this.querySelector('#moveBtnWidgetEle')
        const scrollTop = this.getScrollTop()
        const top = offsetTop + height + this.p - scrollTop
        if (top >= windowHeight || top + height === windowHeight) {
          this.y = windowHeight - height - this.p
        }
      },
      async handleTouchStart(e) {
        const { offsetTop, offsetLeft } = await this.querySelector('#moveBtnWidgetEle')
        const scrollTop = this.getScrollTop()
        const touch = e.touches[0]

        this.x = offsetLeft
        this.y = offsetTop - scrollTop

        this.x0 = touch.clientX - this.x
        this.y0 = touch.clientY - this.y
      },
      async handleTouchMove(e) {
        this.isMove = true
        const { windowWidth, windowHeight } = uni.getSystemInfoSync()
        const { width, height } = await this.querySelector('#moveBtnWidgetEle')
        const touch = e.touches[0]

        //x轴范围
        if (touch.clientX >= windowWidth - width - this.p) {
          this.x = windowWidth - width - this.p
        } else if (touch.clientX <= this.p + this.x0) {
          this.x = this.p
        } else {
          this.x = touch.clientX - this.x0
        }

        //y轴范围
        if (touch.clientY >= windowHeight - height - this.p) {
          this.y = windowHeight - height - this.p
        } else if (touch.clientY <= this.p + this.y0) {
          this.y = this.p
        } else {
          this.y = touch.clientY - this.y0
        }
      },
      async handleTouchEnd() {
        const { width, height } = await this.querySelector('#moveBtnWidgetEle')
        const { windowWidth, windowHeight } = uni.getSystemInfoSync()

        //中间线
        const o = this.x + width / 2

        //判断拖动结束后x，y坐标范围
        if (this.x <= this.l) {
          //x小于左侧吸附线
          this.x = this.p
        } else if (this.x + width >= this.r) {
          //x大于右侧吸附线
          this.x = windowWidth - width - this.p
        } else {
          if (this.y <= height / 2 + this.p) {
            //y的值小于自身1/2高度与边界p的和,向顶部吸附
            this.y = this.p
          } else if (this.y >= windowHeight - height * 1.5 - this.p) {
            this.y = windowHeight - height - this.p
          } else if (o <= windowWidth / 2) {
            //x小于或等于o，向左吸附,否则向右吸附
            this.x = this.p
          } else {
            this.x = windowWidth - width - this.p
          }
        }

        this.isMove = false
      },
    },
  }
</script>

<style lang="scss" scoped>
  .g-mc-movemenu {
    position: fixed;
    width: 100rpx;
    border: 2rpx solid transparent;
    padding: 8rpx;
    border-radius: 100rpx;
    box-sizing: border-box;
    z-index: 100;
    transform: translateZ(0);
    &.active {
      border-color: #dadada;
    }
    .g-mc-movemenu-btn {
      width: 80rpx;
      height: 80rpx;
      line-height: 80rpx;
      text-align: center;
      border-radius: 50%;
      background-color: rgba(#000, 0.5);
      margin-top: 20rpx;
      &.active {
        margin-top: 0;
      }
      &:first-child {
        margin-top: 0;
      }
      .uiconfont:before {
        color: #fff;
        font-size: 36rpx;
      }
    }
  }
</style>
