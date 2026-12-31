<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" label-width="180px" size="large">
            <el-form-item
              label="车位图"
              prop="ParkingMap"
              :rules="{ required: true, message: '请上传车位图', trigger: 'blur' }"
            >
              <customUpload
                :height="720"
                :width="654"
                :ShowSty="{ width: 180, height: 200 }"
                fKey="ParkingMap"
                v-model="form"
              ></customUpload>
            </el-form-item>
            <el-form-item label="客服电话" style="width: 34%" prop="ContractTel">
              <el-input v-model="form.ContractTel"> </el-input>
            </el-form-item>
            <el-form-item label="等级配置" style="width: 34%" prop="ReserveCardTypeConfigList">
              <el-table
                :data="form.ReserveCardTypeConfigList"
                empty-text="暂未配置会员卡等级"
              >
                <el-table-column  prop="CardTypeName" label="是否启用">
                  <template slot-scope="{ row }">
                    <el-switch v-model="row.IsSelect"> </el-switch>
                  </template>
                </el-table-column>
                <el-table-column prop="CardTypeName"  label="卡类型名称">
                  <template slot-scope="{ row }">
                    <span>{{ row.CardTypeName }}</span>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <!-- <el-form-item
              label="最少需提前"
              prop="MinAheadMins"
              style="width: 80%"
              :rules="{ required: true, message: '请输入预约最少需提前时长', trigger: 'blur' }"
            >
            <div class="input-row">
                <el-input-number
                  v-model="form.MinAheadMins"
                  :min="0"
                  :step="1"
                  :precision="0"
                  :max="100000"
                  size="small"
                  label="请输入时长"
                ></el-input-number>
                <span>分钟预约</span>
            </div>
            </el-form-item>
            <el-form-item
              label="最多能提前"
              style="width: 80%"
              prop="MaxAheadMins"
              :rules="{ required: true, message: '请输入预约最多能提前时长', trigger: 'blur' }"
            >
            <div class="input-row">
                <el-input-number
                  v-model="form.MaxAheadMins"
                  :min="0"
                  :step="1"
                  :precision="0"
                  :max="100000"
                  size="small"
                  label="请输入时长"
                ></el-input-number>
             
                <span>分钟预约</span>
            </div>
            </el-form-item> -->
            <el-form-item label="预约有效期" prop="ValidityPeriodType" :rules="{ required: true, message: '请选择预约有效期', trigger: 'blur' }">
                  <el-select
                    v-model="form.ValidityPeriodType"
                    placeholder="请选择"
                  >
                    <el-option label="预约时间区间有效" :value="0"> </el-option>
                    <el-option label="预约当天有效" :value="1"> </el-option>
                  </el-select>
                </el-form-item>
            <el-form-item
              label="到期前最少需提前"
              prop="CancelLimitMins"
              style="width: 80%"
              :rules="{ required: true, message: '请输入预约取消最少需提前时长', trigger: 'blur' }"
            >
            <div class="input-row">
                <el-input-number
                  v-model="form.CancelLimitMins"
                  :min="0"
                  :step="1"
                  :precision="0"
                  :max="100000"
                  size="small"
                  label="请输入"
                ></el-input-number>
             
                <span>分钟才能取消预约</span>
            </div>
            </el-form-item>

            <el-form-item label="开启预约提醒" style="width: 80%" prop="IsReserverNotice">
              <el-col :span="2">
                <el-switch v-model="form.IsReserverNotice"> </el-switch>
              </el-col>
            </el-form-item>
            <el-form-item v-if="form.IsReserverNotice" label="预约提醒时间" style="width: 80%" prop="ReserverNoticeMins"
              :rules="{ required: true, message: '请输入时长', trigger: 'blur' }">
              <div class="input-row">
                <span style="padding-right:4px;">到期前</span>
                <el-input-number style="width: 110px" v-model="form.ReserverNoticeMins" :min="0" :step="1" size="small"
                  :precision="0" :max="100000" label="请输入时长"></el-input-number>
                <span style="padding-left:4px;">分钟发送消息提醒</span>
              </div>
            </el-form-item>
            <el-form-item label="开启爽约黑名单" style="width: 40%" prop="IsUseBlack">
              <el-col :span="13">
                <el-switch v-model="form.IsUseBlack"> </el-switch>
              </el-col>
            </el-form-item>
            <el-form-item v-if="form.IsUseBlack" label="黑名单周期" style="width: 80%">
              <div class="input-row">
                <span>最近</span>
                <el-form-item
                  prop="BlackCycleDays"
                  :rules="{ required: true, message: '请输入', trigger: 'blur' }"
                >
                  <el-input-number
                    v-model="form.BlackCycleDays"
                    style="width: 110px"
                    :min="1"
                    :step="1"
                    size="small"
                    :precision="0"
                    :max="100000"
                    label="请输入时长"
                  ></el-input-number>
                </el-form-item>
                <span>天，爽约</span>
                <el-form-item
                  prop="BreakAppointCount"
                  :rules="{ required: true, message: '请输入', trigger: 'blur' }"
                >
                  <el-input-number
                    v-model="form.BreakAppointCount"
                    :min="1"
                    :step="1"
                    style="width: 110px"
                    size="small"
                    :precision="0"
                    :max="100000"
                    label="请输入次数"
                  ></el-input-number>
                </el-form-item>
                <span>次，进入黑名单禁用</span>
                <el-form-item
                  prop="DisabledDays"
                  :rules="{ required: true, message: '请输入', trigger: 'blur' }"
                >
                  <el-input-number
                    v-model="form.DisabledDays"
                    :min="1"
                    :step="1"
                    style="width: 110px"
                    size="small"
                    :precision="0"
                    :max="100000"
                    label="请输入禁用天数"
                  ></el-input-number>
                </el-form-item>
             
                <span>天</span>
              </div>
            </el-form-item>
            <el-form-item label="预约及取消规则" prop="RuleDesc">
              <quill-editor
                style="width: 60%"
                :height="200"
                id="s0523"
                v-model="form.RuleDesc"
                :value="form.RuleDesc"
              ></quill-editor>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="onSubmit">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { GetReserveBasicConfig, EditReserveBasicConfig } from "@/api/wuyeu-api";
