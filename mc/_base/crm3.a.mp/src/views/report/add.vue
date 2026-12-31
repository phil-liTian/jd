<template>
  <div class="app-container">
    <div class="pg-con-box">
      <div v-if="this.type == 1" class="pg-edit-box">
        <el-form ref="form" :model="form" :rules="rules" label-width="170px">
          <el-form-item label="积分池" prop="bonusPoolId">
            <el-select v-model="form.bonusPoolId" class="wd-500 mg-b-5" filterable>
              <el-option
                v-for="item in bonusPoolList"
                :key="item.id"
                :value="item.id"
                value-key="id"
                :label="item.name"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="起止日期" prop="exportTime">
            <el-date-picker
              v-model="form.exportTime"
              class="wd-500 mg-b-5"
              style="width: 500px"
              clearable
              type="daterange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              :default-time="['00:00:00', '23:59:59']"
              :picker-options="pickerOptions"
            />
          </el-form-item>
          <el-form-item class="mg-t-40">
            <el-button type="primary" size="medium" @click="onSubmit">生成</el-button>
            <el-button size="medium" @click="goBack">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div v-if="this.type == 2" class="pg-edit-box">
        <el-form ref="form" :model="form" :rules="rules" label-width="170px">
          <el-form-item label="积分池" prop="bonusPoolId">
            <el-select v-model="form.bonusPoolId" class="wd-500 mg-b-5" filterable>
              <el-option
                v-for="item in bonusPoolList"
                :key="item.id"
                :value="item.id"
                value-key="id"
                :label="item.name"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="统计方式" prop="collectType">
            <el-radio-group v-model="form.collectType">
              <el-radio class="radio-item" :label="2">按积分清零规则清零时间点分段统计</el-radio>
              <el-radio class="radio-item" :label="3">统计指定截止日期前要过期的积分</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item v-if="form.collectType == 3" label="截止时间" prop="endTime">
            <el-date-picker
              v-model="form.endTime"
              style="width: 320px"
              clearable
              type="date"
              placeholder="截止时间"
              value-format="yyyy-MM-dd 23:59:59"
              :picker-options="pickerOptions2"
            />
            <span style="padding: 0 0 0 10px">前需要过期的积分</span>
          </el-form-item>
          <el-form-item class="mg-t-40">
            <el-button type="primary" size="medium" @click="onSubmit">生成</el-button>
            <el-button size="medium" @click="goBack">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div v-if="this.type == 3" class="pg-edit-box">
        <el-form ref="form" :model="form" :rules="rules" label-width="170px">
          <el-form-item label="截止日期" prop="endTime">
            <el-date-picker
              v-model="form.endTime"
              style="width: 500px"
              clearable
              type="date"
              placeholder="截止时间"
              value-format="yyyy-MM-dd 23:59:59"
              :picker-options="pickerOptions2"
            />
          </el-form-item>
          <el-form-item label="会员池" prop="memberPoolId">
            <el-select v-model="form.memberPoolId" class="wd-500 mg-b-5" filterable disabled>
              <el-option
                v-for="item in memberPoolList"
                :key="item.id"
                :value="item.id"
                value-key="id"
                :label="item.name"
              />
            </el-select>
          </el-form-item>
          <el-form-item class="mg-t-40">
            <el-button type="primary" size="medium" @click="onSubmit">生成</el-button>
            <el-button size="medium" @click="goBack">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { getGroupPool } from "@/api/project/index";
import {
  addBonusStatementReport,
  addBonusClearReport,
  addUserPreClearBonusReport
} from "@/api/report/index";
import { parseTime } from "@/utils/index";

