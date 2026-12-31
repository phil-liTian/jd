<template>
  <view :class="showTepm ? 'container' : ''" @touchmove.stop.prevent="preventTouchMove">
    <view class="page-body uni-content-info" v-if="isShowImg">
      <view class="cropper-content">
        <view class="uni-corpper" :style="'width:' + cropperInitW + 'px;height:' + cropperInitH + 'px;background:rgba(0, 0, 0, 0.8)'">
          <view class="uni-corpper-content" :style="'width:' + cropperW + 'px;height:' + cropperH + 'px;left:' + cropperL + 'px;top:' + cropperT + 'px'">
            <image :src="imageSrc" :style="'width:' + cropperW + 'px;height:' + cropperH + 'px'"></image>
            <view
              class="uni-corpper-crop-box"
              @touchstart.stop="contentStartMove"
              @touchmove.stop="contentMoveing"
              @touchend.stop="contentTouchEnd"
              :style="'left:' + cutL + 'px;top:' + cutT + 'px;right:' + cutR + 'px;bottom:' + cutB + 'px'"
            >
              <view class="uni-cropper-view-box">
                <!-- <view class="uni-cropper-dashed-h"></view>
                <view class="uni-cropper-dashed-v"></view> -->
                <view class="uni-cropper-line-t" data-drag="top" @touchstart.stop="dragStart" @touchmove.stop="dragMove"></view>
                <view class="uni-cropper-line-r" data-drag="right" @touchstart.stop="dragStart" @touchmove.stop="dragMove"></view>
                <view class="uni-cropper-line-b" data-drag="bottom" @touchstart.stop="dragStart" @touchmove.stop="dragMove"></view>
                <view class="uni-cropper-line-l" data-drag="left" @touchstart.stop="dragStart" @touchmove.stop="dragMove"></view>
                <view class="uni-cropper-point point-t" data-drag="top" @touchstart.stop="dragStart" @touchmove.stop="dragMove"></view>
                <view class="uni-cropper-point point-tr" data-drag="topTight"></view>
                <view class="uni-cropper-point point-r" data-drag="right" @touchstart.stop="dragStart" @touchmove.stop="dragMove"></view>
                <view class="uni-cropper-point point point-rb" data-drag="rightBottom" @touchstart.stop="dragStart" @touchmove.stop="dragMove"></view>
                <view class="uni-cropper-point point point-rt" data-drag="leftTop" @touchstart.stop="dragStart" @touchmove.stop="dragMove"></view>
                <view class="uni-cropper-point point point-lt" data-drag="leftTop" @touchstart.stop="dragStart" @touchmove.stop="dragMove"></view>
                <view class="uni-cropper-point point point-lb" data-drag="leftTop" @touchstart.stop="dragStart" @touchmove.stop="dragMove"></view>
                <view class="uni-cropper-point point-b" data-drag="bottom" @touchstart.stop="dragStart" @touchmove.stop="dragMove" @touchend.stop="dragEnd"></view>
                <view class="uni-cropper-point point-bl" data-drag="bottomLeft"></view>
                <view class="uni-cropper-point point-l" data-drag="left" @touchstart.stop="dragStart" @touchmove.stop="dragMove"></view>
                <view class="uni-cropper-point point-lt" data-drag="leftTop"></view>
              </view>
            </view>
          </view>
        </view>
      </view>
    </view>
    <canvas canvas-id="canvasId" id="canvasId" :style="'width:' + imageW + 'px;' + 'height:' + imageH + 'px;position:absolute;top:-9999px;left:0px;right:0'"></canvas>
    <canvas canvas-id="myCanvas" id="myCanvas" :style="'position:absolute;border: 1px solid red; width:' + imageW + 'px;height:' + imageH + 'px;top:-9999px;left:0px;right:0'"></canvas>
  </view>
</template>

