<template>
  <!-- 筛选  -->
  <!-- <filterComponents :propFilterInfo="propItemInfo" /> -->
  <component :is="temps[type + 'Filter']" :propFilterInfo="propItemInfo" @changeitem="changeItem" />
</template>

<script setup lang="ts">
import { ref, onMounted, reactive } from 'vue'
// import filterComponents from '@/components/filter/filterComponents.vue'
import selectFilter from '@/components/filter/selectFilter.vue'
import dateFilter from '@/components/filter/dateFilter.vue'
import conditionFilter from '@/components/filter/conditionFilter.vue'
import cardSet from '@/components_dashboard/cardSet/index.vue'
const temps = {
  selectFilter: selectFilter,
  dateFilter: dateFilter,
  conditionFilter: conditionFilter,
}
const emit = defineEmits(['changeitem'])
const type = ref('')
const props = defineProps<{
  propItemInfo?: any
}>()

const changeItem = (data) => {
  emit('changeitem', data)
}

onMounted(() => {
  type.value = props.propItemInfo.definition.settings.elementSet.content.filterType
})
</script>

<style lang="scss" scoped></style>
