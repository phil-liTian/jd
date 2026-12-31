<template>
  <div>
    <div class="mask" v-if="isShow" @touchmove.stop.prevent></div>
    <div class="picker-dialog" :class="{ in: isShow }" @touchmove.stop.prevent>
      <div class="picker-dialog__body">
        <div class="slot-btns">
          <div class="slot-btn" @click="takePhoto">拍照票据配置</div>
          <div class="slot-btn" @click="chooseImage">从相册选取票据</div>
        </div>
      </div>
      <div class="bill-bottom-btns">
        <button class="bill-bottom-btn bill-bottom-btn--default font14" @click="handleCancel">
          取消
        </button>
      </div>
    </div>
    <!-- 相机 -->
    <input type="file" ref="fileCamera" accept="image/*" style="display: none;" capture="camera" @change="handleFileSelect" />
    <!-- 相册 -->
    <input type="file" ref="fileAlbum" accept="image/*" style="display: none;" @change="handleFileSelect" />
  </div>
</template>

<script>
import store from "@/store"
import Compressor from "compressorjs"

export default {
  data() {
    return {
      isShow: false,
      options: {},
    }
  },
  watch: {
    isShow: {
      immediate: true,
      handler(value) {
        if (!value) return
        if (store.getters.isInsideMcApp_Android) {
          this.loadAppUpload()
        }
      },
    },
  },
  created() {
    if (store.getters.isInsideWechat) {
      store.dispatch("wx/initWxConfig", { mallId: this.$route.query.mallId })
    }
  },
  methods: {
    /**
     * 压缩图片，根据文件大小分级选择压缩质量
     * 使用 compressorjs（基于 Canvas API），兼容微信H5、APP WebView、普通浏览器等多端环境
     * @param {File|Blob} file - 图片文件
     * @returns {Promise<File|Blob>} 压缩后的图片文件
     */
    compressImage(file) {
      return new Promise(resolve => {
        const size = file.size
        let quality = 1

        if (size <= 1024 * 500) {
          // ≤ 500KB，不压缩
          quality = 1
        } else if (size <= 1024 * 1024 * 1) {
          // ≤ 1MB
          quality = 0.8
        } else if (size <= 1024 * 1024 * 2) {
          // ≤ 2MB
          quality = 0.5
        } else if (size <= 1024 * 1024 * 3) {
          // ≤ 3MB
          quality = 0.4
        } else if (size <= 1024 * 1024 * 5) {
          // ≤ 5MB
          quality = 0.3
        } else {
          // > 5MB
          quality = 0.2
        }

        if (quality === 1) {
          resolve(file)
          return
        }

        new Compressor(file, {
          quality,
          success(result) {
            if (result.size >= size) {
              // 压缩后反而变大，回退使用原图
              console.log(
                "图片压缩后变大，使用原图，原始大小：" +
                  (size / 1024).toFixed(2) +
                  "KB，压缩后大小：" +
                  (result.size / 1024).toFixed(2) +
                  "KB，压缩质量：" +
                  quality,
              )
              resolve(file)
            } else {
              console.log(
                "图片压缩成功，原始大小：" + (size / 1024).toFixed(2) + "KB，压缩后大小：" + (result.size / 1024).toFixed(2) + "KB，压缩质量：" + quality,
              )
              resolve(result)
            }
          },
          error(err) {
            console.log("图片压缩失败：" + err.message)
            // 压缩失败时回退使用原图
            resolve(file)
          },
        })
      })
    },
    /**
     * 将 base64 转为 Blob 对象，用于 compressorjs 压缩
     * @param {string} base64 - base64 格式图片
     * @returns {Blob} Blob 对象
     */
    base64ToBlob(base64) {
      const arr = base64.split(",")
      const mime = arr[0].match(/:(.*?);/)[1]
      const bstr = atob(arr[1])
      let n = bstr.length
      const u8arr = new Uint8Array(n)
      while (n--) {
        u8arr[n] = bstr.charCodeAt(n)
      }
      return new Blob([u8arr], { type: mime })
    },
    async handleFileSelect(event) {
      const file = event.target.files[0]
      if (file) {
        let compressed = file
        if (this.options.compress) {
          compressed = await this.compressImage(file)
        }
        const reader = new FileReader()
        reader.onload = e => {
          const base64 = e.target.result
          this.options.success && this.options.success({ url: base64 })
          this.isShow = false
        }
        reader.readAsDataURL(compressed)
        event.target.value = ""
      }
    },
    loadAppUpload() {
      const callbackOk = dataURL => {
        if (dataURL) {
          const base64 = dataURL
          this.options.success && this.options.success({ url: base64 })
          this.isShow = false
        } else {
          this.$toast("选择图片错误")
        }
      }
      const callbackError = () => {
        this.$toast("选择图片错误")
      }

      window.callbackok = callbackOk
      window.callbackerr = callbackError
    },
    init(options) {
      this.options = options
      this.isShow = true
    },
    takePhoto() {
      // 微信H5
      if (store.getters.isInsideWechat) {
        wx.chooseImage({
          count: 1,
          sizeType: ["original", "compressed"],
          sourceType: ["camera"],
          success: async res => {
            let base64 = await this.getLocalImgData(res.localIds[0])
            if (base64 && this.options.compress) {
              base64 = await this.compressBase64(base64)
            }
            this.options.success && this.options.success({ url: base64 })
            this.isShow = false
          },
        })
        return
      }

      // 猫管家APP Android
      if (store.getters.isInsideMcApp_Android) {
        this.openCamera("callbackok", "callbackerr", "0")
        return
      }

      // 其他环境
      this.$refs.fileCamera.click()
    },
    chooseImage() {
      // 微信H5
      if (store.getters.isInsideWechat) {
        wx.chooseImage({
          count: 1,
          sizeType: ["original", "compressed"],
          sourceType: ["album"],
          success: async res => {
            let base64 = await this.getLocalImgData(res.localIds[0])
            if (base64 && this.options.compress) {
              base64 = await this.compressBase64(base64)
            }
            this.options.success && this.options.success({ url: base64 })
            this.isShow = false
          },
        })
        return
      }

      // 猫管家APP Android
      if (store.getters.isInsideMcApp_Android) {
        this.openAlbum("callbackok", "callbackerr", "0")
        return
      }

      // 其他环境
      this.$refs.fileAlbum.click()
    },
    /**
     * 压缩 base64 格式的图片（微信环境使用）
     * 先将 base64 转 Blob，再用 compressorjs 压缩，最后转回 base64
     * @param {string} base64 - base64 格式图片
     * @returns {Promise<string>} 压缩后的 base64 图片
     */
    async compressBase64(base64) {
      try {
        const blob = this.base64ToBlob(base64)
        const compressedBlob = await this.compressImage(blob)
        // 如果压缩后还是同一个对象（未压缩），直接返回原 base64
        if (compressedBlob === blob) {
          return base64
        }
        return await this.blobToBase64(compressedBlob)
      } catch (err) {
        console.log("base64图片压缩失败：" + err.message)
        return base64
      }
    },
    /**
     * 将 Blob 转为 base64
     * @param {Blob} blob - Blob 对象
     * @returns {Promise<string>} base64 格式图片
     */
    blobToBase64(blob) {
      return new Promise(resolve => {
        const reader = new FileReader()
        reader.onload = e => {
          resolve(e.target.result)
        }
        reader.readAsDataURL(blob)
      })
    },
    getLocalImgData(localId) {
      return new Promise(resolve => {
        wx.getLocalImgData({
          localId,
          success: res => {
            let localData = res.localData
            if (localData.indexOf("data:image") != 0) {
              localData = "data:image/jpeg;base64," + localData
            }
            localData = localData.replace(/\r|\n/g, "").replace("data:image/jpg", "data:image/jpeg")
            resolve(localData)
          },
          fail: res => {
            console.log("error:", res)
            resolve("")
          },
        })
      })
    },
    handleCancel() {
      this.isShow = false
      this.options.fail && this.options.fail()
    },
  },
}
</script>

