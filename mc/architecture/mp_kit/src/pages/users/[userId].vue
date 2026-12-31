<template>
  <div class="page-container">
    <el-page-header @back="$router.back()" title="返回" content="用户详情" />
    <el-descriptions :column="2" border class="detail-card">
      <el-descriptions-item label="用户ID">{{ userId }}</el-descriptions-item>
      <el-descriptions-item label="用户名">admin</el-descriptions-item>
      <el-descriptions-item label="昵称">超级管理员</el-descriptions-item>
      <el-descriptions-item label="角色">admin</el-descriptions-item>
    </el-descriptions>
  </div>
</template>

<script setup lang="ts">
definePage({
  meta: {
    title: '用户详情',
    permission: 'user:detail',
    requiresAuth: true,
    hidden: true,
  },
})

import { useRoute } from 'vue-router'

const route = useRoute()
const userId = route.params.userId
</script>



<style scoped>
.page-container {
  padding: 20px;
}
.detail-card {
  margin-top: 20px;
}
</style>
