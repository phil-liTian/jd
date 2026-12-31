<script setup lang="ts">
  defineOptions({ name: 'NoPermission' });

  definePage({
    name: 'NoPermission',
    meta: { title: '无权限' },
  });
</script>

<template>
  <el-result
    icon="warning"
    title="无访问权限"
    sub-title="您没有访问该页面的权限，请联系管理员开通。"
  >
    <template #extra>
      <el-button type="primary" @click="$router.back()">返回</el-button>
    </template>
  </el-result>
</template>

<style scoped></style>
