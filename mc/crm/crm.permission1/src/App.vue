<!--
 * @Author: phil
 * @Date: 2025-07-23 17:05:46
-->
<script setup lang="ts">
import { RouterView } from 'vue-router';
</script>

<template>
  <el-config-provider>
    <RouterView />
  </el-config-provider>
</template>

<style scoped>
.logo {
  height: 6em;
  padding: 1.5em;
  will-change: filter;
  transition: filter 300ms;
}
.logo:hover {
  filter: drop-shadow(0 0 2em #646cffaa);
}
.logo.vue:hover {
  filter: drop-shadow(0 0 2em #42b883aa);
}
</style>
