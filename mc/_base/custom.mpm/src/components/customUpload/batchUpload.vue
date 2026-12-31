<template>
  <div>
    <div class="upbatch" :style="{ '--width': (ShowSty.width || width) + 'px' }">
      <el-carousel
        ref="ccarousel"
        :autoplay="false"
        arrow="always"
        @change="carouselChange"
        :height="`${ShowSty.height + (showtip?40:0)}px`"
      >
        <el-carousel-item :name="`carouselItem${index}`" v-for="(item, index) in value[fKey]" :key="index">
          <span
            @click="delimg(index)"
            :style="{ '--width': (ShowSty.width || width) - 14 + 'px' }"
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
                  return handleiconSuccess(obj, item, index);
                }
              "
            >
              <img
                v-if="item"
                :src="formatImgUrl(item, ShowSty.width || width, ShowSty.height || height)"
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
          <el-alert
            v-show="showtip"
            @close="showtip=false"
            class="tip"
            :title="`请上传${width}px*${height}px的图片`"
            type="error"
          ></el-alert>
        </el-carousel-item>
      </el-carousel>
    </div>

    <el-button @click="addpic">添加图片</el-button>
  </div>
</template>

<script>
import { formatImgUrl, uploadSuccess } from "@/utils";
export default {
  name: "custom-upload",
  data() {
    return {
      showtip: false
    };
  },
  props: {
    value: {
      type: Object,
      default: null
    },
    fKey: {
      type: String,
      require: true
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
  computed: {},
  watch: {},
  methods: {
    async handleiconSuccess(obj, row, index) {
      try {
        let res = await uploadSuccess(obj, {
          width: this.width,
          height: this.height
        });
        this.value[this.fKey].splice(index, 1, res.path);
        this.showtip=false
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    delimg(index) {
      this.value[this.fKey].splice(index, 1);
    },
    addpic() {
       let that=this
      this.value[this.fKey].push("");
      setTimeout(() => {
          that.$refs.ccarousel.setActiveItem(this.value[this.fKey].length-1)          
      }, 100);
      this.showtip=true;
    },
    carouselChange(v1) {
      if (this.value[this.fKey][v1]) {
        this.showtip = false;
      }else{
          this.showtip=true;
      }
    }
  },
  mounted: function () {}
};
</script>
<style scoped lang="sass" >
.upbatch
    width: var(--width)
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

