<!--
 * @Author: phil
 * @Date: 2025-12-02 17:44:46
-->
<script setup lang="ts">
  import { computed } from 'vue';
  import { useRoute } from 'vue-router';
  import { useUserStore } from '@s/modules/user';

  const route = useRoute();
  const userStore = useUserStore();

  const withLayout = computed(() => route.meta?.layout !== false);
  const appId = computed(() => userStore.getAppId ?? '');
  const publicPath = import.meta.env.BASE_URL;
</script>

<template>
  <el-config-provider>
    <mp-layout v-if="withLayout" :app-id="appId" :menu-identify="publicPath">
      <RouterView />
    </mp-layout>
    <RouterView v-else />
  </el-config-provider>
</template>

<style scoped></style>
