<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ title }}</h1>
      </div>
      <div class="mg-con-box">
        <h3>批量激活</h3>
      </div>
      <div class="mg-main mg-con-box">
        <div class="mg-main-model">
          <div class="model-title">1.下载导入模版</div>
          <div class="model-tips">依据提示信息完善表格内容</div>
          <el-button type="primary" @click="downLoadLink" icon="el-icon-download">下载邀请成员模板</el-button>
        </div>
        <div class="mg-main-model">
          <div class="model-title">2.导入模版</div>
          <div class="model-tips">依据提示信息完善表格内容后上传模板</div>
          <template v-if="true">
            <!-- <el-button type="primary" icon="el-icon-upload2">上传邀请成员模板</el-button> -->
            <div class="upload-main">
              <el-upload class="upload-demo" action="#" ref="upload" show-file-list :on-success="fileUploadSuccess"
                :on-error="fileUploadError" :on-remove="removeFile" :http-request="fileUpload" :limit="1">
                <template v-if="fileStatus != 1 && fileStatus != 4">
                  <div v-if="fileStatus == 2">
                    <div>导入完成，共计{{ fileObj.d.totalCount }}条数据</div>
                  </div>
                  <div v-if="fileStatus == 3">导入失败，失败原因：{{ fileObj.e }} </div>
                </template>
                <el-button v-if="fileStatus == 1" type="primary" icon="el-icon-upload2">上传邀请成员模板</el-button>
              </el-upload>
            </div>
          </template>
        </div>
        <div class="mg-main-model">
          <div class="model-title">3.邀请类型</div>
          <el-radio v-model="sendType" :label="1">短信邀请</el-radio>
          <el-radio v-model="sendType" :label="2">生成邀请链接</el-radio>
          <div class="model-tips mt20">注意：短信邀请将使用短信邀请商户创建并激活账号，请确保项目短信额度足够本次短信邀请。</div>
        </div>
        <div class="mg-main-model-btn">
          <el-button type="primary" @click="submitFormData" :disabled="fileStatus != 2">提 交</el-button>
          <el-button @click="$router.go(-1)">取 消</el-button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import {
  checkMerchantTemplateApi
} from "@/api/account/account";
import axios from 'axios'
import { MessageBox } from "element-ui";
export default {
  data () {
    return {
      sendType: 1,
      title: "批量邀请商户创建账号",
      fileCheckObj: {
        fileName: ''
      },
      fileObj: {},
      fileDataObj: {},
      fileStatus: 1,  // 1 未上传  2 上传成功 3 上传失败 4 上传中
    };
  },
  created () {

  },
  mounted () {

  },
  methods: {
    downLoadLink () {
      window.location.href = '/a/pmsn/商户导入模板.xlsx'
    },
    checkMerchantTemplate () {

    },
    fileUploadSuccess () { },
    fileUploadError () { },
    async fileUpload (fileObj) {
      this.fileDataObj = fileObj.file
      this.fileStatus = 4
      let formData = new FormData();
      formData.append('file', this.fileDataObj);
      try {
        const response = await axios.post('/api/pmsn/account/importInvite/check', formData, {
          headers: {
            'Content-Type': 'multipart/form-data'
          }
        });
        console.log('File uploaded successfully:', response.data);
        let d = response.data
        if (response.data.m == 1) {
          this.fileObj = d
          this.fileStatus = 2
        } else {
          this.fileStatus = 3
          this.fileObj = d
        }
      } catch (error) {
        console.error('Error uploading file:', error);
        this.fileStatus = 3
        this.$message.error('上传失败')
      }
    },
    removeFile () {
      this.fileStatus = 1
      this.fileObj = {}
    },
    async submitFormData () {
      let formData = new FormData();
      formData.append('file', this.fileDataObj);
      formData.append('identityType', this.sendType)
      try {
        const response = await axios.post('/api/pmsn/account/importInvite/active', formData, {
          headers: {
            'Content-Type': 'multipart/form-data'
          }
        });
        console.log('File uploaded successfully:', response.data);
        let d = response.data
        if (response.data.m == 1) {
          this.$message.success('提交成功')
          this.$router.push({
            name: "invitationResult",
            params: d.d
          })
        } else {
          this.$message.error(d.e)
        }
      } catch (error) {
        console.error('Error uploading file:', error);
        this.$message.error('提交失败')
      }
    },
  },
};
</script>

<style lang="scss" scoped>
.mg-main {
  margin-left: 20px;

  .title {
    line-height: 60px;
    padding: 0 20px;
    font-size: 18px;
  }

  width: 100%;
}

.mg-con-box {
  padding: 20px;
}

.mg-main-model {
  margin-bottom: 60px;

  .model-title {
    font-size: 16px;
  }

  .model-tips {
    color: #909399;
  }

  div {
    margin-bottom: 20px;
  }

  .mt20 {
    margin-top: 20px;
  }
}

.mg-main-model-btn {
  width: 100%;
  display: flex;
  align-items: center;
  // justify-content: center;
}

.upload-main {
  width: 400px;
}
</style>
