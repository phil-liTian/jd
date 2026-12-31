<template>
  <div>
    <div class="mg-l-10 mg-b-10">
      <el-row class="rule">
        <el-col :span="24">
          <span>*规则：</span>
          <ul>
            <li>1、空表示无上限;</li>            
            <li>2、项目每一积分/次数项要大于等于对应的个人每一积分/次数项；</li>
            <li>3、总积分/次数要大于等于下方所有积分/次数项总和</li>
            <li>4、积分值大于0时算为一次有效积分。</li>
          </ul>
          <el-button v-if="checkPermission('BonusLimit')" class="link_rule" type="primary" @click="goLimitRule2">消费积分上限升级规则</el-button>
        </el-col>
      </el-row>
    </div>
    <div class="content-box">
      <el-form ref="form" :model="form" :rules="rules">
        <el-table :data="form.list" ref="myTable" class="table">
          <el-table-column label="积分类型" prop="bonusActionCN"></el-table-column>
          <el-table-column label="项目每天积分上限（积分）" prop="totalBonusDay">
            <template slot-scope="scope">
              <el-form-item
                label-width="0px"
                :prop="'list.' + scope.$index + '.totalBonusDay'"
                :rules="getTotalBonusDayRules(scope.$index)"
              >
                <el-input v-model.number="scope.row.totalBonusDay" maxlength="13">
                  <template slot="append">积分</template>
                </el-input>
              </el-form-item>
            </template>
          </el-table-column>
          <el-table-column label="项目每天次数上限（次）" prop="totalTimesDay">
            <template slot-scope="scope">
              <el-form-item
                label-width="0px"
                :prop="'list.' + scope.$index + '.totalTimesDay'"
                :rules="getTotalTimesDayRules(scope.$index)"
              >
                <el-input v-model.number="scope.row.totalTimesDay" maxlength="10">
                  <template slot="append">次</template>
                </el-input>
              </el-form-item>
            </template>
          </el-table-column>
          <el-table-column label="个人每天积分上限（积分）" prop="totalBonusPerDay">
            <template slot-scope="scope">
              <el-form-item
                v-if="!isBonusActionAll(scope.row.bonusAction)"
                label-width="0px"
                :prop="'list.' + scope.$index + '.totalBonusPerDay'"
                :rules="getTotalBonusPerDayRules(scope.$index)"
              >
                <el-input v-model.number="scope.row.totalBonusPerDay" maxlength="13">
                  <template slot="append">积分</template>
                </el-input>
              </el-form-item>
              <span
                v-else
              >{{ !isBonusActionAll(scope.row.bonusAction) ? scope.row.totalBonusPerDay : "" }}</span>
            </template>
          </el-table-column>
          <el-table-column label="个人每天次数上限（次）" prop="totalTimesPerDay">
            <template slot-scope="scope">
              <el-form-item
                v-if="!isBonusActionAll(scope.row.bonusAction)"
                label-width="0px"
                :prop="'list.' + scope.$index + '.totalTimesPerDay'"
                :rules="getTotalTimesPerDayRules(scope.$index)"
              >
                <el-input v-model.number="scope.row.totalTimesPerDay" maxlength="10">
                  <template slot="append">次</template>
                </el-input>
              </el-form-item>
              <span
                v-else
              >{{!isBonusActionAll(scope.row.bonusAction) ? scope.row.totalTimesPerDay : "" }}</span>
            </template>
          </el-table-column>
          <el-table-column label="个人每月积分上限（积分）" prop="totalBonusPerMonth">
            <template slot-scope="scope">
              <el-form-item
                v-if="!isBonusActionAll(scope.row.bonusAction)"
                label-width="0px"
                :prop="'list.' + scope.$index + '.totalBonusPerMonth'"
                :rules="getTotalBonusPerMonthRules(scope.$index)"
              >
                <el-input v-model.number="scope.row.totalBonusPerMonth" maxlength="13">
                  <template slot="append">积分</template>
                </el-input>
              </el-form-item>
              <span
                v-else
              >{{ !isBonusActionAll(scope.row.bonusAction) ? scope.row.totalBonusPerMonth : "" }}</span>
            </template>
          </el-table-column>
          <el-table-column label="个人每月次数上限（次）" prop="totalTimesPerMonth">
            <template slot-scope="scope">
              <el-form-item
                v-if="!isBonusActionAll(scope.row.bonusAction)"
                label-width="0px"
                :prop="'list.' + scope.$index + '.totalTimesPerMonth'"
                :rules="getTotalTimesPerMonthRules(scope.$index)"
              >
                <el-input v-model.number="scope.row.totalTimesPerMonth" maxlength="10">
                  <template slot="append">次</template>
                </el-input>
              </el-form-item>
            </template>
          </el-table-column>
        </el-table>
        <div class="bottom-button">
          <el-row>
            <el-col :span="24" v-if="checkPermission('BonusLimitEdit')">
              <el-button
                type="primary"
                @click="submit('form')"
                size="medium"
                :disabled="disabled"
              >提交</el-button>
              <el-button size="medium" @click="cancel" v-if="showCancel" :disabled="disabled">取消</el-button>
            </el-col>
          </el-row>
        </div>
      </el-form>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { getBonusLimits, updateBonusLimit } from "@/api/pointrule";
