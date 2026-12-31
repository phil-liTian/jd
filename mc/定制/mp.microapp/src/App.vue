<script setup lang="ts">
import { RouterView } from 'vue-router'
</script>

<template>
  <el-config-provider namespace="ec">
    <RouterView />
  </el-config-provider>
</template>

<style>
html,
body {
  background-color: #f2f6fc;
}
</style>
