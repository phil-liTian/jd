<!--
 * @Author: phil
 * @Date: 2025-05-23 10:15:38
-->
<template>
  <div class="jt-page">
    <div v-if="props.pageType === 'navPage'" class="jt-nav-title">
      {{ showTitle }}
    </div>
    <div :style="{ padding: '20px' }">
      <slot />
    </div>
  </div>
</template>

<script setup>
import { useRoute } from 'vue-router'
import { basicProps } from './props'
import { computed } from 'vue'
defineOptions({ name: 'JtPage' })
const props = defineProps(basicProps)
const route = useRoute()
console.log('router', route)
const showTitle = computed(() => {
  return props.title || route.meta.title
})
</script>

<style scoped lang="scss">
.jt-page {
  margin: 10px;
  height: calc(100vh - 80px);
  background-color: #fff;
  overflow-y: auto;
  .jt-nav-title {
    font-weight: 600;
    font-size: 18px;
    height: 57px;
    line-height: 57px;
    padding-left: 10px;
    border-bottom: 1px solid #eaeaea;
  }
}
</style>
