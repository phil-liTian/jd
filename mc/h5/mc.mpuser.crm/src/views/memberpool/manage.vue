<template>
  <div class="app-container">
    <div class="mmp-m-main pg-box">
      <page-head :name="`会员池管理 - ${name}`" :link="`/memberpool/list?orgId=${groupId}&keytime=${$route.query.keytime}`"
        link-name="返回会员池列表" />
      <div v-if="checkPermission('BusinessPoolList')" class="m-tabs">
        <el-tabs v-model="activeName">
          <el-tab-pane label="会员池设置" name="first">
            <set v-if="activeName === 'first'" :id="id" :disabled="disabled" />
          </el-tab-pane>
          <el-tab-pane label="会员等级管理" name="second">
            <level v-if="activeName === 'second'" :id="id" :disabled="disabled" />
          </el-tab-pane>
          <el-tab-pane label="成长值管理" name="growthValue">
            <growth-value v-if="activeName === 'growthValue'" :id="id" :disabled="disabled" />
          </el-tab-pane>
          <el-tab-pane label="成长规则" name="growthRules">
            <growth-rules v-if="activeName === 'growthRules'" :id="id" :disabled="disabled" />
          </el-tab-pane>
          <!-- <el-tab-pane label="会员升降级规则" name="third">
            <levelrule v-if="activeName === 'third'" :id="id" :disabled="disabled" />
          </el-tab-pane> -->
          <el-tab-pane label="卡升降级预警" name="fourth">
            <levelwarningrule v-if="activeName === 'fourth'" :id="id" :disabled="disabled" />
          </el-tab-pane>
          <!-- <el-tab-pane v-if="checkPermission('GradeWhiteList')" label="降级白名单配置" name="five">
            <gradewhite v-if="activeName === 'five'" :id="id" :disabled="disabled" />
          </el-tab-pane> -->
          <el-tab-pane v-if="checkPermission('BonusAdancedSetting')" label="高级配置" name="six">
            <advancesetting v-if="activeName === 'six'" :id="id" :disabled="disabled" />
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import set from "./components/set";
import level from "./components/level";
import levelrule from "./components/levelrule";
import levelwarningrule from "./components/levelwarningrule";
import gradewhite from "./components/gradewhite";
import { getMemberDetail, getBaseSettings } from "@/api/memberpool";
import advancesetting from "./components/advancesetting";
import growthValue from "./components/growthValue/index.vue";
import growthRules from "./components/growthRules/index.vue";
import { scrollTo } from "@/utils/scroll-to";
export default {
  name: "MemberpoolManage",
  components: {
    growthValue,
    set,
    level,
    levelrule,
    levelwarningrule,
    gradewhite,
    advancesetting,
    growthRules
  },
  data() {
    return {
      activeName: "first",
      id: this.$route.query.id,
      name: "",
      disabled: false
    };
  },
  computed: {
    ...mapGetters(["groupId"])
  },
  created() {
    this.getMemberDetail();
    this.getBaseSettings();
  },
  watch: {
    activeName() {
      this.$nextTick(() => {
        const r = document.getElementsByTagName("mp-layout")[0];
        const shadowRoot = r?.__vue__?.$el?.shadowRoot;
        if (shadowRoot) {
          const main = shadowRoot.querySelector(".mp-layout-main");
          main && (main.scrollTop = 0);
          const content = shadowRoot.querySelector(".mp-layout-content");
          content && (content.scrollTop = 0);
        }
      });
    }
  },
  methods: {
    getMemberDetail() {
      getMemberDetail({ id: this.id })
        .then(res => {
          if (res && res.data) {
            this.name = res.data.name;
          }
        })
        .catch(err => { });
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
        .catch(err => { });
    }
  }
};
</script>

<style lang="scss" scoped>
.el-dialog {
  .el-input {
    width: 300px;
  }
}

.mmp-m-main {
  .m-tabs {
    padding: 10px 20px;
    margin-top: 20px;
  }
}
</style>
