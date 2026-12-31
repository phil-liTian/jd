<template>
  <div id="divList"></div>
</template>

<script lang="ts" setup>
import { ref, watch } from 'vue'
import { getOrderDatasAPI } from '../api'

const props = defineProps<{
  refresh: Function
  dateRange: string[]
}>()

const emit = defineEmits<{
  loaded: []
}>()

const tableData = ref<any[]>([])

watch(
  () => props.dateRange,
  () => {
    emit('loaded')
  }
)
</script>
