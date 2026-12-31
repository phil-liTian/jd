<template>
  <div class="page-container">
    <div class="page-header">
      <h2>用户管理</h2>
      <el-button type="primary" @click="$router.push('/users/create')">新增用户</el-button>
    </div>
    <el-table :data="tableData" stripe border style="width: 100%">
      <el-table-column prop="id" label="ID" width="80" />
      <el-table-column prop="username" label="用户名" />
      <el-table-column prop="nickname" label="昵称" />
      <el-table-column prop="roles" label="角色" />
      <el-table-column label="操作" width="180">
        <template #default="{ row }">
          <el-button size="small" @click="$router.push(`/users/${row.id}`)">查看</el-button>
          <el-button size="small" type="danger" @click="handleDelete(row.id)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>
  </div>
</template>

<script setup lang="ts">
definePage({
  meta: {
    title: '用户管理',
    icon: 'User',
    permission: 'user:list',
    requiresAuth: true,
  },
})

import { ref } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'

const tableData = ref([
  { id: 1, username: 'admin', nickname: '超级管理员', roles: 'admin' },
  { id: 2, username: 'user1', nickname: '普通用户', roles: 'user' },
])

async function handleDelete(id: number) {
  await ElMessageBox.confirm('确认删除该用户吗？', '提示', { type: 'warning' })
  ElMessage.success(`删除用户 ${id} 成功（模拟）`)
}
</script>



<style scoped>
.page-container {
  padding: 20px;
}
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}
</style>
