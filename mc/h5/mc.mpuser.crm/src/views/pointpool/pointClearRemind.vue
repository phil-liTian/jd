<template>
  <el-form ref="form" size="large" label-width="170px" inline :model="form" :rules="rules">
    <el-row>
      <div class="title mg-b-10">
        <strong>清零前提醒设置</strong>
      </div>
    </el-row>
    <el-row v-if="!isOpen && level == 1">
      <el-col style="margin-bottom: 20px">
        <span class="graytip pd-b-30">{{ bonusClearRemindTip }}</span>
      </el-col>
    </el-row>
    <div v-else>
      <el-row>
        <el-col v-if="level == 0">
          <el-form-item label="积分清零前提醒消息">
            <el-switch
              v-model="form.bonusClearBonusPoolRemind.isOpenRemind"
              @change="handleSwitchChange"
            />
            <span class="graytip">需要在MP系统-消息中心中配置积分清零提醒通知模板，并开启推送</span>
          </el-form-item>
        </el-col>
        <el-col v-else>
          <el-form-item label="积分清零前提醒消息">
            <el-switch v-model="form.bonusClearRemind.isOpenRemind" @change="handleSwitchChange" />
            <span class="graytip">需要在MP系统-消息中心中配置积分清零提醒通知模板，并开启推送</span>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row v-if="level == 1 && isOpen">
        <el-col>
          <el-form-item label="本项目使用独立规则配置">
            <el-switch
              v-model="form.bonusClearRemind.isProjectAloneSetting"
              @change="handleSubSwitchChange"
            />
            <span class="graytip">开启后在积分池中配置的积分清零提醒规则将在本项目中失效</span>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row
        v-if="
          form.bonusClearRemind.bonusClearRemindItemList &&
          ((level == 0 && form.bonusClearBonusPoolRemind.isOpenRemind) || level == 1)
        "
        style="margin-bottom: 15px"
      >
        <el-col
          v-for="(itemData, index) in form.bonusClearRemind.bonusClearRemindItemList"
          :key="index"
        >
          <el-form-item label="提醒时间" style="width: 250px">积分清零前</el-form-item>
          <el-form-item
            :prop="'bonusClearRemind.bonusClearRemindItemList.' + index + '.bonusClearDay'"
            :rules="rules.bonusClearDay"
            label-width="50px"
          >
            <el-input
              v-model.number="form.bonusClearRemind.bonusClearRemindItemList[index].bonusClearDay"
              maxlength="3"
              autocomplete="off"
              style="width: 230px"
              :disabled="ruleDisabled"
            >
              <template slot="append">天</template>
            </el-input>
          </el-form-item>

          <el-form-item
            :prop="'bonusClearRemind.bonusClearRemindItemList.' + index + '.sendMsgTime'"
            label-width="30px"
            :rules="rules.sendMsgTime"
          >
            <el-time-picker
              v-model="form.bonusClearRemind.bonusClearRemindItemList[index].sendMsgTime"
              value-format="yyyy-MM-dd HH:mm:ss"
              :picker-options="{ selectableRange: '00:00:01 - 23:59:59' }"
              placeholder="清零时间"
              :disabled="ruleDisabled"
            />
          </el-form-item>

          <el-form-item label-width="110px">
            <span class="mg-l-10">发送提醒通知</span>
            <span class="graytip">通知量大时，可能会存在延迟</span>
          </el-form-item>
          <el-form-item v-if="index > 0 && !ruleDisabled">
            <el-button type="text" size="small" class="mg-l-30" @click="handleRemoveRowRule(index)">
              删除
            </el-button>
          </el-form-item>
        </el-col>
        <el-col>
          <el-button
            v-if="form.bonusClearRemind.bonusClearRemindItemList.length < 10 && isShowAdd"
            type="text"
            style="margin-left: 103px"
            @click="handleAddRowRule"
            >添加一条提醒规则</el-button
          >
        </el-col>
      </el-row>
    </div>
    <el-row>
      <div class="title mg-b-10">
        <strong>清零后通知设置</strong>
      </div>
    </el-row>
    <el-row>
      <el-col>
        <el-form-item label="积分清零后通知">
          <el-switch v-model="form.bonusClearInform.isOpenRemind" :disabled="formDisabled" />
          <span class="graytip">需要在MP系统-消息中心中配置积分清零提醒通知模板，并开启推送</span>
        </el-form-item>
      </el-col>
    </el-row>
    <el-row v-if="form.bonusClearInform.isOpenRemind">
      <el-col>
        <el-form-item label="通知时间">积分清零后当天</el-form-item>
        <el-form-item prop="bonusClearInform.sendMsgTime" label-width="80px">
          <el-time-picker
            :disabled="formDisabled"
            v-model="form.bonusClearInform.sendMsgTime"
            value-format="yyyy-MM-dd HH:mm:ss"
            :picker-options="{ selectableRange: '00:00:01 - 23:59:59' }"
            placeholder="通知时间"
          />
        </el-form-item>
        <el-form-item label>
          <span class="mg-l-10">发送通知</span>
          <span class="graytip">通知量大时，可能会存在延迟</span>
        </el-form-item>
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="24">
        <el-form-item v-if="checkPermission('BonusClearRuleEdit')">
          <el-button type="primary" size="large" @click="submit('form')">提交</el-button>
          <el-button v-if="showCancel" size="large" @click="cancel">取消</el-button>
        </el-form-item>
      </el-col>
    </el-row>
  </el-form>
