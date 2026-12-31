<template>
  <div class="page-container">
    <div class="page-header">
      <div class="page-title">{{ $route.meta.title }}</div>
    </div>

    <div class="page-body">
      <iframe :src="iframeUrl" class="dashboard-iframe" frameborder="0"></iframe>
    </div>
  </div>
</template>

<script lang="ts" setup>
  import { useRoute } from 'vue-router';
  import { ref } from 'vue';

  const route = useRoute();
  const mallID = ref(route.query.mallID);
  const iframeUrl = ref(
    `${import.meta.env.VITE_APP_BI_URL}/v2/dashboard/me/${mallID.value}?mpiframe=true#/76026`
  );
</script>

<style lang="scss" scoped>
.page-body {
  height: calc(100vh - 130px);
}
.dashboard-iframe {
  width: 100%;
  height: 100%;
  border: none;
  overflow-y: auto;
}
</style>
