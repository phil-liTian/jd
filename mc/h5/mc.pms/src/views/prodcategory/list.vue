<template>
  <div class="app-container">
    <div class="mg-box">
      <!-- title -->
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-tabs type="border-card">
          <el-tab-pane label="一级分类">
            <levelone></levelone>
          </el-tab-pane>
          <el-tab-pane label="二级分类">
            <leveltwo></leveltwo>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>

<script>
import levelone from "./components/levelone";
import leveltwo from "./components/leveltwo";
export default {
  components: { levelone, leveltwo }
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