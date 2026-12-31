<template>
  <div>
    <!-- 多图片上传列表 -->
    <el-upload
      v-if="multiple"
      class="avatar-list"
      action="#"
      list-type="picture-card"
      accept="image/*"
      :auto-upload="false"
      :on-preview="handlePreview"
      :on-remove="handleRemove"
      :on-change="handleCrop"
      :file-list="uploadList"
      :http-request="upload"
    >
      <i slot="default" class="el-icon-plus"></i>
    </el-upload>

    <!-- 单图片上传列表 -->
    <el-upload
      v-else
      class="avatar-uploader"
      action="'string'"
      list-type="picture"
      accept="image/*"
      :auto-upload="false"
      :show-file-list="false"
      :on-change="handleCropSingle"
      :http-request="upload"
    >
      <img
        v-if="imageUrl"
        :src="imageUrl"
        class="avatar"
        ref="singleImg"
        @mouseenter="mouseEnter"
        @mouseleave="mouseLeave"
        :style="{ width: width + 'px', height: height + 'px' }"
      />
      <i
        v-else
        class="el-icon-plus avatar-uploader-icon"
        :style="{
          width: width + 'px',
          height: height + 'px',
          'line-height': height + 'px',
          'font-size': height / 6 + 'px',
        }"
      ></i>
      <div
        id="uploadIcon"
        v-if="imageUrl"
        ref="reupload"
        @mouseenter="mouseEnter"
        @mouseleave="mouseLeave"
        :style="{ width: '100%' }"
      >
        <i
          class="el-icon-zoom-in"
          @click.stop="handlePreviewSingle"
          :style="{
            color: '#2E2E2E',
            fontSize: '25px',
            display: 'inline-block',
            paddingRight: '15px',
          }"
        ></i>
        <i
          class="el-icon-upload"
          :style="{
            color: '#2E2E2E',
            fontSize: '25px',
            display: 'inline-block',
          }"
        ></i>
      </div>
      <div
        class="reupload"
        ref="uploading"
        :style="{
          width: reuploadWidth + 'px',
          height: reuploadWidth + 'px',
          'line-height': reuploadWidth + 'px',
          'font-size': reuploadWidth / 5 + 'px',
        }"
      >
        上传中..
      </div>
      <div
        class="reupload"
        ref="failUpload"
        :style="{
          width: reuploadWidth + 'px',
          height: reuploadWidth + 'px',
          'line-height': reuploadWidth + 'px',
          'font-size': reuploadWidth / 5 + 'px',
        }"
      >
        上传失败
      </div>
    </el-upload>

    <!-- 多图片预览弹窗 -->
    <el-dialog :visible.sync="dialogVisible" :append-to-body="true">
      <img width="100%" :src="dialogImageUrl" alt />
    </el-dialog>

    <!-- 剪裁组件弹窗 -->
    <el-dialog
      :visible.sync="cropperModel"
      width="790px"
      :before-close="beforeClose"
      :append-to-body="true"
    >
      <!-- width="1600px" -->
      <Cropper
        ref="vueCropper"
        @upload="upload"
        :img-file="file"
        :fixedNumber="fixedNumber"
        :outputType="outputType"
        :autoCropWidth="autoCropWidth"
        :autoCropHeight="autoCropHeight"
      ></Cropper>
    </el-dialog>
  </div>
</template>
<script>
import Cropper from "./components/cropper";
import { UpLoad } from "@/api/upload";