<script>
  const sysInfo = uni.getSystemInfoSync()
  const SCREEN_WIDTH = sysInfo.windowWidth
  let PAGE_X // 手按下的x位置
  let PAGE_Y // 手按下y的位置
  let T_PAGE_X // 手移动的时候x的位置
  let T_PAGE_Y // 手移动的时候Y的位置
  let CUT_L // 初始化拖拽元素的left值
  let CUT_T // 初始化拖拽元素的top值
  let CUT_R // 初始化拖拽元素的
  let CUT_B // 初始化拖拽元素的
  let IMG_RATIO // 图片比例
  let IMG_REAL_W // 图片实际的宽度
  let IMG_REAL_H // 图片实际的高度
  const DRAFG_MOVE_RATIO = 1 //移动时候的比例,
  let INIT_DRAG_POSITION = 100 // 初始化屏幕宽度和裁剪区域的宽度之差，用于设置初始化裁剪的宽度
  const DRAW_IMAGE_W = sysInfo.windowWidth // 设置生成的图片宽度

  export default {
    /**
     * 页面的初始数据
     */
    data() {
      return {
        imageSrc: '',
        isShowImg: false,
        // 初始化的宽高
        cropperInitW: SCREEN_WIDTH,
        cropperInitH: SCREEN_WIDTH,
        // 动态的宽高
        cropperW: SCREEN_WIDTH,
        cropperH: SCREEN_WIDTH,
        // 动态的left top值
        cropperL: 0,
        cropperT: 0,

        transL: 0,
        transT: 0,

        // 图片缩放值
        scaleP: 0,
        imageW: 0,
        imageH: 0,

        // 裁剪框 宽高
        cutL: 0,
        cutT: 0,
        cutB: SCREEN_WIDTH,
        cutR: '100%',
        qualityWidth: DRAW_IMAGE_W,
        innerAspectRadio: DRAFG_MOVE_RATIO,
        showTepm: false,
        ctx: '',
        canvasWidth: 0,
        canvasHeight: 0,
      }
    },
    props: {
      showImgCropper: {
        type: Boolean,
        default: false,
      },
      img: {
        type: String,
        default: '',
      },
    },
    watch: {
      showImgCropper: {
        handler: function (value) {
          this.showTepm = value
          this.isShowImg = value
        },
        immediate: true,
      },
      img: {
        handler: function (value) {
          this.showTepm = true
          this.loadImage(value)
        },
      },
    },
    methods: {
      preventTouchMove() {
        return
      },
      setData: function (obj) {
        Object.keys(obj).forEach((key) => {
          this.$set(this.$data, key, obj[key])
        })
      },
      getImage: function () {
        var _this = this
        this.$common.chooseImage({
          count: 1,
          success: function (res) {
            const tempFilesItem = res.tempFiles[0]
            _this.setData({
              imageSrc: tempFilesItem.path,
            })
            _this.loadImage()
          },
        })
      },
      loadImage: function (imgvalue) {
        var _this = this
        _this.imageSrc = imgvalue

        // uni.showLoading({
        //   title: '图片加载中...',
        // })

        uni.getImageInfo({
          src: _this.imageSrc,
          success: function success(res) {
            IMG_RATIO = res.width / res.height
            if (IMG_RATIO >= 1) {
              IMG_REAL_W = SCREEN_WIDTH
              IMG_REAL_H = SCREEN_WIDTH / IMG_RATIO
            } else {
              IMG_REAL_W = SCREEN_WIDTH * IMG_RATIO
              IMG_REAL_H = SCREEN_WIDTH
            }
            const minRange = IMG_REAL_W > IMG_REAL_H ? IMG_REAL_W : IMG_REAL_H
            INIT_DRAG_POSITION = minRange > INIT_DRAG_POSITION ? INIT_DRAG_POSITION : minRange
            // 根据图片的宽高显示不同的效果   保证图片可以正常显示
            if (IMG_RATIO >= 1) {
              const cutT = Math.ceil((IMG_REAL_H - (IMG_REAL_H - INIT_DRAG_POSITION)) / 2)
              const cutB = cutT
              //const cutL = Math.ceil((SCREEN_WIDTH - IMG_REAL_W + INIT_DRAG_POSITION) / 2) //(IMG_REAL_H - cutT*2)=(IMG_REAL_W-2*x)
              const cutL = Math.ceil((IMG_REAL_W - (IMG_REAL_H - cutT * 2)) / 2)
              const cutR = cutL
              console.log(
                '设置的宽高+宽度高于高度',
                JSON.stringify({
                  windowWidth: sysInfo.windowWidth,
                  windowHeight: sysInfo.windowHeight,
                  orgimgWidth: res.width,
                  orgimgHeight: res.height,
                  IMG_RATIO: IMG_RATIO,
                  cropperW: SCREEN_WIDTH,
                  cropperH: SCREEN_WIDTH / IMG_RATIO,
                  // 初始化left right
                  cropperL: Math.ceil((SCREEN_WIDTH - SCREEN_WIDTH) / 2),
                  cropperT: Math.ceil((SCREEN_WIDTH - SCREEN_WIDTH / IMG_RATIO) / 2),
                  cutL: cutL,
                  cutT: cutT,
                  cutR: cutR,
                  cutB: cutB,
                  // 图片缩放值
                  imageW: IMG_REAL_W,
                  imageH: IMG_REAL_H,
                  scaleP: IMG_REAL_W / SCREEN_WIDTH,
                  qualityWidth: DRAW_IMAGE_W,
                  innerAspectRadio: IMG_RATIO,
                })
              )
              _this.setData({
                cropperW: SCREEN_WIDTH,
                cropperH: SCREEN_WIDTH / IMG_RATIO,
                // 初始化left right
                cropperL: Math.ceil((SCREEN_WIDTH - SCREEN_WIDTH) / 2),
                cropperT: Math.ceil((SCREEN_WIDTH - SCREEN_WIDTH / IMG_RATIO) / 2),
                cutL: cutL,
                cutT: cutT,
                cutR: cutR,
                cutB: cutB,
                // 图片缩放值
                imageW: IMG_REAL_W,
                imageH: IMG_REAL_H,
                scaleP: IMG_REAL_W / SCREEN_WIDTH,
                qualityWidth: DRAW_IMAGE_W,
                innerAspectRadio: IMG_RATIO,
              })
            } else {
              const cutL = Math.ceil((SCREEN_WIDTH * IMG_RATIO - SCREEN_WIDTH * IMG_RATIO) / 2)
              const cutR = cutL
              // const cutT = Math.ceil((SCREEN_WIDTH - INIT_DRAG_POSITION) / 2) //(IMG_REAL_H - (IMG_REAL_W - cutL * 2)) / 2
              const cutT = Math.ceil((IMG_REAL_H - (IMG_REAL_W - cutL * 2)) / 2)
              const cutB = cutT
              console.log(
                '高度大于宽度',
                JSON.stringify({
                  orgimgWidth: res.width,
                  orgimgHeight: res.height,
                  IMG_RATIO: IMG_RATIO,
                  cropperW: SCREEN_WIDTH * IMG_RATIO,
                  cropperH: SCREEN_WIDTH,
                  // 初始化left right
                  cropperL: Math.ceil((SCREEN_WIDTH - SCREEN_WIDTH * IMG_RATIO) / 2),
                  cropperT: Math.ceil((SCREEN_WIDTH - SCREEN_WIDTH) / 2),

                  cutL: cutL,
                  cutT: cutT,
                  cutR: cutR,
                  cutB: cutB,
                  // 图片缩放值
                  imageW: IMG_REAL_W,
                  imageH: IMG_REAL_H,
                  scaleP: IMG_REAL_W / SCREEN_WIDTH,
                  qualityWidth: DRAW_IMAGE_W,
                  innerAspectRadio: IMG_RATIO,
                })
              )
              _this.setData({
                cropperW: SCREEN_WIDTH * IMG_RATIO,
                cropperH: SCREEN_WIDTH,
                // 初始化left right
                cropperL: Math.ceil((SCREEN_WIDTH - SCREEN_WIDTH * IMG_RATIO) / 2),
                cropperT: Math.ceil((SCREEN_WIDTH - SCREEN_WIDTH) / 2),

                cutL: cutL,
                cutT: cutT,
                cutR: cutR,
                cutB: cutB,
                // 图片缩放值
                imageW: IMG_REAL_W,
                imageH: IMG_REAL_H,
                scaleP: IMG_REAL_W / SCREEN_WIDTH,
                qualityWidth: DRAW_IMAGE_W,
                innerAspectRadio: IMG_RATIO,
              })
            }
            _this.setData({
              isShowImg: true,
            })
            // uni.hideLoading()
          },
        })
      },
      // 拖动时候触发的touchStart事件
      contentStartMove(e) {
        PAGE_X = e.touches[0].pageX
        PAGE_Y = e.touches[0].pageY
      },

      // 拖动时候触发的touchMove事件
      contentMoveing(e) {
        var dragLengthX = (PAGE_X - e.touches[0].pageX) * DRAFG_MOVE_RATIO
        var dragLengthY = (PAGE_Y - e.touches[0].pageY) * DRAFG_MOVE_RATIO
        // 左移
        if (dragLengthX > 0) {
          if (this.cutL - dragLengthX < 0) dragLengthX = this.cutL
        } else {
          if (this.cutR + dragLengthX < 0) dragLengthX = -this.cutR
        }

        if (dragLengthY > 0) {
          if (this.cutT - dragLengthY < 0) dragLengthY = this.cutT
        } else {
          if (this.cutB + dragLengthY < 0) dragLengthY = -this.cutB
        }
        this.setData({
          cutL: this.cutL - dragLengthX,
          cutT: this.cutT - dragLengthY,
          cutR: this.cutR + dragLengthX,
          cutB: this.cutB + dragLengthY,
        })

        PAGE_X = e.touches[0].pageX
        PAGE_Y = e.touches[0].pageY
      },

      contentTouchEnd() {},

      // 获取图片
      getImageData(getCallback) {
        var _this = this
        _this.ctx = uni.createCanvasContext('myCanvas', _this)
        _this.ctx.drawImage(_this.imageSrc, 0, 0, IMG_REAL_W, IMG_REAL_H)
        _this.ctx.draw(
          true,
          setTimeout(() => {
            // 获取画布要裁剪的位置和宽度   均为百分比 * 画布中图片的宽度    保证了在微信小程序中裁剪的图片模糊  位置不对的问题 canvasT = (_this.cutT / _this.cropperH) * (_this.imageH / pixelRatio)
            const canvasW = ((_this.cropperW - _this.cutL - _this.cutR) / _this.cropperW) * IMG_REAL_W
            const canvasH = ((_this.cropperH - _this.cutT - _this.cutB) / _this.cropperH) * IMG_REAL_H
            const canvasL = (_this.cutL / _this.cropperW) * IMG_REAL_W
            const canvasT = (_this.cutT / _this.cropperH) * IMG_REAL_H

            uni.canvasToTempFilePath(
              {
                x: canvasL,
                y: canvasT,
                width: canvasW,
                height: canvasH,
                destWidth: 400,
                destHeight: 400,
                quality: 1,
                canvasId: 'myCanvas',
                success: function (res) {
                  _this.showTepm = false
                  _this.isShowImg = false
                  _this.imageSrc = res.tempFilePath
                  // #ifdef H5
                  getCallback({
                    url: res.tempFilePath,
                  })
                  // #endif
                  // #ifndef H5
                  _this.$common.imgFilePathToBase64(
                    {
                      canvasId: 'canvasId',
                      path: res.tempFilePath, // imgFilePath：调用chooseImage选择的的图片地址， 例如：res.tempFiles[0]
                      success: (result) => {
                        getCallback({
                          url: result,
                        })
                      },
                      fail: () => {
                        // base64转换失败回调
                      },
                    },
                    _this
                  )
                  // #endif
                },
              },
              _this
            )
          }, 500)
        )
      },

      // 设置大小的时候触发的touchStart事件
      dragStart(e) {
        T_PAGE_X = e.touches[0].pageX
        T_PAGE_Y = e.touches[0].pageY
        CUT_L = this.cutL
        CUT_R = this.cutR
        CUT_B = this.cutB
        CUT_T = this.cutT
      },

      // 设置大小的时候触发的touchMove事件
      dragMove(e) {
        // var _this = this
        const dragType = e.target.dataset.drag
        let dragLength = 0
        let dragLengthX = 0
        let dragLengthY = 0
        let cutB = 0
        let cutR = 0
        switch (dragType) {
          case 'right':
            dragLength = (T_PAGE_X - e.touches[0].pageX) * DRAFG_MOVE_RATIO
            if (CUT_R + dragLength < 0) dragLength = -CUT_R
            this.setData({
              cutR: CUT_R + dragLength,
              cutB: this.imageH - (this.imageW - (CUT_R + dragLength) - CUT_L) - CUT_T,
            })
            break
          case 'left':
            dragLength = (T_PAGE_X - e.touches[0].pageX) * DRAFG_MOVE_RATIO
            if (CUT_L - dragLength < 0) dragLength = CUT_L
            if (CUT_L - dragLength > this.cropperW - this.cutR) {
              dragLength = CUT_L - (this.cropperW - this.cutR)
            }
            this.setData({
              cutL: CUT_L - dragLength,
              cutT: this.imageH - (this.imageW - (CUT_L - dragLength) - CUT_R) - CUT_B,
            })
            break
          case 'top':
            dragLength = (T_PAGE_Y - e.touches[0].pageY) * DRAFG_MOVE_RATIO
            if (CUT_T - dragLength < 0) dragLength = CUT_T
            if (CUT_T - dragLength > this.cropperH - this.cutB) {
              dragLength = CUT_T - (this.cropperH - this.cutB)
            }
            this.setData({
              cutT: CUT_T - dragLength,
              cutL: this.imageW - (this.imageH - (CUT_T - dragLength) - CUT_B) - CUT_R,
            })
            break
          case 'bottom':
            dragLength = (T_PAGE_Y - e.touches[0].pageY) * DRAFG_MOVE_RATIO
            if (CUT_B + dragLength < 0) dragLength = -CUT_B
            this.setData({
              cutB: CUT_B + dragLength,
              cutR: this.imageW - (this.imageH - (CUT_B + dragLength) - CUT_T) - CUT_L,
            })
            break
          case 'rightBottom':
            dragLengthX = (T_PAGE_X - e.touches[0].pageX) * DRAFG_MOVE_RATIO
            dragLengthY = (T_PAGE_Y - e.touches[0].pageY) * DRAFG_MOVE_RATIO

            if (CUT_B + dragLengthY < 0) {
              dragLengthY = -CUT_B
            }
            if (CUT_R + dragLengthX < 0) {
              dragLengthX = -CUT_R
            }
            cutB = CUT_B + dragLengthY
            cutR = CUT_R + dragLengthX

            if (dragLengthY > dragLengthX) {
              this.setData({
                cutB: cutB,
                cutR: this.imageW - (this.imageH - cutB - CUT_T) - CUT_L,
              })
            } else {
              this.setData({
                cutB: this.imageH - (this.imageW - cutR - CUT_L) - CUT_T,
                cutR: cutR,
              })
            }

            break
          default:
            break
        }
      },
    },
  }
