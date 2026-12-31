<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <div class="pg-tabcon-box">
        <el-tabs v-model="activeName">
          <el-tab-pane label="积分池信息" name="1">
            <pointPoolsetting :form-disabled="formDisabled" :show-cancel="showCancel" />
          </el-tab-pane>
          <el-tab-pane label="积分兑换期限规则" name="2">
            <pointValidity :form-disabled="formDisabled" :show-cancel="showCancel" />
          </el-tab-pane>
          <!-- <el-tab-pane label="消费积分规则" name="2">
            <pointValidity :form-disabled="formDisabled" :show-cancel="showCancel" />
          </el-tab-pane> -->
          <el-tab-pane label="积分清零规则" name="3">
            <pointClear :form-disabled="formDisabled" :show-cancel="showCancel" />
          </el-tab-pane>
          <el-tab-pane label="积分清零提醒规则" name="4">
            <pointClearRemind :form-disabled="formDisabled" :show-cancel="showCancel" :level="1" />
          </el-tab-pane>
          <el-tab-pane label="积分上限规则" name="5">
            <pointUpperLimitPart :show-cancel="showCancel" v-if="levelPointLimit===1" :levelPointLimit.sync="levelPointLimit"/>
            <pointUpperLimitPart2 :show-cancel="showCancel" v-if="levelPointLimit===2" :levelPointLimit.sync="levelPointLimit"/>
          </el-tab-pane>
          <el-tab-pane label="退货退积分规则" name="6">
            <returnPointRule :show-cancel="showCancel" />
          </el-tab-pane>
          <el-tab-pane v-if="showAdvancedSetting" label="高级配置" name="7">
            <advancedSetting :show-cancel="showCancel" />
          </el-tab-pane>
          <el-tab-pane
            v-if="checkPermission('StatementUnitList') && showStatement"
            label="积分结算单位"
            name="8"
          >
            <bonusStatementUnit :level="1" />
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import pointPoolsetting from "./pointPoolsetting";
import pointValidity from "./pointValidity";
import pointClear from "./pointClear";
import pointClearRemind from "./pointClearRemind";
import pointUpperLimitPart from "../pointrule/pointUpperLimitPart";
import pointUpperLimitPart2 from "../pointrule/pointUpperLimitPart2";
import returnPointRule from "../pointrule/returnPointRule";
import advancedSetting from "./advancedSetting";

import { getBaseSettings } from "@/api/memberpool/index";
import bonusStatementUnit from "../bonusStatement/statementUnit";
import { isUsable } from "@/api/bonusstatement/index";
export default {
  name: "PointPoolProjectManage",
  components: {
    pointPoolsetting,
    pointValidity,
    pointClear,
    pointClearRemind,
    pointUpperLimitPart,
    pointUpperLimitPart2,
    returnPointRule,
    advancedSetting,
    bonusStatementUnit
  },
  props: {},
  data() {
    return {
      activeName: "1",
      formDisabled: true, // 积分池配置是否不可编辑（true：不可编辑，false：可编辑）
      showCancel: false, // 项目层中不显示取消按钮
      showAdvancedSetting: false, // 是否显示高级配置tab
      // 是否显示积分结算单功能
      showStatement: false,
      showAdvancedSetting: false, // 是否显示高级配置tab
      levelPointLimit: 1, //默认显示上一级
    };
  },
  created() {
    if (this.$route.query.activeName) {
      this.activeName = this.$route.query.activeName;
    }
  },
  computed: {
    ...mapGetters(["groupId"]),
    ...mapGetters(["projectId"])
  },
  mounted() {
    this.getGroupProjectInfoAsync();
    this.showAdvancedSetting =
      window.MallcooApi.showAdvancedSettingGroupIds &&
      window.MallcooApi.showAdvancedSettingGroupIds.indexOf(this.groupId) > -1;
    this.isUsableStatement();
  },
  methods: {
    // 获取集团基础信息
    async getGroupProjectInfoAsync() {
      const res = await getBaseSettings({
        groupId: this.$store.getters.groupId,
        projectId: this.$route.query.projectId
      });
      if (res.bizCode === 1 && res.data) {
        if (res.data.businessPoolType === 3) {
          this.formDisabled = false;
        }
      }
    },
    isUsableStatement() {
      isUsable({ groupId: this.groupId }).then(res => {
        if (res && res.bizCode == 1 && res.data) {
          this.showStatement = true;
        } else {
          this.showStatement = false;
        }
      });
    }
  }
};
</script>

<style lang="scss" scoped>
</style>
