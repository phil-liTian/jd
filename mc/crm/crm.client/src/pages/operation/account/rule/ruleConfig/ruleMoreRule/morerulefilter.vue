<template>
  <div class="morerule-filter">
    <h3>适用条件（Contions）</h3>
    <div class="filter-box">
      <groupFilterItem ref="groupFilterRef" :propertyFields="(subjectTriggerProperty && subjectTriggerProperty.propertyFields) || []" :groupItem="initFilter" :triggerId="triggerId" />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { Delete } from '@element-plus/icons-vue'
import { getLocalesKey } from '@/i18n'
import storGlobal from '@/stores'
import groupFilterItem from '@/components/groupFilter/groupFilterItem.vue'
const globalStore = storGlobal()
const subjectTriggerProperty = globalStore.subjectTriggerProperty

let props = defineProps<{
  propInfo?: object
  triggerId?: any
}>()
const initFilter = ref()
if (props.propInfo && props.propInfo.vgrCaDsl) {
  initFilter.value = props.propInfo.vgrCaDsl.filters[0].filter[0]
} else {
  initFilter.value = {
    operator: 'and',
    conditions: []
  }
}

const groupFilterRef = ref(null)
const exportfilter = () => {
  const filters = groupFilterRef.value.exportfilter()
  return filters
}

onMounted(() => {})

defineExpose({
  exportfilter
})
</script>

<style scoped lang="scss">
.morerule-filter {
  margin-top: 20px;
  h3 {
    padding-left: 5px;
    border-left: 3px solid #22c55e;
  }
  .filter-box {
    margin-top: 15px;
    border: 1px solid #ebeef5;
    box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
  }
}
</style>