</script>

<style lang="scss" scoped>
  /* pages/uni-cropper/index.wxss */
  .container {
    position: fixed;
    bottom: 0;
    top: 0;
    /* #ifdef MP-WEIXIN */
    top: 88px;
    /* #endif */
    left: 0;
    right: 0;
    background: rgba(0, 0, 0, 0.8);
  }
  .uni-content-info {
    margin-top: 88px;
  }

  .cropper-config {
    padding: 20rpx 40rpx;
  }

  .cropper-content {
    position: absolute;
    bottom: 0;
    top: 88px;
    left: 0;
    right: 0;
    width: 100%;
  }

  .uni-corpper {
    width: 100%;
    overflow: hidden;
    -webkit-user-select: none;
    -moz-user-select: none;
    -ms-user-select: none;
    user-select: none;
    -webkit-tap-highlight-color: transparent;
    -webkit-touch-callout: none;
    box-sizing: border-box;
  }

  .uni-corpper-content {
    position: absolute;
    image {
      display: block;
      width: 100%;
      min-width: 0 !important;
      max-width: none !important;
      height: 100%;
      min-height: 0 !important;
      max-height: none !important;
      image-orientation: 0deg !important;
      margin: 0 auto;
    }
  }
  /* 移动图片效果 */

  .uni-cropper-drag-box {
    position: absolute;
    top: 0;
    right: 0;
    bottom: 0;
    left: 0;
    cursor: move;
    background: rgba(0, 0, 0, 0.6);
    z-index: 1;
  }
  /* 内部的信息 */

  .uni-corpper-crop-box {
    position: absolute;
    background: rgba(255, 255, 255, 0.3);
    z-index: 2;
  }

  .uni-corpper-crop-box .uni-cropper-view-box {
    position: relative;
    display: block;
    width: 100%;
    height: 100%;
    overflow: visible;
    outline: 4rpx solid #fff;
    outline-color: #fff;
  }
  /* 横向虚线 */

  .uni-cropper-dashed-h {
    position: absolute;
    top: 33.33333333%;
    left: 0;
    width: 100%;
    height: 33.33333333%;
    border-top: 4rpx dashed rgba(255, 255, 255, 0.5);
    border-bottom: 4rpx dashed rgba(255, 255, 255, 0.5);
  }
  /* 纵向虚线 */

  .uni-cropper-dashed-v {
    position: absolute;
    left: 33.33333333%;
    top: 0;
    width: 33.33333333%;
    height: 100%;
    border-left: 4rpx dashed rgba(255, 255, 255, 0.5);
    border-right: 4rpx dashed rgba(255, 255, 255, 0.5);
  }
  /* 四个方向的线  为了之后的拖动事件*/

  .uni-cropper-line-t {
    position: absolute;
    display: block;
    width: 100%;
    background-color: #fff;
    top: 0;
    left: 0;
    height: 1rpx;
    opacity: 0.1;
    cursor: n-resize;
  }

  .uni-cropper-line-t::before {
    content: '';
    position: absolute;
    top: 50%;
    right: 0rpx;
    width: 100%;
    -webkit-transform: translate3d(0, -50%, 0);
    transform: translate3d(0, -50%, 0);
    bottom: 0;
    height: 41rpx;
    background: transparent;
    z-index: 11;
  }

  .uni-cropper-line-r {
    position: absolute;
    display: block;
    background-color: #fff;
    top: 0;
    right: 0rpx;
    width: 4rpx;
    opacity: 0.1;
    height: 100%;
    cursor: e-resize;
  }

  .uni-cropper-line-r::before {
    content: '';
    position: absolute;
    top: 0;
    left: 50%;
    width: 41rpx;
    -webkit-transform: translate3d(-50%, 0, 0);
    transform: translate3d(-50%, 0, 0);
    bottom: 0;
    height: 100%;
    background: transparent;
    z-index: 11;
  }

  .uni-cropper-line-b {
    position: absolute;
    display: block;
    width: 100%;
    background-color: #fff;
    bottom: 0;
    left: 0;
    height: 4rpx;
    opacity: 0.1;
    cursor: s-resize;
  }

  .uni-cropper-line-b::before {
    content: '';
    position: absolute;
    top: 50%;
    right: 0rpx;
    width: 100%;
    -webkit-transform: translate3d(0, -50%, 0);
    transform: translate3d(0, -50%, 0);
    bottom: 0;
    height: 41rpx;
    background: transparent;
    z-index: 11;
  }

  .uni-cropper-line-l {
    position: absolute;
    display: block;
    background-color: #fff;
    top: 0;
    left: 0;
    width: 4rpx;
    opacity: 0.1;
    height: 100%;
    cursor: w-resize;
  }

  .uni-cropper-line-l::before {
    content: '';
    position: absolute;
    top: 0;
    left: 50%;
    width: 41rpx;
    -webkit-transform: translate3d(-50%, 0, 0);
    transform: translate3d(-50%, 0, 0);
    bottom: 0;
    height: 100%;
    background: transparent;
    z-index: 11;
  }

  .uni-cropper-point {
    width: 5rpx;
    height: 5rpx;
    background-color: #fff;
    opacity: 0.75;
    position: absolute;
    z-index: 3;
  }

  .point-t {
    top: -3rpx;
    left: 50%;
    margin-left: -3rpx;
    cursor: n-resize;
  }

  .point-tr {
    top: -3rpx;
    left: 100%;
    margin-left: -3rpx;
    cursor: n-resize;
  }

  .point-r {
    top: 50%;
    left: 100%;
    margin-left: -3rpx;
    margin-top: -3rpx;
    cursor: n-resize;
  }

  .point {
    -webkit-transform: translate3d(-50%, -50%, 0);
    transform: translate3d(-50%, -50%, 0);
    cursor: n-resize;
    width: 18rpx;
    height: 18rpx;
    background-color: #fff;
    position: absolute;
    z-index: 1112;
    opacity: 1;
    &-lt {
      right: 100%;
      bottom: 100%;
    }
    &-lb {
      right: 100%;
      top: 100%;
      margin-right: -8px;
    }

    &-rt {
      left: 100%;
      bottom: 100%;
      margin-bottom: -8px;
    }
    &-rb {
      left: 100%;
      top: 100%;
    }
  }

  .point-b {
    left: 50%;
    top: 100%;
    margin-left: -3rpx;
    margin-top: -3rpx;
    cursor: n-resize;
  }

  .point-bl {
    left: 0%;
    top: 100%;
    margin-left: -3rpx;
    margin-top: -3rpx;
    cursor: n-resize;
  }

  .point-l {
    left: 0%;
    top: 50%;
    margin-left: -3rpx;
    margin-top: -3rpx;
    cursor: n-resize;
  }

  .point-lt {
    left: 0%;
    top: 0%;
    margin-left: -3rpx;
    margin-top: -3rpx;
    cursor: n-resize;
  }
  /* 裁剪框预览内容 */

  .uni-cropper-viewer {
    position: relative;
    width: 100%;
    height: 100%;
    overflow: hidden;
  }

  .uni-cropper-viewer image {
    position: absolute;
    z-index: 2;
  }
</style>
