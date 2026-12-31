<template>
  <div v-if="needPre">
    <el-image
      v-if="imgUrl"
      :src="formatImgUrl(imgUrl, ShowSty.width || width, ShowSty.height || height)"
      :style="{
        '--width': (ShowSty.width || width) + 'px',
        '--height': (ShowSty.height || height) + 'px'
      }"
      :preview-src-list="prewSrc"
      :z-index="9999999999"
    >
    </el-image>
  </div>
  <div v-else>
    <div v-if="!batch">
      <div style="position: relative">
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
            :accept="accpectStr"
          >
            <img
              v-if="imgUrl"
              :src="formatImgUrl(imgUrl, ShowSty.width || width, ShowSty.height || height)"
              :style="{
                '--width': (ShowSty.width || width) + 'px',
                '--height': (ShowSty.height || height) + 'px'
              }"
            />
            <div
              :style="{
                width: (ShowSty.width || width) + 'px',
                height: (ShowSty.height || height) + 'px'
              }"
              class="icon-uploader-placeholder"
              v-else
            >
              <i
                :style="{ '--fontsize': Iconfontsize + 'px' }"
                class="el-icon-plus icon-uploader-icon"
              ></i>
            </div>
          </el-upload>
        </div>
      </div>

      <!--      <el-alert-->
      <!--        v-if="check && !imgUrl"-->
      <!--        class="tip"-->
      <!--        :title="checkTip || `请上传${width}px*${height}px的图片`"-->
      <!--        type="error"-->
      <!--        :closable="false"-->
      <!--      ></el-alert>-->
    </div>
    <div v-else>
      <batchUpload
        :height="height"
        :width="width"
        :Iconfontsize="Iconfontsize"
        :ShowSty="{
          width: ShowSty.width,
          height: ShowSty.height
        }"
        :fKey="fKey"
        v-model="value"
      >
      </batchUpload>
    </div>
  </div>
</template>

<script>
import { formatImgUrl, uploadSuccess } from "@/utils";
import batchUpload from "./batchUpload";
export default {
  components: {
    batchUpload
  },
  name: "custom-upload",
  data() {
    return {};
  },
  props: {
    preSize: {
      type: Object
    },
    needPre: {
      type: Boolean,
      default: false
    },
    PreviewSrcList: {
      type: Array,
      default: null
    },
    batch: {
      type: Boolean,
      default: false
    },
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
    minWidth: {
      type: Number,
      default: 0
    },
    minHeight: {
      type: Number,
      default: 0
    },
    ratio: {
      // 宽高比
      type: Number,
      default: 0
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
    },
    check: {
      type: Boolean,
      default: true
    },
    checkTip: {
      type: String,
      default: ""
    },
    accpectStr: {
      type: String,
      default: ""
    }
  },
  computed: {
    imgUrl() {
      return this.value[this.fKey];
    },
    prewSrc() {
      let temp = [];
      if (this.PreviewSrcList) {
        this.PreviewSrcList.forEach(element => {
          if (this.preSize) {
            temp.push(formatImgUrl(element, this.preSize.width, this.preSize.height));
          } else {
            temp.push(
              formatImgUrl(
                element,
                this.ShowSty.width || this.width,
                this.ShowSty.height || this.height
              )
            );
          }
        });
      }
      return temp;
    }
  },
  watch: {},
  methods: {
    async handleiconSuccess(obj, row) {
      console.info(obj);
      try {
        var opts = {};
        if (this.check) {
          opts = {
            width: this.width,
            height: this.height,
            minWidth: this.minWidth,
            minHeight: this.minHeight,
            ratio: this.ratio
          };
        }
        let res = await uploadSuccess(obj, opts);
        this.value[this.fKey] = res.path;
        this.$emit("img-change", obj);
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
  cursor: pointer
  float: right
  position: absolute
  width: 10px
  height: 10px
  left: var(--width)
  top: -8px
  &:hover
    color: red

.icon-uploader-placeholder
  display: flex
  justify-content: center
  align-items: center
.icon-uploader-icon
  font-size: var(--fontsize)
  color: #8c939d
img
  width: var(--width)
  height: var(--height)
</style>>
