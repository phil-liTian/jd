<template>
  <div class="page-container">
    <h2>角色管理</h2>
    <el-table :data="roles" stripe border style="width: 100%; margin-top: 16px">
      <el-table-column prop="id" label="ID" width="80" />
      <el-table-column prop="name" label="角色名称" />
      <el-table-column prop="code" label="角色标识" />
      <el-table-column prop="description" label="描述" />
    </el-table>
  </div>
</template>

<script setup lang="ts">
definePage({
  meta: {
    title: '角色管理',
    icon: 'Avatar',
    permission: 'role:list',
    requiresAuth: true,
  },
})

const roles = [
  { id: 1, name: '超级管理员', code: 'admin', description: '拥有所有权限' },
  { id: 2, name: '普通用户', code: 'user', description: '基础查看权限' },
]
</script>



<style scoped>
.page-container {
  padding: 20px;
}
</style>
