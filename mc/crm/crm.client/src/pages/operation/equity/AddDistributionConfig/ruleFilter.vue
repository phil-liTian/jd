<template>
  <div class="rule-filter">
    <h3>规则适用条件<span>先满足此条件，才会进入子规则判断</span></h3>
    <groupFilter ref="groupFilterRef" :propFilter="initFilter" :propertyFields="propertyFields" />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, watch, computed } from 'vue'
import { useRouter } from 'vue-router'
import { getLocalesKey } from '@/i18n'
import groupFilter from '@/components/groupFilter/index.vue'
import storGlobal from '@/stores'
const globalStore = storGlobal()

let props = defineProps<{
  propInfo?: {
    grantCondition?: any
    [key: string]: any
  }
  accountInfo?: object
}>()

const initFilter = ref()

// 创建响应式的 propertyFields，监听全局 store 的变化
const propertyFields = computed(() => {
  return globalStore.subjectTriggerProperty?.propertyFields || []
})

// 监听propInfo变化，及时更新过滤条件
watch(
  () => props.propInfo,
  (newPropInfo) => {
    if (newPropInfo) {
      // 权益模块使用grantCondition，账户模块使用vgcCondition
      const conditionData = newPropInfo.grantCondition
      // 直接赋值，不转换数据格式
      if (conditionData) {
        initFilter.value = conditionData
      }
    }
  },
  { deep: true, immediate: true }
)
const groupFilterRef = ref<any>(null)
const exportParam = () => {
  if (!groupFilterRef.value) {
    console.warn('groupFilterRef is not available')
    return []
  }
  const filters = groupFilterRef.value.exportfilter()
  return filters ? [filters] : []
}

onMounted(() => {})

defineExpose({
  exportParam
})
</script>

<style scoped lang="scss">
.rule-filter {
  h3 {
    display: flex;
    justify-content: space-between;
    span {
      font-size: 12px;
      font-weight: normal;
      padding: 2px 8px;
      background: #e5e7ed;
      color: #606266;
      border-radius: 5px;
    }
  }
}
</style>
