<template>
  <div>
    <div class="cropper-content">
      <!-- 剪裁框 -->
      <div class="cropper">
        <vueCropper
          ref="cropper"
          @imgLoad="imgLoad"
          :img="option.img"
          :outputSize="option.size"
          :info="true"
          :full="option.full"
          :canMove="option.canMove"
          :canMoveBox="option.canMoveBox"
          :original="option.original"
          :autoCrop="option.autoCrop"
          :autoCropWidth="option.autoCropWidth"
          :autoCropHeight="option.autoCropHeight"
          :fixedBox="option.fixedBox"
          :fixed="option.fixed"
          :fixedNumber="option.fixedNumber"
          :outputType="outputType"
          @realTime="realTime"
        ></vueCropper>
        <!-- <vueCropper ref="cropper" :img="option.img" :outputSize="option.size" :outputType="option.outputType"></vueCropper> -->
      </div>
      <!-- 预览框 -->
      <!-- <div
        class="show-preview"
        :style="{'width': '750px', 'height': '750px',  'overflow': 'hidden', 'margin': '0 25px', 'display':'flex', 'align-items' : 'center'}"
      >
        <div :style="previews.div" class="preview">
          <img :src="previews.url" :style="previews.img" />
        </div>
      </div>-->
    </div>
    <div class="footer-btn">
      <!-- 缩放旋转按钮 -->
      <div class="scope-btn">
        <el-button icon="el-icon-zoom-in" @click="changeScale(1)"></el-button>
        <el-button icon="el-icon-zoom-out" @click="changeScale(-1)"></el-button>
        <el-button icon="el-icon-refresh-left" @click="rotateLeft"></el-button>
        <el-button icon="el-icon-refresh-right" @click="rotateRight"></el-button>
        <el-button
          type="primary"
          :disabled="isDisabled"
          icon="el-icon-upload"
          @click="uploadImg('base64')"
        >上传</el-button>

        <div style="padding: 6px 12px;">
          固定比例
          <el-switch
            v-model="option.fixed"
            active-color="#409EFF"
            inactive-color="#ddd"
            @change="changeSwitch"
          ></el-switch>
        </div>
      </div>
      <!-- 确认上传按钮 -->
      <div class="upload-btn">
        <!-- 图片比例 -->
        <template v-if="option.fixed">
          <el-select
            v-model="ratio"
            placeholder="选择比例"
            @change="changeRatio"
            clearable
          >
            <el-option
              v-for="item in ratioList"
              :key="item.value"
              :label="item.label"
              :value="item.value"
            ></el-option>
          </el-select>
        </template>

        <!-- 自定义宽高 -->
        <div class="input-cropsize" v-else>
          宽：
          <el-input v-model="customWidth" size="small" clearable></el-input>高：
          <el-input v-model="customHeight" size="small" clearable></el-input>
          <el-button type="primary" @click="confirm">确认</el-button>
        </div>
        <!-- <el-button type="primary" @click="uploadImg('blob')">上传</el-button> -->
        <!-- <el-button type="primary" :disabled="isDisabled" icon="el-icon-upload" @click="uploadImg('base64')">上传</el-button> -->
      </div>
    </div>
  </div>
</template>

<script>
//参考：https://www.jianshu.com/p/9b4de1c5b9c0
//vue-cropper: https://github.com/xyxiao001/vue-cropper

