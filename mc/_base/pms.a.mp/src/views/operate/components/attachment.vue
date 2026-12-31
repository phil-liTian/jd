<template>
  <el-dialog :title="'附件管理'" :visible.sync="visible" width="35%" :before-close="dilagHide">
    <el-form
      ref="attachform"
      :model="attachform"
      :rules="rules"
      label-width="150px"
      size="large"
      @submit.native.prevent
    >
      <el-form-item label="合同" prop="contractFileList" v-if="attachform.prodOrderId">
        <el-upload
          action="#"
          multiple
          :file-list="attachform.contractFileList"
          :limit="10"
          :on-exceed="showLimitInfo"
          :on-change="
            (file, fileList) => {
              customHandle(file, fileList, 1);
            }
          "
          :on-remove="
            (file, fileList) => {
              removeHandle(file, fileList, 1);
            }
          "
        >
          <el-button size="small" type="primary">点击上传</el-button>
          <el-tooltip style="margin-left: 30px" effect="dark" placement="right">
            <div slot="content">请按提示上传附件，最多上传10个文件</div>
            <i class="el-icon-question"></i>
          </el-tooltip>
        </el-upload>
      </el-form-item>
      <!-- <el-form-item label="上线确认单" prop="onlineFileList" v-if="mallOnlineTime">
        <el-upload
          action="#"
          multiple
          :file-list="attachform.onlineFileList"
          :limit="10"
          :on-exceed="showLimitInfo"
          :on-change="
            (file, fileList) => {
              customHandle(file, fileList, 2);
            }
          "
          :on-remove="
            (file, fileList) => {
              removeHandle(file, fileList, 2);
            }
          "
        >
          <el-button size="small" type="primary">点击上传</el-button>
          <el-tooltip style="margin-left: 30px" effect="dark" placement="right">
            <div slot="content">请按提示上传附件，最多上传10个文件</div>
            <i class="el-icon-question"></i>
          </el-tooltip>
        </el-upload>
      </el-form-item>
      <el-form-item label="终验确认单" prop="checkFileList" v-if="mallCheckTime">
        <el-upload
          action="#"
          multiple
          :file-list="attachform.checkFileList"
          :limit="10"
          :on-exceed="showLimitInfo"
          :on-change="
            (file, fileList) => {
              customHandle(file, fileList, 3);
            }
          "
          :on-remove="
            (file, fileList) => {
              removeHandle(file, fileList, 3);
            }
          "
        >
          <el-button size="small" type="primary">点击上传</el-button>
          <el-tooltip style="margin-left: 30px" effect="dark" placement="right">
            <div slot="content">请按提示上传附件，最多上传10个文件</div>
            <i class="el-icon-question"></i>
          </el-tooltip>
        </el-upload>
      </el-form-item> -->
      <el-form-item label="已上传附件下载" v-if="uploadedFileList.length">
        <div>
          <p
            v-for="item in uploadedFileList"
            :key="item.id"
            @click="downHandle(item)"
            class="download-btn"
          >
            {{ item.name }}
          </p>
        </div>
      </el-form-item>
    </el-form>
    <div slot="footer" class="dialog-footer">
      <el-button @click="dilagHide">取消</el-button>
      <el-button type="primary" @click="save">确认</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { attachManage, getAttachmentList } from "@/api/operate";
import { uploadImg } from "@/utils/img";
import { DownLoad } from "@/api/upload";
export default {
  props: {},
  data() {
    return {
      visible: false,
      mallOnlineTime: null,
      mallCheckTime: null,
      attachform: {
        id: null,
        prodOrderId: null,
        mallId: null,
        contractFileList: [],
        onlineFileList: [],
        checkFileList: []
      },
      rules: {},
      uploadedFileList: []
    };
  },
  mounted() {},
  methods: {
    onOpen(row) {
      this.visible = true;
      this.attachform.id = row.id;
      this.attachform.mallId = row.mallId;
      this.mallOnlineTime = row.mallOnlineTime;
      this.mallCheckTime = row.mallCheckTime;
      this.getUploadFileList();
    },
    async getUploadFileList() {
      var req = {
        id: this.attachform.id,
        mallId: this.attachform.mallId
      };
      let res = await getAttachmentList(req);
      let result = res.d.data || {};
      this.attachform.contractFileList = result.contractFileList;
      this.attachform.onlineFileList = result.onlineFileList;
      this.attachform.checkFileList = result.checkFileList;
      this.attachform.prodOrderId = result.prodOrderId;

      if (result.contractFileList) {
        this.uploadedFileList = this.uploadedFileList.concat(result.contractFileList);
      }
      if (result.onlineFileList) {
        this.uploadedFileList = this.uploadedFileList.concat(result.onlineFileList);
      }
      if (result.checkFileList) {
        this.uploadedFileList = this.uploadedFileList.concat(result.checkFileList);
      }
    },
    save() {
      this.$refs.attachform.validate(async val => {
        if (!val) {
          return;
        }

        let res = await attachManage(this.attachform);
        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.$message.success("保存成功");
          this.dilagHide();
        } else {
          this.$message.error(msg);
        }
      });
    },
    dilagHide() {
      this.visible = false;
      this.attachform = this.$options.data().attachform;
      this.uploadedFileList = [];
    },
    customHandle(data, fileList, index) {
      if (data.status == "ready") return;
      uploadImg(data.raw).then(res => {
        if (res.err) {
          this.$message({
            type: "error",
            message: "不支持的文件类型!"
          });
          return;
        }

        if (index == 1) {
          let file = {
            name: res.fileName + "." + res.fileType,
            url: res.fullPath,
            refId: this.attachform.prodOrderId,
            bizType: 1,
            mallId: this.attachform.mallId
          };
          this.attachform.contractFileList.push(file);
        } else if (index == 2) {
          let file = {
            name: res.fileName + "." + res.fileType,
            url: res.fullPath,
            refId: this.attachform.id,
            bizType: 2,
            mallId: this.attachform.mallId
          };
          this.attachform.onlineFileList.push(file);
        } else if (index == 3) {
          let file = {
            name: res.fileName + "." + res.fileType,
            url: res.fullPath,
            refId: this.attachform.id,
            bizType: 3,
            mallId: this.attachform.mallId
          };
          this.attachform.checkFileList.push(file);
        }
      });
    },
    removeHandle(file, fileList, index) {
      if (index == 1) {
        let index = this.attachform.contractFileList.findIndex(function (item) {
          return item.name == file.name;
        });
        this.attachform.contractFileList.splice(index, 1);
      } else if (index == 2) {
        let index = this.attachform.onlineFileList.findIndex(function (item) {
          return item.name == file.name;
        });
        this.attachform.onlineFileList.splice(index, 1);
      } else if (index == 3) {
        let index = this.attachform.checkFileList.findIndex(function (item) {
          return item.name == file.name;
        });
        this.attachform.checkFileList.splice(index, 1);
      }
    },
    downHandle({ url, name }) {
      DownLoad({
        url: url,
        params: { AuthType: 3 },
        responseType: "blob"
      }).then(res => {
        let url = window.URL.createObjectURL(new Blob([res.data]));
        let link = document.createElement("a");
        link.style.display = "none";
        link.href = url;
        link.download = name;
        document.body.appendChild(link);
        link.click();
      });
    },
    showLimitInfo(files, fileList) {
      this.$message.error("上传文件数量不能超过十个！");
    }
  }
};
</script>
<style lang="scss" scoped>
.download-btn {
  color: #409eff;
  cursor: pointer;
  &:hover {
    text-decoration: underline;
  }
}
</style>