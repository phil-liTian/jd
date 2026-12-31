<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box" v-if="!loading">
          <el-form ref="formData" :model="formData" label-width="180px">
            <el-form-item label="生效日期" prop="effectiveTime" class="wd-600"
              :rules="{ required: true, message: '选择生效日期', trigger: 'blur' }">
              <el-date-picker v-model="formData.effectiveTime" type="datetime" placeholder="选择日期时间"
                value-format="yyyy-MM-dd HH:mm:ss" format="yyyy-MM-dd HH:mm:ss">
              </el-date-picker>
            </el-form-item>
            <el-form-item label="积分换算规则：" prop="originPoints" class="wd-600" :rules="[
              { validator: validateRule, trigger: 'change' }
            ]">
              <el-input-number v-model="formData.originPoints" :min="1" :precision="0" :step="1"
                style="width:120px"></el-input-number>
              &nbsp;&nbsp;积分=
              <el-input-number v-model="formData.destPoints" :min="1" :precision="0" :step="1"
                style="width:120px"></el-input-number>
              &nbsp;&nbsp;
              <el-input v-model="formData.destType" style="width:100px"></el-input>
            </el-form-item>
            <el-form-item label="最小兑换单位：" prop="minExUnit" class="wd-600"
              :rules="{ required: true, message: '录入最小兑换单位', trigger: 'blur' }">
              <el-input-number v-model="formData.minExUnit" :min="1" :precision="0" :step="1"
                style="width:120px"></el-input-number>&nbsp;&nbsp;积分
            </el-form-item>
            <el-form-item label="兑换限制：" prop="limitType" class="wd-600">
              <el-radio-group v-model="formData.limitType">
                <el-radio :label="0">不限</el-radio>
                <el-radio :label="1">每日</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item prop="limitNum" class="wd-600" v-if="formData.limitType == 1"
              :rules="[{ required: true, message: '请填写限制次数', trigger: 'blur' }]">
              <el-input-number v-model="formData.limitNum" :min="1" :precision="0" :step="1"
                style="width:120px"></el-input-number>&nbsp;&nbsp;次
            </el-form-item>
            <el-form-item label="用户单次最低兑换：" prop="minPointsPre" class="wd-600"
              :rules="{ required: true, message: '录入用户使用限制', trigger: 'blur' }">
              <el-input-number v-model="formData.minPointsPre" :min="1" :precision="0" :step="1"
                style="width:120px"></el-input-number>&nbsp;&nbsp;积分/次
            </el-form-item>
            <el-form-item label="用户单次最多兑换：" prop="maxPointsPre" class="wd-600"
              :rules="{ required: true, message: '录入用户使用限制', trigger: 'blur' }">
              <el-input-number v-model="formData.maxPointsPre" :min="1" :precision="0" :step="1"
                style="width:120px"></el-input-number>&nbsp;&nbsp;积分/次
            </el-form-item>
            <el-form-item label="兑换规则：" prop="exchangeRules">
              <quill-editor id="ydg01" ref="text" v-model="formData.exchangeRules" class="myQuillEditor wd-500"
                :height="220"></quill-editor>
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
import { mapGetters } from "vuex";
import QuillEditor from "@/components/QuillEditor";
import { exchangeRuleDetail, updateExchangeRule } from "@/api/common";

export default {
  components: {
    customDateTime,
    QuillEditor
  },
  data() {
    return {
      loading: false,
      formData: {
        id: 0,
        effectiveTime: null,
        originPoints: "",
        originType: "",
        destPoints: "",
        destType: "",
        minExUnit: "",
        limitType: 0,
        limitNum: 0,
        maxPointsPre: "",
        minPointsPre: "",
        exchangeRules:""
      }
    };
  },
  mounted() {
    // this.formData.id = this.$route.query.id || "0";
    this.getExchangeRuleDetail();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    validateRule(rule, value, callback) {
      if (!this.formData.originPoints) {
        callback(new Error("请填写积分"));
      } else if (!this.formData.destPoints) {
        callback(new Error("请填写目前积分"));
      } else if (!this.formData.destType) {
        callback(new Error("请填写兑换目标类型"));
      }
      else {
        callback();
      }
    },
    getExchangeRuleDetail() {
      this.loading = true
      exchangeRuleDetail({ MallID: this.mallId })
        .then(response => {
          this.loading = false
          if (response.m == 1) {
            if (response.d.bizCode == 1 && response.d.data) {
              this.formData = response.d.data;
            }
          }
        })
        .catch(() => { });
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {
          this.formData.mallId = this.mallId;
          updateExchangeRule(this.formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    this.getExchangeRuleDetail()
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
  