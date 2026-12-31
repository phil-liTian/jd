<template>
  <div>
    <div>
      <span
        v-if="imgUrl"
        @click="delimg"
        :style="{ '--width': (ShowSty.width || width) - 11 + 'px' }"
        class="delimg"
        >X</span
      >
      <div
        :v-bind:value="value"
        :style="{
          '--width': (ShowSty.width || width) + 'px',
          '--height': (ShowSty.height || height) + 'px'
        }"
        class="logo-uploader con"
      >
        <el-upload
          class="icon-uploader"
          action="#"
          :show-file-list="false"
          :http-request="
            obj => {
              return handleiconSuccess(obj, imgUrl);
            }
          "
        >
          <img
            v-if="imgUrl"
            :src="formatImgUrl(imgUrl, ShowSty.width || width, ShowSty.height || height)"
            :style="{
              '--width': (ShowSty.width || width) + 'px',
              '--height': (ShowSty.height || height) + 'px'
            }"
          />
          <i
            v-else
            :style="{ '--fontsize': Iconfontsize + 'px' }"
            class="el-icon-plus icon-uploader-icon"
          ></i>
        </el-upload>
      </div>
    </div>

    <el-alert
      v-if="!imgUrl"
      class="tip"
      :title="`请上传${width}px*${height}px的图片`"
      type="error"
    ></el-alert>
  </div>
</template>

<script>
import { formatImgUrl, uploadSuccess } from "@/utils";
export default {
  name: "custom-upload",
  data() {
    return {};
  },
  props: {
    value: {
      type: Object,
      default: null
    },
    fKey: {
      type: String,
      default: "Icon"
    },
    width: {
      type: Number,
      default: 50
    },
    height: {
      type: Number,
      default: 50
    },
    Iconfontsize: {
      type: Number,
      default: 28
    },
    ShowSty: {
      type: Object,
      default: () => {
        return {
          width: null,
          height: null
        };
      }
    }
  },
  computed: {
    imgUrl() {
      return this.value[this.fKey];
    }
  },
  watch: {},
  methods: {
    async handleiconSuccess(obj, row) {
      try {
        let res = await uploadSuccess(obj, {
          width: this.width,
          height: this.height
        });
        this.value[this.fKey] = res.path;
        return true;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    delimg() {
      this.value[this.fKey] = null;
    }
  },
  mounted: function () {}
};
</script>
<style scoped lang="sass" >
.con
  width: var(--width)
  height: var(--height)
  border: 1px dashed #d9d9d9
  display: flex
  justify-content: center
  align-items: center
  &:hover
    border-color: #409eff
  .icon-uploader
    line-height: 0px
.tip
  line-height: 0px
  width: 80%
  margin-top: 5px
.delimg
  float: right
  position: absolute
  width: 10px
  height: 10px
  left: var(--width)
  top: -8px
  &:hover
    color: red

.icon-uploader-icon
  font-size: var(--fontsize)
  color: #8c939d
img
  width: var(--width)
  height: var(--height)
</style>>
