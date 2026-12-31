<template>
  <RouterView />
</template>

<script setup lang="ts">
import { computed } from 'vue'
const isDark = computed(() => {
  return localStorage.getItem('isDark') === 'true'
})
</script>

<style>
@import '@/assets/iconfont/iconfont.css';
</style>
<style lang="scss">
@import '@/assets/style/css.scss';
#app {
  width: 100%;
  height: 100%;
}
</style>
