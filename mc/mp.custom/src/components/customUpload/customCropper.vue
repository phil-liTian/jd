<template>
  <div>
    <div class="image-container" v-if="localSrc" :style="{
      'width': (ShowSty.width || width) + 'px',
      'height': (ShowSty.height || height) + 'px'
    }">
      <img class="image" :src="localSrc" alt="" />
      <i @click="submitQrCodePicture('')" class="el-icon-delete delimg"></i>
    </div>
    <mcCropper v-else :options="localOptions" @submit="submitQrCodePicture" />
    <div class="el-upload__tip">{{ checkTip || '请上传' + width + 'px*' + height + 'px的图片' }}</div>
  </div>
</template>

<script>
import { mcCropper } from "mc_cropper_v2";
import { formatImgUrl } from "@/utils";
export default {
  components: {
    mcCropper
  },
  name: "custom-cropper",
  data() {
    return {
    };
  },
  computed: {
    localOptions() {
      return {
        autoCropHeight: this.height,
        autoCropWidth: this.width,
        fixedNumber: [1, this.height / this.width],
        ...this.options,
      }
    },
    localSrc() {
      const { value, fKey, } = this
      const src = value[fKey]
      return src ? formatImgUrl(src,this.width,this.height) : ''
    }
  },
  props: {
    ShowSty: {
      type: Object,
      default: () => {
        return {
          width: null,
          height: null
        };
      }
    },
    checkTip: {
      type: String,
      default: ""
    },
    width: {
      type: Number,
      default: null
    },
    height: {
      type: Number,
      default: null
    },
    fKey: {
      type: String
    },
    value: {
      type: Object
    },
    disabled: {
      type: Boolean
    },
    options: {
      type: Object,
      default() {
        return {}
      }
    }
  },
  methods: {
    submitQrCodePicture(e) {
      if (e.code !== 1 && e) {
        this.$message.error(e.message);
      }
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', e)
      const path = e ? 'sp_mall/' + e.filePath : ''
      this.$emit('input', {
        ...this.value,
        [this.fKey]: path
      })
    },
  },
  mounted: function () {

  }
};
</script>
<style scoped lang="scss">
.delimg {
  cursor: pointer;
  position: absolute;
  right: 0;
  top: 0;
  background: #fff;
  opacity: .6;
  font-size: 16px;
}

.image-container {
  position: relative;
  border: 1px solid #ccc;

  .image {
    width: 100%;
    height: 100%;
  }
}

.el-upload__tip {
  color: #f56c6c;
  font-size: 12px;
  margin-top: 7px;
}
</style>
