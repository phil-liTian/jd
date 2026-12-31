<template>
  <div class="page-title" :class="{ collapse: $store.isCollapse }">
    <h2>{{ showTitle }}</h2>
  </div>
</template>
<script setup lang="ts">
import { ref, reactive, computed, watch, onMounted } from 'vue'
import globalStore from '@/stores/global'
const $store = globalStore()
import { useRoute } from 'vue-router'
const route = useRoute()

const props = defineProps<{
  title?: string
}>()
const showTitle = ref('')
const init = () => {
  if (props.title) {
    showTitle.value = props.title
  } else {
    showTitle.value = route.meta.name
  }
}

onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.page-title {
  width: calc(100% - 220px);
  height: 50px;
  margin: -10px -10px -10px -20px;
  padding: 0 15px 0 15px;
  position: fixed;
  z-index: 99;
  display: flex;
  align-items: center;
  background: var(--el-bg-color-overlay);
  box-shadow: var(--el-box-shadow-light);
  transition: 0.3s ease-in-out;
  &.collapse {
    width: calc(100% - 80px);
  }
  h2 {
    font-size: 16px;
    flex: 1;
  }
}
</style>