<style lang="scss" scoped>
.picker-dialog {
  position: fixed;
  bottom: 0;
  left: 50%;
  width: 100%;
  z-index: 100;
  background: #ffffff;
  border-radius: 8px 8px 0 0;
  overflow: hidden;
  transform: translate3d(-50%, 100%, 0);
  transition: transform 0.3s ease-out;
  &.in {
    transform: translate3d(-50%, 0, 0);
    transition: transform 0.3s ease-in-out;
  }
  &__header {
    padding: 20px 0 16px;
    text-align: center;
  }
  &__title {
    font-size: 14px;
  }
  &__body {
    max-height: 50vh;
    -webkit-overflow-scrolling: touch;
  }
}

@media (min-width: 886px) {
  .picker-dialog {
    max-width: 618px;
  }
}

.bill-bottom-btns {
  display: flex;
  align-items: center;
  padding: 8px 16px 26px;
  background: #fff;
  .bill-bottom-btn {
    flex: 1;
  }
}

.bill-bottom-btn {
  width: 100%;
  height: 40px;
  line-height: 40px;
  text-align: center;
  border: 0 none;
  font-size: 16px;
  color: #fff;
  background: $bg_blue;
  border-radius: 22px;
  &--disabled {
    background: #ddd;
  }
  &--default {
    background: #ebeef5;
    color: #606266;
  }
  &--plain {
    background: #fff;
    border: 1px solid #3aa0ff;
    color: #3aa0ff;
  }
}

.slot-btns {
  padding: 20px 16px 8px;
  .slot-btn {
    background: #ffffff;
    box-shadow: 0 1px 16px 0 rgba(0, 0, 0, 0.08);
    border-radius: 12px;
    height: 50px;
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 16px;
    color: #333333;
    font-weight: 500;
    & + .slot-btn {
      margin-top: 10px;
    }
  }
}
</style>
