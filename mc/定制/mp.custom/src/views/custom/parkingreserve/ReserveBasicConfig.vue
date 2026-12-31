<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" label-width="160px" size="large">
            <el-form-item
              label="Banner图"
              prop="BannerList"
              :rules="{ required: true, message: '请上传Banner图', trigger: 'blur' }"
            >
              <el-button type="primary" size="small" icon="el-icon-plus" @click="addBanner()"
                >添加</el-button
              >
            </el-form-item>
            <el-form-item label="">
              <el-table :data="form.BannerList" border style="width: 70%">
                <el-table-column prop="Photo" label="图片" width="180">
                  <template slot-scope="{ row }">
                    <el-image
                      :src="formatImgUrl(row.Photo, 120, 68)"
                      :preview-src-list="formatImgPreview(row.Photo)"
                      class="avatar"
                    />
                  </template>
                </el-table-column>
                <el-table-column prop="Title" label="名称" width="180"> </el-table-column>
                <el-table-column prop="Url" label="跳转链接"> </el-table-column>
                <el-table-column label="操作" width="130">
                  <template slot-scope="{ row, $index }">
                    <span v-if="$index > 0" @click="moveIndex($index, $index - 1)" class="icontb"
                      ><i class="el-icon-top"></i
                    ></span>
                    <span
                      class="icontb"
                      @click="moveIndex($index, $index + 1)"
                      v-if="form.BannerList.length != 1 && $index != form.BannerList.length - 1"
                      ><i class="el-icon-bottom"></i
                    ></span>
                    <el-button type="text" size="small" @click="editBanner(row, $index)"
                      >编辑</el-button
                    >
                    <el-button type="text" size="small" @click="delBanner(row, $index)"
                      >删除</el-button
                    >
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item
              label="VIP车位图"
              prop="ParkingMap"
              :rules="{ required: true, message: '请上传VIP车位图', trigger: 'blur' }"
            >
              <customUpload
                :height="720"
                :width="654"
                :ShowSty="{ width: 180, height: 200 }"
                fKey="ParkingMap"
                v-model="form"
              ></customUpload>
            </el-form-item>
            <el-form-item label="车位图跳转链接" style="width: 55%" prop="ParkingMapUrl">
              <el-input v-model="form.ParkingMapUrl"> </el-input>
            </el-form-item>
            <el-form-item label="等级配置" prop="ReserveCardTypeConfigList">
              <el-table
                :data="form.ReserveCardTypeConfigList"
                style="width: 50%"
                empty-text="暂未配置会员卡等级"
              >
                <el-table-column width="100" prop="CardTypeName" label="是否启用">
                  <template slot-scope="{ row }">
                    <el-switch v-model="row.IsSelect"> </el-switch>
                  </template>
                </el-table-column>
                <el-table-column prop="CardTypeName" width="160" label="卡类型名称">
                  <template slot-scope="{ row }">
                    <span>{{ row.CardTypeName }}</span>
                  </template>
                </el-table-column>
                <el-table-column prop="Bonus" label="扣减积分">
                  <template slot-scope="{ row }">
                    <el-input-number
                      v-if="row.IsSelect"
                      v-model="row.Bonus"
                      :min="0"
                      :step="1"
                      :precision="0"
                      :max="100000"
                      label="请输入扣减积分"
                    ></el-input-number>
                    <el-input-number
                      v-else
                      v-model="row.Bonus"
                      disabled
                      :min="0"
                      :step="1"
                      :precision="0"
                      :max="100000"
                      label="请输入扣减积分"
                    ></el-input-number>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item
              label="最少需提前"
              prop="MinAheadMins"
              style="width: 80%"
              :rules="{ required: true, message: '请输入预约最少需提前时长', trigger: 'blur' }"
            >
              <el-col :span="4">
                <el-input-number
                  v-model="form.MinAheadMins"
                  :min="0"
                  :step="1"
                  :precision="0"
                  :max="100000"
                  size="small"
                  label="请输入时长"
                ></el-input-number>
              </el-col>
              <el-col :span="3">
                <span>分钟预约</span>
              </el-col>
            </el-form-item>
            <el-form-item
              label="最多能提前"
              style="width: 80%"
              prop="MaxAheadMins"
              :rules="{ required: true, message: '请输入预约最多能提前时长', trigger: 'blur' }"
            >
              <el-col :span="4">
                <el-input-number
                  v-model="form.MaxAheadMins"
                  :min="0"
                  :step="1"
                  :precision="0"
                  :max="100000"
                  size="small"
                  label="请输入时长"
                ></el-input-number>
              </el-col>
              <el-col :span="3">
                <span>分钟预约</span>
              </el-col>
            </el-form-item>
            <el-form-item
              label="到期前最少需提前"
              prop="CancelLimitMins"
              style="width: 80%"
              :rules="{ required: true, message: '请输入预约取消最少需提前时长', trigger: 'blur' }"
            >
              <el-col :span="4">
                <el-input-number
                  v-model="form.CancelLimitMins"
                  :min="0"
                  :step="1"
                  :precision="0"
                  :max="100000"
                  size="small"
                  label="请输入"
                ></el-input-number>
              </el-col>
              <el-col :span="4">
                <span>分钟才能取消预约</span>
              </el-col>
            </el-form-item>
            <el-form-item
              label="预约到期后保留"
              style="width: 80%"
              prop="RemainMins"
              :rules="{ required: true, message: '请输入预约保留时长', trigger: 'blur' }"
            >
              <el-col :span="4">
                <el-input-number
                  v-model="form.RemainMins"
                  :min="0"
                  :step="1"
                  size="small"
                  :precision="0"
                  :max="100000"
                  label="请输入时长"
                ></el-input-number>
              </el-col>
              <el-col :span="3">
                <span>分钟</span>
              </el-col>
            </el-form-item>
            <el-form-item label="开启预约提醒" style="width: 80%" prop="IsReserverNotice">
              <el-col :span="1">
                <el-switch v-model="form.IsReserverNotice"> </el-switch>
              </el-col>
              <el-col :span="8">
                <el-form-item
                  v-if="form.IsReserverNotice"
                  label="到期前"
                  prop="ReserverNoticeMins"
                  :rules="{ required: true, message: '请输入时长', trigger: 'blur' }"
                >
                  <el-input-number
                    style="width: 110px"
                    v-model="form.ReserverNoticeMins"
                    :min="0"
                    :step="1"
                    size="small"
                    :precision="0"
                    :max="100000"
                    label="请输入时长"
                  ></el-input-number>
                </el-form-item>
              </el-col>
              <el-col :span="4" v-if="form.IsReserverNotice">
                <span>分钟发送短信提醒</span>
              </el-col>
            </el-form-item>

            <el-form-item
              v-if="form.IsReserverNotice"
              label="预约提醒模板"
              style="width: 100%"
              prop="NoticeTemplate"
            >
              <el-col :span="8">
                <el-input
                  @blur="handleTemplateInputBlur"
                  v-model="form.NoticeTemplate"
                  type="textarea"
                  :rows="3"
                >
                </el-input>
              </el-col>
              <el-col :span="6">
                <el-tag
                  v-for="(tidi, tidx) in tags"
                  :key="tidx"
                  size="small"
                  @click="addTag(tidi)"
                  >{{ tidi.name }}</el-tag
                >
              </el-col>
            </el-form-item>

            <el-form-item label="落锁失败提醒" style="width: 80%" prop="IsUnLockFailNotice">
              <el-col :span="1">
                <el-switch v-model="form.IsUnLockFailNotice"> </el-switch>
              </el-col>
            </el-form-item>

            <el-form-item
              v-if="form.IsUnLockFailNotice"
              label="落锁失败短信模板"
              style="width: 100%"
              prop="UnLockFailNoticeTemplate"
            >
              <el-col :span="8">
                <el-input
                  @blur="handleUnLockTemplateInputBlur"
                  v-model="form.UnLockFailNoticeTemplate"
                  type="textarea"
                  :rows="3"
                >
                </el-input>
              </el-col>
              <el-col :span="6">
                <el-tag
                  v-for="(tidi, tidx) in unLockTags"
                  :key="tidx"
                  size="small"
                  @click="addUnLockTag(tidi)"
                  >{{ tidi.name }}</el-tag
                >
              </el-col>
            </el-form-item>

            <el-form-item label="落锁失败提醒人"  v-if="form.IsUnLockFailNotice" style="width: 80%" prop="UnLockFailNoticeMobiles">
              <el-col :span="20">
                <el-tag
                  :key="nmobile"
                  v-for="(nmobile, nindex) in form.UnLockFailNoticeMobiles"
                  closable
                  :disable-transitions="false"
                  @close="handleNMobileClose(nindex)"
                >
                  {{ nmobile }}
                </el-tag>
                <el-input
                  class="input-new-tag"
                  v-if="nMobileVisible"
                  v-model="nMobileValue"
                  ref="saveTagInput"
                  size="small"
                  @keyup.enter.native="handleNMobileConfirm"
                  @blur="handleNMobileConfirm"
                >
                </el-input>
                <el-button v-else class="button-new-tag" size="small" @click="showNMobileInput"
                  >+ 添 加</el-button
                >
              </el-col>
            </el-form-item>

            <el-form-item label="开启爽约黑名单" style="width: 40%" prop="IsUseBlack">
              <el-col :span="13">
                <el-switch v-model="form.IsUseBlack"> </el-switch>
              </el-col>
            </el-form-item>
            <el-form-item v-if="form.IsUseBlack" label="黑名单周期" style="width: 80%">
              <el-col :span="1">
                <span>最近</span>
              </el-col>
              <el-col :span="4">
                <el-form-item
                  prop="BlackCycleDays"
                  :rules="{ required: true, message: '请输入', trigger: 'blur' }"
                >
                  <el-input-number
                    v-model="form.BlackCycleDays"
                    :min="1"
                    :step="1"
                    size="small"
                    :precision="0"
                    :max="100000"
                    label="请输入时长"
                  ></el-input-number>
                </el-form-item>
              </el-col>
              <el-col :span="2">
                <span>天，爽约</span>
              </el-col>
              <el-col :span="4">
                <el-form-item
                  prop="BreakAppointCount"
                  :rules="{ required: true, message: '请输入', trigger: 'blur' }"
                >
                  <el-input-number
                    v-model="form.BreakAppointCount"
                    :min="1"
                    :step="1"
                    size="small"
                    :precision="0"
                    :max="100000"
                    label="请输入次数"
                  ></el-input-number>
                </el-form-item>
              </el-col>
              <el-col :span="4">
                <span>次，进入黑名单禁用</span>
              </el-col>
              <el-col :span="4">
                <el-form-item
                  prop="DisabledDays"
                  :rules="{ required: true, message: '请输入', trigger: 'blur' }"
                >
                  <el-input-number
                    v-model="form.DisabledDays"
                    :min="1"
                    :step="1"
                    size="small"
                    :precision="0"
                    :max="100000"
                    label="请输入禁用天数"
                  ></el-input-number>
                </el-form-item>
              </el-col>
              <el-col :span="1">
                <span>天</span>
              </el-col>
            </el-form-item>
            <el-form-item label="预约及取消规则" prop="RuleDesc">
              <quill-editor
                style="width: 80%"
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
      <el-dialog title="Banner" :visible.sync="bannerDialogVisible" width="40%">
        <el-form
          label-position="right"
          ref="bannerForm"
          label-width="100px"
          style="width: 90%"
          :model="bannerForm"
        >
          <el-form-item label="名称" prop="Title">
            <el-input v-model="bannerForm.Title"> </el-input>
          </el-form-item>
          <el-form-item label="跳转链接" prop="Url">
            <el-input v-model="bannerForm.Url"> </el-input>
          </el-form-item>

          <el-form-item label="图片" prop="Photo">
            <el-col :span="24">
              <custom-upload
                :height="290"
                :width="686"
                :ShowSty="{
                  width: 200,
                  height: 100
                }"
                fKey="Photo"
                v-model="bannerForm"
              ></custom-upload>
            </el-col>
          </el-form-item>
        </el-form>
        <span slot="footer" class="dialog-footer">
          <el-button @click="bannerDialogVisible = false">取 消</el-button>
          <el-button type="primary" @click="saveBanner">保 存</el-button>
        </span>
      </el-dialog>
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
.el-alert {
  width: 50% !important;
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
</style>