</template>

<script>
import { mapGetters } from "vuex";
import { getBonusClearRemindDetail, updateBonusClearRemind } from "@/api/pointpool/index";
export default {
  name: "PointClearRemind",
  props: {
    formDisabled: {
      type: Boolean,
      default: false
    },
    showCancel: {
      type: Boolean,
      default: true
    },
    // 所在层级 0：积分池层，1：项目层
    level: {
      type: Number,
      default: 0
    }
  },
  data() {
    // 积分清零前天数校验
    const bonusClearDayCheck = (rule, value, callback) => {
      // 如果打开了“积分清零前提醒消息”，则要验证其相关输入
      if (
        (this.level == 0 && this.form.bonusClearRemind.isOpenRemind) ||
        (this.level == 1 && this.form.bonusClearRemind.isProjectAloneSetting)
      ) {
        if (!Number.isInteger(value) || value <= 0 || value > 180) {
          return callback(new Error("请输入大于1 - 180之间的正整数"));
        }

        if (
          this.form.bonusClearRemind.bonusClearRemindItemList.filter(t => t.bonusClearDay == value)
            .length > 1
        ) {
          return callback(new Error("天数重复"));
        }
      }
      callback();
    };

    return {
      disabled: false,
      form: {
        bonusClearRemind: {
          isOpenRemind: 0,
          bonusClearDay: null
        },
        bonusClearBonusPoolRemind: {},
        // bonusClearRemindItemList: [],
        bonusClearInform: {}
      },
      isOpen: false,
      bonusClearRemindTip: "请先开启积分池的积分清零提醒，方能在项目中设置",
      bonusPoolItemList: [], // 积分池下的提醒规则
      projectItemList: [], // 项目下的提醒规则
      isShowAdd: true, // 是否显示添加新规则按钮
      isShowRuleList: false, // 是否显示规则列表
      ruleDisabled: false, // 规则是否可编辑
      rules: {
        // "bonusClearRemind.bonusClearDay": [{ validator: bonusClearDayCheck, trigger: "blur" }],
        // "bonusClearRemind.sendMsgTime": [
        //   { required: true, message: "请输入清零时间", trigger: "blur" }
        // ],
        "bonusClearInform.sendMsgTime": [
          { required: true, message: "请输入清零后提醒时间", trigger: "blur" }
        ],
        bonusClearDay: [{ validator: bonusClearDayCheck, trigger: "blur" }],
        sendMsgTime: [{ required: true, message: "请输入清零时间", trigger: "blur" }]
      }
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  created() {},
  mounted() {
    this.getBonusClearRemindDetailAsync();
  },
  methods: {
    handleSwitchChange(val) {
      // 积分池层
      if (this.level == 0) {
        this.isShowAdd = val != 0;
        this.ruleDisabled = !this.isShowAdd;
        if (val == 0) {
          this.form.bonusClearRemind.bonusClearRemindItemList = [];
        } else {
          this.form.bonusClearRemind.bonusClearRemindItemList = this.bonusPoolItemList;
        }
      }
      // 项目层
      else {
        if (val == 0) {
          this.form.bonusClearRemind.bonusClearRemindItemList = this.projectItemList;
        } else {
          if (this.form.bonusClearRemind.isProjectAloneSetting) {
            this.form.bonusClearRemind.bonusClearRemindItemList = this.projectItemList;
          } else {
            this.form.bonusClearRemind.bonusClearRemindItemList = this.bonusPoolItemList;
          }
        }
      }
    },
    handleSubSwitchChange(val) {
      this.isShowAdd = !this.isShowAdd;
      this.ruleDisabled = !this.isShowAdd;
      if (val == 0) {
        if (this.form.bonusClearRemind.isOpenRemind) {
          this.form.bonusClearRemind.bonusClearRemindItemList = this.bonusPoolItemList;
        } else {
          this.form.bonusClearRemind.bonusClearRemindItemList = this.projectItemList;
        }
      } else {
        this.form.bonusClearRemind.bonusClearRemindItemList = this.projectItemList;
      }
    },
    // 添加一条提醒规则
    handleAddRowRule() {
      if (this.form.bonusClearRemind.bonusClearRemindItemList.length >= 10) {
        return;
      }

      this.form.bonusClearRemind.bonusClearRemindItemList.push({});
    },
    // 删除一条提醒规则
    handleRemoveRowRule(index) {
      this.form.bonusClearRemind.bonusClearRemindItemList.splice(index, 1);
    },
    cancel() {
      this.$router.back();
    },
    submit(formName) {
      this.$refs[formName].validate(async valid => {
        if (valid) {
          await this.updateBonusClearRemindAsync();
        }
      });
    },
    getBonusClearRemindDetailAsync() {
      const param = {
        groupId: this.groupId,
        projectId: this.projectId,
        bonusPoolId: this.$route.query.bonusPoolId
      };
      getBonusClearRemindDetail(param).then(res => {
        if (res.bizCode === 1) {
          this.form = res.data || {};
          this.bonusPoolItemList = res.data.bonusClearBonusPoolRemind.bonusClearRemindItemList;
          this.projectItemList = res.data.bonusClearRemind.bonusClearRemindItemList;

          if (res.data.bonusClearBonusPoolRemind.isOpenRemind) {
            if (this.level == 0) {
              this.form.bonusClearRemind.bonusClearRemindItemList = this.bonusPoolItemList;
            } else {
              if (
                res.data.bonusClearRemind.isOpenRemind &&
                !res.data.bonusClearRemind.isProjectAloneSetting
              ) {
                this.form.bonusClearRemind.bonusClearRemindItemList = this.bonusPoolItemList;
              }
            }
          }
          if (this.level == 0) {
            // 积分池层
            this.isOpen = res.data.bonusClearBonusPoolRemind.isOpenRemind;
          } else {
            const businessPoolType =
              this.$store.getters.projectInfo[this.projectId].businessPoolType;
            this.isOpen = businessPoolType === 3 || res.data.bonusClearBonusPoolRemind.isOpenRemind;
          }
          // if (this.level == 0 && res.data.bonusClearBonusPoolRemind.isOpenRemind) {
          //   this.form.bonusClearRemind.bonusClearRemindItemList = this.bonusPoolItemList;
          // }
          // 是否显示 “添加一条提醒规则”
          if (this.level == 0) {
            this.isShowAdd = res.data.bonusClearBonusPoolRemind.isOpenRemind;
            this.ruleDisabled = !this.isShowAdd;
          } else {
            this.isShowAdd = res.data.bonusClearRemind.isProjectAloneSetting;
            this.ruleDisabled = !this.isShowAdd;
          }
        } else if (res.bizCode == 202) {
          this.bonusClearRemindTip = res.msg;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    async updateBonusClearRemindAsync() {
      const isOpenRemind =
        this.level == 0
          ? this.form.bonusClearBonusPoolRemind.isOpenRemind
          : this.form.bonusClearRemind.isOpenRemind;
      const sendMsgTime =
        this.form.bonusClearRemind.bonusClearRemindItemList.length > 0
          ? this.form.bonusClearRemind.bonusClearRemindItemList[0].sendMsgTime
          : this.form.bonusClearRemind.sendMsgTime;
      const request = {
        groupId: this.groupId,
        projectId: this.projectId,
        bonusPoolId: this.$route.query.bonusPoolId,
        bonusClearRemind: {
          isOpenRemind: isOpenRemind,
          isProjectAloneSetting: this.form.bonusClearRemind.isProjectAloneSetting,
          bonusClearDay: this.form.bonusClearRemind.bonusClearDay,
          sendMsgTime: sendMsgTime,
          bonusClearRemindItemList: this.form.bonusClearRemind.bonusClearRemindItemList
        },
        bonusClearInform: this.form.bonusClearInform
        // ...this.form
      };
      console.log(this.form);
      this.disabled = true;
      const res = await updateBonusClearRemind(request);
      if (res.bizCode === 1) {
        await this.getBonusClearRemindDetailAsync();
        this.$message.success("保存成功");
      } else {
        this.$message.error(res.msg);
      }
      this.disabled = false;
    }
  }
};
</script>

<style lang="scss" scoped>
.line-tag {
  height: 30px;
  line-height: 30px;
  padding: 0px 30px;
  font-size: 16px;
  color: #303133;
  margin: 20px 0px;
  background: rgba(242, 246, 252, 0.5);
}
.spanwidth100 {
  display: inline-block;
  width: 100px;
}
</style>