import { bonusActionEnum } from "@/utils/enum/enums";
export default {
  name: "pointUpperLimitPart",
  props: {
    showCancel: {
      type: Boolean,
      default: true,
    },
  },
  data() {
    //正整数校验
    let checkTotalDay = (rule, value, callback) => {
      if (!this.isNullOrEmpty(value)) {
        if (!Number.isInteger(value) || value < 0) {
          return callback(new Error("请输入正整数"));
        }
      }
      callback();
    };
    //正整数最大值校验（次数）
    let checkTotalDayMax = (rule, value, callback) => {
      if (!this.isNullOrEmpty(value)) {
        if (Number(value) > 2000000000) {
          return callback(new Error("值范围在1-2000000000"));
        }
      }
      callback();
    };

    //个人积分上限小于项目积分上限校验【个人每天上限不能大于项目每天上限】
    let checkBonusPersonLeMall = (rule, value, callback) => {
      if (!this.isNullOrEmpty(value)) {
        let index = this.getFormListIndex(rule.fullField);
        let totalBonusDay = this.form.list[index].totalBonusDay;
        if (!this.isNullOrEmpty(totalBonusDay)) {
          if (
            Number(this.form.list[index].totalBonusPerDay) >
            Number(totalBonusDay)
          ) {
            return callback(new Error("个人积分要小于项目积分"));
          }
        }
      }
      callback();
    };
    //个人次数上限小于项目次数上限校验【个人每天上限不能大于项目每天上限】
    let checkCountPersonLeMall = (rule, value, callback) => {
      if (value !== "" && value !== null && value !== undefined) {
        let index = this.getFormListIndex(rule.fullField);
        let totalTimesDay = this.form.list[index].totalTimesDay;
        if (!this.isNullOrEmpty(totalTimesDay)) {
          if (
            Number(this.form.list[index].totalTimesPerDay) >
            Number(totalTimesDay)
          ) {
            return callback(new Error("个人次数要小于项目次数"));
          }
        }
      }
      callback();
    };

    //个人积分上限小于个人每月积分上限校验【个人每天上限不能大于个人每月上限】
    let checkBonusPersonLeMonth = (rule, value, callback) => {
      if (!this.isNullOrEmpty(value)) {
        let index = this.getFormListIndex(rule.fullField);
        let totalBonusPerMonth = this.form.list[index].totalBonusPerMonth;
        if (!this.isNullOrEmpty(totalBonusPerMonth)) {
          if (
            Number(this.form.list[index].totalBonusPerDay) >
            Number(totalBonusPerMonth)
          ) {
            return callback(new Error("个人积分要小于个人每月"));
          }
        }
      }
      callback();
    };
    //个人次数上限小于个人每月次数上限校验【个人每天上限不能大于个人每月上限】
    let checkCountPersonLeMonth = (rule, value, callback) => {
      if (value !== "" && value !== null && value !== undefined) {
        let index = this.getFormListIndex(rule.fullField);
        let totalTimesPerMonth = this.form.list[index].totalTimesPerMonth;
        if (!this.isNullOrEmpty(totalTimesPerMonth)) {
          if (
            Number(this.form.list[index].totalTimesPerDay) >
            Number(totalTimesPerMonth)
          ) {
            return callback(new Error("个人次数要小于个人每月"));
          }
        }
      }
      callback();
    };

    //项目每天数量上限总积分校验【单个积分类型的上限值不能大于全部类型的上限值】
    let checkSumBonusDay = (rule, value, callback) => {
      let param = this.getUpdateRequest();
      if (!this.isNullOrEmpty(param.bonusSum) && !this.isNullOrEmpty(value)) {
        if (Number(param.bonusSum) < Number(value)) {
          return callback(new Error("单类型积分要小于全部"));
        }
      }
      callback();
    };
    //项目每天次数上限总次数校验【单个积分类型的上限值不能大于全部类型的上限值】
    let checkSumDay = (rule, value, callback) => {
      let param = this.getUpdateRequest();
      if (
        !this.isNullOrEmpty(param.bonusSumLimit) &&
        !this.isNullOrEmpty(value)
      ) {
        if (Number(param.bonusSumLimit) < Number(value)) {
          return callback(new Error("单类型次数要小于全部"));
        }
      }
      callback();
    };

    //商户上限值校验【单个商户的上限值不能大于全部商户的上限值】
    let checkShopTotalBonusDay = (rule, value, callback) => {
      let param = this.getUpdateRequest();
      if (!this.isNullOrEmpty(param.cost) && !this.isNullOrEmpty(value)) {
        if (Number(param.cost) < Number(value)) {
          return callback(new Error("单商户要小于全部商户"));
        }
      }
      callback();
    };
    //商户上限值校验【单个商户的上限值不能大于全部商户的上限值】
    let checkShopTotalBonusPerDay = (rule, value, callback) => {
      let param = this.getUpdateRequest();
      if (!this.isNullOrEmpty(param.costPer) && !this.isNullOrEmpty(value)) {
        if (Number(param.costPer) < Number(value)) {
          return callback(new Error("单商户要小于全部商户"));
        }
      }
      callback();
    };
    //商户上限值校验【单个商户的上限值不能大于全部商户的上限值】
    let checkShopTotalTimesDay = (rule, value, callback) => {
      let param = this.getUpdateRequest();
      if (!this.isNullOrEmpty(param.costLimit) && !this.isNullOrEmpty(value)) {
        if (Number(param.costLimit) < Number(value)) {
          return callback(new Error("单商户要小于全部商户"));
        }
      }
      callback();
    };
    //商户上限值校验【单个商户的上限值不能大于全部商户的上限值】
    let checkShopTotalTimesPerDay = (rule, value, callback) => {
      let param = this.getUpdateRequest();
      if (
        !this.isNullOrEmpty(param.costPerLimit) &&
        !this.isNullOrEmpty(value)
      ) {
        if (Number(param.costPerLimit) < Number(value)) {
          return callback(new Error("单商户要小于全部商户"));
        }
      }
      callback();
    };
    //商户上限值校验【单个商户的上限值不能大于全部商户的上限值】
    let checkShopTotalTimesPerMonth = (rule, value, callback) => {
      let param = this.getUpdateRequest();
      if (
        !this.isNullOrEmpty(param.costPerLimitMonth) &&
        !this.isNullOrEmpty(value)
      ) {
        if (Number(param.costPerLimitMonth) < Number(value)) {
          return callback(new Error("单商户要小于全部商户"));
        }
      }
      callback();
    };
    //商户上限值校验【单个商户的上限值不能大于全部商户的上限值】
    let checkShopTotalBonusPerMonth = (rule, value, callback) => {
      let param = this.getUpdateRequest();
      if (
        !this.isNullOrEmpty(param.costPerLimitMonthBonus) &&
        !this.isNullOrEmpty(value)
      ) {
        if (Number(param.costPerLimitMonthBonus) < Number(value)) {
          return callback(new Error("单商户要小于全部商户"));
        }
      }
      callback();
    };

    return {
      disabled: false,
      form: { list: [] },
      rules: {
        totalBonusDay: { validator: checkTotalDay, trigger: "blur" },
        checkMax: { validator: checkTotalDayMax, trigger: "blur" },

        sumBonusDay: { validator: checkSumBonusDay, trigger: "blur" },
        sumDay: { validator: checkSumDay, trigger: "blur" },

        bonusPersonLeMall: {
          validator: checkBonusPersonLeMall,
          trigger: "blur",
        },
        countPersonLeMall: {
          validator: checkCountPersonLeMall,
          trigger: "blur",
        },

        bonusPersonLeMonth: {
          validator: checkBonusPersonLeMonth,
          trigger: "blur",
        },
        countPersonLeMonth: {
          validator: checkCountPersonLeMonth,
          trigger: "blur",
        },

        shopTotalBonusDay: {
          validator: checkShopTotalBonusDay,
          trigger: "blur",
        },
        shopTotalBonusPerDay: {
          validator: checkShopTotalBonusPerDay,
          trigger: "blur",
        },
        shopTotalTimesDay: {
          validator: checkShopTotalTimesDay,
          trigger: "blur",
        },
        shopTotalTimesPerDay: {
          validator: checkShopTotalTimesPerDay,
          trigger: "blur",
        },
        shopTotalTimesPerMonth: {
          validator: checkShopTotalTimesPerMonth,
          trigger: "blur",
        },
        shopTotalBonusPerMonth: {
          validator: checkShopTotalBonusPerMonth,
          trigger: "blur",
        },
      },
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"]),
  },
  created() {},
  mounted() {
    this.initForm();
    this.getBonusLimitAsync();
  },
  methods: {
    initForm() {
      this.form.list = [
        {
          bonusActionCN: "项目",
          bonusAction: 2,
          totalBonusDay: "",
          totalBonusPerDay: "",
          totalTimesDay: "",
          totalTimesPerDay: "",
          totalTimesPerMonth: "",
          totalBonusPerMonth: "",
        },
        {
          bonusActionCN: "消费积分   全部交易方",
          bonusAction: 1,
          totalBonusDay: "",
          totalBonusPerDay: "",
          totalTimesDay: "",
          totalTimesPerDay: "",
          totalTimesPerMonth: "",
          totalBonusPerMonth: "",
        },
        {
          bonusActionCN: "消费积分    单个交易方",
          bonusAction: 999997,
          totalBonusDay: "",
          totalBonusPerDay: "",
          totalTimesDay: "",
          totalTimesPerDay: "",
          totalTimesPerMonth: "",
          totalBonusPerMonth: "",
        },
        {
          bonusActionCN: "积分调整",
          bonusAction: 4,
          totalBonusDay: "",
          totalBonusPerDay: "",
          totalTimesDay: "",
          totalTimesPerDay: "",
          totalTimesPerMonth: "",
          totalBonusPerMonth: "",
        },
        {
          bonusActionCN: "抽奖发放积分",
          bonusAction: 6,
          totalBonusDay: "",
          totalBonusPerDay: "",
          totalTimesDay: "",
          totalTimesPerDay: "",
          totalTimesPerMonth: "",
          totalBonusPerMonth: "",
        },
        // {
        //   bonusActionCN: "签到发放积分",
        //   bonusAction: 7,
        //   totalBonusDay: "",
        //   totalBonusPerDay: "",
        //   totalTimesDay: "",
        //   totalTimesPerDay: "",
        //   totalTimesPerMonth: "",
        //   totalBonusPerMonth: "",
        // },
        // {
        //   bonusActionCN: "新用户奖励积分",
        //   bonusAction: 10,
        //   totalBonusDay: "",
        //   totalBonusPerDay: "",
        //   totalTimesDay: "",
        //   totalTimesPerDay: "",
        //   totalTimesPerMonth: "",
        //   totalBonusPerMonth: "",
        // },
        // {
        //   bonusActionCN: "完善个人资料",
        //   bonusAction: 12,
        //   totalBonusDay: "",
        //   totalBonusPerDay: "",
        //   totalTimesDay: "",
        //   totalTimesPerDay: "",
        //   totalTimesPerMonth: "",
        //   totalBonusPerMonth: "",
        // },
      ];
    },
    getFormListIndex(field) {
      return Number(
        field.substring(field.indexOf(".") + 1, field.lastIndexOf("."))
      );
    },
    isNullOrEmpty(value) {
      if (value !== "" && value !== null && value !== undefined) {
        return false;
      }
      return true;
    },
    //获取“项目每天积分上限（积分）”的rules
    getTotalBonusDayRules(index) {
      if (index == 0) {
        //全部
        return [this.rules.totalBonusDay];
      } else if (index == 2) {
        //消费积分（单个商户）
        return [
          this.rules.totalBonusDay,
          this.rules.sumBonusDay,
          this.rules.shopTotalBonusDay,
        ];
      } else {
        return [this.rules.totalBonusDay, this.rules.sumBonusDay];
      }
    },
    //获取“项目每天次数上限（次）”的rules
    getTotalTimesDayRules(index) {
      if (index == 0) {
        return [this.rules.totalBonusDay, this.rules.checkMax];
      } else if (index == 2) {
        //消费积分（单个商户）
        return [
          this.rules.totalBonusDay,
          this.rules.checkMax,
          this.rules.sumDay,
          this.rules.shopTotalTimesDay,
        ];
      } else {
        return [
          this.rules.totalBonusDay,
          this.rules.checkMax,
          this.rules.sumDay,
        ];
      }
    },
    //获取“个人每天积分上限（积分）”的rules
    getTotalBonusPerDayRules(index) {
      if (index == 2) {
        return [
          this.rules.totalBonusDay,
          this.rules.bonusPersonLeMall,
          this.rules.bonusPersonLeMonth,
          this.rules.shopTotalBonusPerDay,
        ];
      } else {
        return [
          this.rules.totalBonusDay,
          this.rules.bonusPersonLeMall,
          this.rules.bonusPersonLeMonth,
        ];
      }
    },
    //获取“个人每天次数上限（次）”的rules
    getTotalTimesPerDayRules(index) {
      if (index == 2) {
        return [
          this.rules.totalBonusDay,
          this.rules.checkMax,
          this.rules.countPersonLeMall,
          this.rules.countPersonLeMonth,
          this.rules.shopTotalTimesPerDay,
        ];
      } else {
        return [
          this.rules.totalBonusDay,
          this.rules.checkMax,
          this.rules.countPersonLeMall,
          this.rules.countPersonLeMonth,
        ];
      }
    },
    //获取“个人每月积分上限（积分）”的rules
    getTotalBonusPerMonthRules(index) {
      if (index == 2) {
        return [
          this.rules.totalBonusDay,
          this.rules.bonusPersonLeMonth,
          this.rules.shopTotalBonusPerMonth,
        ];
      } else {
        return [this.rules.totalBonusDay, this.rules.bonusPersonLeMonth];
      }
    },
    //获取“个人每月次数上限（次）”的rules
    getTotalTimesPerMonthRules(index) {
      if (index == 2) {
        return [
          this.rules.totalBonusDay,
          this.rules.checkMax,
          this.rules.shopTotalTimesPerMonth,
        ];
      } else {
        return [this.rules.totalBonusDay, this.rules.checkMax];
      }
    },
    isBonusActionAll(bonusAction) {
      return false;
      //return bonusAction === 2;
    },
    cancel() {
      this.$router.back();
    },
    submit(formName) {
      this.$refs[formName].validate((valid) => {
        if (valid) {
          this.updateBonusLimitAsync();
        }
      });
    },
    async getBonusLimitAsync() {
      let res = await getBonusLimits({
        groupId: this.groupId,
        projectId: this.projectId,
      });
      if (res.bizCode === 1) {
        if (res.data && res.data.length > 0) {
          this.form.list = res.data.map((item) => {
            let cn = bonusActionEnum
              .getList()
              .find((t) => t.value === item.bonusAction)?.label;
            if (cn === undefined) {
              cn = "项目";
            }
            if (item.bonusAction === 1) {
              cn = "消费积分   全部交易方";
            } else if (item.bonusAction === 999997) {
              cn = "消费积分   单个交易方";
            }
            return { bonusActionCN: cn, ...item };
          });
        }
      } else {
        this.$message.error(res.msg);
      }
    },
    async updateBonusLimitAsync() {
      let param = this.getUpdateRequest();

      this.disabled = true;
      let res = await updateBonusLimit(param);
      if (res.bizCode === 1) {
        this.$message.success("保存成功");
        await this.getBonusLimitAsync();
      } else {
        this.$message.error(res.msg);
      }
      this.disabled = false;
    },
    //获取编辑接口入参
    getUpdateRequest() {
      let param = {
        groupId: this.groupId,
        projectId: this.projectId,
        bonusSum: this.form.list.find((t) => t.bonusAction === 2).totalBonusDay,
        bonusSumPer: this.form.list.find((t) => t.bonusAction === 2).totalBonusPerDay,
        bonusSumLimit: this.form.list.find((t) => t.bonusAction === 2).totalTimesDay,
        bonusSumPerLimit: this.form.list.find((t) => t.bonusAction === 2).totalTimesPerDay,
        bonusSumPerLimitMonth: this.form.list.find((t) => t.bonusAction === 2).totalTimesPerMonth,
        bonusSumPerLimitMonthBonus: this.form.list.find((t) => t.bonusAction === 2).totalBonusPerMonth,
        cost: this.form.list.find((t) => t.bonusAction === 1).totalBonusDay,
        costPer: this.form.list.find((t) => t.bonusAction === 1).totalBonusPerDay,
        costLimit: this.form.list.find((t) => t.bonusAction === 1).totalTimesDay,
        costPerLimit: this.form.list.find((t) => t.bonusAction === 1).totalTimesPerDay,
        costPerLimitMonth: this.form.list.find((t) => t.bonusAction === 1).totalTimesPerMonth,
        costPerLimitMonthBonus: this.form.list.find((t) => t.bonusAction === 1).totalBonusPerMonth,
        manual: this.form.list.find((t) => t.bonusAction === 4).totalBonusDay,
        manualPer: this.form.list.find((t) => t.bonusAction === 4).totalBonusPerDay,
        manualLimit: this.form.list.find((t) => t.bonusAction === 4).totalTimesDay,
        manualPerLimit: this.form.list.find((t) => t.bonusAction === 4).totalTimesPerDay,
        manualPerLimitMonth: this.form.list.find((t) => t.bonusAction === 4).totalTimesPerMonth,
        manualPerLimitMonthBonus: this.form.list.find((t) => t.bonusAction === 4).totalBonusPerMonth,
        // newUser: this.form.list.find((t) => t.bonusAction === 10).totalBonusDay,
        // newUserPer: this.form.list.find((t) => t.bonusAction === 10).totalBonusPerDay,
        // newUserLimit: this.form.list.find((t) => t.bonusAction === 10).totalTimesDay,
        // newUserPerLimit: this.form.list.find((t) => t.bonusAction === 10).totalTimesPerDay,
        // newUserPerLimitMonth: this.form.list.find((t) => t.bonusAction === 10).totalTimesPerMonth,
        // newUserPerLimitMonthBonus: this.form.list.find((t) => t.bonusAction === 10).totalBonusPerMonth,
        // signIn: this.form.list.find((t) => t.bonusAction === 7).totalBonusDay,
        // signInPer: this.form.list.find((t) => t.bonusAction === 7).totalBonusPerDay,
        // signInLimit: this.form.list.find((t) => t.bonusAction === 7).totalTimesDay,
        // signInPerLimit: this.form.list.find((t) => t.bonusAction === 7).totalTimesPerDay,
        // signInPerLimitMonth: this.form.list.find((t) => t.bonusAction === 7).totalTimesPerMonth,
        // signInPerLimitMonthBonus: this.form.list.find(
        //   (t) => t.bonusAction === 7
        // ).totalBonusPerMonth,
        // personInfo: this.form.list.find((t) => t.bonusAction === 12)
        //   .totalBonusDay,
        // personInfoPer: this.form.list.find((t) => t.bonusAction === 12)
        //   .totalBonusPerDay,
        // personInfoLimit: this.form.list.find((t) => t.bonusAction === 12)
        //   .totalTimesDay,
        // personInfoPerLimit: this.form.list.find((t) => t.bonusAction === 12)
        //   .totalTimesPerDay,
        // personInfoPerLimitMonth: this.form.list.find(
        //   (t) => t.bonusAction === 12
        // ).totalTimesPerMonth,
        // personInfoPerLimitMonthBonus: this.form.list.find(
        //   (t) => t.bonusAction === 12
        // ).totalBonusPerMonth,
        lottery: this.form.list.find((t) => t.bonusAction === 6).totalBonusDay,
        lotteryPer: this.form.list.find((t) => t.bonusAction === 6).totalBonusPerDay,
        lotteryLimit: this.form.list.find((t) => t.bonusAction === 6).totalTimesDay,
        lotteryPerLimit: this.form.list.find((t) => t.bonusAction === 6).totalTimesPerDay,
        lotteryPerLimitMonth: this.form.list.find((t) => t.bonusAction === 6).totalTimesPerMonth,
        lotteryPerLimitMonthBonus: this.form.list.find((t) => t.bonusAction === 6).totalBonusPerMonth,
        shopCost: this.form.list.find((t) => t.bonusAction === 999997)
          .totalBonusDay,
        shopCostPer: this.form.list.find((t) => t.bonusAction === 999997)
          .totalBonusPerDay,
        shopCostLimit: this.form.list.find((t) => t.bonusAction === 999997)
          .totalTimesDay,
        shopCostPerLimit: this.form.list.find((t) => t.bonusAction === 999997)
          .totalTimesPerDay,
        shopCostPerLimitMonth: this.form.list.find(
          (t) => t.bonusAction === 999997
        ).totalTimesPerMonth,
        shopCostPerLimitMonthBonus: this.form.list.find(
          (t) => t.bonusAction === 999997
        ).totalBonusPerMonth,
      };
      return param;
    },
    goLimitRule2(){
      this.$emit('update:levelPointLimit', 2);
    }
  },
};
</script>

<style lang="scss" scoped>
.rule {
  color: red;
}
.rule ul > li {
  margin: 5px 0;
  font-size: 12px;
}
.bottom-button {
  margin-top: 20px;
}
</style>
<style scoped>
.table >>> .el-table__row {
  height: 68px;
}
/* .table >>> .el-form-item {
  margin-bottom: 0px;
} */
.table >>> .el-form-item {
  margin-top: 18px;
}
.link_rule{
  position: absolute;
  right: 0;
  bottom: 0;
}
</style>
