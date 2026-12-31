<template>
  <div class="dashboard-page">
    <h1>仪表盘</h1>
    <el-row :gutter="20" class="stat-row">
      <el-col :span="6" v-for="stat in stats" :key="stat.label">
        <el-card shadow="hover">
          <div class="stat-card">
            <div class="stat-value">{{ stat.value }}</div>
            <div class="stat-label">{{ stat.label }}</div>
          </div>
        </el-card>
      </el-col>
    </el-row>
  </div>
</template>

<script setup lang="ts">
definePage({
  meta: {
    title: '仪表盘',
    icon: 'Odometer',
    requiresAuth: true,
  },
})

const stats = [
  { label: '用户总数', value: '1,234' },
  { label: '今日活跃', value: '56' },
  { label: '角色数量', value: '8' },
  { label: '权限项目', value: '42' },
]
</script>



<style scoped>
.dashboard-page {
  padding: 20px;
}
.stat-row {
  margin-top: 20px;
}
.stat-card {
  text-align: center;
}
.stat-value {
  font-size: 28px;
  font-weight: bold;
  color: #409eff;
}
.stat-label {
  margin-top: 8px;
  color: #909399;
}
</style>
