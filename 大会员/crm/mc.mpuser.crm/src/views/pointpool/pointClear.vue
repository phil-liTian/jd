<template>
  <el-form
    ref="form"
    label-width="150px"
    size="large"
    :model="form"
    :rules="rules"
    :disabled="formDisabled"
  >
    <el-row>
      <el-col :span="24">
        <el-form-item>
          <div class="notice">
            <span>设置的清零时间间隔请尽量大于31天，如果小于会导致以下问题：</span>
            <span
              >1、用户31天内获得的消费积分被清零后发生退货退积分，可能导致积分被重复扣减的情况；</span
            >
            <span>2、用户刚获得的积分就被清零，没有时间去使用，导致用户客诉。</span>
            <span>3、清零时间请设置在当前时间的7天以后。</span>
          </div>
        </el-form-item>
      </el-col>
    </el-row>
    <el-row v-for="(itemData, index) in form.bonusClearRules" :key="itemData.id">
      <el-col :span="3">
        <el-form-item :label="'规则' + (index + 1) + ': '" label-width="150px" />
      </el-col>
      <el-col :span="1">
        <el-form-item label-width="0px">
          <span>每年的</span>
        </el-form-item>
      </el-col>
      <el-col :span="3">
        <el-form-item
          label-width="0px"
          :prop="'bonusClearRules.' + index + '.clearTimeArray'"
          :rules="rules.clearTimeArray"
        >
          <el-cascader
            v-model="form.bonusClearRules[index].clearTimeArray"
            :options="enums.clearTimeList"
            clearable
            style="width: 100%"
          />
        </el-form-item>
      </el-col>
      <el-col :span="2">
        <el-form-item label-width="0px" style="text-align: center">
          <span>00:00:00 清除</span>
        </el-form-item>
      </el-col>
      <el-col :span="3">
        <el-form-item
          label-width="0px"
          :prop="'bonusClearRules.' + index + '.clearYear'"
          :rules="rules.clearYear"
        >
          <el-select v-model="form.bonusClearRules[index].clearYear" placeholder="请选择" clearable>
            <el-option
              v-for="item in enums.clearYearList"
              :key="item.value"
              :label="item.label"
              :value="item.value"
            />
          </el-select>
        </el-form-item>
      </el-col>
      <el-col :span="3" style="margin: 0 20px">
        <el-form-item
          label-width="0px"
          :prop="'bonusClearRules.' + index + '.clearEndTimeArray'"
          :rules="rules.clearEndTimeArray"
        >
          <el-cascader
            v-model="form.bonusClearRules[index].clearEndTimeArray"
            :options="enums.clearTimeList"
            clearable
          />
        </el-form-item>
      </el-col>
      <el-col :span="4">
        <el-form-item label-width="0px">
          <span>00:00:00 (含)之前的积分</span>
        </el-form-item>
      </el-col>
      <el-col :span="4">
        <el-button
          type="danger"
          icon="el-icon-minus"
          circle
          plain
          @click="removeRule(index, itemData.id)"
        />
        <el-button
          v-if="index === form.bonusClearRules.length - 1 && index < 3"
          type="primary"
          icon="el-icon-plus"
          circle
          plain
          @click="addRule"
        />
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="24">
        <el-form-item v-if="checkPermission('BonusClearRule')" class="mg-t-30">
          <el-button type="primary" size="large" :disabled="disabled" @click="submit('form')"
            >提交</el-button
          >
          <el-button v-if="showCancel" size="large" :disabled="disabled" @click="cancel"
            >取消</el-button
          >
        </el-form-item>
      </el-col>
    </el-row>
  </el-form>
</template>

