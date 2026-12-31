<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box" v-if="!loading">
          <el-form ref="formData" :model="formData" label-width="180px">
            <!-- <el-form-item label="生效日期：" prop="EffectiveTime" class="wd-600">
              <el-date-picker v-model="formData.EffectiveTime" type="datetime" placeholder="选择日期时间"
                value-format="yyyy-MM-dd HH:mm:ss" format="yyyy-MM-dd HH:mm:ss">
              </el-date-picker>
            </el-form-item> -->

            <el-form-item label="适用卡级：" prop="cardLevel" style="width: 600px">
            <el-select
              v-model="formData.cardLevel"
              clearable
              placeholder="请选择适用会员卡级"
              style="width: 100%"
              @change="changeConfig"
            >
              <el-option
                v-for="item in memberCardList"
                :key="item.cardLevel"
                :label="item.title"
                :value="item.cardLevel"
              >
              </el-option>
            </el-select>
          </el-form-item>

            <el-form-item label="生效日期：">
                <custom-date-time
                  ref="custombeginEnd"
                  v-model="formData"
                  beginKey="effectiveStartTime"
                  endKey="effectiveEndTime"
                ></custom-date-time>
              </el-form-item>

            <el-form-item label="积分使用规则(平日)：" prop="weekdayIntegral" class="wd-600" :rules="[
              { validator: validateRule, trigger: 'change' }
            ]">
              <el-input v-model="formData.weekdayIntegral" placeholder="" style="width:100px"></el-input>&nbsp;&nbsp;积分=
              <el-input v-model="formData.weekdayAmount" style="width:100px"></el-input>&nbsp;&nbsp;元
            </el-form-item>
            <!-- <el-form-item label="最小兑换单位(平日)：" prop="weekdayMinIntegral" class="wd-600">
              <el-input v-model="formData.weekdayMinIntegral" placeholder="" style="width:100px"></el-input>&nbsp;&nbsp;积分
            </el-form-item> -->
            <el-form-item label="积分使用规则(非平日)：" prop="nonWeekdayIntegral" class="wd-600" :rules="[
              { validator: validateNonRule, trigger: 'change' }
            ]">
              <el-input v-model="formData.nonWeekdayIntegral" placeholder="" style="width:100px"></el-input>&nbsp;&nbsp;积分=
              <el-input v-model="formData.nonWeekdayAmount" style="width:100px"></el-input>&nbsp;&nbsp;元
            </el-form-item>
            <!-- <el-form-item label="最小兑换单位(非平日)：" prop="nonWeekdayMinIntegral" class="wd-600">
              <el-input v-model="formData.nonWeekdayMinIntegral" placeholder="" style="width:100px"></el-input>&nbsp;&nbsp;积分
            </el-form-item> -->
            <el-form-item label="当日最大限额：" prop="maxAmount" class="wd-600">
              <el-input v-model="formData.maxAmount" placeholder="" style="width:100px" type="Number"></el-input>
              &nbsp;&nbsp;元
            </el-form-item>
            <el-form-item label="单车每天积分消耗次数：" prop="maxTimesPerDay" class="wd-600">
              <el-input v-model="formData.maxTimesPerDay" placeholder="" style="width:100px" type="Number"></el-input>
              &nbsp;&nbsp;次
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="submitForm">保存</el-button>
              <el-button @click="$router.go(-1)" size="medium" class="wd-80">取消</el-button>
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

import { GetMemberCardConfig, GetPointRule, SavePointRule } from "@/api/shangjia-api";

export default {
  components: {
    customUpload,
    customDateTime,
    QuillEditor,
    coupon
  },
  data() {
    return {
      loading: false,
      memberCardList: [],
      formData: {
        id: 0,
        ruleNo: "",
        ruleStatus: "",
        cardLevel: "",
        cardName: "",
        effectiveStartTime: "",
        effectiveEndTime: "",
        weekdayIntegral: "",
        weekdayAmount: "",
        weekdayMinIntegral: "",
        nonWeekdayIntegral: "",
        nonWeekdayAmount: "",
        nonWeekdayMinIntegral: "",
        maxAmount: "",
        maxTimesPerDay: ""
      }
    };
  },
  mounted() {
    this.getMemberCardConfig()
    this.formData.id = this.$route.query.id || "0";
    if (this.formData.id > 0) {
      this.getPointRule();
    }
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    changeConfig(e) {
      console.log(e);
      debugger;
      this.memberCardList.forEach(element => {
        if (element.cardLevel == e) {
          this.formData.cardLevel = element.cardLevel;
          this.formData.cardName = element.title;
          debugger;
        }
      });
    },
    validateRule(rule, value, callback) {
      if (!this.formData.weekdayIntegral) {
        callback(new Error("请填写积分"));
      } else if (!this.formData.weekdayAmount) {
        callback(new Error("请填写金额"));
      } else {
        if(this.formData.weekdayIntegral / this.formData.weekdayAmount < 1){
          callback(new Error("检查到您的金额无法被积分整除，为了保证对账问题，请重新设置"));
        }
        callback();
      }
    },
    validateNonRule(rule, value, callback) {
      if (!this.formData.nonWeekdayIntegral) {
        callback(new Error("请填写积分"));
      } else if (!this.formData.nonWeekdayAmount) {
        callback(new Error("请填写金额"));
      } else {
        if(this.formData.nonWeekdayIntegral / this.formData.nonWeekdayAmount < 1){
          callback(new Error("检查到您的金额无法被积分整除，为了保证对账问题，请重新设置"));
        }
        callback();
      }
    },
    getMemberCardConfig(){
      GetMemberCardConfig({ MallID: this.mallId })
        .then(response => {
          if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          this.memberCardList = response.d.data;
          }
        })
        .catch(() =>{});
    },
    getPointRule() {
      this.loading = true
      GetPointRule({ Id: this.formData.id, MallID: this.mallId })
        .then(response => {
          if (response.m == 1) {
            if (response.d.bizCode == 1) {
              this.loading = false
              if (response.d.data) {
                this.formData = response.d.data;
              }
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
          debugger;
          SavePointRule(this.formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    // this.getAmountExchangeRule()
                    this.$router.go(-1);
                  }
                });
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.e);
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
  

