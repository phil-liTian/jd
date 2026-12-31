<template>
  <div class="dataUpload pg_hd">
    <div class="inner">
      <div class="sitem">
        <div class="stit">需上传资料要求</div>
        <div class="scon">
          <p>{{ content }}</p>
        </div>
      </div>

      <!--申请说明-->
      <div class="sitem">
        <div class="explaincon">
          <div class="tit">申请说明</div>
          <van-field v-model="Acontent" rows="3" autosize type="textarea" maxlength="100" show-word-limit placeholder="请输入申请内容" :border="false" />
        </div>
      </div>

      <!--文件上传-->
      <div class="sitem">
        <div class="filecontents">
          <div class="tit">
            <span>申请说明</span>
            <em>{{ fileLgh }}/{{ maxLgh }}</em>
          </div>

          <div class="file-item" v-for="(item, index) in fileList" :key="item.ID">
            <img class="img" :src="item.fileIcon" />
            <span class="con">{{ item.fileName }}</span>
            <i class="iconfont2 icon2-trash del" @click="fileDel(index)"></i>
          </div>
          <van-uploader class="i-upload" :after-read="afterRead" v-if="fileLgh < maxLgh" :max-size="10 * 1024 * 1024" @oversize="onOversize">
            <div class="upbtn"><i class="iconfont2 icon2-added"></i><span>文件上传</span></div>
          </van-uploader>
        </div>
      </div>
    </div>
    <div class="bottom-btns">
      <button class="bottom-btn font16" @click="submitOrder">
        确定提交
      </button>
    </div>
  </div>
</template>
<script>
import { DataUpload, GetDataUploadInfo } from '@/api/advertisement'
import common_ad from '@/utils/common_ad'
import common from '@/utils/common'

