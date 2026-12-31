<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box" v-if="!loading">
          <el-form ref="formData" :model="formData" label-width="180px">
            <el-form-item
              label="券活动名称："
              prop="Name"
              class="wd-600"
              :rules="[{ required: true, message: '请填写券活动名称', trigger: 'blur' }]"
            >
              <el-input v-model="formData.Name" placeholder="请填写券活动名称"></el-input>
            </el-form-item>
              <el-form-item
              label="券简介："
              prop="Blurb"
              class="wd-600"
            >
              <el-input v-model="formData.Blurb" placeholder="请填写券简介"></el-input>
            </el-form-item>
            <el-form-item
              label="券批次ID："
              prop="ThirdId"
              class="wd-600"
              :rules="[{ required: true, message: '请填写券批次ID', trigger: 'blur' }]"
            >
              <el-input v-model="formData.ThirdId" placeholder="请填写通道编号" :disabled="formData.Id>0"></el-input> 
              <div class="help-block" style="color: red;">请填写全民惠中对应券批次 ID</div>
            </el-form-item>
               <el-form-item
              label="优惠金额："
              prop="DiscountAmount"
              class="wd-600"
              :rules="[{ required: true, message: '请填写优惠金额', trigger: 'blur' }]"
            >
              <el-input-number v-model="formData.DiscountAmount" placeholder="请填写优惠金额" :min="0" :precision="2" :step="0.01"></el-input-number>
               <div class="help-block" style="color: red;">请填写全民惠中对应券优惠金额</div>
            </el-form-item>
            <el-form-item
              label="库存："
              prop="StockCount"
              class="wd-600"
              :rules="[{ required: true, message: '请填写库存', trigger: 'blur' }]"
            >
              <el-input-number v-model="formData.StockCount" placeholder="请填写库存" :disabled="formData.Id>0" :min="1" :step="1" :precision="0"></el-input-number>
            </el-form-item>
            <el-form-item
              label="列表图："
              prop="Thumbnail"
              class="wd-700"
              :rules="[{ required: true, message: '请选择列表图', trigger: 'blur' }]"
            >
              <customUpload
                :ShowSty="{ width: 150, height: 150 }"
                :height="750"
                :width="750"
                :check="true"
                fKey="Thumbnail"
                v-model="formData"
              >
              </customUpload>
            </el-form-item>
            <el-form-item
              label="详情图："
              prop="Pictures"
              class="wd-1000"
              :rules="[{ required: true, message: '请选择详情图', trigger: 'blur' }]"
            >
              <custom-batch-upload
                v-model="formData"
                :height="750"
                :width="750"
                :showStyWidth="150"
                :showStyHeight="150"
                fieldKey="Pictures"
              ></custom-batch-upload>
               <div class="help-block">图片尺寸：750px*750px；图片格式支持：PNG、JPG、JPEG；最大支持4M</div>
            </el-form-item>
            <el-form-item label="前端展示：" prop="">
              <el-radio-group v-model="formData.IsShow">
                <el-radio :label="true">展示</el-radio>
                <el-radio :label="false">隐藏</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="等级限制：" prop="IsCardTypeLimit">
              <el-switch v-model="formData.IsCardTypeLimit"> </el-switch>
              <div class="help-block">开启后仅限指定卡等级可买</div>
            </el-form-item>
            <el-form-item prop="CardTypeIds" v-if="formData.IsCardTypeLimit">
              <el-checkbox-group v-model="formData.CardTypeIds">
                <el-checkbox v-for="item in memberCardConfigData" :key="item.ID" :label="item.ID">
                  {{ item.Title }}
                </el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item prop="IsBITagLimit" label="标签限制：">
              <el-switch v-model="formData.IsBITagLimit"> </el-switch>
              <div class="help-block">开启后仅限指定标签可买</div>
            </el-form-item>
            <el-form-item class="wd-1000" prop="BITag" v-if="formData.IsBITagLimit" :rules="[
                  { required: true, message: '请选择标签', trigger: 'blur' }
                ]">
              <el-select v-model="formData.BITag" clearable style="width:100%" multiple>
                <template v-for="item in BITag">
                  <template v-if="item.customTags">
                    <el-option
                      v-for="subItem in item.customTags"
                      :key="(subItem.group || '') + '-' + subItem.name"
                      :label="(subItem.group || '') + '-' + subItem.name"
                      :value="(subItem.group?subItem.group+':':'')+ subItem.name"
                    >
                    </el-option>
                  </template>
                </template>
              </el-select>
            </el-form-item>
            <el-form-item prop="IsExchangeLimit" label="限购限制：">
              <el-switch v-model="formData.IsExchangeLimit"> </el-switch>
              <div class="help-block">开启后可设定限购规则</div>
            </el-form-item>
            <el-form-item v-if="formData.IsExchangeLimit">
              <el-form-item
                label="每日限购数量："
                prop="ExchangeLimit.LimitDay"
                class="wd-600"
                :rules="[
                  { required: true, message: '请输入每日限购数量', trigger: 'blur' }
                ]"
              >
                <el-input-number
                  v-model="formData.ExchangeLimit.LimitDay"
                  placeholder=""
                  style="width:150px"
                  :min="0" :step="1" :precision="0"
                ></el-input-number>
                <div class="help-block">每个自然日限制的总库存数，0不限制</div>
              </el-form-item>
              <el-form-item
                label="每人限购数量："
                prop="ExchangeLimit.LimitPerson"
                class="wd-600"
                :rules="[
                  { required: true, message: '请输入每人限购数量', trigger: 'blur' }
                ]"
              >
                <el-input-number
                  v-model="formData.ExchangeLimit.LimitPerson"
                  placeholder=""
                  style="width:150px"
                  :min="0" :step="1" :precision="0"
                ></el-input-number>
                <div class="help-block">每个人限制的总购买数，0不限制</div>
              </el-form-item>
              <el-form-item
                label="每人每日限购数量："
                prop="ExchangeLimit.LimitPersonByDay"
                class="wd-600"
                :rules="[
                  { required: true, message: '请输入每人每日限购数量', trigger: 'blur' }
                ]"
              >
                <el-input-number
                  v-model="formData.ExchangeLimit.LimitPersonByDay"
                  placeholder=""
                  style="width:150px"
                   :min="0" :step="1" :precision="0"
                ></el-input-number>
                <div class="help-block">每个人每天限制的购买数，0不限制</div>
              </el-form-item>
              <el-form-item label="每人N月一张：" class="wd-600" style="margin-bottom: 10px;">
                <el-switch v-model="formData.ExchangeLimit.IsCustomMonthConfig"> </el-switch>
              </el-form-item>
              <el-form-item label="" class="wd-600" label-width="180px" v-if="formData.ExchangeLimit.IsCustomMonthConfig">
                <el-form-item label="" style="margin-bottom: 10px;" :rules="[
                { required: true, message: '请选择日期', trigger: 'blur' }
              ]" prop="ExchangeLimit.PutInTime">
                  <div class="help-block" style="margin: 0 10px 0 0;">自</div>
                  <el-date-picker v-model="formData.ExchangeLimit.PutInTime" type="date" placeholder="选择日期">
                  </el-date-picker>
                  <div class="help-block">起</div>
                </el-form-item>
                <el-form-item label=""  :rules="[
                { required: true, message: '请选择', trigger: 'blur' }
              ]" prop="ExchangeLimit.MonthInterval">
                  <div class="help-block" style="margin: 0 10px 0 0;">每</div><el-select v-model="formData.ExchangeLimit.MonthInterval"
                    placeholder="请选择">
                    <el-option v-for="i in 12" :key="i" :label="i" :value="i">
                    </el-option>
                  </el-select>
                  <div class="help-block">月领取1张</div>
                </el-form-item>
              </el-form-item>
            </el-form-item>

            <el-form-item prop="HasMedal" label="勋章限制：">
              <el-switch v-model="formData.HasMedal"> </el-switch>
              <div class="help-block">开启后仅指定勋章可买</div>
            </el-form-item>
            <template v-if="formData.HasMedal">
              <el-form-item prop="MedalId" label="" :rules="[
                { required: true, message: '请选择勋章', trigger: 'blur' }
              ]">
                <el-select v-model="formData.MedalId" placeholder="请选择" clearable filterable>
                  <el-option v-for="item in medalList" :key="item.id" :label="item.name" :value="item.id">
                    {{ item.name }}
                  </el-option>
                </el-select>
              </el-form-item>
              <el-form-item label="" prop="MedalUrl" class="wd-1000">
                <div style="display: flex; align-items: center; width: 100%;">
                  <div class="help-block" style="margin-left: 0; margin-right: 10px; white-space: nowrap; color: #606266;">不满足勋章要求的跳转：</div>
                  <el-input v-model="formData.MedalUrl" placeholder="请输入跳转链接"></el-input>
                </div>
              </el-form-item>
            </template>

            <el-form-item
              label="积分："
              prop="Bonus"
              class="wd-600"
              :rules="[
                { required: true, message: '请输入积分', trigger: 'blur' },
                {
                  validator: this.validatePositiveInteger,
                  trigger: 'blur',
                  message: '请输入有效的积分'
                }
              ]"
            >
              <el-input-number v-model="formData.Bonus" :min="0" :step="1" :precision="0"></el-input-number>
            </el-form-item>
            <el-form-item
              label="券说明："
              :rules="[{ required: true, message: '请输入券说明', trigger: 'blur' }]"
              prop="Info"
            >
              <quill-editor
                id="ydg01"
                ref="text"
                maxlength="15000"
                :value="formData.Info"
                v-model="formData.Info"
                class="myQuillEditor wd-700"
              />
            </el-form-item>
            <el-form-item
              label="排序权重："
              prop="Rank"
              class="wd-600"
              :rules="[
                { required: true, message: '请输入排序权重', trigger: 'blur' }
              ]"
            >
              <el-input-number v-model="formData.Rank" :min="0" :step="1" :precision="0"></el-input-number>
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
import customDateTime from "@/components/customDateTimeV2";
import QuillEditor from "@/components/QuillEditor";
import customUpload from "@/components/customUpload/customCropper";
import customBatchUpload from "@/components/customBatchUpload";
import { MemberCardConfig, getMedalList } from "@/api/common";
import { mapGetters } from "vuex";

