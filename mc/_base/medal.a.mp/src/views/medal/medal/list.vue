<template>
  <div class="app-container">
    <div class="mg-box">
      <!-- title -->
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-tabs v-model="activeName" type="border-card">
          <el-tab-pane name="1" label="标准勋章">
            <medalList :medalType="0"></medalList>
          </el-tab-pane>
          <el-tab-pane name="2" label="升降级勋章">
            <medalList :medalType="1"></medalList>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>

<script>
import medalList from "./components/medalList";
export default {
  components: { medalList },
  data() {
    return {
      activeName: "1"
    };
  },
  mounted() {
    if (this.$route.query.a) {
      this.activeName = this.$route.query.a;
    }
  }
};
</script>
<style scoped lang="scss">
::v-deep .el-tabs {
  .el-tabs__nav-wrap {
    padding: 0px;
  }
  .el-tabs__content {
    padding: 10px 20px;
  }
}
</style>