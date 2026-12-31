<template>
  <div class="rule-filter">
    <h3>全局适用条件<span>先满足此条件，才会进入子规则判断</span></h3>
    <groupFilter ref="groupFilterRef" :propFilter="initFilter" :triggerId="triggerId" :propertyFields="(subjectTriggerProperty && subjectTriggerProperty.propertyFields) || []" />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { getLocalesKey } from '@/i18n'
import groupFilter from '@/components/groupFilter/index.vue'
import storGlobal from '@/stores'
const globalStore = storGlobal()

const subjectTriggerProperty = globalStore.subjectTriggerProperty

let props = defineProps<{
  propInfo?: object
  triggerId?: any
}>()
const initFilter = ref()
if (props.propInfo && props.propInfo.vgcCondition) {
  initFilter.value = props.propInfo.vgcCondition
}

const groupFilterRef = ref(null)
const exportParam = () => {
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
