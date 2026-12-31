<script setup lang="ts">
import { RouterView, useRoute } from 'vue-router'
const route = useRoute()

const projectId = Number(route.query.projectId || route.query.projectID)

const urlParams = new URLSearchParams(window.location.search)
const callback = urlParams.get('callback') || urlParams.get('Callback')
</script>

<template>
  <div class="layout" :class="{ 'callback-layout': callback }">
    <mp-layout :app-id="9" style="width: 100%; height: 100%">
      <el-config-provider namespace="ec">
        <RouterView />
      </el-config-provider>
    </mp-layout>
  </div>
</template>

<style>
html,
body {
  background-color: #f2f6fc;
}
</style>

<style lang="scss">
@import '@/components/menu/src/styles/index.scss';
@import '@/components/menu/src/assets/iconfont/iconfont.css';
.layout {
  width: 100%;
  height: 100%;
  &.callback-layout {
    opacity: 0;
  }
}
</style>