<script>
import { mapGetters } from "vuex";
import {
  getBonusClearRules,
  deleteBonusClearRule,
  updateBonusClearRule
} from "@/api/pointpool/index";
export default {
  name: "PointClear",
  props: {
    formDisabled: {
      type: Boolean,
      default: false
    },
    showCancel: {
      type: Boolean,
      default: true
    }
  },
  data() {
    const checkClearTimeArray = (rule, value, callback) => {
      if (value == undefined || value === null || value === "" || value.length === 0) {
        return callback(new Error("请选择每年清零的月和日"));
      }

      callback();
    };
    const checkClearEndTimeArray = (rule, value, callback) => {
      if (value == undefined || value === null || value === "" || value.length === 0) {
        return callback(new Error("请选择清零截止月和日"));
      }

      callback();
    };
    const checkClearYear = (rule, value, callback) => {
      if (value == undefined) {
        return callback(new Error("请选择清零的年类别"));
      }

      callback();
    };

    return {
      disabled: false,
      enums: {
        clearYearList: [
          { label: "本年度", value: 1 },
          { label: "去年", value: 2 },
          { label: "前年", value: 3 }
        ],
        clearTimeList: []
      },
      form: {
        bonusClearRules: []
      },
      rules: {
        clearTimeArray: [{ validator: checkClearTimeArray, trigger: "change" }],
        clearEndTimeArray: [{ validator: checkClearEndTimeArray, trigger: "change" }],
        clearYear: [{ validator: checkClearYear }]
      }
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  created() {},
  mounted() {
    this.buildMonthDate();
    this.getBonusClearRulesAsync();
  },
  methods: {
    cancel() {
      this.$router.back();
    },
    removeRule(index, id) {
      this.$confirm("是否确定删除该规则?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        this.form.bonusClearRules.splice(index, 1);
        if (this.form.bonusClearRules.length == 0) {
          this.addRule();
        }
        this.deleteBonusClearRuleAsync(id);
      });
    },
    addRule() {
      this.form.bonusClearRules.push({});
    },
    submit(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          this.updateBonusClearRuleAsync();
        }
      });
    },
    // 查询
    async getBonusClearRulesAsync() {
      const param = {
        groupId: this.groupId,
        projectId: this.projectId,
        bonusPoolId: this.$route.query.bonusPoolId
      };
      const res = await getBonusClearRules(param);
      if (res.bizCode === 1) {
        this.form.bonusClearRules = [];
        if (res.data && res.data.length > 0) {
          res.data.map(item => {
            this.form.bonusClearRules.push({
              clearTimeArray: [
                item.clearTime.split(" ")[0].split("-")[1],
                item.clearTime.split(" ")[0].split("-")[2]
              ],
              clearEndTimeArray: [
                item.clearEndTime.split(" ")[0].split("-")[1],
                item.clearEndTime.split(" ")[0].split("-")[2]
              ],
              clearYear: item.clearYear,
              id: item.id
            });
          });
        } else {
          this.addRule();
        }
      } else {
        this.$message.error(res.msg);
      }
    },
    // 删除
    async deleteBonusClearRuleAsync(id) {
      if (!id || id <= 0) {
        return;
      }

      this.disabled = true;
      const res = await deleteBonusClearRule({ id: id });
      if (res.bizCode === 1) {
        this.$message.success("保存成功");
      } else {
        this.$message.error(res.msg);
      }
      this.disabled = false;
    },
    // 更新
    async updateBonusClearRuleAsync() {
      const param = {
        groupId: this.groupId,
        projectId: this.projectId,
        bonusPoolId: this.$route.query.bonusPoolId,
        bonusClearRules: []
      };

      for (var item of this.form.bonusClearRules) {
        const temp = {
          id: item.id,
          clearTime: this.dateForamt(
            new Date().getFullYear(),
            item.clearTimeArray[0],
            item.clearTimeArray[1]
          ),
          clearEndTime: this.dateForamt(
            new Date().getFullYear(),
            item.clearEndTimeArray[0],
            item.clearEndTimeArray[1]
          ),
          clearYear: item.clearYear
        };

        const clearTime = new Date(
          new Date().getFullYear(),
          item.clearTimeArray[0],
          item.clearTimeArray[1]
        );

        const dayDiff = Math.floor(
          (clearTime.getTime() - new Date().getTime()) / (24 * 3600 * 1000)
        );
        if (dayDiff >= 0 && dayDiff < 7) {
          this.$message.error("清零时间请设置在当前时间的7天以后");
          return;
        }

        param.bonusClearRules.push(temp);
      }

      this.disabled = true;
      const res = await updateBonusClearRule(param);
      if (res.bizCode === 1) {
        await this.getBonusClearRulesAsync();
        this.$message.success("保存成功");
      } else {
        this.$message.error(res.msg);
      }
      this.disabled = false;
    },
    // 时间格式化
    dateForamt(year, month, day) {
      return year + "-" + month + "-" + day + " 00:00:00";
    },
    // 构建月日下拉数据
    buildMonthDate() {
      // 月
      for (let i = 1; i <= 12; i++) {
        let month = i;
        if (i < 10) {
          month = "0" + i;
        } else {
          month = String(i);
        }

        // 日
        const dateArray = [];
        const maxDate = this.getMonthDay(new Date().getFullYear(), i);
        for (let j = 1; j <= maxDate; j++) {
          let date = j;
          if (j < 10) {
            date = "0" + j;
          } else {
            date = String(j);
          }
          dateArray.push({ label: date, value: date });
        }

        this.enums.clearTimeList.push({
          label: month,
          value: month,
          children: dateArray
        });
      }
    },
    // 获取指定年份月份下有多少天
    getMonthDay(year, month) {
      const days = new Date(year, month, 0).getDate();
      return days;
    }
  }
};
</script>

<style lang="scss" scoped>
.notice span {
  display: block;
  color: red;
}
</style>
