<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" label-width="160px" size="large">
            <el-form-item label="预约入场时间" prop="EntryTimeList"
              :rules="{ required: true, message: '请维护预约入场时间', trigger: 'blur' }">
              <el-button type="primary" size="small" icon="el-icon-plus" @click="addCustomItem(1)">添加</el-button>
            </el-form-item>
            <el-form-item label="">
              <el-table :data="form.EntryTimeList" border style="width: 40%">
                <el-table-column prop="Value" label="时间(分钟)">
                  <template slot-scope="{ row }">
                    <el-input-number style="width: 110px" size="small" v-model="row.Value" :min="0" :step="1"
                      :precision="0" :max="100000"></el-input-number>
                  </template>
                </el-table-column>
                <el-table-column prop="Name" label="选择项名称">
                  <template slot-scope="{ row , $index }">
                    <el-form-item label="" prop="EntryTimeList" :prop="'EntryTimeList[' + $index + '].Name'"
                      :rules="{ required: true, message: '请输入选择项名称', trigger: 'blur' }">
                      <el-input style="width: 130px" size="small" v-model="row.Name"></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="130">
                  <template slot-scope="{ row, $index }">
                    <span v-if="$index > 0" @click="moveIndex($index, $index - 1, 1)" class="icontb"><i
                        class="el-icon-top"></i></span>
                    <span class="icontb" @click="moveIndex($index, $index + 1, 1)"
                      v-if="form.EntryTimeList.length != 1 && $index != form.EntryTimeList.length - 1"><i
                        class="el-icon-bottom"></i></span>
                    <el-button type="text" size="small" @click="delCustomItem(row, $index, 1)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item label="停车楼层" style="width: 20%" prop="Floor"
              :rules="{ required: true, message: '请输入停车楼层', trigger: 'blur' }">
              <el-input v-model="form.Floor"> </el-input>
            </el-form-item>
            <el-form-item label="等级配置" prop="ReserveCardTypeConfigList">
              <el-table :data="form.ReserveCardTypeConfigList" style="width: 80%" empty-text="暂未配置会员卡等级">
                <el-table-column width="100" prop="CardTypeName" label="是否启用">
                  <template slot-scope="{ row }">
                    <el-switch v-model="row.IsSelect"> </el-switch>
                  </template>
                </el-table-column>
                <el-table-column prop="CardTypeName" width="140" label="卡类型名称">
                  <template slot-scope="{ row }">
                    <span>{{ row.CardTypeName }}</span>
                  </template>
                </el-table-column>
                <el-table-column prop="Bonus" label="免费预约次数">
                  <template slot-scope="{ row }">
                    <el-row style="padding-bottom: 6px;">
                      <el-col>
                        <span style="padding-right:4px;">每日:</span>
                        <el-input-number style="width: 110px"
                          :disabled="row.IsSelect == false || row.FreeTimesForMonth > 0" size="small"
                          v-model="row.FreeTimesForDay" :min="0" :step="1" :precision="0" :max="100000"></el-input-number>
                        <span style="padding-left:4px;">次</span>
                      </el-col>
                    </el-row>
                    <el-row>
                      <el-col>
                        <span style="padding-right:4px;">每月:</span>
                        <el-input-number style="width: 110px" :disabled="row.IsSelect == false || row.FreeTimesForDay > 0"
                          size="small" v-model="row.FreeTimesForMonth" :min="0" :step="1" :precision="0"
                          :max="100000"></el-input-number>
                        <span style="padding-left:4px;">次</span>
                      </el-col>
                    </el-row>
                  </template>
                </el-table-column>
                <el-table-column prop="Bonus" label="扣减积分值">
                  <template slot-scope="{ row }">
                    <el-input-number style="width: 110px" size="small" :disabled="!row.IsSelect" v-model="row.Bonus"
                      :min="0" :step="1" :precision="0" :max="100000" label="请输入扣减积分"></el-input-number>
                  </template>
                </el-table-column>
                <el-table-column prop="Icon" label="卡等级Icon图">
                  <template slot-scope="{ row }">
                    <custom-upload v-if="row.IsSelect" :height="48" :width="270" :ShowSty="{
                      width: 150,
                      height: 30
                    }" fKey="Icon" v-model="row"></custom-upload>
                  </template>
                </el-table-column>
                <el-table-column prop="TitleIcon" label="卡等级头图">
                  <template slot-scope="{ row }">
                    <custom-upload v-if="row.IsSelect" :height="116" :width="619" :ShowSty="{
                      width: 150,
                      height: 30
                    }" fKey="TitleIcon" v-model="row"></custom-upload>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>

            <el-form-item label="取消预约" prop="CancelLimitMins" style="width: 80%"
              :rules="{ required: true, message: '请输入预约取消最少需提前时长', trigger: 'blur' }">
              <el-col :span="10">
                <span style="padding-right:4px;">到期前最少</span>
                <el-input-number style="width: 110px" v-model="form.CancelLimitMins" :min="0" :step="1" :precision="0"
                  :max="100000" size="small" label="请输入"></el-input-number>
                <span style="padding-left:4px;">分钟才能取消预约</span>
              </el-col>
            </el-form-item>

            <el-form-item label="取消预约原因" prop="CancelReasonList"
              :rules="{ required: true, message: '请维护取消预约原因', trigger: 'blur' }">
              <el-button type="primary" size="small" icon="el-icon-plus" @click="addCustomItem(2)">添加</el-button>
            </el-form-item>
            <el-form-item label="">
              <el-table :data="form.CancelReasonList" border style="width: 40%">
                <el-table-column prop="Value" label="选择项值">
                  <template slot-scope="{ row }">
                    <el-input-number style="width: 110px" size="small" v-model="row.Value" :min="0" :step="1"
                      :precision="0" :max="100"></el-input-number>
                  </template>
                </el-table-column>
                <el-table-column prop="Name" label="取消原因描述">
                  <template slot-scope="{ row , $index }">
                    <el-form-item label="" prop="CancelReasonList" :prop="'CancelReasonList[' + $index + '].Name'"
                      :rules="{ required: true, message: '请输入描述', trigger: 'blur' }">
                      <el-input style="width: 130px" size="small" v-model="row.Name"></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="130">
                  <template slot-scope="{ row, $index }">
                    <span v-if="$index > 0" @click="moveIndex($index, $index - 1, 2)" class="icontb"><i
                        class="el-icon-top"></i></span>
                    <span class="icontb" @click="moveIndex($index, $index + 1, 2)"
                      v-if="form.CancelReasonList.length != 1 && $index != form.CancelReasonList.length - 1"><i
                        class="el-icon-bottom"></i></span>
                    <el-button type="text" size="small" @click="delCustomItem(row, $index, 2)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>

            <el-form-item label="开启预约提醒" style="width: 80%" prop="IsReserverNotice">
              <el-col :span="2">
                <el-switch v-model="form.IsReserverNotice"> </el-switch>
              </el-col>
            </el-form-item>
            <el-form-item v-if="form.IsReserverNotice" label="预约提醒时间" style="width: 80%" prop="ReserverNoticeMins"
              :rules="{ required: true, message: '请输入时长', trigger: 'blur' }">
              <el-col :span="8">
                <span style="padding-right:4px;">到期前</span>
                <el-input-number style="width: 110px" v-model="form.ReserverNoticeMins" :min="0" :step="1" size="small"
                  :precision="0" :max="100000" label="请输入时长"></el-input-number>
                <span style="padding-left:4px;">分钟发送消息提醒</span>
              </el-col>
            </el-form-item>

            <el-form-item label="预约及取消规则" prop="RuleDesc">
              <quill-editor style="width: 80%" :height="200" id="s0523" v-model="form.RuleDesc"
                :value="form.RuleDesc"></quill-editor>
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
    moveIndex(from, to, type) {
      if (type == 1) {
        var entryTime = [...this.form.EntryTimeList];
        entryTime.splice(to, 0, ...entryTime.splice(from, 1));
        this.form.EntryTimeList = entryTime;
      }
      else {
        var reasons = [...this.form.CancelReasonList];
        reasons.splice(to, 0, ...reasons.splice(from, 1));
        this.form.CancelReasonList = reasons;
      }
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
    delCustomItem(row, index, type) {
      if (type == 1) {
        this.form.EntryTimeList.splice(index, 1);
      }
      else {
        this.form.CancelReasonList.splice(index, 1);
      }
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

          // 特殊字段处理
          postData.MinAheadMins = 0;
          postData.MaxAheadMins = 0;
          postData.RemainMins = 0;
          postData.NoticeTemplate = "";
          postData.IsUseBlack = false;
          postData.IsUnLockFailNotice = false;
          console.log(postData)
          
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
          postData.IsMutiBook = true;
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
    },
    addCustomItem(type) {
      if (type == 1) {
        var entryTimes = this.form.EntryTimeList
        entryTimes.push({
          Idx: (entryTimes.length + 1),
          Value: 0,
          Name: ""
        })
        this.form.EntryTimeList = entryTimes
      }
      else {
        var entryTimes = this.form.CancelReasonList
        entryTimes.push({
          Idx: (entryTimes.length + 1),
          Value: 0,
          Name: ""
        })
        this.form.CancelReasonList = entryTimes
      }
    }
  },
  mounted() {
    GetReserveBasicConfig({}).then(res => {
      if (res.d.ID == 0) {
        this.form.IsReserverNotice = res.d.IsReserverNotice;
        this.form.IsUseBlack = res.d.IsUseBlack;
        this.form.NoticeTemplate = res.d.NoticeTemplate;
        this.form.CancelReasonList = res.d.CancelReasonList;
        this.form.EntryTimeList = res.d.EntryTimeList;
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

.el-alert {
  width: 70% !important;
  padding: 4px 2px !important;
}

.el-alert__title {
  font-size: 10px;
}

.icontb {
  cursor: pointer;
  color: #409eff;
  padding-right: 4px;
}

.el-tag+.el-tag {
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
</style>
