<template>
  <view class="photoboxs">
    <canvas id="canvasphoto" class="canvasview" :style="{ width: canvasWidth + 'px', height: canvasHeight + 'px' }"></canvas>
    <view v-for="(item, index) in pics" :key="index" class="photo-box" :data-index="index" data-pickey="path" :data-picdata="pics" @tap="imgPreview">
      <view class="photo-img_inner">
        <image class="img" :src="item.path" :mode="item.mode" @load="uploadImageLoad($event, index)"></image>
        <view class="result_del" :data-index="index" @tap.stop="deleteImg">
          <view class="close"></view>
        </view>
      </view>
    </view>
    <view class="photo-box" @click="selectImg" v-if="showUploadBox">
      <view class="photo-box_inner">
        <view class="uiconfont uicon-camera"></view>
        <view class="num-group">
          <text class="num-item">{{ pics.length ? pics.length : 0 }}</text
          >/
          <text class="num-item">{{ imgCount }}</text>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import common from '@/libs/utils/common'
  export default {
    data() {
      return {
        pics: [],
        canvasWidth: '', //绘制canvas的默认宽度
        canvasHeight: '', //绘制canvas的默认高度
        base64: '',
      }
    },
    props: {
      // 单次可选择图片数量
      imgCount: {
        type: [Number, String],
        default: 5,
      },

      /**
       * 选择图片之后是否立即上传
       * true，则每次上传完可通过uploadevent回调函数直接获取上传结果，无须最后一次调用getImgUrl
       * false, 则最后一次需要调用getImgUrl获取图片结果
       * */
      autoUpload: {
        type: Boolean,
        default: true,
      },
      // 是否需要校验图片
      needCheck: {
        type: Boolean,
        default: true,
      },
      // 短路劲前缀目录
      folder: {
        type: String,
        default: common.img_folder || 'sp_mall',
      },

      /**
       * 设置图片初始数据
       * [{
       *    path: '',         // 图片全地址
       *    filePath: '',     // 图片短地址
       * }]
       */
      initImgs: {
        type: Array,
        default: () => [],
      },
      // 上传图片尺寸
      width: {
        type: Number || String,
        default: '',
      },
      height: {
        type: Number || String,
        default: '',
      },
    },
    watch: {
      initImgs: {
        handler(val) {
          if (val?.length && !this.pics.length) {
            this.pics = val
          }
        },
        immediate: true,
        deep: true,
      },
    },
    computed: {
      showUploadBox() {
        return this.pics.length != this.imgCount
      },
    },
    methods: {
      /**
       * 通过方法设置图片初始数据
       * @params pics
       * [{
       *    path: '',         // 图片全地址
       *    filePath: '',     // 图片短地址
       * }]
       */
      initImg(option) {
        this.setImgData(option.pics, true)
      },

      uploadImageLoad(e, index) {
        if (e.detail.width >= e.detail.height) {
          this.$set(this.pics[index], 'mode', 'widthFix')
        } else {
          this.$set(this.pics[index], 'mode', 'aspectFit')
        }
      },

      handleChange(pics) {
        const { baseFilePaths, folderFilePaths } = this.formatUploadResult(pics)
        this.$emit('uploadevent', {
          detail: {
            pics,
            baseFilePaths,
            folderFilePaths,
          },
        })
      },

      deleteImg(e) {
        const { index } = e.currentTarget.dataset
        const { pics } = this
        pics.splice(index, 1)

        this.handleChange(pics)
        this.pics = pics
      },

      selectImg() {
        const { imgCount, pics } = this
        const count = imgCount - pics.length
        if (count === 0) return
        this.$common.chooseImage({
          count,
          sizeType: ['compressed'],
          sourceType: ['album', 'camera'],
          success: (res) => {
            this.handleUploadImg(res)
          },
        })
      },

      async handleUploadImg(res1) {
        const fileList = res1.tempFiles

        if (this.autoUpload) {
          uni.showLoading({
            title: '上传图片中',
            mask: true,
          })
        }

        for (let i = 0, len = fileList.length; i < len; i++) {
          try {
            const uploadPath = await this.$common.getUploadImgFilePath(fileList[i], true)
            const displayPath = fileList[i].path

            if (this.autoUpload) {
              try {
                const res = await this.$common.getUploadImageData({ canvasId: 'canvasphoto', path: uploadPath, width: this.width, height: this.height }, this)
                if (this.needCheck) {
                  try {
                    await this.$common.checkImageFit(res.fullPath)
                  } catch (e) {
                    uni.hideLoading()
                    return
                  }
                }
                this.setImgData([
                  {
                    path: displayPath,
                    filePath: res.filePath,
                  },
                ])
              } catch (e) {
                uni.hideLoading()
                return
              }
            } else {
              this.setImgData([
                {
                  path: displayPath,
                  filePath: '',
                },
              ])
            }
          } catch (e) {
            if (this.autoUpload) {
              uni.hideLoading()
            }
            return
          }
        }

        if (this.autoUpload) {
          uni.hideLoading()
        }
      },

      setImgData(currentPics, first = false) {
        if (first) {
          this.pics = currentPics
        } else {
          this.pics = this.pics.concat(currentPics)
        }
        this.handleChange(this.pics)
      },

      imgPreview(e) {
        this.$common.imgPreview(e)
      },

      formatUploadResult(pics) {
        const baseFilePaths = pics.map((item) => item.filePath)
        const folderFilePaths = pics.map((item) => `${this.folder}/${item.filePath}`)
        return {
          baseFilePaths,
          folderFilePaths,
        }
      },

      getImgUrl() {
        return new Promise(async (resolve, reject) => {
          const { pics, needCheck } = this
          const isUploaded = pics.every((item) => item.filePath !== '')

          if (!isUploaded) {
            uni.showLoading({
              title: '上传图片中',
            })

            for (let i = 0, len = pics.length; i < len; i++) {
              const item = pics[i]

              if (item.filePath === '') {
                try {
                  const res = await this.$common.getUploadImageData({ canvasId: 'canvasphoto', path: item.path }, this)
                  if (needCheck) {
                    try {
                      await this.$common.checkImageFit(res.fullPath)
                    } catch (e) {
                      uni.hideLoading()
                      reject()
                      return
                    }
                  }

                  item.filePath = res.filePath
                } catch (e) {
                  uni.hideLoading()
                  reject()
                  return
                }
              }
            }

            uni.hideLoading()
          }

          this.pics = pics
          const { baseFilePaths, folderFilePaths } = this.formatUploadResult(pics)
          resolve({
            baseFilePaths,
            folderFilePaths,
          })
        })
      },
    },
  }
