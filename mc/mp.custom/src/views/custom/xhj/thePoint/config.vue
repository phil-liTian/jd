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
              label="兑换活动时间："
              prop="StartTime"
              :rules="[{ required: true, message: '请选择兑换活动时间', trigger: 'blur' }]"
            >
              <custom-date-time
                ref="custombeginEnd"
                v-model="formData"
                beginKey="StartTime"
                endKey="EndTime"
              ></custom-date-time>
            </el-form-item>
            <el-form-item
              label="兑换比例："
              prop="Bonus"
              style="color: #606266;"
              :rules="[{ required: true, message: '请输入积分', trigger: 'blur' }]"
            >
              <el-form-item
                :rules="[
                  { required: true, message: '请输入积分', trigger: 'blur' },
                  {
                    validator: this.validatePositiveInteger,
                    trigger: 'blur',
                    message: '请输入有效的积分'
                  }
                ]"
                label-width="0"
                style="display: inline-block;margin-bottom: 0;"
                prop="Bonus"
              >
                <el-input v-model="formData.Bonus" placeholder="" style="width:80px"></el-input>
              </el-form-item>
              &nbsp;&nbsp;积分&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;兑换&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
              <el-form-item
                :rules="[
                  { required: true, message: '请输入the point积分', trigger: 'blur' },
                  {
                    validator: this.validatePositiveInteger,
                    trigger: 'blur',
                    message: '请输入有效的the point积分'
                  }
                ]"
                label-width="0"
                style="display: inline-block;margin-bottom: 0;"
                prop="ThePoint"
              >
                <el-input v-model="formData.ThePoint" style="width:80px"></el-input>
              </el-form-item>
              &nbsp;&nbsp;the
              point积分&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;等于&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
              <el-form-item
                :rules="[
                  { required: true, message: '请输入港币', trigger: 'blur' },
                  { validator: this.validateAmount, trigger: 'blur', message: '请输入有效的港币值' }
                ]"
                label-width="0"
                style="display: inline-block;margin-bottom: 0;"
                prop="HKDollar"
              >
                <el-input v-model="formData.HKDollar" style="width:80px"></el-input>
              </el-form-item>
              &nbsp;&nbsp;港币
            </el-form-item>
            <el-form-item
              label="单次最低起兑值："
              prop="MinBonus"
              class="wd-600"
              :rules="[
                { required: true, message: '请输入单次最低起兑值', trigger: 'blur' },
                {
                  validator: this.validatePositiveInteger,
                  trigger: 'blur',
                  message: '请输入有效的积分'
                }
              ]"
            >
              <el-input v-model="formData.MinBonus" placeholder="" style="width:80px"></el-input>
            </el-form-item>
            <el-form-item
              label="单次最高兑换值："
              prop="MaxBonus"
              class="wd-600"
              :rules="[
                { required: true, message: '请输入单次最高兑换值', trigger: 'blur' },
                {
                  validator: this.validatePositiveInteger,
                  trigger: 'blur',
                  message: '请输入有效的积分'
                }
              ]"
            >
              <el-input v-model="formData.MaxBonus" placeholder="" style="width:80px"></el-input>
            </el-form-item>
            <el-form-item label="指定BI标签用户不能兑换：" prop="ExcludeBiTag" class="wd-1000">
              <el-select v-model="formData.ExcludeBiTag" clearable style="width:100%">
                <el-option
                  v-for="item in BITag"
                  :key="(item.group||'')+'-'+item.name"
                  :label="(item.group||'')+'-'+item.name"
                  :value="(item.group||'')+'-'+item.name"
                >
                </el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="兑换限制：" prop="" class="wd-600" style="color: #606266;">
              <div>
                <el-row
                  :gutter="24"
                  style=" display: flex;
  justify-content: center;    text-align: center;"
                >
                  <el-col :span="5">&nbsp;</el-col>
                  <el-col :span="8">可兑换积分上限</el-col>
                  <el-col :span="8">可兑换次数上限</el-col>
                </el-row>
                <el-row
                  :gutter="24"
                  style=" display: flex;
  justify-content: center;    text-align: center;"
                >
                  <el-col :span="5">每人每天</el-col>
                  <el-col :span="8">
                    <el-form-item
                      label=""
                      prop="LimitDay.Bonus"
                      label-width="0"
                      :rules="[
                        {
                          validator: this.validatePositiveInteger,
                          trigger: 'blur',
                          message: '请输入有效的积分'
                        }
                      ]"
                    >
                      <el-input
                        v-model="formData.LimitDay.Bonus"
                        placeholder=""
                        style="width:80px"
                      ></el-input>
                    </el-form-item>
                  </el-col>
                  <el-col :span="8"
                    ><el-form-item
                      label=""
                      prop="LimitDay.Number"
                      label-width="0"
                      :rules="[
                        {
                          validator: this.validatePositiveInteger,
                          trigger: 'blur',
                          message: '请输入有效的次数'
                        }
                      ]"
                    >
                      <el-input
                        v-model="formData.LimitDay.Number"
                        placeholder=""
                        style="width:80px"
                      ></el-input> </el-form-item
                  ></el-col>
                </el-row>
                <el-row
                  :gutter="24"
                  style=" display: flex;
  justify-content: center;    text-align: center;"
                >
                  <el-col :span="5">每人每月</el-col>
                  <el-col :span="8">
                    <el-form-item
                      label=""
                      prop="LimitMonth.Bonus"
                      label-width="0"
                      :rules="[
                        {
                          validator: this.validatePositiveInteger,
                          trigger: 'blur',
                          message: '请输入有效的积分'
                        }
                      ]"
                    >
                      <el-input
                        v-model="formData.LimitMonth.Bonus"
                        placeholder=""
                        style="width:80px"
                      ></el-input>
                    </el-form-item>
                  </el-col>
                  <el-col :span="8"
                    ><el-form-item
                      label=""
                      prop="LimitMonth.Number"
                      label-width="0"
                      :rules="[
                        {
                          validator: this.validatePositiveInteger,
                          trigger: 'blur',
                          message: '请输入有效的次数'
                        }
                      ]"
                    >
                      <el-input
                        v-model="formData.LimitMonth.Number"
                        placeholder=""
                        style="width:80px"
                      ></el-input> </el-form-item
                  ></el-col>
                </el-row>
                <el-row
                  :gutter="24"
                  style=" display: flex;
  justify-content: center;    text-align: center;"
                >
                  <el-col :span="5">每人每季</el-col>
                  <el-col :span="8">
                    <el-form-item
                      label=""
                      prop="LimitQuarter.Bonus"
                      label-width="0"
                      :rules="[
                        {
                          validator: this.validatePositiveInteger,
                          trigger: 'blur',
                          message: '请输入有效的积分'
                        }
                      ]"
                    >
                      <el-input
                        v-model="formData.LimitQuarter.Bonus"
                        placeholder=""
                        style="width:80px"
                      ></el-input>
                    </el-form-item>
                  </el-col>
                  <el-col :span="8"
                    ><el-form-item
                      label=""
                      prop="LimitQuarter.Number"
                      label-width="0"
                      :rules="[
                        {
                          validator: this.validatePositiveInteger,
                          trigger: 'blur',
                          message: '请输入有效的次数'
                        }
                      ]"
                    >
                      <el-input
                        v-model="formData.LimitQuarter.Number"
                        placeholder=""
                        style="width:80px"
                      ></el-input> </el-form-item
                  ></el-col>
                </el-row>
              </div>
            </el-form-item>
            <el-form-item
              label="兑换规则："
              :rules="[{ required: true, message: '请输入兑换规则', trigger: 'blur' }]"
              prop="Rule"
            >
              <quill-editor
                id="ydg01"
                ref="text"
                maxlength="15000"
                :value="formData.Rule"
                v-model="formData.Rule"
                class="myQuillEditor wd-700"
              />
            </el-form-item>
            <el-form-item label="分享标题：" prop="ShareContent.Title" class="wd-700">
              <el-input v-model="formData.ShareContent.Title" placeholder=""></el-input>
            </el-form-item>
            <el-form-item label="分享图片：" prop="ShareImage" class="wd-700">
              <customUpload
                :ShowSty="{ width: 250, height: 200 }"
                :height="400"
                :width="500"
                :check="true"
                fKey="ShareImage"
                v-model="formData"
              >
              </customUpload>
            </el-form-item>
            <el-form-item
              label="注册同意函："
              :rules="[{ required: true, message: '请输入注册同意函', trigger: 'blur' }]"
              prop="RegisterAgreement"
            >
              <quill-editor
                id="ydg02"
                ref="text"
                maxlength="15000"
                :value="formData.RegisterAgreement"
                v-model="formData.RegisterAgreement"
                class="myQuillEditor wd-700"
              />
            </el-form-item>
            <el-form-item
              label="兑换同意函："
              :rules="[{ required: true, message: '请输入兑换同意函', trigger: 'blur' }]"
              prop="ExchangeAgreement"
            >
              <quill-editor
                id="ydg03"
                ref="text"
                maxlength="15000"
                :value="formData.ExchangeAgreement"
                v-model="formData.ExchangeAgreement"
                class="myQuillEditor wd-700"
              />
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
// import customUpload from "@/components/customUpload";
import customUpload from "@/components/customUpload/customCropper";
import { mapGetters } from "vuex";

