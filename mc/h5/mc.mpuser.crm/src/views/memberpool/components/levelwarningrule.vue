<template>
  <div class="mmp-lwr-main">
    <div class="title-box">
      <div class="title">通知逻辑</div>
      <el-radio-group v-model="formData.noticeType" :disabled="isProject">
        <el-radio :label="1">根据开卡项目通知</el-radio>
        <el-radio :label="2">统一向指定项目通知</el-radio>
      </el-radio-group>
      <el-select
        :disabled="isProject"
        v-show="formData.noticeType == 2"
        v-model="formData.noticeProjectId"
        style="margin-left: 20px"
        filterable
        placeholder="请选择"
      >
        <el-option
          v-for="item in options"
          :key="item.value"
          :label="item.label"
          :value="item.value"
        />
      </el-select>
    </div>
    <el-form ref="formModel" :model="formData" label-width="170px">
      <div class="mmp-l-title">
        <strong>升级进度提醒设置</strong>
      </div>
      <el-row>
        <el-col :span="24">
          <el-form-item label="升级进度提醒开关：" prop="upRemindSwitch">
            <div class="inner-text">
              <el-switch
                v-model="formData.upRemindSwitch"
                :disabled="disabled"
                :inactive-value="0"
                :active-value="1"
              />
              <span>
                开关开启后，系统会根据设置的规则发送消息提醒用户。需要在运营管理-消息中心开启升级提醒推送，并配置对应消息模板。
              </span>
            </div>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row v-if="formData.upRemindSwitch == 1">
        <el-col :span="24">
          <el-form-item label="提醒规则设置：" prop="upRemindRuleList">
            <div class="inner-box">
              <div class="inner-text">
                <span>
                  当会员发生消费或者积分时，如果不满足升级条件，系统会计算会员是否满足提醒条件。提醒值不设置则不做提醒。
                </span>
              </div>
              <div class="mmp-l-table">
                <el-table :data="formData.gradeUpRemindList" stripe>
                  <el-table-column prop="cardTypeTitle" label="当前等级" width="100px">
                  </el-table-column>
                  <el-table-column
                    prop="consumeGrowthCriteriaValue"
                    label="消费升级条件值"
                    width="120px"
                  >
                  </el-table-column>
                  <el-table-column prop="timeCondition" label="消费提醒值">
                    <template slot-scope="{ row }">
                      <el-input
                        @input="v => filterNumber(v, row, 'consumeGrowthValue')"
                        v-model="row.consumeGrowthValue"
                        placeholder="请输入消费提醒值"
                        :disabled="isProject"
                        v-if="row.consumeGrowthCriteriaValue"
                        :maxlength="8"
                      />
                      <template v-else>{{ row.consumeGrowthValue }}</template>
                    </template>
                  </el-table-column>
                  <el-table-column prop="assetGrowthCriteriaValue" label="不动产升级条件值">
                  </el-table-column>
                  <el-table-column prop="conditionValue" label="不动产提醒值">
                    <template slot-scope="{ row }">
                      <el-input
                        @input="v => filterNumber(v, row, 'assetGrowthValue')"
                        v-model="row.assetGrowthValue"
                        placeholder="请输入不动产提醒值"
                        :disabled="isProject"
                        v-if="row.assetGrowthCriteriaValue"
                        :maxlength="8"
                      />
                      <template v-else>{{ row.assetGrowthValue }}</template>
                    </template>
                  </el-table-column>
                  <el-table-column prop="dayCriteriaAmount" label="单日消费条件值" />
                  <el-table-column prop="preRemindValue" label="单日消费提醒值">
                    <template slot-scope="{ row }">
                      <el-input
                        v-model="row.dayAmount"
                        @input="v => filterNumber(v, row, 'dayAmount')"
                        placeholder="请输入单日消费提醒值"
                        :disabled="isProject"
                        v-if="row.dayCriteriaAmount"
                        :maxlength="8"
                      />
                      <template v-else>{{ row.dayAmount }}</template>
                    </template>
                  </el-table-column>
                </el-table>
              </div>
            </div>
          </el-form-item>
        </el-col>
      </el-row>
      <div class="mmp-l-title">
        <strong>降级进度提醒设置</strong>
      </div>
      <el-row>
        <el-col :span="24">
          <el-form-item label="降级进度提醒开关：" prop="deRemindSwitch">
            <div class="inner-text">
              <el-switch
                v-model="formData.deRemindSwitch"
                :disabled="disabled"
                :inactive-value="0"
                :active-value="1"
              />
              <span>
                开关开启后，系统会根据设置的规则发送消息提醒用户。需要在运营管理-消息中心开启降级提醒推送，并配置对应消息模板。
              </span>
            </div>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row v-if="formData.deRemindSwitch == 1">
        <el-col :span="24">
          <el-form-item label="提醒规则设置：" prop="deRemindRuleList">
            <div class="inner-text">
              <span>发送量较大时，会存在发送延迟</span>
            </div>
            <div class="list-box">
              <div v-for="(item, index) in formData.deRemindRuleList" :key="index" class="item">
                <span>降级前</span>
                <el-form-item :prop="'deRemindRuleList.' + index + '.dayNum'" :rules="rules.dayNum">
                  <el-input
                    v-model="formData.deRemindRuleList[index].dayNum"
                    size="small"
                    style="width: 120px"
                    :disabled="disabled"
                  />
                </el-form-item>
                <span>天</span>
                <el-form-item :prop="'deRemindRuleList.' + index + '.times'" :rules="rules.times">
                  <el-time-picker
                    v-model="formData.deRemindRuleList[index].times"
                    :disabled="disabled"
                    style="width: 120px"
                    placeholder="hh:mm:ss"
                  />
                </el-form-item>
                <span>发送降级提醒</span>
                <el-button
                  class="delete-color"
                  type="text"
                  size="small"
                  :disabled="disabled"
                  @click="removeRow(index)"
                >
                  删除
                </el-button>
              </div>
              <div v-if="formData.deRemindRuleList.length < 3" style="padding-left: 10px">
                <el-button type="text" size="small" :disabled="disabled" @click="addRow()">
                  增加一条
                </el-button>
              </div>
            </div>
          </el-form-item>
        </el-col>
      </el-row>

      <div class="mmp-l-title">
        <strong>降级后通知设置</strong>
      </div>
      <el-row>
        <el-col :span="24">
          <el-form-item label="降级后通知：" prop="memberDeMessageSettingDTO.messageSwitch">
            <div class="inner-text">
              <el-switch
                v-model="formData.memberDeMessageSettingDTO.messageSwitch"
                :disabled="disabled"
                :inactive-value="0"
                :active-value="1"
              />
              <span
                >开关开启后，系统会根据设置的通知时间提醒用户降级成功，需要在运营管理-消息中心开启会员等级变更提醒推送，并配置对应消息模板。</span
              >
            </div>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="24">
          <el-form-item
            v-if="formData.memberDeMessageSettingDTO.messageSwitch == 1"
            label="通知时间："
            prop="memberDeMessageSettingDTO.times"
            :rules="rules.deNotifyTimes"
          >
            <div class="inner-text">
              降级后当天
              <el-time-picker
                v-model="formData.memberDeMessageSettingDTO.times"
                :disabled="disabled"
                placeholder=""
              />
              发送通知
              <span>通知量大时，可能会存在延迟。</span>
            </div>
          </el-form-item>
        </el-col>
      </el-row>
      <div class="mmp-l-title">
        <strong>保级后通知设置</strong>
      </div>
      <el-row>
        <el-col :span="24">
          <el-form-item label="保级后通知：" prop="memberGradingMessageSettingDTO.messageSwitch">
            <div class="inner-text">
              <el-switch
                v-model="formData.memberGradingMessageSettingDTO.messageSwitch"
                :disabled="disabled"
                :inactive-value="0"
                :active-value="1"
              />
              <span
                >开关开启后，系统会根据设置的通知时间提醒用户保级成功，需要在运营管理-消息中心开启保级成功提醒推送，并配置对应消息模板。</span
              >
            </div>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="24">
          <el-form-item
            v-if="formData.memberGradingMessageSettingDTO.messageSwitch == 1"
            label="通知时间："
            prop="memberGradingMessageSettingDTO.times"
            :rules="rules.gradingNotifyTimes"
          >
            <div class="inner-text">
              保级后当天
              <el-time-picker
                v-model="formData.memberGradingMessageSettingDTO.times"
                :disabled="disabled"
                placeholder=""
              />
              发送通知
              <span>通知量大时，可能会存在延迟。</span>
            </div>
          </el-form-item>
        </el-col>
      </el-row>

      <el-row>
        <el-col v-if="!disabled" :span="24">
          <el-form-item v-if="checkPermission('MemberUpDeRemindSettingList')">
            <el-button
              size="small"
              type="primary"
              icon="el-icon-edit"
              :loading="loading"
              @click="saveHandle()"
            >
              保存
            </el-button>
          </el-form-item>
        </el-col>
      </el-row>
    </el-form>
  </div>
