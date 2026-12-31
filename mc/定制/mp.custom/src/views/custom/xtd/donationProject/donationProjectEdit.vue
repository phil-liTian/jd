<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="formData"  :model="formData" label-width="180px">
            <el-form-item
              label="项目名称："
              prop="Name"
              class="wd-600"
              :rules="[{ required: true, message: '请填写项目名称', trigger: 'blur' }]"
            >
              <el-input v-model="formData.Name" placeholder="请填写项目名称"></el-input>
            </el-form-item>
            <el-form-item label="简介：" prop="BriefIntroduction" class="wd-600">
              <el-input v-model="formData.BriefIntroduction" placeholder="请填写简介"   type="textarea"
  :rows="4" maxlength="25"></el-input>
            </el-form-item>
            <el-form-item
              label="缩略图："
              prop="Thumbnail"
              :rules="[{ required: true, message: '请选择图片', trigger: 'change' }]"
            >
              <custom-upload
                :height="300"
                :width="630"
                :check="false"
                :ShowSty="{
                  width: 210,
                  height: 100
                }"
                fKey="Thumbnail"
                v-model="formData"
              ></custom-upload>
              <span
                class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
                >建议上传图片宽度尺寸为630PX*300PX的图片</span
              >
            </el-form-item>
            <el-form-item
              label="图片："
              prop="Picture"
              :rules="[{ required: true, message: '请选择图片', trigger: 'change' }]"
            >
              <custom-upload
                :height="610"
                :width="750"
                :check="false"
                :ShowSty="{
                  width: 150,
                  height: 102
                }"
                fKey="Picture"
                v-model="formData"
              ></custom-upload>
              <span
                class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
                >建议上传图片宽度尺寸为750PX*610PX的图片</span
              >
            </el-form-item>
            <el-form-item
              label="项目介绍："
              prop="Introduction"
              :rules="[{ required: true, message: '请填写项目介绍', trigger: 'change' }]"
            >
              <quill-editor
                id="introduction"
                ref="introduction"
                v-model="formData.Introduction"
                class="myQuillEditor wd-800"
                :height="220"
              ></quill-editor>
            </el-form-item>
            <!-- <el-form-item
              label="活动规则："
              prop="Rule"
              :rules="[{ required: true, message: '请填写活动规则', trigger: 'change' }]"
            >
              <quill-editor
                id="rule"
                ref="rule"
                v-model="formData.Rule"
                class="myQuillEditor wd-800"
                :height="220"
              ></quill-editor>
            </el-form-item> -->
            <el-form-item
              label="展示时间："
              prop="ShowStartTime"
              :rules="[{ required: true, message: '请选择展示时间', trigger: 'change' }]"
            >
              <custom-date-time
                ref="showTimeStr"
                v-model="formData"
                beginKey="ShowStartTime"
                endKey="ShowEndTime"
              ></custom-date-time>
            </el-form-item>
            <el-form-item
              label="活动时间："
              prop="StartTime"
              :rules="[{ required: true, message: '请选择活动时间', trigger: 'change' }]"
            >
              <custom-date-time
                ref="startTimeStr"
                v-model="formData"
                beginKey="StartTime"
                endKey="EndTime"
              ></custom-date-time>
            </el-form-item>
            <el-form-item label="权重：" prop="Rank" class="wd-600">
              <el-input v-model="formData.Rank" placeholder="" type="Number"></el-input>
            </el-form-item>
            <el-form-item label="累计捐赠上限：" prop="MaxIntegral" class="wd-600">
              <el-input v-model="formData.MaxIntegral" placeholder="" type="Number" :min="0"></el-input>
              <span
                class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
                >0或不填表示不限</span
              >
            </el-form-item>
            <el-form-item label="单用户累计捐赠上限：" prop="UserMaxIntegral" class="wd-600">
              <el-input v-model="formData.UserMaxIntegral" placeholder="" type="Number" :min=0></el-input>
              <span
                class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
                >0或不填表示不限</span
              >
            </el-form-item>
            <el-form-item
              prop="Certificate"
              :rules="[{ required: true, message: '请选择证书', trigger: 'change' }]"
            >
              <span slot="label">
                <span class="span-box">
                  <span>证书</span>
                  <el-popover  trigger="click" class="clearfix">
<div class="certificate-item">
                      <img
                       
                        :src="formatImgUrl(formData.Certificate)"
                      />
                        <div class="certificate-item-content">
            <div class="nickname">尊敬的ITIANDI，</div>
            <div class="text">您已参与了【{{formData.Name}}】项目并为此做出了贡献，特此颁发证书，感谢您的支持与参与！</div>

          </div>
                    </div>
                    
                    <i class="el-icon-question" slot="reference"><span style="color: #606266;">:&nbsp;&nbsp;</span></i>
                  </el-popover>
                </span>
              </span>
              <custom-upload
                :height="420"
                :width="600"
                :check="false"
                :ShowSty="{
                  width: 120,
                  height: 84
                }"
                fKey="Certificate"
                v-model="formData"
              ></custom-upload>
              <span
                class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
                >建议上传图片宽度尺寸为600PX*420PX的图片</span
              >
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="submitForm">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import QuillEditor from "@/components/QuillEditor";
import coupon from "@/components/Coupon";
import { formatImgUrl, uploadSuccess } from "@/utils";
import { mapGetters } from "vuex";

import { getDonationProject, updateDonationProject } from "@/api/xtd-api";

export default {
  components: {
    customUpload,
    customDateTime,
    QuillEditor,
    coupon
  },
  data() {
    return {
      formData: {
        ID: 0,
        Name: "",
        BriefIntroduction: "",
        ShowStartTime: "",
        ShowEndTime: "",
        StartTime: "",
        EndTime: "",
        Introduction: "",
        Rule: "",
        Rank: "",
        Picture: "",
        Certificate: "",
        Thumbnail: "",
        UserMaxIntegral:"0",
        MaxIntegral:"0",
      }
    };
  },
  mounted() {
    this.formData.id = this.$route.query.id || "0";
    this.getDonationProject();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    getDonationProject() {
      var self = this;
      if (self.formData.id > 0) {
        getDonationProject({ id: self.formData.id })
          .then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                response.d.data.isUpdateCoupon = response.d.data.isRewardCoupon;
                response.d.data.deleteCouponRuleList = [];
                self.formData = response.d.data;
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          })
          .catch(() => {});
      }
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        debugger;
        if (valid) {
          this.formData.mallId = this.mallId;
          updateDonationProject(this.formData).then(res => {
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
        } else {
          return false;
        }
      });
    }
  }
};
</script>
<style scoped>
.certificate-item{
  width: 346px;
  height: 242px;
  margin-top: 38px;
  position: relative;
}
.certificate-item img{
    width: 346px;
  height: 242px;
}
.certificate-item-content{
    position: absolute;
    top: 62px;
    left: 0;
  }
 .certificate-item-content .nickname{
    padding: 0 32px 10px;
    font-size: 12px;
    color: #000000;
    line-height: 18px;
    font-weight: 400;
  }
  .certificate-item-content .text{
    font-family: PingFangSC-Regular;
    font-size: 10px;
    color: #000000;
    line-height: 14px;
    font-weight: 400;
    padding: 0 18px;
    text-indent: 14px;
    margin-top: 5px;
}
</style>