import { updateActivity, getActivity, getMallBITag } from "@/api/tianhuan-api";

export default {
  components: {
    customDateTime,
    QuillEditor,
    customUpload,
    customBatchUpload
  },
  data() {
    return {
      loading: false,
      formData: {
        Id: 0,
        Name: "",
        ThirdId: "",
        Bonus: null,
        StockCount: null,
        IsCardTypeLimit: false,
        CardTypeIds: [],
        IsBITagLimit: false,
        BITagLimit: [],
        IsExchangeLimit: false,
        ExchangeLimit: {
          LimitDay: null,
          LimitPersonByDay: null,
          LimitPerson: null,
          IsCustomMonthConfig:false,
          PutInTime:null,
          MonthInterval:1,
          MonthlyLimit:1,
        },
        Pictures: [],
        IsShow: true,
        Blurb:"",
        HasMedal:false,
        MedalId:null,
        MedalUrl:""
      },
      BITag: [],
      memberCardConfigData: [],
      medalList:[]
    };
  },
  mounted() {
    this.formData.Id = this.$route.query.id || 0;
    if (this.formData.Id > 0) {
      getActivity({ id: this.formData.Id, MallID: this.mallId })
        .then(response => {
          if (response.m == 1) {
            if (response.d.bizCode == 1 && response.d.data) {
              this.formData = response.d.data;
              this.formData.HasMedal = this.formData.HasMedal === true || this.formData.HasMedal === 1;
              this.formData.Id=0;
            } else {
              this.$message.error(response.d.msg);
            }
          } else {
            this.$message.error(response.e);
          }
        })
        .catch(() => {});
    }else{
        this.$message({
                  message: "参数异常",
                  type: "error",
                  onClose: () => {
                    this.$router.go(-1);
                  }
                });
    }
    //this.getExchangeConfig();
    this.getMemberCardConfig();
    getMallBITag({ MallID: this.mallId }).then(res => {
      if (res.d && res.d.data) {
        this.BITag = res.d.data;
      }
    });
    getMedalList({ MallID: this.mallId,type:1 }).then(res => {
      if (res.d && res.d.data) {
        this.medalList = res.d.data;
      }
    });
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    getMemberCardConfig() {
      MemberCardConfig({}).then(res => {
        if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          this.memberCardConfigData = res.d.data.sort((a, b) => {
            return a.CardLevel - b.CardLevel;
          });
        }
      });
    },
    validatePositiveInteger(rule, value, callback) {
      // 校验是否为正整数
      // 校验是否为正整数
      if (!value) {
        callback();
      } else if (!/^[1-9]\d*$/.test(value)) {
        // 正整数的正则表达式：不能以0开头，必须是数字
        callback(new Error(rule.message));
      } else {
        callback();
      }
    },
    validateAmount(rule, value, callback) {
      // 校验是否为有效的港币金额
      if (!value) {
        callback();
      } else if (!/^\d+(\.\d{1,2})?$/.test(value)) {
        callback(new Error(rule.message));
      } else {
        callback();
      }
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {
          console.log("this.formData", this.formData);
          if (!this.formData.IsCardTypeLimit) {
            this.formData.CardTypeIds = [];
          }
          if (!this.formData.IsBITagLimit) {
            this.formData.BITagLimit = [];
          }
          if (!this.formData.IsExchangeLimit) {
            this.formData.ExchangeLimit = null;
          }
          this.formData.MallID = this.mallId;
          updateActivity(this.formData).then(res => {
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
.portlet-title {
  margin-bottom: 10px;
  padding: 0 10px;
  background: #eee;
  color: #666;
  font-size: 16px;
  line-height: 40px;
}

.el-checkbox-button {
  margin: 20px 20px 20px 0;
}

.el-checkbox-button /deep/ .el-checkbox-button__inner {
  overflow: hidden;
  white-space: nowrap;
  text-overflow: ellipsis;
  display: inline-block;
  border: 1px solid #dcdfe6;
}
.help-block {
  font-size: 14px;
  color: #999;
  margin-left: 10px;
  display: inline-block;
}
</style>
