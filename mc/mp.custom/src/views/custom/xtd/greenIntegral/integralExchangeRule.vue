<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box" v-if="!loading">
          <el-form ref="formData" :model="formData" label-width="180px">
            <el-form-item label="生效日期" prop="EffectiveTime" class="wd-600">
              <el-date-picker v-model="formData.EffectiveTime" type="datetime" placeholder="选择日期时间"
                value-format="yyyy-MM-dd HH:mm:ss" format="yyyy-MM-dd HH:mm:ss">
              </el-date-picker>
            </el-form-item>
            <el-form-item label="积绿心换算规则：" prop="Integral" class="wd-600" :rules="[
              { validator: validateRule, trigger: 'change' }
            ]">
              <el-input v-model="formData.Integral" placeholder="" style="width:80px"></el-input>&nbsp;&nbsp;积分=
              <el-input v-model="formData.GreenIntegral" style="width:80px"></el-input>&nbsp;&nbsp;绿心
            </el-form-item>
            <el-form-item label="最小兑换单位：" prop="MinIntegral" class="wd-600">
              <el-input v-model="formData.MinIntegral" placeholder="" style="width:80px"></el-input>&nbsp;&nbsp;积分
            </el-form-item>
            <el-form-item label="兑换限制：" prop="LimitType" class="wd-600">
              <el-radio-group v-model="formData.LimitType">
                <el-radio :label="0">不限</el-radio>
                <el-radio :label="1">每日</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item prop="LimitNum" class="wd-600" v-if="formData.LimitType == 1"
              :rules="[{ required: true, message: '请填写限制次数', trigger: 'blur' }]">
              <el-input v-model="formData.LimitNum" placeholder="" style="width:80px" type="Number"></el-input>&nbsp;&nbsp;次
            </el-form-item>
            <el-form-item label="用户最多可使用：" prop="MaxIntegral" class="wd-600">
              <el-input v-model="formData.MaxIntegral" placeholder="" style="width:100px" type="Number"></el-input>&nbsp;&nbsp;积分/次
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

import { getGreenIntegralExchangeRule, updateGreenIntegralExchangeRule } from "@/api/xtd-api";

export default {
  components: {
    customUpload,
    customDateTime,
    QuillEditor,
    coupon
  },
  data() {
    return {
      loading:false,
      formData: {
        ID: 0,
        RuleLevel: 1,
        RuleName: "",
        EffectiveTime: "",
        Integral: "",
        GreenIntegral: "",
        MinIntegral: "",
        MaxIntegral: "",
        LimitType: 0,
        LimitNum: "",
      }
    };
  },
  mounted() {
    // this.formData.id = this.$route.query.id || "0";
    this.getGreenIntegralExchangeRule();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    validateRule(rule, value, callback) {
      if (!this.formData.Integral) {
        callback(new Error("请填写积分"));
      } else if (!this.formData.GreenIntegral) {
        callback(new Error("请填写绿心"));
      } else {
        callback();
      }
    },
    getGreenIntegralExchangeRule() {
      this.loading=true
      getGreenIntegralExchangeRule({ MallID: this.mallId })
        .then(response => {
          if (response.m == 1) {
            if (response.d.bizCode == 1 && response.d.data) {
              this.loading=false
              this.formData = response.d.data;
            } else {
              this.$message.error(response.d.msg);
            }
          } else {
            this.$message.error(response.e);
          }
        })
        .catch(() => { });
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {
          this.formData.mallId = this.mallId;
          updateGreenIntegralExchangeRule(this.formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    this.getGreenIntegralExchangeRule()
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
