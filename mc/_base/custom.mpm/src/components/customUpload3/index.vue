<template>
    <div>
      <div style="position: relative">
        <div
          :v-bind:value="value"
          :style="{
            '--width': width + 'px',
            '--height': height + 'px'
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
              :src="formatImgUrl(imgUrl)"
              style="object-fit: contain;"
            />
            <div
              :style="{
                width:  width + 'px',
                height:  height + 'px',
                'line-height':  height+ 'px'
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
            :style="{ '--width':  width - 14 + 'px' }"
            @click="delimg"
          ></i>
        </div>
      </div>
    </div>
</template>

<script>
import { formatImgUrl, uploadSuccess } from "@/utils";
export default {
  name: "custom-upload",
  data() {
    return {
      
    };
  },
  props: {
    PreviewSrcList: {
      type: Array,
      default: null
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
    customOnload: {
      type: Function,
      default: null
    },
    disabled: {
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
    async handleiconSuccess(obj, row) {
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
        this.value[this.fKey] = res.path;
        this.$emit("change", res.path);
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
    }
  },
  mounted: function() {}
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
  height: var(--height)</style
>>
