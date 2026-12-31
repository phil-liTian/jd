<template>
  <div class="upload-list">
    <div class="upload-item" v-for="(item, index) in itemList" :key="index">
      <img @click="imgPreview(index, itemList)" class="img" :src="item" alt />
      <div @click.stop v-if="!disabled && !(index === displayIndex)" class="del-pic-btn" @click="delImg(index)"></div>
      <div class="remark-tip" v-if="displayIndex === index">
        <div class="name">{{ displayText }}</div>
      </div>
    </div>
    <div class="upload-item" @click="chooseImg" v-if="itemList.length < maxLength">
      <div class="upload-tip">
        <span class="iconfont icon-camera"></span>
        <div class="name" v-if="itemList.length">{{ itemList.length }}/{{ maxLength }}</div>
        <div class="name" v-else>添加照片</div>
      </div>
    </div>
    <!-- 相机 -->
    <custom-camera ref="cameraRef"></custom-camera>
  </div>
</template>

<script>
import customCamera from "./custom-camera.vue"
import common from "@/utils/common"
import { ImagePreview } from "vant"

export default {
  components: {
    customCamera,
  },
  props: {
    isMutiImg: {
      type: Boolean,
      default: false,
    },
    disabled: {
      type: Boolean,
      default: false,
    },
    maxLength: {
      type: [Number, String],
      default: 5,
    },
    initImg: {
      type: Array,
      default: () => [],
    },
    mutiImg: {
      type: Array,
      default: () => [],
    },
    size: {
      type: [Number, String],
      default: 2,
    },
    //仅用来展示
    onlyDisplay: {
      type: Boolean,
      default: false,
    },
    displayIndex: {
      type: Number,
      defautl: -1,
    },
    displayText: {
      type: String,
      default: "",
    },
    useFullPath: {
      type: Boolean,
      default: false,
    },
  },
  computed: {
    itemList() {
      const arr = this.imgList.map(item => common.formatImgUrl(item, undefined, undefined, 1, 100, "_raw"))
      return arr
    },
  },
  watch: {
    initImg: {
      immediate: true,
      handler(val) {
        this.imgList = val
      },
    },
    mutiImg: {
      imediate: true,
      handler(val) {
        this.mutiImgList = val
      },
    },
  },
  data() {
    return {
      imgList: [],
      mutiImgList: [],
    }
  },
  methods: {
    async chooseImg() {
      if (this.disabled) return
      this.$refs.cameraRef.init({
        success: async res => {
          common.showLoading({
            title: "上传中",
            mask: true,
          })
          const base64Url = res.url
          try {
            const { fullPath, filePath } = await this.uploadBase64({
              data: base64Url,
            })
            if (this.onlyDisplay) {
              this.$emit("upload", {
                fullPath,
                realImgUrl: `sp_mall/${filePath}`,
              })
            } else {
              this.uploadWxPicture({
                fullPath,
                realImgUrl: `sp_mall/${filePath}`,
              })
            }
          } catch (e) {}
          if (!this.isMutiImg) {
            common.hideLoading()
          }
        },
        fail: () => {
          common.hideLoading()
        },
      })
    },
    delImg(i) {
      if (this.onlyDisplay) {
        this.$emit("delete", { idx: i })
      } else {
        this.deletePicture(i)
      }
    },
    async uploadWxPicture(imgObj) {
      this.imgList.push(this.useFullPath ? imgObj.fullPath : imgObj.realImgUrl)
      this.$emit("getUploadImg", this.imgList)
    },
    deletePicture(i) {
      this.imgList.splice(i, 1)
      this.$emit("getUploadImg", this.imgList)
    },
    imgPreview(index, imgList) {
      ImagePreview({
        images: imgList,
        startPosition: index,
      })
    },
  },
}
</script>

<style lang="scss" scoped>
.upload-list {
  margin-top: 10px;
  .upload-item {
    position: relative;
    display: inline-block;
    overflow: hidden;
    width: 70px;
    height: 70px;
    margin-right: 10px;
    margin-bottom: 10px;
    vertical-align: top;
    border: 1px dashed #ddd;
    border-radius: 4px;
    background: rgba(64, 158, 255, 0.1);
    .upload-tip {
      position: absolute;
      top: 50%;
      left: 50%;
      text-align: center;
      transform: translate(-50%, -50%);
      .icon-camera {
        color: #999;
        font-size: 23px;
      }
      .name {
        font-size: 12px;
        color: #999;
        white-space: nowrap;
      }
    }
    .remark-tip {
      position: absolute;
      left: 0;
      bottom: 0;
      width: 100%;
      background: rgba(#000, 0.3);
      .name {
        padding: 5px 0;
        font-size: 12px;
        color: #fff;
        text-align: center;
        white-space: nowrap;
      }
    }
    .img {
      position: absolute;
      top: 0;
      left: 0;
      right: 0;
      bottom: 0;
      max-width: 100%;
      max-height: 100%;
      margin: auto;
    }
  }
  .del-pic-btn {
    position: absolute;
    top: 0;
    right: 0;
    width: 15px;
    height: 15px;
    background: rgba(#fff, 0.59);
    z-index: 2;
    &::before,
    &::after {
      content: "";
      position: absolute;
      height: 15px;
      width: 1px;
      top: 1px;
      right: 6px;
      background: #999;
    }
    &::before {
      transform: rotate(45deg);
    }
    &::after {
      transform: rotate(-45deg);
    }
  }
}
</style>
