<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{
            this.formData.type == 1
              ? "便民服务全局配置"
              : this.formData.type == 2
              ? "礼品包装全局配置"
              : this.$route.meta.title
          }}
        </h1>
      </div>

      <div class="mg-con-box">
        <el-form
          ref="formData"
          :rules="rules"
          :model="formData"
          label-width="180px"
          v-if="!loading"
        >
          <el-form-item :label="pageTitle" prop="agreement">
            <quill-editor
              id="ydg01"
              ref="text"
              :value="formData.agreement"
              v-model="formData.agreement"
              class="myQuillEditor wd-800"
            />
          </el-form-item>
          <el-form-item label="广告位：" prop="AdvertPhoto">
            <custom-upload
              :height="348"
              :width="464"
              :check="false"
              :ShowSty="{
                width: 150,
                height: 140
              }"
              fKey="photo"
              v-model="formData"
            ></custom-upload>
            <span
              class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
              >建议上传尺寸为658PX*224PX的图片</span
            >
          </el-form-item>

          <el-form-item label="广告位链接：" prop="sysID">
            <custom-system
              ref="editSys"
              :sysId="formData.sysID"
              v-model="formData.sysID"
            ></custom-system>
          </el-form-item>

          <el-form-item style="margin-top: 20px">
            <el-button type="primary" size="medium" class="wd-80" @click="submitForm()">保存</el-button>
            <el-button size="medium" class="wd-80" @click="$router.go(-1)">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script>
import QuillEditor from "@/components/QuillEditor";
import customSystem from "@/components/custom-system";
import customUpload from "@/components/customUpload";
import { mapGetters } from "vuex";
import { SaveReceiveServiceConfig, GetReceiveServiceConfig } from "@/api/hj-api";

export default {
  components: {
    QuillEditor,
    customSystem,
    customUpload
  },
  data() {
    return {
      pageTitle: "",
      formData: {
        id: 0,
        type: 0,
        agreement: "",
        photo: "",
        url: "",
        sysID:""
      },
      rules: {
        // agreement: [{ required: true, message: "请输入相关协议", trigger: "blur" }],
        photo: [{ required: true, message: "请上传图片", trigger: "blur" }]
      },
      loading: true
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.formData.type = this.$route.query.type || "1";
    this.pageTitle =
      this.formData.type == 1
        ? "便民服务协议："
        : this.formData.type == 2
        ? "礼品包装协议："
        : "服务协议：";
    this.getConfig();
    document.title = this.formData.type == 1
              ? "便民服务全局配置"
              : this.formData.type == 2
              ? "礼品包装全局配置"
              : this.$route.meta.title;
  },
  methods: {
    getConfig() {
      GetReceiveServiceConfig({ type: this.formData.type, MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              this.formData = _.cloneDeep(res.d.data);
            }
            this.loading = false;
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
        }
        this.loading = false;
      });
    },
    async submitForm() {
      var sysData = await this.$refs.editSys.getSysfunctionData();
      this.formData.url = sysData.Url;
      this.formData.sysID = sysData.SysId;
      SaveReceiveServiceConfig(this.formData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
           
            this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    this.$router.go(-1);
                  }
                });
                
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
</style>