<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-tit-bar">
      <h1>客户管理</h1>
      <div class="act">
        <el-button type="primary">新建项目</el-button>
        <el-button>模板下载</el-button>
        <el-button @click="dialogFormVisible = true">打开表单dialog</el-button>
      </div>
    </div>
    <!-- 容器 -->
    <div class="pg-box">容器</div>
  </div>
</template>
<script>
export default {
  data() {
    return {}
  },
}
</script>