import { VueCropper } from 'vue-cropper'
export default {
  props: {
    imgFile: {
      type: Object,
      default: {},
    },
    fixedNumber: {
      type: Array,
      default: [],
    },
    outputType: {
      type: String,
      default: 'jpg',
    },
    autoCropWidth: {
      type: Number,
      default: 0,
    },
    autoCropHeight: {
      type: Number,
      default: 0,
    },
  },
  components: { VueCropper },
  data() {
    return {
      previews: {}, // 预览数据
      option: {
        // outputSize: 1, // 裁剪生成图片的质量  (默认:1)
        // full: false, // 是否输出原图比例的截图 选true生成的图片会非常大  (默认:false)
        // outputType: 'png', // 裁剪生成图片的格式  (默认:jpg)
        // canMove: true, // 上传图片是否可以移动  (默认:true)
        // original: false, // 上传图片按照原始比例渲染  (默认:false)
        // canMoveBox: true, // 截图框能否拖动  (默认:true)
        // fixedBox: true, // 固定截图框大小 不允许改变  (默认:false)
        // fixedNumber: [1.5, 1], // 截图框比例  (默认:[1:1])
        // enlarge: 1,
        img: '', // 裁剪图片的地址  (默认：空)
        autoCrop: true, // 是否默认生成截图框  (默认:false)
        autoCropWidth: 0, // 默认生成截图框宽度  (默认:80%)
        autoCropHeight: 0, // 默认生成截图框高度  (默认:80%)
        fixed: true, // 是否开启截图框宽高固定比例  (默认:false)
        fixedNumber: this.fixedNumber,
      },
      isDisabled: false,
      downImg: '#',
      openResize: false,
      customWidth: 0,
      customHeight: 0,
      ratio: '',
      ratioList: [
        {
          label: '1:1',
          value: '1:1',
        },
        {
          label: '3:2',
          value: '3:2',
        },
        {
          label: '16:9',
          value: '16:9',
        },
      ],
    }
  },
  computed: {},
  mounted() {
    this.initData()
  },
  methods: {
    imgLoad() {
      this.initData()
    },
    initData() {
      this.option.autoCropWidth = this.autoCropWidth
      this.option.autoCropHeight = this.autoCropHeight
      this.option.fixed = true
      this.ratio = ''
    },
    confirm() {
      this.option.autoCropWidth = this.customWidth
      this.option.autoCropHeight = this.customHeight
    },
    changeSwitch(e) {
      if (e) {
        this.ratio = ''
      }
    },
    changeRatio(e) {
      if (e !== '') {
        this.option.fixedNumber = e.split(':').map(item => +item)
        this.option.autoCropWidth = this.autoCropWidth * this.option.fixedNumber[0]
        this.option.autoCropHeight = this.autoCropHeight * this.option.fixedNumber[1]
      }
    },
    changeScale(e) {
      // 图片缩放
      num = e || 1
      this.$refs.cropper.changeScale(num)
    },
    rotateLeft() {
      // 向左旋转
      this.$refs.cropper.rotateLeft()
    },
    rotateRight() {
      // 向右旋转
      this.$refs.cropper.rotateRight()
    },
    Update() {
      // this.file = this.imgFile
      this.option.img = this.imgFile.url
    },
    realTime(data) {
      // 实时预览
      this.previews = data
      this.customWidth = this.$refs.cropper.cropW
      this.customHeight = this.$refs.cropper.cropH
    },
    uploadImg(type) {
      // 将剪裁好的图片回传给父组件
      event.preventDefault()
      this.isDisabled = true
      let that = this
      if (type === 'blob') {
        this.$refs.cropper.getCropBlob(data => {
          that.$emit('upload', data)
        })
      } else {
        this.$refs.cropper.getCropData(data => {
          that.$emit('upload', data)
        })
      }
    },
  },
}
</script>
<style lang="scss">
.cropper-content {
  display:         flex;
  display: -webkit-flex;
          justify-content: flex-end;

  -webkit-justify-content: flex-end;
}
.cropper-content .cropper {
  width: 750px;
  height: 750px;
}
.cropper-content .show-preview {
  display:         flex;
  display: -webkit-flex;
          justify-content: center;
          flex: 1;
  overflow: hidden;
  margin-left: 40px;
  background: #ccc;
  border: 1px solid #ccc;

  -webkit-flex: 1;
  -webkit-justify-content: center;
}
.preview {
  overflow: hidden;
  background: #ccc;
  border: 1px solid #ccc;
}
.footer-btn {
  display:         flex;
  display: -webkit-flex;
          justify-content: flex-end;
  margin-top: 30px;

  -webkit-justify-content: flex-end;
}
.footer-btn .scope-btn {
  display:         flex;
  display: -webkit-flex;
          justify-content: space-between;

  -webkit-justify-content: space-between;
}
.footer-btn .upload-btn {
  display:         flex;
  display: -webkit-flex;
          justify-content: flex-start;
          flex: 1;

  -webkit-flex: 1;
  -webkit-justify-content: flex-start;
}
.footer-btn .btn {
  display: inline-block;
          box-sizing: border-box;
  padding: 8px 15px;
  margin: 0;
  color: #fff;
  font-size: 12px;
  font-weight: 500;
  line-height: 1;
  text-align: center;
  white-space: nowrap;
  background-color: #67c23a;
  border-color: #67c23a;
  border-radius: 3px;
  outline: none;
  outline: 0;
          transition: .1s;
  cursor: pointer;

  -webkit-appearance: none;
  -webkit-box-sizing: border-box;
  -webkit-transition: .1s;
}

.upload-btn {
  .el-select {
    display: inline-block;
    max-width: 150px;
  }
}

.input-cropsize {
  .el-input {
    display: inline-block;
    max-width: 80px;
    margin-right: 20px;
  }
}
</style>
