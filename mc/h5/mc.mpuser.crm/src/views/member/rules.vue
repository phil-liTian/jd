<template>
  <div class="app-container">
    <div class="pg-box">
      <page-head :name="`会员规则 - ${name}`" />
      <div class="pg-tabcon-box">
        <el-tabs v-model="activeName">
          <el-tab-pane label="会员池设置" name="first">
            <set v-if="activeName === 'first' && id" :id="id" :disabled="disabled" />
          </el-tab-pane>
          <el-tab-pane label="会员等级管理" name="second">
            <level v-if="activeName === 'second' && id" :id="id" :disabled="disabled" />
          </el-tab-pane>
          <!-- <el-tab-pane label="会员升降级规则" name="third">
            <levelrule v-if="activeName === 'third' && id" :id="id" :disabled="disabled" />
          </el-tab-pane> -->
          <el-tab-pane label="成长规则" name="growthRules">
            <growth-rules v-if="activeName === 'growthRules'" :id="id" :disabled="disabled" />
          </el-tab-pane>
          <el-tab-pane label="卡升降级预警" name="fourth">
            <levelwarningrule v-if="activeName === 'fourth' && id" :id="id" :disabled="disabled" />
          </el-tab-pane>
          <!-- <el-tab-pane v-if="checkPermission('GradeWhiteList')" label="降级白名单配置" :v-if="false" name="five"> -->
          <el-tab-pane label="降级白名单配置" v-if="false" name="five">
            <gradewhite v-if="activeName === 'five'" :id="id" :disabled="disabled" />
          </el-tab-pane>
          <el-tab-pane v-if="checkPermission('BonusAdancedSetting')" label="高级配置" name="six">
            <advancesetting v-if="activeName === 'six'" :id="id" :disabled="disabled" />
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>

<script>
import set from "@/views/memberpool/components/set";
import level from "@/views/memberpool/components/level";
// import levelrule from "@/views/memberpool/components/levelrule";
import levelwarningrule from "@/views/memberpool/components/levelwarningrule";
import { getMemberpoolDetailByProjectid, getBaseSettings } from "@/api/memberpool";
import gradewhite from "@/views/memberpool/components/gradewhite";
import advancesetting from "@/views/memberpool/components/advancesetting";
import growthRules from "@/views/memberpool/components/growthRules/index.vue";
export default {
  name: "MemberpoolManage",
  components: {
    set,
    level,
    // levelrule,
    levelwarningrule,
    gradewhite,
    advancesetting,
    growthRules
  },
  data() {
    return {
      activeName: "first",
      id: "",
      name: "",
      disabled: false
    };
  },
  created() {
    this.getMemberDetail();
    this.getBaseSettings();
  },
  methods: {
    getMemberDetail() {
      getMemberpoolDetailByProjectid({
        businessPoolType: 1,
        projectId: this.$store.getters.projectId
      })
        .then(res => {
          if (res && res.data) {
            this.name = res.data.name;
            this.id = res.data.id;
          }
        })
        .catch(err => {});
    },
    getBaseSettings() {
      if (!this.$route.query.projectId) return;
      getBaseSettings({
        groupId: this.$store.getters.groupId,
        projectId: this.$route.query.projectId
      })
        .then(res => {
          if (res.data.businessPoolType == 1 || res.data.businessPoolType == 2) {
            this.disabled = true;
          }
        })
        .catch(err => {});
    }
  }
};
</script>

<style lang="scss" scoped>
.mmp-m-main {
  padding: 10px 0px;
  .m-title {
    display: flex;
    justify-content: space-between;
    strong {
      font-size: 18px;
      line-height: 46px;
    }
  }
  .m-tabs {
    margin-top: 20px;
    padding: 0 20px;
  }
}
</style>
