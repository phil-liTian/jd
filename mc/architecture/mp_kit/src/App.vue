<template>
  <component :is="layoutComponent" :app-id="5" :menu-identify="'pmsn'">
    <RouterView />
  </component>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import BlankLayout from '@/layouts/BlankLayout.vue'

const route = useRoute()

const layoutComponent = computed(() => {
  const layout = route.meta?.layout as string | undefined
  if (layout === 'blank' || !route.meta?.requiresAuth) return BlankLayout
  // return DefaultLayout
  return 'mp-layout'
})
</script>
