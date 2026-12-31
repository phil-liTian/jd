<template>
  <div class="app-container">
    <div class="mmp-m-main pg-box">
      <page-head name="风控规则"></page-head>
      <div class="m-tabs">
        <!-- @tab-click="tabClick" -->
        <el-tabs v-model="activeName">
          <el-tab-pane label="基础设置" name="1">
            <basic :type="type" v-if="activeName == 1" />
          </el-tab-pane>
          <el-tab-pane label="异常积分规则" name="2">
            <abnormalPoint :type="type" v-if="activeName == 2" />
          </el-tab-pane>
          <el-tab-pane label="黑名单限制子规则" name="3" v-if="checkPermission('RiskBlacklistRuleList')">
            <blackrule :type="type" v-if="activeName == 3" />
          </el-tab-pane>
          <!-- <el-tab-pane label="积分上限规则" name="3" v-if="type === 'project'">
            <upperLimit v-if="activeName == 3" />
          </el-tab-pane> -->
          <!-- <el-tab-pane label="异常用户规则" name="4">
            <abnormalUser :type="type" />
          </el-tab-pane> -->
        </el-tabs>
      </div>
    </div>
  </div>
</template>

<script>
import basic from "./src/basic"
import abnormalPoint from "./src/abnormalPoint"
import upperLimit from "./src/upperLimit"
import abnormalUser from "./src/abnormalUser"
import blackrule from "./src/blackrule"
export default {
  name: "memberpoolManage",
  props: ['type'],
  data() {
    return {
      activeName: "1",
      disabled: false,
    };
  },
  components: {
    basic,
    abnormalPoint,
    upperLimit,
    abnormalUser,
    blackrule
  },
  created() {
    if(this.$route.query.activeName) {
      this.activeName = this.$route.query.activeName
    }
  },
  methods: {
    tabClick() {
      const _path = this.$route.path
      const _query = this.$route.query
      if(_query.activeName) {
        let q = Object.keys(_query).filter(f => f !== 'activeName').map(m => `${m}=${_query[m]}`).join('&')
        this.$router.replace(`${_path}?${q}`)
      }
    }
  },
};
</script>

<style lang="scss">
@import './style/index.scss';
</style>