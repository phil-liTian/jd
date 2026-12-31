<template>
<div>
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
  <div v-else-if="multiple">
    <el-upload
      class="upload-demo"
      style="width: fit-content;"
      action="#"
      :disabled="disabled"
      :file-list="fileList"
      :show-file-list="false"
      list-type="picture"
      :http-request="
        obj => {
          return handleiconSuccess(obj, imgUrl, true);
        }
      "
    >
      <el-button size="small" type="primary">点击上传</el-button>
      <template #tip>
        <div class="imgs-lay" v-if="fileList.length">
          <div class="img-item" v-for="(item, i) in fileList" :key="i">
            <img v-if="imgUrl" :src="formatImgUrl(item.url)" style="width:100px;height: 100px;" />
            <i
              class="el-icon-delete delimg"
              style="width: 14px; right: 0;"
              @click="delImgItem(i)"
            ></i>
          </div>
        </div>
      </template>
    </el-upload>
  </div>
  <div v-else-if="multiplev2">
    <el-upload
      style="width: fit-content;"
      action="#"
      :disabled="disabled"
      :file-list="fileList"
      list-type="picture-card"
      :http-request="
        obj => {
          return handleiconSuccess(obj, imgUrl, true);
        }
      "
    >
      <i slot="default" class="el-icon-plus"></i>
      <div slot="file" slot-scope="{ file }" style="width:100%;height:100%;">
        <img v-if="file.url" class="el-upload-list__item-thumbnail" :src="formatImgUrl(file.url)" />
        <span class="el-upload-list__item-actions">
          <span class="el-upload-list__item-preview" @click="handlePictureCardPreview(file)">
            <i class="el-icon-zoom-in"></i>
          </span>
          <span v-if="!disabled" class="el-upload-list__item-delete" @click="handleRemove(file)">
            <i class="el-icon-delete"></i>
          </span>
        </span>
      </div>
    </el-upload>
    
  </div>
  <div v-else>
    <div v-if="!batch">
      <div style="position: relative">
        <!-- <span
          v-if="imgUrl"
          @click="delimg"
          :style="{ '--width': (ShowSty.width || width) - 11 + 'px' }"
          class="delimg"
          >X</span
        > -->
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
            :disabled="disabled"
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
            <div
              :style="{
                width: (ShowSty.width || width) + 'px',
                height: (ShowSty.height || height) + 'px',
                'line-height': (ShowSty.height || height) + 'px'
              }"
              v-else
            >
              <i
                :style="{ '--fontsize': Iconfontsize + 'px' }"
                class="el-icon-plus icon-uploader-icon"
              ></i>
            </div>
          </el-upload>
          <i
            class="el-icon-delete delimg"
            v-if="imgUrl"
            :style="{ '--width': (ShowSty.width || width) - 14 + 'px' }"
            @click="delimg"
          ></i>
        </div>
      </div>

      <el-alert
        v-if="check && !imgUrl && showCheckTip"
        class="tip"
        :style="{ width: tipwidth }"
        :title="checkTip || `请上传${width}px*${height}px的${type === null ? '' : type}图片`"
        type="error"
        :closable="false"
      >
      </el-alert>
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
  <el-dialog :visible.sync="dialogImgVisible">
      <img style="width:100%;" :src="dialogImageUrl" alt="" />
    </el-dialog></div>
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
    return {
      fileList: [],
      dialogImageUrl: '',
      dialogImgVisible: false,
    };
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
      default: null
    },
    height: {
      type: Number,
      default: null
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
    type: {
      type: String,
      default: null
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
    customOnload: {
      type: Function,
      default: null
    },
    tipwidth: {
      type: String | Number,
      default: "20%"
    },
    showCheckTip: {
      type: Boolean,
      default: true
    },
    disabled: {
      type: Boolean,
      default: false
    },
    multiple: {
      type: Boolean,
      default: false
    },
    multiplev2: {
      type: Boolean,
      default: false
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
    async handleiconSuccess(obj, row, isList) {
      try {
        var opts = {};
        if (this.check) {
          opts = {
            width: this.width,
            height: this.height,
            minWidth: this.minWidth,
            minHeight: this.minHeight,
            ratio: this.ratio,
            type: this.type
          };
        }

        opts.customOnload = this.customOnload;
        let res = await uploadSuccess(obj, opts);
        isList ? this.value[this.fKey].push(res.path) : (this.value[this.fKey] = res.path);
        if (isList) {
          this.fileList.push({
            name: "name",
            url: res.path
          });
        }

        this.$emit("change", res.path);
        console.log(this.fileList);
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
      this.$emit("change", null);
    },
    delImgItem(index) {
      this.value[this.fKey].splice(index, 1);
      this.fileList.splice(index, 1);
      console.log(this.value[this.fKey]);
      console.log(this.fileList);
    },
    handlePictureCardPreview(file) {
        console.log(this.formatImgUrl(file.url))
        this.dialogImageUrl = this.formatImgUrl(file.url);
        this.dialogImgVisible = true;
      },
  },
  mounted: function() {
    if ((this.multiple || this.multiplev2) && this.value[this.fKey].length) {
      this.value[this.fKey].forEach((ele, index) => {
        this.fileList.push({
          name: "name",
          url: ele
        });
      });
    }
  }
};
</script>
<style scoped lang="sass">
.con
  width: var(--width)
  height: var(--height)
  border: 1px dashed #d9d9d9
  display: flex
  justify-content: center
  align-items: center
  position: relative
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
  position: absolute
  left: var(--width)
  top: 0px
  background: #fff
  opacity: 0.6
  &:hover
    color: red

.icon-uploader-icon
  font-size: var(--fontsize)
  color: #8c939d
  line-height: inherit
img
  width: var(--width)
  height: var(--height)
.imgs-lay
  display: flex
  width: 750px
  flex-wrap: wrap
.img-item
  position: relative
  margin-top: 20px
  margin-right: 20px</style>