import { mapGetters } from "vuex";
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";
import QuillEditor from "@/components/QuillEditor";
export default {
  components: {
    customUpload,
    QuillEditor
  },
  data() {
    return {
      form: {
        ParkingMap: "",
        ReserveCardTypeConfigList: [],
        IsReserverNotice: true,
        IsUseBlack: true,
        BannerList: [],
        RuleDesc: "",
        NoticeTemplate: "",
        IsUnLockFailNotice: false,
        UnLockFailNoticeMobiles: [],
        UnLockFailNoticeTemplate: ""
      },
      templateCursorIndex: 0,
      tags: [
        { name: "车牌号", val: "PlateNo" },
        { name: "车位号", val: "ParkingNum" },
        { name: "预约时间", val: "ReserveInTime" }
      ],
      unLockCursorIndex: 0,
      unLockTags: [
        { name: "车牌号", val: "PlateNo" },
        { name: "车位号", val: "ParkingNum" },
        { name: "落锁时间", val: "UnLockTime" }
      ],
      bannerForm: {},
      bannerDialogVisible: false,
      bannerIndex: -1,
      nMobileVisible: false,
      nMobileValue: ""
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    handleNMobileClose(index) {
      this.form.UnLockFailNoticeMobiles.splice(index, 1);
    },
    showNMobileInput() {
      this.nMobileVisible = true;
      this.$nextTick(_ => {
        this.$refs.saveTagInput.$refs.input.focus();
      });
    },
    handleNMobileConfirm() {
      let inputValue = this.nMobileValue;
      // 手机号合法性校验
      var mrule = /^[1]([3-9])[0-9]{9}$/;
      if (!mrule.test(inputValue)) {
        this.$message({
          message: "手机号不合法",
          type: "error",
          duration: 1500
        });
        return;
      }
      if (this.form.UnLockFailNoticeMobiles == null) {
        this.form.UnLockFailNoticeMobiles = [];
      }
      if (inputValue) {
        this.form.UnLockFailNoticeMobiles.push(inputValue);
      }
      this.nMobileVisible = false;
      this.nMobileValue = "";
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    formatImgPreview(path) {
      return [formatImgUrl(path, 0, 0)];
    },
    moveIndex(from, to) {
      var bannerList = [...this.form.BannerList];
      bannerList.splice(to, 0, ...bannerList.splice(from, 1));
      this.form.BannerList = bannerList;
    },
    addBanner() {
      this.bannerIndex = -1;
      this.bannerForm = { Photo: null };
      this.bannerDialogVisible = true;
    },
    editBanner(row, index) {
      this.bannerIndex = index;
      this.bannerForm = Object.assign({}, row);
      this.bannerDialogVisible = true;
    },
    delBanner(row, index) {
      this.form.BannerList.splice(index, 1);
    },
    saveBanner() {
      this.$refs["bannerForm"].validate(valid => {
        if (valid) {
          this.bannerDialogVisible = false;
          if (this.bannerIndex != -1) {
            this.form.BannerList.splice(this.bannerIndex, 1, this.bannerForm);
          } else {
            this.form.BannerList.push(this.bannerForm);
          }
        }
      });
    },
    addTag(tag) {
      var srcVal = this.form.NoticeTemplate;
      var tagName = "{{" + tag.name + "}}";
      if (!srcVal) {
        this.form.NoticeTemplate = tagName;
        return;
      }
      if (srcVal.length < this.templateCursorIndex) {
        this.form.NoticeTemplate = srcVal + tagName;
      } else {
        var s1 = srcVal.substring(0, this.templateCursorIndex);
        var s2 = srcVal.substring(this.templateCursorIndex, srcVal.length);
        this.form.NoticeTemplate = s1 + tagName + s2;
      }
    },
    addUnLockTag(tag) {
      var srcVal = this.form.UnLockFailNoticeTemplate;
      var tagName = "{{" + tag.name + "}}";
      if (!srcVal) {
        this.form.UnLockFailNoticeTemplate = tagName;
        return;
      }
      if (srcVal.length < this.unLockCursorIndex) {
        this.form.UnLockFailNoticeTemplate = srcVal + tagName;
      } else {
        var s1 = srcVal.substring(0, this.unLockCursorIndex);
        var s2 = srcVal.substring(this.unLockCursorIndex, srcVal.length);
        this.form.UnLockFailNoticeTemplate = s1 + tagName + s2;
      }
    },
    handleUnLockTemplateInputBlur(e) {
      this.unLockCursorIndex = e.srcElement.selectionStart;
    },
    handleTemplateInputBlur(e) {
      this.templateCursorIndex = e.srcElement.selectionStart;
    },
    onSubmit() {
      this.$refs["form"].validate(valid => {
        if (valid) {
          var postData = this.form;
          // 替换短信模板内容
          if (postData.NoticeTemplate) {
            this.tags.forEach(element => {
              postData.NoticeTemplate = postData.NoticeTemplate.replace(
                "{{" + element.name + "}}",
                "{{" + element.val + "}}"
              );
            });
          }
          if (postData.IsUnLockFailNotice) {
            this.unLockTags.forEach(element => {
              postData.UnLockFailNoticeTemplate = postData.UnLockFailNoticeTemplate.replace(
                "{{" + element.name + "}}",
                "{{" + element.val + "}}"
              );
            });
          }
          postData.IsMutiBook = false;
          postData.RemainMins=30;//默认保留30分钟
          postData.MinAheadMins=0;
          postData.MaxAheadMins=0;
          EditReserveBasicConfig({ ReserveBasicConfig: postData }).then(response => {
            if (response.m == 1 && response.d) {
              this.$message({
                message: "保存成功",
                type: "success",
                duration: 1500
              });
            }
          });
        }
      });
    }
  },
  mounted() {
    GetReserveBasicConfig({}).then(res => {
      if (res.d.ID == 0) {
        this.form.IsReserverNotice = res.d.IsReserverNotice;
        this.form.IsUseBlack = res.d.IsUseBlack;
        this.form.NoticeTemplate = res.d.NoticeTemplate;
        this.form.UnLockFailNoticeTemplate = res.d.UnLockFailNoticeTemplate;
        this.form.ReserveCardTypeConfigList = res.d.ReserveCardTypeConfigList;
      } else {
        if (res.d.NoticeTemplate && res.d.NoticeTemplate) {
          this.tags.forEach(element => {
            res.d.NoticeTemplate = res.d.NoticeTemplate.replace(
              "{{" + element.val + "}}",
              "{{" + element.name + "}}"
            );
          });
        }
        if (res.d.IsUnLockFailNotice && res.d.UnLockFailNoticeTemplate) {
          this.unLockTags.forEach(element => {
            res.d.UnLockFailNoticeTemplate = res.d.UnLockFailNoticeTemplate.replace(
              "{{" + element.val + "}}",
              "{{" + element.name + "}}"
            );
          });
        }
        this.form = res.d;
      }
    });
  }
};
</script>
<style>

.el-tag {
  margin: auto 4px;
  cursor: pointer;
}

.icontb {
  cursor: pointer;
  color: #409eff;
  padding-right: 4px;
}

.el-tag + .el-tag {
  margin-left: 10px;
}
.button-new-tag {
  margin-left: 10px;
  height: 32px;
  line-height: 30px;
  padding-top: 0;
  padding-bottom: 0;
}
.input-new-tag {
  width: 120px;
  margin-left: 10px;
  vertical-align: bottom;
}
.input-row {
  display: flex;
  align-items: center;
}

.input-row > * {
  margin-right: 10px;
}
</style>
