<template>
  <el-result icon="warning" title="403" sub-title="抱歉，您没有权限访问该页面">
    <template #extra>
      <el-button type="primary" @click="$router.push('/')">回到首页</el-button>
    </template>
  </el-result>
</template>

<script setup lang="ts">
definePage({
  meta: {
    title: '无权限',
    layout: 'blank',
    requiresAuth: false,
    hidden: true,
  },
})
</script>
