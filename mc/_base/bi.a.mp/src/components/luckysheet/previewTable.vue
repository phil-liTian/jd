<template>
  <div class="preview-table" :style="{ 'max-height': isPagination ? 'calc(100% - 42px)' : '100%' }">
    <div class="table-body" ref="previewElement"></div>
  </div>
  <el-pagination
    v-if="isPagination"
    :small="'small'"
    :current-page="pagging.currentpage"
    :page-size="pagging.size"
    layout="total, sizes,prev, pager, next"
    :total="pagging.total"
    @size-change="handleSizeChange"
    @current-change="handleCurrentChange"
    style="margin-top: 10px"
  />
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed, watch, nextTick } from 'vue'
import { worksheetToHtml } from '@/components/luckysheet/excelscripts/exportExcel'

const props = defineProps<{
  tableWorksheet?: any
  settings?: any
  tableHtml?: any
}>()

const previewElement: any = ref(null)
const previewHtml = ref()
const init = async () => {
  await nextTick()

  initPagination()
}

// 分页
const rows = ref()
const pagging = reactive({
  size: 20,
  currentpage: 1,
  total: 0,
})
const initPagination = () => {
  if (!previewElement.value) return
  rows.value = previewElement.value?.getElementsByTagName('table')[0]?.getElementsByTagName('tr') || []
  pagging.total = props.tableWorksheet._rows.length
  filterTable()
}
const handleSizeChange = (item) => {
  pagging.size = item
  filterTable()
}
const handleCurrentChange = (item) => {
  pagging.currentpage = item
  filterTable()
}
const filterTable = async () => {
  const styleSet = props.settings.styleSet
  const { isFreezeHeader, freezeValue } = styleSet
  if (!isFreezeHeader) {
    previewHtml.value = await worksheetToHtml({ worksheet: props.tableWorksheet, settings: props.settings, pagging })
    previewElement.value.innerHTML = previewHtml.value
  } else {
    previewHtml.value = await worksheetToHtml({
      worksheet: props.tableWorksheet,
      settings: props.settings,
      pagging: { size: pagging.size, currentpage: pagging.currentpage, freezeValue },
    })
    previewElement.value.innerHTML = previewHtml.value

    setTimeout(() => {
      const liElements = previewElement.value.querySelectorAll('tr')
      for (let i = 0; i < freezeValue; i++) {
        liElements[i].style.position = 'sticky'
        liElements[i].style.top = -1 * (i + 1) + i * 36 + 'px'
        liElements[i].style.background = '#fff'
      }
    }, 0)
  }
}

const isPagination = computed(() => props.settings && props.settings.styleSet.isPagination)
const isFreezeHeader = computed(() => props.settings && props.settings.styleSet.isFreezeHeader)
const freezeValue = computed(() => props.settings && props.settings.styleSet.freezeValue)
watch(
  () => isPagination.value,
  (newval, oldval) => {
    initPagination()
  },
  { deep: true },
)
watch(
  () => isFreezeHeader.value,
  (newval, oldval) => {
    pagging.currentpage = 1
    initPagination()
  },
  { deep: true },
)
watch(
  () => freezeValue.value,
  (newval, oldval) => {
    pagging.currentpage = 1
    initPagination()
  },
  { deep: true },
)

onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.preview-table {
  width: 100%;
  max-width: 100%;
  display: inline-block;
  overflow: auto;
  @include theme_border_color($theme-border-light);
  &::-webkit-scrollbar-thumb {
    cursor: default;
  }
  .table-body {
    // max-height: 100%;
    // overflow: auto;
  }
}
</style>
