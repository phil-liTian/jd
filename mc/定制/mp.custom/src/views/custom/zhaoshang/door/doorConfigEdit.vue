<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="formData" :model="formData" label-width="180px" v-if="tab == 1">
            <el-form-item
              label="通道编号："
              prop="ChannelID"
              class="wd-600"
              :rules="[{ required: true, message: '请填写通道编号', trigger: 'blur' }]"
            >
              <el-input v-model="formData.ChannelID" placeholder="请填写通道编号"></el-input>
            </el-form-item>
            <el-form-item
              label="通道名称："
              prop="ChannelName"
              class="wd-600"
              :rules="[{ required: true, message: '请填写通道名称', trigger: 'blur' }]"
            >
              <el-input v-model="formData.ChannelName" placeholder="请填写通道名称"></el-input>
            </el-form-item>
            <el-form-item
              label="使用指南标题："
              prop="UsageGuideTitle"
              class="wd-600"
              :rules="[{ required: true, message: '请填写使用指南标题', trigger: 'blur' }]"
            >
              <el-input
                v-model="formData.UsageGuideTitle"
                placeholder="请填写使用指南标题"
              ></el-input>
            </el-form-item>
            <el-form-item
              label="使用指南："
              prop="UsageGuideContent"
              :rules="[{ required: true, message: '请填写使用指南', trigger: 'change' }]"
            >
              <quill-editor
                id="UsageGuideContent"
                ref="UsageGuideContent"
                v-model="formData.UsageGuideContent"
                class="myQuillEditor wd-800"
                :height="220"
              >
              </quill-editor>
            </el-form-item>
            <el-form-item
              label="协议名称："
              prop="AgreementTitle"
              class="wd-600"
              :rules="[{ required: true, message: '请填写协议名称', trigger: 'blur' }]"
            >
              <el-input v-model="formData.AgreementTitle" placeholder="请填写协议名称"></el-input>
            </el-form-item>
            <el-form-item
              label="协议内容："
              prop="AgreementContent"
              :rules="[{ required: true, message: '请填写协议内容', trigger: 'change' }]"
            >
              <quill-editor
                id="AgreementContent"
                ref="AgreementContent"
                v-model="formData.AgreementContent"
                class="myQuillEditor wd-800"
                :height="220"
              >
              </quill-editor>
            </el-form-item>
            <el-form-item label="单日开门上限：" prop="OpenLimitByDay" class="wd-600">
              <!-- <el-input v-model="formData.OpenLimitByDay" placeholder="" type="Number" :formatter="formatNumber" :parser="parseNumber"></el-input> -->
              <el-input-number v-model="formData.OpenLimitByDay" :min="1" :step="1"></el-input-number>
            </el-form-item>
            <el-form-item label="是否需要积分：" prop="NeedBonus" class="wd-600">
              <el-switch
                v-model="formData.NeedBonus"
              >
              </el-switch>
            </el-form-item>
            <el-form-item label="所需积分：" prop="Bonus" class="wd-600" v-if="formData.NeedBonus">
              <!-- <el-input v-model="formData.Bonus" placeholder="" type="Bonus"></el-input> -->

              <el-input-number v-model="formData.Bonus" :min="1" :step="1"></el-input-number>
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="submitForm">保存</el-button>
              <!-- <el-button size="medium" type="primary" @click="nextTab(2)">下一步</el-button> -->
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
import { mapGetters } from "vuex";
import { getConfig, updateConfig } from "@/api/zhaoshang-api";

export default {
  components: {
    customUpload,
    customDateTime,
    QuillEditor,
    coupon
  },
  data() {
    return {
      tab: 1,
      formData: {
        ID: 0,
        Name: "",
        Background: "",
        Rule: "",
        Rank: 0,
        Picture: "",
        Pictures: [],
        MainPicture: "",
        ReceiveReward: {
          HasRewardBonus: false,
          HasRewardCoupon: false,
          RewardBonus: "",
          CouponRuleList: [],
          HasRewardGame: false,
          RewardGameList: [],
          Count: 1,
          RewardUpperLimit: ""
        },
        WriteOffReward: {
          HasRewardBonus: false,
          HasRewardCoupon: false,
          RewardBonus: "",
          CouponRuleList: [],
          HasRewardGame: false,
          RewardGameList: [],
          Count: 1,
          RewardUpperLimit: ""
        }
      },
      objConfig: {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$store.getters.mallId +
          "&platformsToShow=1&orgurl="
      },
      shopData: [],
      showSelectCouponVisible: false,
      selectCouponType: 0,
      selectCouponIndex: null,
      selectGameType: 0,
      modifyDialogVisible: false,
      modifyFormData: {
        count: 0
      },
      dialogGameInfoVisible: false,
      iframeSrc:
        process.env.VUE_APP_IFRAME_GAME_SRC +
        "?mallID=" +
        this.$store.getters.mallId +
        "&channelNo=23",
      gameSelected: null
    };
  },
  mounted() {
    this.formData.id = this.$route.query.id || "0";
    this.getConfig();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    formatNumber(value) {
      return value.replace(/[^\d]/g, "");
    },
    parseNumber(value) {
      return value.replace(/[^\d]/g, "");
    },
    getConfig() {
      var self = this;
      if (self.formData.id > 0) {
        getConfig({ id: self.formData.id })
          .then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                response.d.data.OpenLimitByDay =response.d.data.OpenLimitByDay?response.d.data.OpenLimitByDay:undefined
                response.d.data.Bonus =response.d.data.NeedBonus&&response.d.data.Bonus?response.d.data.Bonus:undefined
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
        if (valid) {
          this.formData.mallId = this.mallId;
          updateConfig(this.formData).then(res => {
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
hr {
  height: 1px;
  border: 0;
  background: #e9e9e9;
  margin: 16px 0;
  clear: both;
}
.imgBlock {
  display: block;
  width: 133px;
  height: 142px;
  float: left;
  margin-right: 10px;
  position: relative;
}
.imgBlock .el-icon-delete {
  cursor: pointer;
  position: absolute;
  right: 0px;
  top: 0px;
  background: #fff;
  opacity: 0.6;
}
</style>
