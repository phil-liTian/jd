<!--
 * @Author: phil
 * @Date: 2025-12-05 16:56:24
 * @Description: mp-layout 已在 index.html 作为外壳；此处仅承载业务路由出口
-->
<template>
  <RouterView>
    <template #default="{ Component }">
      <component :is="Component" />
    </template>
  </RouterView>
</template>

<script setup lang="ts">
  import { RouterView } from 'vue-router';

  defineOptions({
    name: 'LayoutIndex',
  });
</script>

<style scoped lang="less"></style>
