<template>
  <div v-if="isShow" class="custom-preview-img-body">
    <img @click.stop :src="url" :style="imgStyle" />
    <div class="fixed-close-btn" @click.stop="isShow = false">
      <div class="iconfont icon-close"></div>
    </div>
  </div>
</template>

<script>
export default {
  data() {
    return {
      url: "",
      isShow: false,
      rotateAngle: 0,
      imgStyle: "",
      imgWidth: 0,
      imgHeight: 0,
    }
  },
  methods: {
    show(options) {
      const { url, rotateAngle, manualRotateAngle } = options

      // 获取上传图片宽高
      const image = new Image()
      image.onload = () => {
        this.realSrc = image.path
        this.imgWidth = image.width
        this.imgHeight = image.height

        this.url = url
        const defaultAngle = (rotateAngle > 0 ? 360 - rotateAngle : rotateAngle) || 0
        this.rotateAngle = defaultAngle + (manualRotateAngle || 0)
        this.imgStyle = this.getImgStyle()
        this.isShow = true
      }
      image.src = url
    },
    getImgStyle() {
      const windowWidth = window.innerWidth

      let scale = 1
      let width = 0

      if (this.imgWidth > windowWidth) {
        width = `${windowWidth}`
      } else {
        width = `${this.imgWidth}`
      }

      let styleStr = ""
      if (this.rotateAngle === 90 || this.rotateAngle === 270) {
        // 横图
        if (this.imgWidth > this.imgHeight) {
          scale = this.imgWidth / this.imgHeight
          styleStr = `transform: rotate(${this.rotateAngle}deg) scale(${scale});width: ${width}px;`
        } else {
          width = width * (this.imgWidth / this.imgHeight)
          styleStr = `transform: rotate(${this.rotateAngle}deg);width: ${width}px;`
        }
      } else {
        // 竖图
        styleStr = `transform: rotate(${this.rotateAngle}deg);width: ${width}px;`
      }

      return styleStr
    },
  },
}
</script>

<style lang="scss">
.custom-preview-img-body {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  z-index: 10000;
  background: #000;
  display: flex;
  align-items: center;
  justify-content: center;
  overflow: auto;
  -webkit-overflow-scrolling: touch;
  .img {
    max-width: 100%;
    max-width: 100%;
    max-height: 100%;
    min-width: 0;
    overflow: auto;
    -webkit-overflow-scrolling: touch;
  }
  .fixed-close-btn {
    position: fixed;
    left: 50%;
    transform: translateX(-50%);
    bottom: 50px;
    z-index: 2;
    .iconfont {
      font-size: 40px;
      color: #fff;
    }
  }
}
</style>
