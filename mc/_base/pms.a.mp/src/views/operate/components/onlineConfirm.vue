<template>
  <el-dialog :title="'上线确认'" :visible="visible" width="40%" :before-close="dilagHide">
    <el-form ref="form" :model="form" :rules="rules" label-width="150px" size="large">
      <el-form-item label="上线时间" prop="mallOnlineTime">
        <el-date-picker
          v-model="form.mallOnlineTime"
          type="date"
          value-format="yyyy-MM-dd"
        ></el-date-picker>
      </el-form-item>
      <el-form-item prop="fileList" label="上线确认单">
        <el-upload
          action="#"
          multiple
          :file-list="form.fileList"
          :on-change="changeHandle"
          :on-remove="removeHandle"
          :limit="10"
          :on-exceed="showLimitInfo"
        >
          <el-button size="small" type="primary">点击上传</el-button>
          <el-tooltip style="margin-left: 30px" effect="dark" placement="right">
            <div slot="content">请按提示上传附件，最多上传10个文件</div>
            <i class="el-icon-question"></i>
          </el-tooltip>
        </el-upload>
      </el-form-item>
    </el-form>
    <div slot="footer" class="dialog-footer">
      <el-button style="margin-right: 50px" @click="dilagHide">取消</el-button>
      <el-button style="margin-right: 180px" type="primary" @click="save">确认</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { updateMallOnline, getAttachmentList } from "@/api/operate";
import { uploadImg } from "@/utils/img";
export default {
  props: {
    visible: {
      type: Boolean,
      default: true
    }
  },
  data() {
    return {
      lastQuery: null,
      form: {
        id: null,
        mallId: null,
        mallOnlineTime: null,
        fileList: []
      },
      rules: {
        mallOnlineTime: [{ required: true, message: "请选择上线时间", trigger: "blur" }],
        fileList: [{ required: true, message: "请上传上线确认单", trigger: "blur" }]
      }
    };
  },
  mounted() {},
  methods: {
    onOpen(row, lastQuery) {
      this.form.id = row.id;
      this.form.mallId = row.mallId;
      this.form.mallOnlineTime = row.mallOnlineTime;
      this.lastQuery = lastQuery;
      this.getUploadFileList();
    },
    async getUploadFileList() {
      var req = {
        id: this.form.id
      };
      let res = await getAttachmentList(req);
      let result = res.d.data || {};
      this.form.fileList = result.onlineFileList;
    },
    save() {
      this.$refs.form.validate(async val => {
        if (!val) {
          return;
        }

        if (this.form.mallOnlineTime && this.form.mallOnlineTime.length <= 10) {
          this.form.mallOnlineTime += " 00:00:00";
        }

        updateMallOnline(this.form).then(res => {
          if (res.m == 1 && res.d.bizCode == 1) {
            this.$message({
              message: "成功！",
              type: "success"
            });
            this.$parent.getList(this.lastQuery);
            this.dilagHide();
          } else {
            this.$message.error("确认失败！");
          }
        });
      });
    },
    dilagHide() {
      this.form = this.$options.data().form;
      this.$emit("update:visible", false);
    },
    async changeHandle(data, fileList) {
      if (data.status == "ready") return;
      await uploadImg(data.raw).then(res => {
        if (res.err) {
          this.$message({
            type: "error",
            message: "不支持的文件类型!"
          });
          return;
        }
        let file = {
          name: res.fileName + "." + res.fileType,
          url: res.fullPath,
          refId: this.form.id,
          bizType: 2,
          refName: "上线确认单"
        };
        this.form.fileList.push(file);
      });
    },
    removeHandle(file) {
      let index = this.form.fileList.findIndex(function (item) {
        return item.name == file.name;
      });
      this.form.fileList.splice(index, 1);
    },

    showLimitInfo(files, fileList) {
      this.$message.error("上传文件数量不能超过十个！");
    }
  }
};
</script>
