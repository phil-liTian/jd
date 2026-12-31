<template>
  <router-view v-if="isRouterAlive" />
</template>

<script lang="ts" setup>
import { ref, provide, nextTick } from 'vue'
import { reloadKey } from '@/utils/index'
const isRouterAlive = ref(true)

// 刷新页面
const reload = () => {
  isRouterAlive.value = false
  nextTick(() => {
    isRouterAlive.value = true
  })
}

provide(reloadKey, reload)
</script>
