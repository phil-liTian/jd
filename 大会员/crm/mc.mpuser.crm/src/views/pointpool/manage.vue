<template>
  <div class="app-container">
    <div class="pg-box">
      <page-head :name="$route.meta.title" :link="-1" />
      <div class="pg-con-box">
        <div class="pg-edit-box">
          <el-tabs>
            <el-tab-pane label="积分池信息">
              <pointPoolsetting />
            </el-tab-pane>
            <el-tab-pane label="积分兑换期限规则">
              <pointValidity />
            </el-tab-pane>
            <el-tab-pane label="积分清零规则">
              <pointClear />
            </el-tab-pane>
            <el-tab-pane label="积分清零提醒规则">
              <pointClearRemind />
            </el-tab-pane>
            <el-tab-pane v-if="showAdvancedSetting" label="高级配置">
              <advancedSetting />
            </el-tab-pane>
            <el-tab-pane
              v-if="checkPermission('StatementUnitList') && showStatement"
              label="积分结算单位"
            >
              <bonusStatementUnit />
            </el-tab-pane>
          </el-tabs>
        </div>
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
import advancedSetting from "./advancedSetting";
import bonusStatementUnit from "../bonusStatement/statementUnit";
import { isUsable } from "@/api/bonusstatement/index";
export default {
  name: "PointPoolManage",
  components: {
    pointPoolsetting,
    pointValidity,
    pointClear,
    pointClearRemind,
    advancedSetting,
    bonusStatementUnit
  },
  props: {},
  data() {
    return {
      showAdvancedSetting: false, // 是否显示高级配置tab
      // 是否显示积分结算单功能
      showStatement: false
    };
  },
  created() {},
  computed: {
    ...mapGetters(["groupId"]),
    ...mapGetters(["projectId"])
  },
  mounted() {
    this.isUsableStatement();
    this.showAdvancedSetting =
      window.MallcooApi.showAdvancedSettingGroupIds &&
      window.MallcooApi.showAdvancedSettingGroupIds.indexOf(this.groupId) > -1;
  },
  methods: {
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

<style lang="scss" scoped></style>