import { getExchangeConfig, updateExchangeConfig,getMallBITag } from "@/api/xhj-api";

export default {
  components: {
    customDateTime,
    QuillEditor,
    customUpload
  },
  data() {
    return {
      loading: false,
      formData: {
        Bonus: null,
        LimitDay: {
          Number: null,
          Bonus: null
        },
        LimitMonth: {
          Number: null,
          Bonus: null
        },
        LimitQuarter: {
          Number: null,
          Bonus: null
        },
        ShareContent: {
          Title: "",
          Image: ""
        },
        ShareImage: ""
      },
      BITag:[]
    };
  },
  mounted() {
    this.getExchangeConfig();
    getMallBITag({MallID:this.mallId}).then(res=>{
      if(res.d&&res.d.data){
             this.BITag=res.d.data
      }
      console.log(this.BITag)
    });
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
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
    getExchangeConfig() {
      getExchangeConfig({ MallID: this.mallId })
        .then(response => {
          if (response.m == 1) {
            if (response.d.bizCode == 1 && response.d.data) {
              response.d.data.ShareContent = response.d.data.ShareContent ?? {
                Title: "",
                Image: ""
              };
              response.d.data.ShareImage = response.d.data.ShareContent.Image;
              response.d.data.LimitDay = response.d.data.LimitDay ?? {
                Number: null,
                Bonus: null
              };
              response.d.data.LimitMonth = response.d.data.LimitMonth ?? {
                Number: null,
                Bonus: null
              };
              response.d.data.LimitQuarter = response.d.data.LimitQuarter ?? {
                Number: null,
                Bonus: null
              };
              this.formData = _.cloneDeep(response.d.data);
            } else {
            }
          } else {
          }
        })
        .catch(() => {});
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {
          console.log("this.formData", this.formData);
          if (this.formData.ShareImage) {
            this.formData.ShareContent.Image = this.formData.ShareImage;
          }
          this.formData.MallID = this.mallId;
          updateExchangeConfig(this.formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    getExchangeConfig();
                    //this.$router.go(-1);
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
</style>
