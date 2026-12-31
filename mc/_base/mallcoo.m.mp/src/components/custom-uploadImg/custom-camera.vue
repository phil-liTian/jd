<template>
  <div>
    <div class="mask" v-if="isShow" @touchmove.stop.prevent></div>
    <div class="picker-dialog" :class="{ in: isShow }" @touchmove.stop.prevent>
      <div class="picker-dialog__body">
        <div class="slot-btns">
          <div class="slot-btn" @click="takePhoto">拍照</div>
          <div class="slot-btn" @click="chooseImage">从相册选取</div>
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
import store from '@/store'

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
      store.dispatch('wx/initWxConfig', { mallId: this.$route.query.mallId })
    }
  },
  methods: {
    handleFileSelect(event) {
      const file = event.target.files[0]
      if (file) {
        const reader = new FileReader()
        reader.onload = e => {
          const base64 = e.target.result
          this.options.success && this.options.success({ url: base64 })
          this.isShow = false
        }
        reader.readAsDataURL(file)
      }
    },
    loadAppUpload() {
      const callbackOk = dataURL => {
        if (dataURL) {
          const base64 = dataURL
          this.options.success && this.options.success({ url: base64 })
          this.isShow = false
        } else {
          this.$toast('选择图片错误')
        }
      }
      const callbackError = () => {
        this.$toast('选择图片错误')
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
          sizeType: ['original', 'compressed'],
          sourceType: ['camera'],
          success: async res => {
            const base64 = await this.getLocalImgData(res.localIds[0])
            this.options.success && this.options.success({ url: base64 })
            this.isShow = false
          },
        })
        return
      }

      // 猫管家APP Android
      if (store.getters.isInsideMcApp_Android) {
        this.openCamera('callbackok', 'callbackerr', '0')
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
          sizeType: ['original', 'compressed'],
          sourceType: ['album'],
          success: async res => {
            const base64 = await this.getLocalImgData(res.localIds[0])
            this.options.success && this.options.success({ url: base64 })
            this.isShow = false
          },
        })
        return
      }

      // 猫管家APP Android
      if (store.getters.isInsideMcApp_Android) {
        this.openAlbum('callbackok', 'callbackerr', '0')
        return
      }

      // 其他环境
      this.$refs.fileAlbum.click()
    },
    getLocalImgData(localId) {
      return new Promise(resolve => {
        wx.getLocalImgData({
          localId,
          success: res => {
            let localData = res.localData
            if (localData.indexOf('data:image') != 0) {
              localData = 'data:image/jpeg;base64,' + localData
            }
            localData = localData.replace(/\r|\n/g, '').replace('data:image/jpg', 'data:image/jpeg')
            resolve(localData)
          },
          fail: res => {
            console.log('error:', res)
            resolve('')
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
