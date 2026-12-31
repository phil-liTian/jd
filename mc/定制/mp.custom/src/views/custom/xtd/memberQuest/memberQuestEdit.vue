<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="formData" :model="formData" label-width="180px">
            <el-form-item
              label="任务ID(规则引擎ID)："
              prop="PlanId"
              class="wd-600"
              :rules="[{ required: true, message: '请填写任务ID', trigger: 'blur' }]"
            >
              <el-input
                v-model="formData.PlanId"
                placeholder="请填写任务ID"
                type="number"
              ></el-input>
            </el-form-item>
            <el-form-item
              label="任务名称："
              prop="PlanName"
              class="wd-600"
              :rules="[{ required: true, message: '请填写任务名称', trigger: 'blur' }]"
            >
              <el-input v-model="formData.PlanName" placeholder="请填写任务名称"></el-input>
            </el-form-item>
                        <el-form-item
              label="奖励次数："
              prop="RewardNumber"
              class="wd-600"
            >
              <el-input
                v-model="formData.RewardNumber"
                placeholder="奖励次数(0或者空表示不限制)"
                type="number"
              ></el-input>
            </el-form-item>
            <el-form-item label="是否奖励积分：" prop="HasRewardBonus" class="wd-600">
              <el-switch v-model="formData.HasRewardBonus">
              </el-switch>
            </el-form-item>
            <el-form-item
              label="奖励积分："
              prop="RewardBonus"
              class="wd-600"
              v-if="formData.HasRewardBonus"
              :rules="[{ required: true, message: '请填写奖励积分', trigger: 'blur' }]"
            >
              <el-input
                v-model="formData.RewardBonus"
                placeholder="奖励积分"
                type="number"
              ></el-input>
            </el-form-item>
             <el-form-item label="是否奖励绿心：" prop="HasRewardGreenBonus" class="wd-600">
              <el-switch v-model="formData.HasRewardGreenBonus">
              </el-switch>
            </el-form-item>
            <el-form-item
              label="奖励绿心："
              prop="RewardGreenBonus"
              class="wd-600"
              v-if="formData.HasRewardGreenBonus"
              :rules="[{ required: true, message: '请填写奖励绿心', trigger: 'blur' }]"
            >
              <el-input
                v-model="formData.RewardGreenBonus"
                placeholder="奖励绿心"
                type="number"
              ></el-input>
            </el-form-item>
                   <el-form-item label="是否颁发证书：" prop="HasCertificate" class="wd-600">
              <el-switch v-model="formData.HasCertificate">
              </el-switch>
            </el-form-item>
            <el-form-item
              prop="Certificate"
                v-if="formData.HasCertificate"
              :rules="[{ required: true, message: '请选择证书', trigger: 'change' }]"
            >
              <span slot="label">
                <span class="span-box">
                  <span>证书</span>
                  <el-popover trigger="click" class="clearfix">
                    <div class="certificate-item">
                      <img :src="formatImgUrl(formData.Certificate)" />
                      <div class="certificate-item-content">
                        <div class="nickname">尊敬的ITIANDI，</div>
                        <div class="text">
                          瑞安持续倡导绿色健康生活方式，感谢您参与了【{{
                            formData.RuleName
                          }}】活动，也为绿色践行做出了您的贡献，特为您颁发证书，感谢您的支持和参与！
                        </div>
                      </div>
                    </div>
                    <i class="el-icon-question" slot="reference">     <span style="color: #606266;">:&nbsp;&nbsp;</span></i>
               
                  </el-popover>
                </span>
              </span>
              <custom-upload
                :height="420"
                :width="600"
                :check="false"
                :ShowSty="{
                  width: 300,
                  height: 210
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

import { getGreenMemberQuest, updateGreenMemberQuest } from "@/api/xtd-api";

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
        RuleId: "",
        RuleName: "",
        HasRewardBonus: false,
        RewardBonus: "",
        HasRewardGreenBonus: false,
        RewardGreenBonus: "",
        Certificate: "",
      }
    };
  },
  mounted() {
    this.formData.id = this.$route.query.id || "0";
    this.getGreenMemberQuest();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    getGreenMemberQuest() {
      var self = this;
      if (self.formData.id > 0) {
        getGreenMemberQuest({ id: self.formData.id })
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
          updateGreenMemberQuest(this.formData).then(res => {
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
.certificate-item {
  width: 346px;
  height: 242px;
  margin-top: 38px;
  position: relative;
}
.certificate-item img {
  width: 346px;
  height: 242px;
}
.certificate-item-content {
  position: absolute;
  top: 62px;
  left: 0;
}
.certificate-item-content .nickname {
  padding: 0 32px 10px;
  font-size: 12px;
  color: #000000;
  line-height: 18px;
  font-weight: 400;
}
.certificate-item-content .text {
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