</script>
<style lang="scss" scoped>
  .photoboxs {
    background-color: $block-bg-white;
    overflow: hidden;
    .photo-box {
      display: inline-block;
      vertical-align: top;
      position: relative;
      overflow: hidden;
      width: 140rpx;
      height: 140rpx;
      margin-right: 30rpx;
      margin-bottom: 24rpx;
      border: 4rpx dashed #ddd;
      border-radius: 16rpx;
      &.border-0 {
        border: 0;
      }
    }
    .result_del {
      position: absolute;
      top: 0;
      right: 0;
      padding: 0 1rpx 1rpx;
      z-index: 2;
      overflow: hidden;
      background: rgba(255, 255, 255, 0.59);
    }
    .close {
      content: '';
      display: inline-block;
      vertical-align: middle;
      width: 28rpx;
      height: 2rpx;
      background: $black;
      transform: rotate(45deg);
      &:after {
        content: '';
        display: block;
        width: 28rpx;
        height: 2rpx;
        background: $black;
        transform: rotate(-90deg);
      }
    }
    .photo-img_inner {
      position: relative;
      display: flex;
      align-items: center;
      justify-content: center;
      width: 100%;
      height: 100%;
      .img {
        max-width: 100%;
        max-height: 100%;
      }
    }
    .photo-box_inner {
      position: absolute;
      top: 50%;
      left: 0;
      width: 100%;
      transform: translateY(-50%);
      text-align: center;
    }
    .uiconfont {
      font-size: 50rpx;
      color: #c3c3c3;
    }
    .num-group {
      font-size: $h5-font-size;
      color: $gray-300;
      margin-top: 4rpx;
      .num-item {
        padding: 0 10rpx;
      }
    }
  }
  .canvasview {
    position: fixed;
    top: -2000px;
    opacity: 0;
  }
</style>