export default {
  name: "uploader",
  props: {
    multiple: {
      // 多图开关
      type: Boolean,
      default: false,
    },
    initUrl: {
      //初始图片链接 单图:String - 多图:Array['','']
      default: "",
    },
    maxSize: {
      //图片大小限制，5M
      type: Number,
      default: 5,
    },
    fixedNumber: {
      // 剪裁框比例设置
      // 750*375 / 750*432 / 750*750 => [2,1], [2,1.152], [1,1]
      default: function () {
        return [1, 1];
      },
    },
    width: {
      // 单图剪裁框宽度
      type: Number,
      default: 148,
    },
    height: {
      // 单图剪裁框高度
      type: Number,
      default: 148,
    },
    autoCropWidth: {
      type: Number,
      default: 0,
    },
    autoCropHeight: {
      type: Number,
      default: 0,
    },
    disabled: {
      //是否禁用
      type: Boolean,
      default: false,
    },
  },
  components: {
    Cropper,
  },
  data() {
    return {
      file: "", // 当前被选择的图片文件
      imageUrl: "", // 单图情况框内图片链接
      dialogImageUrl: "", // 多图情况弹窗内图片链接
      uploadList: [], // 上传图片列表
      reupload: true, // 控制"重新上传"开关
      dialogVisible: false, // 展示弹窗开关
      cropperModel: false, // 剪裁组件弹窗开关
      reuploadWidth: this.height * 0.7, // 动态改变”重新上传“大小
      outputType: "",
    };
  },
  updated() {
    if (this.$refs.vueCropper) {
      this.$refs.vueCropper.Update();
    }
  },
  watch: {
    initUrl: function (val) {
      console.log("initUrl", val);
      // 监听传入初始化图片
      if (val) {
        if (typeof this.initUrl === "string") {
          this.imageUrl = val;
        } else {
          this.uploadList = this.formatImgArr(val);
        }
      } else {
        this.imageUrl = "";
      }
    },
  },
  mounted() {
    if (typeof this.initUrl === "string") {
      this.imageUrl = this.initUrl;
    } else {
      this.uploadList = this.formatImgArr(this.initUrl);
    }
  },
  methods: {
    //上传之前验证
    beforeUpload(file) {
      const isImage = file.raw.type.includes("image");
      const isLtXM = file.size / (1024 * 1024) < this.maxSize;
      let type,
        target,
        isImgsuffix = true;
      if (isImage) {
        type = file.raw.type.split("/")[1];
        target = type.toUpperCase();
        if (
          target != "JPEG" &&
          target != "JPG" &&
          target != "PNG" &&
          target != "GIF"
        ) {
          isImgsuffix = false;
        }
      }
      if (!isImage || !isImgsuffix) {
        this.$message.error("上传图片类型必须为图片！");
        return false;
      }
      if (!isLtXM) {
        this.$message.error(`上传图片大小不能超过 ${this.maxSize}M!`);
        return false;
      }
      //设置图片类型，默认为jpg
      if (target == "PNG") {
        this.outputType = "png";
      } else if (target == "GIF") {
        this.outputType = "gif";
      }
      return true;
    },

    handleCrop(file, fileList) {
      // 弹出剪裁框，将当前文件设置为文件
      fileList.pop();
      this.uploadList = fileList;
      if (this.beforeUpload(file)) {
        this.cropperModel = true;
        this.file = file;
      }
    },

    /** **************************** multiple多图情况 **************************************/
    handlePreview(file) {
      // 点击进行图片展示
      this.dialogImageUrl = file.url;
      this.dialogVisible = true;
    },
    handleRemove(file, fileList) {
      // 删除图片后更新图片文件列表并通知父级变化
      this.uploadList = fileList;
      this.emitData(this.uploadList);
    },
    /************************************************************************************/

    /** **************************** single单图情况 **************************************/
    handleCropSingle(file, fileList) {
      if (this.beforeUpload(file)) {
        this.cropperModel = true;
        this.file = file;
      }
    },
    handlePreviewSingle(file) {
      // 点击进行图片展示
      this.dialogImageUrl = this.imageUrl;
      this.dialogVisible = true;
    },
    mouseEnter() {
      // 鼠标划入显示“重新上传”
      this.$refs.reupload.style.display = "block";
      if (this.$refs.failUpload.style.display === "block") {
        this.$refs.failUpload.style.display = "none";
      }
      this.$refs.singleImg.style.opacity = "0.6";
    },
    mouseLeave() {
      // 鼠标划出隐藏“重新上传”
      this.$refs.reupload.style.display = "none";
      this.$refs.singleImg.style.opacity = "1";
    },
    /************************************************************************************/

    async upload(data) {
      // 自定义upload事件
      if (!this.multiple) {
        // 如果单图，则显示正在上传
        this.$refs.uploading.style.display = "block";
      }
      let blob = this.dataURItoBlob(data);
      let formData = new FormData();
      formData.append("file", blob, this.file.name);
      this.uploadImg(formData);
    },
    async uploadImg(data) {
      let result = await UpLoad(data);

      if (!this.multiple) {
        // 上传完成后隐藏正在上传
        this.$refs.uploading.style.display = "none";
      }
      console.log(result, "result");
      if (result.m == 1) {
        let imgUrl = result.d;
        console.log(this.multiple);
        if (this.multiple) {
          this.uploadList.push({
            url: imgUrl,
            uid: imgUrl.slice(-12),
          });
          this.emitData(this.uploadList);
        } else {
          console.log("imgUrl", imgUrl);
          this.imageUrl = imgUrl;
          this.emitData(imgUrl);
        }
      } else {
        if (!this.multiple) {
          this.$refs.failUpload.style.display = "block";
        }
      }

      this.$refs.vueCropper.isDisabled = false;
      this.cropperModel = false;
    },
    formatImgArr(arr) {
      const result =
        arr &&
        arr.map((item, index) => {
          if (typeof item === "string") {
            return {
              url: item,
              uid: `index${index}`,
            };
          } else {
            return item.url;
          }
        });
      return result || [];
    },
    beforeClose() {
      this.cropperModel = false;
    },
    // 压缩图片
    // compress(img) {
    //   let canvas = document.createElement('canvas')
    //   let ctx = canvas.getContext('2d')
    //   // let initSize = img.src.length;
    //   let width = img.width
    //   let height = img.height
    //   canvas.width = width
    //   canvas.height = height
    //   // 铺底色
    //   ctx.fillStyle = '#fff'
    //   ctx.fillRect(0, 0, canvas.width, canvas.height)
    //   ctx.drawImage(img, 0, 0, width, height)
    //   // 进行压缩
    //   let ndata = canvas.toDataURL('image/jpeg', 0.8)
    //   return ndata
    // },
    // base64转成bolb对象
    dataURItoBlob(base64Data) {
      let byteString;
      if (base64Data.split(",")[0].indexOf("base64") >= 0) {
        byteString = atob(base64Data.split(",")[1]);
      } else {
        byteString = unescape(base64Data.split(",")[1]);
      }
      let mimeString = base64Data.split(",")[0].split(":")[1].split(";")[0];
      let ia = new Uint8Array(byteString.length);
      for (let i = 0; i < byteString.length; i++) {
        ia[i] = byteString.charCodeAt(i);
      }
      return new Blob([ia], { type: mimeString });
    },
    emitData(data) {
      let arr = [];
      if (this.multiple) {
        data.forEach((item) => {
          arr.push(item.url);
        });
        this.$emit("imgupload", arr);
      } else {
        // arr.push(data)
        this.$emit("imgupload", data);
      }
    },
  },
};
</script>

<style lang="scss" scoped>
.avatar-uploader {
  /deep/ .el-upload {
    border: 1px dashed #d9d9d9;
    border-radius: 6px;
    cursor: pointer;
    position: relative;
    overflow: hidden;
    &:hover {
      border-color: #409eff;
    }
  }
  .avatar {
    vertical-align: middle;
  }
}

// .avatar-list {
//   /deep/ .el-upload--picture-card {
//     width: auto;
//     height: auto;
//     line-height: initial;
//   }
//   .el-icon-plus{
//     vertical-align: top;
//   }
//   /deep/ .el-upload-list__item{
//     width: auto;
//     height: auto;
//     img{
//       vertical-align: top;
//     }
//   }
// }

.reupload {
  border-radius: 50%;
  position: absolute;
  color: #fff;
  background-color: #000000;
  opacity: 0.6;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  display: none;
}
#uploadIcon {
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  display: none;
}
</style>
