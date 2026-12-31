<template>
  <el-dialog
    title="提示"
    :visible.sync="dialogVisible"
    :width="`${2 * width + 40}px`"
    :before-close="handleClose"
  >
    <div :style="`width:${width}px;height:${height + 15}px`">
      <div>
        <video id="videoCamera" :width="width" :height="height" autoplay></video>
        <canvas style="display: none" id="canvasCamera" :width="width" :height="height"></canvas>
      </div>
      <div v-if="imgSrc" :style="`position: relative;left: ${width + 10}px;top: -${height + 5}px;`">
        <img :src="imgSrc" alt="" />
      </div>
    </div>
    <span slot="footer" class="dialog-footer">
      <!-- <el-select @change="changeSel" v-model="selectedCamera" placeholder="切换摄像头">
        <el-option v-for="item in videoList" :key="item.id" :label="item.label" :value="item.id">
        </el-option>
      </el-select> -->
      <el-button @click="setImage">拍照</el-button>
      <el-button @click="upload">上传</el-button>
    </span>
  </el-dialog>
</template>
<script>
import { uploadSuccess } from "@/utils";
export default {
  name: "CameraUpload",
  data() {
    return {
      dialogVisible: false,
      imgSrc: "",
      thisCancas: null,
      thisContext: null,
      thisVideo: null,
      videoList: [],
      selectedCamera: ""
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
    ArrayKey: {
      type: Array,
      require: false
    },
    width: {
      type: Number,
      default: 50
    },
    height: {
      type: Number,
      default: 50
    }
  },
  computed: {},
  methods: {
    changeSel(val) {
      alert(val)
      const videoConstraints = {};
      if (val === "") {
        videoConstraints.facingMode = "environment";
      } else {
        videoConstraints.deviceId = { exact: val };
      }
      var constraints = {
        video: videoConstraints,
        audio: false,
        video: { width: this.width, height: this.height, transform: "scaleX(-1)" }
      };
      this.getCompetence(constraints);
    },

    /*
     *@author wf_Huang
     *@Time 2019/6/5 0005 17:35
     *@function  调用权限
     *****************************************/
    getCompetence(constraints) {
      var _this = this;
      this.thisCancas = document.getElementById("canvasCamera");
      this.thisContext = this.thisCancas.getContext("2d");
      this.thisVideo = document.getElementById("videoCamera");
      // 旧版本浏览器可能根本不支持mediaDevices，我们首先设置一个空对象
      if (navigator.mediaDevices === undefined) {
        navigator.mediaDevices = {};
      }
      // 一些浏览器实现了部分mediaDevices，我们不能只分配一个对象
      // 使用getUserMedia，因为它会覆盖现有的属性。
      // 这里，如果缺少getUserMedia属性，就添加它。
      if (navigator.mediaDevices.getUserMedia === undefined) {
        navigator.mediaDevices.getUserMedia = function (constraints) {
          // 首先获取现存的getUserMedia(如果存在)
          var getUserMedia =
            navigator.webkitGetUserMedia || navigator.mozGetUserMedia || navigator.getUserMedia;
          // 有些浏览器不支持，会返回错误信息
          // 保持接口一致
          if (!getUserMedia) {
            return Promise.reject(new Error("getUserMedia is not implemented in this browser"));
          }
          // 否则，使用Promise将调用包装到旧的navigator.getUserMedia
          return new Promise(function (resolve, reject) {
            getUserMedia.call(navigator, constraints, resolve, reject);
          });
        };
      }
      if (!constraints) {
        constraints = {
          audio: false,
          video: { width: this.width, height: this.height, transform: "scaleX(-1)" }
        };
      }
      navigator.mediaDevices
        .getUserMedia(constraints)
        .then(function (stream) {
          // 旧的浏览器可能没有srcObject
          if (_this.thisVideo && "srcObject" in _this.thisVideo) {
            _this.thisVideo.srcObject = stream;
          } else {
            // 避免在新的浏览器中使用它，因为它正在被弃用。
            _this.thisVideo.src = window.URL.createObjectURL(stream);
          }
          _this.thisVideo.onloadedmetadata = function (e) {
            _this.thisVideo.play();
          };
        })
        .catch(err => {
          console.log(err);
        });
        this.videoList=[]
      navigator.mediaDevices
        .enumerateDevices()
        .then(devices => {
          devices.forEach(device => {
            if (device.kind == "videoinput") {
              this.videoList.push({ label: device.label, id: device.deviceId });
            }
          });
          if (this.videoList.length > 0) {
            this.selectedCamera = this.videoList[0].id;
          }
        })
        .catch(err => {
          this.$Message.error(err.name + ": " + err.message);
        });
    },
    /*
     *@author wf_Huang
     *@Time 2019/6/5 0005 17:32
     *@function  绘制图片
     *****************************************/
    setImage() {
      var _this = this;
      // 点击，canvas画图
      _this.thisContext.drawImage(_this.thisVideo, 0, 0, _this.width, _this.height);
      // 获取图片base64链接
      var image = _this.thisCancas.toDataURL("image/png");
      _this.imgSrc = image;
      _this.$emit("refreshDataList", _this.imgSrc);
      setTimeout(() => {
        _this.getCompetence();
      }, 50);
    },
    /*
     *@author wf_Huang
     *@Time 2019/6/5 0005 17:44
     *@function  base64转文件
     *****************************************/
    dataURLtoFile(dataurl, filename) {
      var arr = dataurl.split(",");
      var mime = arr[0].match(/:(.*?);/)[1];
      var bstr = atob(arr[1]);
      var n = bstr.length;
      var u8arr = new Uint8Array(n);
      while (n--) {
        u8arr[n] = bstr.charCodeAt(n);
      }
      return new File([u8arr], filename, { type: mime });
    },
    /*
     *@author wf_Huang
     *@Time 2019/6/10 0010 3:41
     *@function  关闭摄像头
     *****************************************/
    stopNavigator() {
      this.thisVideo.srcObject.getTracks()[0].stop();
    },
    async upload() {
      try {
        let obj = {
          file: this.dataURLtoFile(this.imgSrc, "tempfile.png")
        };
        let res = await uploadSuccess(obj, {});
        this.value[this.fKey] = res.path;
        if (this.value[this.ArrayKey]) {
          this.value[this.ArrayKey].push(res.path);
        }
        this.handleClose();
        return true;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
    },
    open() {
      this.dialogVisible = true;
      setTimeout(() => {
        this.getCompetence();
      }, 100);
    },
    handleClose() {
      this.stopNavigator();
      this.dialogVisible = false;
    }
  },
  mounted() {
    // this.getCompetence();
  },
  beforeDestroy() {
    this.stopNavigator();
  }
};
</script>
<style lang="scss" scoped>
.camera_outer {
  position: relative;
  overflow: hidden;
  background-size: 100%;

  video,
  canvas,
  .tx_img {
    -moz-transform: scaleX(-1);
    -webkit-transform: scaleX(-1);
    -o-transform: scaleX(-1);
    transform: scaleX(-1);
  }
}
.btn_camera {
  position: absolute;
  bottom: 4px;
  left: 0;
  right: 0;
  height: 50px;
  background-color: rgba(0, 0, 0, 0.3);
  line-height: 50px;
  text-align: center;
  color: #ffffff;
}

.bg_r_img {
  position: absolute;
  bottom: 0;
  left: 0;
  right: 0;
  top: 0;
}

.img_bg_camera {
  position: absolute;
  bottom: 0;
  left: 0;
  right: 0;
  top: 0;
  img {
    width: 540px;
    height: 800px;
  }

  .img_btn_camera {
    position: absolute;
    bottom: 0;
    left: 0;
    right: 0;
    height: 50px;
    line-height: 50px;
    text-align: center;
    background-color: rgba(0, 0, 0, 0.3);
    color: #ffffff;
    .loding_img {
      width: 50px;
      height: 50px;
    }
  }
}
</style>