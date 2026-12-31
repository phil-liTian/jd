<template>
  <div class="app-container">
    <div class="mg-box">
      <!-- title -->
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-tabs v-model="type">
          <el-tab-pane name="1" label="推广配置">
            <extension :config="config"></extension>
          </el-tab-pane>
          <el-tab-pane name="2" label="皮肤管理">
            <skin :config="config"></skin>
          </el-tab-pane>
          <el-tab-pane name="3" label="种树配置">
            <tree :config="config"></tree>
          </el-tab-pane>
          <el-tab-pane name="4" label="分享配置">
            <share :config="config"></share>
          </el-tab-pane>
          <el-tab-pane name="5" label="活动攻略">
            <activity :config="config"></activity>
          </el-tab-pane>
          <el-tab-pane name="6" label="基础规则配置">
            <rule :config="config"></rule>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>

<script>
import extension from "./components/extension.vue";
import skin from "./components/skin.vue";
import share from "./components/share.vue";
import activity from "./components/activity.vue";
import rule from "./components/rule.vue";
import tree from "./components/tree.vue";
import { GetGreenEnergyConfig } from "@/api/hj-energy-api";

export default {
  components: {
    extension,
    skin,
    share,
    activity,
    rule,
    tree
  },
  computed: {},
  data() {
    return {
      type: "1",
      config: {}
    };
  },
  methods: {
    getConfig() {
      GetGreenEnergyConfig({}).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1 && res.d.data) {
            this.config = res.d.data;
          }
        } else {
          this.$message.error(res.e);
        }
      });
    }
  },
  mounted() {
    this.getConfig();
    this.type = this.$route.query.type ? this.$route.query.type : "1";
  }
};
</script>
<style></style>
