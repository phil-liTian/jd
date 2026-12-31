<template>
  <el-result icon="404" title="404" sub-title="抱歉，您访问的页面不存在">
    <template #extra>
      <el-button type="primary" @click="$router.push('/')">回到首页</el-button>
    </template>
  </el-result>
</template>

<script setup lang="ts">
definePage({
  meta: {
    title: '页面不存在',
    layout: 'blank',
    requiresAuth: false,
    hidden: true,
  },
})
</script>
