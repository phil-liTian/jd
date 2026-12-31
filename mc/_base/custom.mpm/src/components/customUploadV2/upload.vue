<template>
    <div>
        <div style="position: relative">
            <el-upload :v-bind:value="value" :style="{
              '--width': (ShowSty.width || width) + 'px',
              '--height': (ShowSty.height || height) + 'px'
            }" class="logo-uploader con icon-uploader" action="#" :show-file-list="false" :http-request="
              obj => {
                return handleiconSuccess(obj, imgUrl);
              }
            " :accept="accpectStr">
                <div v-if="imgUrl">
                    <span @click.stop="delimg" v-if="showClose"
                        :style="{ '--width': (ShowSty.width || width) - 11 + 'px' }" class="delimg">X</span>
                    <img alt="" :src="formatImgUrl(imgUrl, ShowSty.width || width, ShowSty.height || height)" :style="{
                      '--width': (ShowSty.width || width) + 'px',
                      '--height': (ShowSty.height || height) + 'px'
                    }" />
                </div>
                <div :style="{
                  width: (ShowSty.width || width) + 'px',
                  height: (ShowSty.height || height) + 'px',
                  'line-height': (ShowSty.width || width) + 'px'
                }" class="con" v-else>
                    <em :style="{ '--fontsize': Iconfontsize + 'px' }" class="el-icon-plus icon-uploader-icon"></em>
                </div>
            </el-upload>
        </div>
        <el-alert v-if="check && !imgUrl&&width>0&&height>0" class="tip"
            :title="checkTip || `请上传${width}px*${height}px的${accpectStr === null ? '' : accpectStr}图片`" type="error"
            :closable="false">
        </el-alert>
    </div>
</template>
<script>
import { formatImgUrl, uploadSuccess } from "@/utils";
export default {
    name: "upload",
    data() {
        return {
            imgUrl: null
        };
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
            default: 0
        },
        height: {
            type: Number,
            default: 0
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
            default: null
        },
        showClose: {
            type: Boolean,
            default: true
        }
    },
    watch: {
        value: {
            handler(value) {
                console.info(value)
                this.value[this.fKey] = value?.path;
                this.imgUrl = value?.path
            },
            immediate: true
        }
    },
    created() {
    },
    methods: {
        async handleiconSuccess(obj, row) {
            try {
                let opts = {};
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
                this.imgUrl = this.value[this.fKey]
                this.$emit("img-change", obj, this.value[this.fKey]);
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
            this.imgUrl = this.value[this.fKey]
            this.$emit("img-change", null, this.value[this.fKey]);
        },
        initval() {
            this.imgUrl = this.value[this.fKey]
        }
    }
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

.icon-uploader-icon
  font-size: var(--fontsize)
  color: #8c939d
img
  width: var(--width)
  height: var(--height)
  margin-top: 11px
</style>>
