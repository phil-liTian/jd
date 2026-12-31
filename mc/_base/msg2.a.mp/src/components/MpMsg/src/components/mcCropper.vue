<template>
  <div class="upload-demo">
    <mc-cropper class="vue_cropper" :options="cropperOptions" @submit="cropperSubmit" />
    <el-button size="small" type="primary" plain>上传文件</el-button>
    <div class="keywords-tip wd-430">{{ tip }}</div>
    <ul class="el-upload-list el-upload-list--text">
      <li :tabindex="index" class="el-upload-list__item is-success" v-for="(item, index) in list">
        <a class="el-upload-list__item-name">
          <i class="el-icon-document"></i>
          {{ item.name }}
        </a>
        <label class="el-upload-list__item-status-label">
          <i class="el-icon-upload-success el-icon-circle-check"></i>
        </label>
        <i class="el-icon-close" @click="removeFile"></i>
      </li>
    </ul>
  </div>
</template>

<script>
import { mcCropper } from "mc_cropper_v2"

export default {
  props: ['index', 'list', 'tip'],
  components: {
    mcCropper,
  },
  data () {
    return {
      cropperOptions: {
        uploadUrl: `${process.env.VUE_APP_upload}UpLoad/UpLoadBase64`,
        imgTypesLimit: ['png', 'jpeg', 'jpg', 'gif'],
        maxSize: 10,
        autoCrop: true,
        autoCropWidth: 750,
        autoCropHeight: 500,
        fixed: false,
        fixedNumber: [750, 500],
        centerBox: false,
        infoTrue: false,
        canScale: true,
      }
    }
  },
  methods: {
    cropperSubmit (res) {
      const { fileName, fileType, filePath, fullPath } = res
      this.$emit('cropperSubmit', {
        name: `${fileName}.${fileType}`,
        src: fullPath,
        _src: filePath,
        index: this.index
      })
    },
    removeFile () {
      this.$emit('cropperRemove', this.index)
    }
  },
}
</script>

<style lang="scss">
.upload-demo {
  position: relative;
}

.vue_cropper {
  width: 82px;
  height: 34px;
  top: -1px;
  left: -1px;
  position: absolute;
  z-index: 1;
  opacity: 0;
  overflow: hidden;
  cursor: pointer;
}

.vue-cropper {
  width: 960px !important;
  height: 650px !important;
}

.el-dialog.cropper-dialog {
  max-height: 800px !important;
  width: 1000px !important;
}

.cropper-preview {
  display: none;
}
</style>