</template>

<script>
import { getLevelWarning, updateLevelWarning, getMemberDetail } from "@/api/memberpool";
import { parseTime } from "@/utils/index";
import options from "./mixins/options";
export default {
  name: "Levelwarningrule",
  mixins: [options],
  props: ["id", "disabled"],
  data() {
    const validateDayNum = (rule, value, callback) => {
      if (value && /^\+?[1-9]\d*$/.test(value) == false) {
        callback(new Error("请输入不小于1的整数"));
      } else if (value && Number(value) > 365) {
        callback(new Error("请输入小于366的整数"));
      } else {
        callback();
      }
    };
    return {
      options: [],
      formData: {
        upRemindSwitch: 0,
        upRemindRuleList: [],
        deRemindSwitch: 0,
        deRemindRuleList: [],
        gradeUpRemindList: [],
        id: "",
        groupId: "",
        memberPoolId: "",
        memberDeMessageSettingDTO: {},
        memberGradingMessageSettingDTO: {},
        noticeType: 2,
        noticeProjectId: ""
      },
      rules: {
        dayNum: [
          {
            validator: validateDayNum,
            required: true,
            trigger: "blur"
          }
        ],
        times: [{ required: true, trigger: "change", message: "请输入提醒时间" }],
        preRemindValue: [
          { required: false, trigger: "blur", message: "请输入提醒值" },
          { pattern: /^\+?[1-9]\d*$/, message: "请输入不小于1的整数" }
        ],
        deNotifyTimes: [{ required: true, trigger: "blur", message: "请输入通知时间" }],
        gradingNotifyTimes: [{ required: true, trigger: "blur", message: "请输入通知时间" }]
      },
      loading: false
    };
  },
  computed: {
    isProject() {
      return !!this.$route.query.projectId;
    }
  },
  created() {
    this.getMessage();
    this.getProjectOptions();
  },
  methods: {
    filterNumber(v, target, key) {
      target[key] = v.replace(/[^0-9]/g, "");
    },
    async getProjectOptions() {
      const { bizCode, data } = await getMemberDetail({ id: this.id });
      if (bizCode === 1) {
        this.options = data?.projects?.map(i => {
          return {
            label: i.name,
            value: i.id
          };
        });
      }
    },
    findOptValChildren(f, c, n) {
      const obj_f = this.options[n].find(_f => _f.value === f);
      if (obj_f && obj_f.children && obj_f.children.length) {
        return obj_f.children.find(_f => _f.value === c).name;
      }
    },
    getMessage() {
      getLevelWarning({ businessPoolId: this.id })
        .then(res => {
          if (res && res.bizCode == 1) {
            res.data.noticeType = res.data.noticeType || 2;
            res.data.noticeProjectId = res.data.noticeProjectId || null;
            this.formData = res.data;
            this.formData.deRemindRuleList = res.data.deRemindRuleList.map(m => {
              return {
                dayNum: m.dayNum,
                times: m.times ? this.formatTime(m.times) : ""
              };
            });
            const deTimes = res.data.memberDeMessageSettingDTO.times;
            this.formData.memberDeMessageSettingDTO.times = deTimes ? this.formatTime(deTimes) : "";

            const gradingTimes = res.data.memberGradingMessageSettingDTO.times;
            this.formData.memberGradingMessageSettingDTO.times = deTimes
              ? this.formatTime(gradingTimes)
              : "";
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {});
    },
    formatTime(time) {
      const y = new Date().getFullYear();
      const M = new Date().getMonth() + 1;
      const d = new Date().getDate();
      const h = time.split(":")[0];
      const m = time.split(":")[1];
      const s = time.split(":")[2];
      return new Date(y, M, d, h, m, s);
    },
    addRow() {
      this.formData.deRemindRuleList.push({
        days: "",
        time: ""
      });
    },
    removeRow(index) {
      this.$confirm("确认要删除该条数据？", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          this.formData.deRemindRuleList.splice(index, 1);
        })
        .catch(() => {});
    },
    saveHandle() {
      this.$message.closeAll();
      this.$refs["formModel"].validate(val => {
        if (val) {
          this.loading = true;
          const _data = this.formData;
          // const upRemindRuleList = [];
          // _data.upRemindRuleList.map(m => {
          //   m.subConditions.map(item => {
          //     upRemindRuleList.push({
          //       conditionValue: item.conditionValue,
          //       preRemindValue: item.preRemindValue,
          //       ruleId: m.ruleId,
          //       gradeTimeYearCondition: item.gradetimeYearCondition,
          //       upGradeCondition: item.gradeCondition,
          //       upGradeTimeCondition: item.timeCondition
          //     });
          //   });
          // });
          // if (_data.deRemindSwitch != 1) {
          //   _data.deRemindRuleList = [];
          // }

          // if (upRemindRuleList.length) {
          //   const isHas = upRemindRuleList.some(item => {
          //     return item.preRemindValue;
          //   });
          //   if (!isHas && _data.upRemindSwitch == 1) {
          //     this.$message({
          //       message: "请至少设置一个升级提醒值",
          //       type: "warning",
          //       duration: 1500,
          //       onClose: () => {
          //         this.loading = false;
          //       }
          //     });

          //     return;
          //   }
          // }

          const params = {
            id: _data.id,
            gradeUpRemindList: _data.gradeUpRemindList,
            groupId: _data.groupId,
            memberPoolId: _data.memberPoolId,
            upRemindSwitch: _data.upRemindSwitch, //升级
            deRemindSwitch: _data.deRemindSwitch, //降级
            memberDeMessageSettingRequest: {
              messageSwitch: _data.memberDeMessageSettingDTO.messageSwitch,
              times: _data.memberDeMessageSettingDTO.times
                ? parseTime(_data.memberDeMessageSettingDTO.times, "{h}:{i}:{s}")
                : ""
            },
            memberGradingMessageSettingRequest: {
              messageSwitch: _data.memberGradingMessageSettingDTO.messageSwitch,
              times: _data.memberGradingMessageSettingDTO.times
                ? parseTime(_data.memberGradingMessageSettingDTO.times, "{h}:{i}:{s}")
                : ""
            },
            deRemindRuleList: [],
            noticeType: _data.noticeType,
            noticeProjectId: _data.noticeProjectId
          };
          if (_data.deRemindSwitch === 1) {
            params.deRemindRuleList = _data.deRemindRuleList.map(m => {
              return {
                dayNum: m.dayNum,
                times: parseTime(m.times, "{h}:{i}:{s}")
              };
            });
          }
          // {
          //   id: _data.id,
          //   groupId: _data.groupId,
          //   memberPoolId: _data.memberPoolId,
          //   upRemindSwitch: _data.upRemindSwitch,
          //   // upRemindRuleList,
          //   gradeUpRemindList: _data.gradeUpRemindList,
          //   deRemindSwitch: _data.deRemindSwitch,
          //   deRemindRuleList: _data.deRemindRuleList.map(m => {
          //     return {
          //       dayNum: m.dayNum,
          //       times: parseTime(m.times, "{h}:{i}:{s}")
          //     };
          //   }),
          //   memberDeMessageSettingRequest: {
          //     messageSwitch: _data.memberDeMessageSettingDTO.messageSwitch,
          //     times: _data.memberDeMessageSettingDTO.times
          //       ? parseTime(_data.memberDeMessageSettingDTO.times, "{h}:{i}:{s}")
          //       : ""
          //   },
          //   memberGradingMessageSettingRequest: {
          //     messageSwitch: _data.memberGradingMessageSettingDTO.messageSwitch,
          //     times: _data.memberGradingMessageSettingDTO.times
          //       ? parseTime(_data.memberGradingMessageSettingDTO.times, "{h}:{i}:{s}")
          //       : ""
          //   }
          // }
          updateLevelWarning(params)
            .then(res => {
              this.loading = false;
              if (res && res.bizCode == 1) {
                if (!_data.id) {
                  this.getMessage();
                }
                this.$message({
                  message: "保存成功",
                  type: "success"
                });
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch(err => {
              this.loading = false;
            });
        }
      });
    }
  }
};
</script>

<style lang="scss" scoped>
.title-box {
  display: flex;
  align-items: center;
  .title {
    line-height: 32px;
    font-size: 16px;
    font-weight: bold;
    margin-right: 20px;
  }
}
::v-deep.mmp-l-table {
  .el-table {
    .cell {
      line-height: inherit;
    }
    .el-form-item {
      margin: 18px 0px;
    }
  }
}

.mmp-lwr-main {
  .mmp-l-title {
    display: flex;
    justify-content: space-between;
    strong {
      line-height: 32px;
      font-size: 16px;
    }
  }
  .inner-text {
    span {
      margin-left: 12px;
      color: #999;
    }
  }
  .inner-row-box {
    .inner-row-item {
      min-height: 32px;
      &.with-before::before {
        content: "或";
        position: absolute;
        left: -10px;
      }
      &.margin-top {
        margin-top: 24px;
      }
    }
  }
  .list-box {
    .item {
      span {
        margin: 0 10px;
      }
    }
    ::v-deep .el-form-item {
      display: inline-block;
    }
    ::v-deep .delete-color {
      &.el-button--text {
        color: #f56c6c;
      }
    }
  }
}

.el-date-editor.el-input,
.el-date-editor.el-input__inner {
  width: 160px;
}
</style>
