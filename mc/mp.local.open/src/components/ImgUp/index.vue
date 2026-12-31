<template>
  <div>
    <el-upload
      action="#"
      class="avatar-uploader"
      list-type="picture-card"
      accept="image/*"
      :show-file-list="false"
      :on-preview="handlePreview"
      :on-remove="handleRemove"
      :file-list="uploadList"
      :before-upload="beforeUpload"
      :http-request="handleAvatarSuccess"
      :on-change="onchange"
    >
      <i class="el-icon-plus"></i>
    </el-upload>
    <!-- 多图片预览弹窗 -->
    <el-dialog :visible.sync="dialogVisible" :append-to-body="true">
      <img width="100%" :src="dialogImageUrl" alt />
    </el-dialog>
  </div>
</template>
<script>
import { UpLoad } from "@/api/upload";
import { formatImgUrl, uploadSuccess, uploadImg, parseFilePath, uploadFile } from "@/utils";
import config from "@/utils/config";
export default {
  name: "imgup",
  props: {
    width: {
      type: Number,
      default: 750
    },
    height: {
      type: Number,
      default: 750
    },
    initUrl: {
      //初始图片链接 单图:String - 多图:Array['','']
      default: ""
    }
  },
  data() {
    return {
      form: {
        name: "",
        region: "beijing",
        img: "",
        txt: "<p>hello world!!</p>"
      },
      file: "", // 当前被选择的图片文件
      imageUrl: "", // 单图情况框内图片链接
      dialogImageUrl: "", // 多图情况弹窗内图片链接
      dialogVisible: false, // 展示弹窗开关
      uploadList: [], // 上传图片列表
      uploadListCopy: []
    };
  },
  watch: {
    initUrl: {
      handler(val, old) {
        // 监听传入初始化图片
        if (val) {
          // if (typeof this.initUrl === 'string') {
          //   this.imageUrl = val
          // } else {
          //   this.uploadList = this.formatImgArr(val)
          // }
          this.uploadListCopy.push(val);
          this.uploadList = this.formatImgArr(_.cloneDeep(this.uploadListCopy));
        }
      }
      // immediate: true,
      // deep: true,
    }
  },
  methods: {
    onSuccess(response, file, fileList) {
      console.log("fileList", fileList);
    },
    handlePreview(file) {
      // 点击进行图片展示
      this.dialogImageUrl = file.url;
      this.dialogVisible = true;
    },
    handleRemove(file, fileList) {
      // 删除图片后更新图片文件列表并通知父级变化
      // this.uploadList = fileList
      // this.emitData(this.uploadList)
    },
    beforeUpload(file) {
      const isJPG = file.type === "image/png" || file.type === "image/jpeg";
      // const isLt2M = file.size / 1024 / 1024 < 2
      if (!isJPG) {
        this.$message.error("请上传图片JPG|PNG");
      }
      // if (!isLt2M) {
      //   this.$message.error('上传icon大小不能超过 2MB!')
      // }
      const isSize = new Promise(function (resolve, reject) {
        let _URL = window.URL || window.webkitURL;
        let img = new Image();
        img.onload = function () {
          let valid = img.width == this.width && img.height == this.height;
          valid ? resolve() : reject();
        };
        img.src = _URL.createObjectURL(file);
      }).then(
        () => {
          return file;
        },
        () => {
          this.$message.error("请上传" + this.width + "x" + this.height + "图片");
          return Promise.reject();
        }
      );
      return isJPG && isSize;
    },

    onchange(file, fileList) {
      if (fileList) {
        this.$emit("imgupload", fileList[0]);
      }
    },
    async handleAvatarSuccess(obj) {
      try {
        let res = await uploadSuccess(obj, { width: this.width, height: this.height });
        this.uploadListCopy.push(res.path);
        return true;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
    },
    formatImgArr(arr) {
      let result = arr.map((item, index) => {
        return {
          url: `${config.pictureUrl}/sp_mall/${item.replace("sp_mall", "").replace(/\//g, "")}`,
          uid: `index${index}`
        };
      });
      return result;
    }
  }
};
</script>

<style lang="scss">
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 178px;
  height: 178px;
  line-height: 178px;
  text-align: center;
}
.avatar {
  width: 178px;
  display: block;
}
</style>