export default {
  name: 'uploadInfo',
  data() {
    return {
      OrderId: '', //订单id
      content: '', //资料上传要求
      Acontent: '', //申请内容
      fileList: [], //上传文件列表 type: 0,txt 1,pdf, 2,excel 3,视频格式 4,音频格式 5,图片格式 6,其他格式
      FileList: [],
      fileLgh: 0,
      maxLgh: 10, //最大上传文件数量
      isFileUploading: false, //是否正在上传文件
    }
  },
  created() {
    this.OrderId = this.$route.query.OrderId
  },
  mounted() {
    this.GetDataUploadInfo()
  },
  methods: {
    //文件上传
    onOversize(file) {
      this.isFileUploading = false
      common_ad.showToast({ title: '文件超出10MB无法上传，请压缩后重新上传' })
    },
    async afterRead(file) {
      if (this.isFileUploading) {
        return
      }
      this.isFileUploading = true
      // 此时可以自行将文件上传至服务器
      let param = new FormData()
      param.append('file', file.file)
      let res = await common_ad.uploadFile(file)
      if (res.m == 1) {
        let item = {
          uploadUrl: res.d,
          fileName: file.file.name,
        }
        let suffix = file.file.name.match(/\.(\S*)/)[1]
        item = this.getFileType(suffix, item)

        this.fileList.push(item)

        this.fileLgh = this.fileList.length
        this.isFileUploading = false
      } else {
        // common_ad.showToast({ title: res.e })
        this.isFileUploading = false
      }
    },
    getFileType(suffix, item) {
      if (suffix.toLowerCase().indexOf('txt') != -1) {
        item.fileType = 0
        item.fileIcon = require('@/assets/advertisement/Image/file-txt.png')
        return item
      } else if (suffix.toLowerCase().indexOf('pdf') != -1) {
        item.fileType = 1
        item.fileIcon = require('@/assets/advertisement/Image/file-pdf.png')
        return item
      } else if (this.isExcel(suffix)) {
        item.fileType = 2
        item.fileIcon = require('@/assets/advertisement/Image/file-excel.png')
        return item
      } else if (this.isVideo(suffix)) {
        item.fileType = 3
        item.fileIcon = require('@/assets/advertisement/Image/file-video.png')
        return item
      } else if (this.isAudio(suffix)) {
        item.fileType = 4
        item.fileIcon = require('@/assets/advertisement/Image/file-audio.png')
        return item
      } else if (this.isImage(suffix)) {
        item.fileType = 5
        item.fileIcon = require('@/assets/advertisement/Image/file-img.png')
        return item
      } else {
        item.fileType = 6
        item.fileIcon = require('@/assets/advertisement/Image/file-other.png')
        return item
      }
    },
    isExcel(suffix) {
      return ['xls', 'xlsx', 'xlsm'].indexOf(suffix.toLowerCase()) !== -1
    },
    isImage(suffix) {
      return ['png', 'jpg', 'jpeg', 'bmp', 'gif'].indexOf(suffix.toLowerCase()) !== -1
    },
    isAudio(suffix) {
      return ['mp3', 'wav', 'wma', 'm4a', 'flac', 'aac'].indexOf(suffix.toLowerCase()) !== -1
    },
    isVideo(suffix) {
      return ['mp4', 'mpg', 'avi', 'mov', 'mpeg', 'mov'].indexOf(suffix.toLowerCase()) !== -1
    },
    fileDel(index) {
      this.fileList.splice(index, 1)
      this.fileLgh = this.fileList.length
    },

    //获取上传资料要求
    async GetDataUploadInfo() {
      let param = {
        OrderId: this.OrderId,
      }
      let res = await GetDataUploadInfo(param)
      this.content = res.d
    },
    //确认提交
    async submitOrder() {
      if (common.isNullOrEmpty(this.Acontent) || this.fileList.length == 0) {
        common_ad.showToast({ title: '尚未完成信息填写，请填写完成后提交' })
      } else {
        this.fileList.forEach(item => {
          this.FileList.push({
            Name: item.fileName,
            Url: item.uploadUrl,
            Type: item.fileType,
          })
        })
        let postData = {
          DateDesc: this.Acontent, //申请内容
          Files: this.FileList, //附件
          OrderId: this.OrderId, //订单id
        }
        let res = await DataUpload(postData)
        if (res?.m == 1) {
          this.$router.push({
            path: '/m/advertisement/order/payresult',
            query: { id: this.id, ContractTel: res.d.ContractTel, payResultType: 1 },
          })
        } else {
          this.$router.push({
            path: '/m/advertisement/order/payresult',
            query: { id: this.id, ContractTel: res.d.ContractTel, payResultType: 2, failReason: res.e },
          })
        }
      }
    },
  },
}
</script>
<style lang="scss" scoped>
@import '~@/assets/advertisement/css/variables';
.dataUpload {
  padding-bottom: 60px;
  .inner {
    position: relative;
    z-index: 1;
    padding: 20px 16px 0;
    margin-top: -60px;
    .sitem {
      box-shadow: 0px 0px 10px 0px rgba(204, 204, 204, 0.3);
      border-radius: 8px;
      background: #fff;
      margin-bottom: 10px;
      padding: 0 10px;
      .stit {
        display: flex;
        align-items: center;
        justify-content: space-between;
        padding: 17px 0 12px;
        border-bottom: 1px #f4f4f4 solid;
        font-size: 14px;
        color: $color_333;
        font-weight: $font-weight-medium;
      }
      .scon {
        font-size: 14px;
        color: $color_999;
        line-height: 28px;
        padding: 10px 0;
      }
      .explaincon {
        padding: 18px 0;
        font-size: 14px;
        .tit {
          color: $color_666;
          margin-bottom: 6px;
        }
      }
      .filecontents {
        padding: 18px 0;
        .tit {
          color: $color_666;
          margin-bottom: 6px;
          display: flex;
          font-size: 14px;
          em {
            color: rgba(0, 0, 0, 0.25);
            margin-left: 5px;
          }
        }

        .upbtn {
          width: 100%;
          line-height: 36px;
          border: 1px #ccc solid;
          border-radius: 50px;
          text-align: center;
          margin-top: 8px;
          i {
            margin-right: 5px;
            color: $color_333;
          }
          span {
            font-weight: $font-weight-bold;
          }
        }
      }
    }
  }
}

.file-item {
  background: rgba(0, 0, 0, 0.05);
  border-radius: 4px;
  padding: 10px;
  position: relative;
  margin-bottom: 8px;
  display: flex;
  .img {
    width: 15px;
    height: 15px;
  }
  .con {
    font-size: 12px;
    color: #999;
    font-weight: 600;
    width: 80%;
    margin-left: 10px;
    align-self: center;
    display: inline-block;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
  }
  .del {
    position: absolute;
    right: 10px;
    font-size: 14px;
    color: #909399;
  }
}
::v-deep .i-upload {
  width: 100%;
  .van-uploader__input-wrapper {
    width: 100%;
  }
}
::v-deep .van-cell {
  padding: 0;
}
</style>
