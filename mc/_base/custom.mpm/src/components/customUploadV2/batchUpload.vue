<template>
  <div>
    <div v-if="mode=='carousel'">
      <div class="upbatch" :style="{ '--width': (ShowSty.width || width) + 'px' }">
        <el-carousel ref="ccarousel" indicator-position="none" :autoplay="false" arrow="hover" @change="carouselChange"
          :height="`${ShowSty.height }px`">
          <el-carousel-item :name="`carouselItem${index}`" v-for="(item, index) in imgs" :key="index">
            <upload @img-change="imgchange" v-model="item.data" fKey="path" :width="width" :height="height"
              :minWidth="minWidth" :minHeight="minHeight" :ratio="ratio" :Iconfontsize="Iconfontsize" :ShowSty="ShowSty"
              :check="false">
            </upload>
          </el-carousel-item>
        </el-carousel>
      </div>
    </div>
    <div v-else-if="mode=='viewlist'">
      <div class="Item" v-for="(item, index) in imgs" :key="index">
        <upload @img-change="imgchange" :ref="`upload_${index}`" v-model="item.data" fKey="path" :width="width"
          :height="height" :minWidth="minWidth" :minHeight="minHeight" :ratio="ratio" :Iconfontsize="Iconfontsize"
          :ShowSty="ShowSty" :check="false">
        </upload>
      </div>
    </div>

  </div>
</template>

<script>
import upload from "./upload";
export default {
  name: "BatchUpload",
  components: {
    upload
  },
  data() {
    return {
      imgs: [
        { data: { path: null } }
      ]
    };
  },
  props: {
    mode: {
      type: String,
      default: "carousel"
    },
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
    bathCount: {
      type: Number,
      default: null
    }
  },
  methods: {
    addpic(type) {
      if (this.bathCount) {
        if (this.imgs.length >= this.bathCount) {
          return
        }
      }
      if (type == 'del' && this.value[this.fKey].length < this.imgs.length) {
        return
      }
      this.imgs.push({ data: { path: null } })
      let that = this
      if (that.mode == 'carousel') {
        setTimeout(() => {
          that.$refs.ccarousel.setActiveItem(that.imgs.length + 1)
        }, 100);
      }
    },
    carouselChange(v1) {
    },
    imgchange(val, path) {
      if (val) {
        this.value[this.fKey].push(path)
        this.addpic('add')
      } else {
        for (let index in this.imgs) {
          if (this.imgs[index].data.path == null) {
            this.imgs.splice(index, 1)
            this.value[this.fKey].splice(index, 1)
            break
          }
        }
        this.addpic('del')
        this.$forceUpdate()
      }
      this.$emit("img-change", val, path)
    }
  },
  mounted() {
    let that = this;
    if (this.value[this.fKey] && this.value[this.fKey].length > 0) {
      that.imgs = this.value[this.fKey]?.map(n => ({
        data: {
          path: n
        }
      }))    
      this.addpic('add')
    }
  }
};
</script>
<style scoped lang="sass" >
.upbatch
    width: var(--width)
.Item
    float: left
    margin-left:3px
</style>>