export default {
  name: "AddPointReport",
  props: ["type"],
  data() {
    return {
      form: {
        bonusPoolId: "",
        memberPoolId: "",
        exportTime: "", // 实际是数组 ["",""]
        collectType: 2,
        endTime: ""
      },
      bonusPoolList: [],
      memberPoolList: [],
      rules: {
        bonusPoolId: [{ required: true, message: "请选择积分池", trigger: "change" }],
        memberPoolId: [{ required: true, message: "请选择会员池", trigger: "change" }],
        collectType: [{ required: true, message: "请选择统计方式", trigger: "change" }],
        exportTime: [{ required: true, message: "请选择起止时间", trigger: "change" }],
        endTime: [{ required: true, message: "请选择截止时间", trigger: "change" }]
      },
      pickerOptions: {
        disabledDate(time) {
          // 不能选择当天之后的时间
          const m = 24 * 60 * 60 * 1000 - 1;
          return time.getTime() > new Date(new Date().toLocaleDateString()).getTime() + m;
        }
      },
      pickerOptions2: {
        disabledDate(time) {
          // 不能选择当天之前的时间
          return time.getTime() < new Date(new Date().toLocaleDateString()).getTime() - 1;
        }
      }
    };
  },
  computed: {
    ...mapGetters(["groupId"]),
    ...mapGetters(["projectId"])
  },
  mounted() {
    this.getGroupPool();
  },
  methods: {
    onSubmit() {
      if (this.type == 1) {
        this.addBonusStatementReport();
      }
      if (this.type == 2) {
        this.addBonusClearReport();
      }
      if (this.type == 3) {
        this.addUserPreClearBonusReport();
      }
    },
    goBack() {
      this.$refs.form.resetFields();
      // 调用父组件 hideDialog 方法
      this.$emit("hideDialog", "");
    },
    gotoList(type) {
      // 调用父组件 gotoList 方法
      this.$emit("gotoList", type);
    },
    // 获取集团下面的业务池
    getGroupPool() {
      const { groupId } = this;
      getGroupPool({ groupId }).then(res => {
        const { data = [] } = res || {};
        this.bonusPoolList = data.filter(item => {
          // 2是积分池
          return item.businessType == 2 || item.businessType == 3;
        });

        this.memberPoolList = data.filter(item => {
          // 1是会员池
          return item.businessType == 1 || item.businessType == 3;
        });
      });

      if (this.type == 3) {
        this.form.memberPoolId = this.$store.state.user.projectInfo[this.projectId].memberPoolId;
      }
    },
    addBonusStatementReport() {
      this.$refs.form.validate(valid => {
        if (!valid) {
          return false;
        }

        const beginTime =
          this.form.exportTime && this.form.exportTime[0]
            ? parseTime(this.form.exportTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
            : "";
        const endTime =
          this.form.exportTime && this.form.exportTime[1]
            ? parseTime(this.form.exportTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
            : "";

        const { groupId } = this;

        addBonusStatementReport({
          groupId: groupId,
          bonusPoolId: this.form.bonusPoolId,
          beginTime: beginTime,
          endTime: endTime
        })
          .then(res => {
            if (res && res.bizCode == 1) {
              this.$message.success("生成成功");
              this.gotoList(this.type);
            } else {
              this.$message.error(res.msg);
            }
          })
          .catch(err => {
            this.$message.error(err.msg);
          });
      });
    },
    addBonusClearReport() {
      this.$refs.form.validate(valid => {
        if (!valid) {
          return false;
        }

        const endTime = this.form.endTime;

        const { groupId } = this;

        addBonusClearReport({
          groupId: groupId,
          bonusPoolId: this.form.bonusPoolId,
          createrType: this.form.collectType,
          endTime: endTime
        })
          .then(res => {
            if (res && res.bizCode == 1) {
              this.$message.success("生成成功");
              this.gotoList(this.type);
            } else {
              this.$message.error(res.msg);
            }
          })
          .catch(err => {
            this.$message.error(err.msg);
          });
      });
    },
    addUserPreClearBonusReport() {
      this.$refs.form.validate(valid => {
        if (!valid) {
          return false;
        }

        const endTime = this.form.endTime;

        const { groupId, projectId } = this;

        addUserPreClearBonusReport({
          groupId: groupId,
          projectId: projectId,
          endTime: endTime,
          memberPoolId: this.form.memberPoolId
        })
          .then(res => {
            if (res && res.bizCode == 1) {
              this.$message.success("生成成功");
              this.gotoList(this.type);
            } else {
              this.$message.error(res.msg);
            }
          })
          .catch(err => {
            this.$message.error(err.msg);
          });
      });
    }
  }
};
</script>
<style scoped>
.radio-item {
  display: block;
  margin: 10px 0;
}
</style>
