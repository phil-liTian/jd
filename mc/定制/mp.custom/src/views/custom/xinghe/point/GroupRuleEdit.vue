<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
          <h1 style="font-size:18px">积分抵现全局配置</h1>
        <!-- <span style="font-size:12px">以下规则由集团层维护，项目层只读</span> -->
      </div>

      <div class="mg-con-box">
        <div class="mg-edit-box" v-if="!loading">
          <el-form ref="formData" :model="formData" label-width="180px" :rules="rules">

            <el-form-item label="积分抵现比例：" label-width="170px" v-if="formData.groupCardRules.length !== 0">
              <el-table :data="formData.groupCardRules" border style="width: 400px;">
                <el-table-column prop="CardTitle" label="会员等级" width="140px" show-overflow-tooltip>
                </el-table-column>
                <el-table-column prop="cashInRatio" label="抵现比例" width="260px" show-overflow-tooltip>
                  <template slot-scope="{ row }">
                    <el-input v-model="row.cashInRatio" style="width:120px"
                      type="Number"></el-input>
                    <span> = 1元 </span>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>

            <el-form-item label="整单抵扣比例：" prop="orderDeductionRatio" class="wd-600">
              <div>
                <el-input @input="limitInput($event, 'orderDeductionRatio')" v-model="formData.orderDeductionRatio"
                placeholder="请输入折扣百分比" style="width:140px" type="Number"></el-input>
              </div>
              <span style="color: #c0c0c0">集团层设置整单抵扣比例的上限，项目层不可高于此比例</span>
            </el-form-item>

            <el-form-item label="最低订单金额值：" prop="minOrderAmount" class="wd-600">
              <div>
                <el-input @input="limitInput($event, 'minOrderAmount')" v-model="formData.minOrderAmount"
                placeholder="0表示不限制" style="width:140px" type="Number"></el-input>
              </div>
              <span style="color: #c0c0c0">集团层设置最低订单金额，项目层不可低于此比例</span>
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
import { mapGetters } from "vuex";

import { GetIntegralDeductionGroupRule, UpdateIntegralDeductionGroupRule } from "@/api/xinghePoint-api";

export default {
  components: {
  },
  data() {
    const validatorNumber = (rule, value, callback) => {
      // 包含小数的数字
      let reg = /^[+-]?(0|([1-9]\d*))(\.\d+)?$/g;

      if (value === "") {
        callback(new Error());
      } else if (!reg.test(value)) {
        callback(new Error());
      } else {
        callback();
      }
    };
    return {
      rules: {
        orderDeductionRatio: [
          {
            required: true,
            validator: validatorNumber,
            message: "请输入整单折扣比例",
            trigger: "blur"
          }
        ],
        minOrderAmount: [
          {
            required: true,
            validator: validatorNumber,
            message: "请输入最低订单金额",
            trigger: "blur"
          }
        ],
      },
      loading: true,
      formData: {
        id: 0,
        status: "",
        orderDeductionRatio: "",
        minOrderAmount: "",
        groupCardRules: []
      }
    };
  },
  mounted() {
    this.formData.groupID = this.$route.query.mgroupID || "0";
    this.getPointRule();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    /**
     * @param {string} value - 输入的值
     * @param {string} name - 匹配的对象属性
     */
    limitInput(value, name) {
      this.formData[name] =
        ("" + value) // 第一步：转成字符串
          .replace(/[^\d]+/g, "") // 第二步：把不是数字的字符过滤掉
          .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
          .match(/^\d+/g)[0] || ""; // 第四步：匹配以数字开头的部分

      if (name == "orderDeductionRatio") {
        // 第五步：将结果限制在 100 以内
        if (this.formData[name] !== "") {
          const numValue = parseInt(this.formData[name], 10);
          if (numValue > 100) {
            this.formData[name] = "100"; // 如果大于100，则设为100
          }
        }
      } else {
        if (this.formData[name].length >= 10) {
          this.formData[name] = this.formData[name].slice(0, 9);
        }
      }

    },
    getPointRule() {
      this.loading = true
      this.formData.groupID = this.$route.query.mgroupID || "0";
      GetIntegralDeductionGroupRule({ groupID: this.formData.groupID, id: this.formData.id })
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
          this.formData.groupID = this.$route.query.mgroupID || "0";
          this.formData.id = "0";

          if (this.formData.orderDeductionRatio > 100 || this.formData.orderDeductionRatio <= 0) {
            this.$message.error("整单抵扣比率不能大于100或小于等于0");
            return false;
          }

          for (let item in this.formData.groupCardRules) {
            if (this.isNullOrEmpty(this.formData.groupCardRules[item].cashInRatio)) {
              this.$message.error(this.formData.groupCardRules[item].cardTitle + "抵现比例" + "不能为空");
              return false
            }
            if (this.formData.groupCardRules[item].cashInRatio <= 0) {
              this.$message.error(this.formData.groupCardRules[item].cardTitle + "抵现比例" + "必须大于0");
              return false
            }
          }
          UpdateIntegralDeductionGroupRule(this.formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1 && res.d.data) {
                var result = res.d.data;
                if (result) {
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
    },
    //判断是否为空字符或null
    isNullOrEmpty(value) {
      if (value == null || String.prototype.trim.call(value) === "") {
        return true;
      }
      else {
        return false;
      }
    }
  }
};
</script>