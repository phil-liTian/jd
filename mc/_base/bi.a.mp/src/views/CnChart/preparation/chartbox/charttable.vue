<template>
  <div class="charttable" ref="charttableref">
    <vxe-table :data="showTableData" size="small" border show-overflow :min-height="50" :max-height="maxHeight" :scroll-y="{ enabled: true }">
      <vxe-column v-for="column in tableColumns" :key="column.alias" :field="column.alias" :title="column.title"></vxe-column>
    </vxe-table>
    <el-pagination
      v-model:current-page="pagging.currentpage"
      :page-size="pagging.size"
      layout="total, prev, pager, next"
      :total="pagging.total"
      @size-change="handleSizeChange"
      @current-change="handleCurrentChange"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'

const props = defineProps<{
  propsChartOption?: any
}>()

const chartoption = props.propsChartOption
const searchParam = ref(null)

const tableColumns: any = ref([])
const tableData = ref([])
const showTableData = ref([])
const init = () => {
  tableColumns.value = chartoption.searchRes.columns
  tableData.value = chartoption.searchRes.rows
  pagging.value.total = tableData.value.length
  filterTableData()
}

// 分页
const pagging = ref({
  size: 20,
  currentpage: 1,
  total: 0,
})
const handleSizeChange = () => {
  filterTableData()
}
const handleCurrentChange = () => {
  filterTableData()
}
const filterTableData = () => {
  showTableData.value = chartoption.searchRes.rows.slice(pagging.value.size * (pagging.value.currentpage - 1), pagging.value.size * pagging.value.currentpage)
}

const maxWidth = ref(0)
const maxHeight = ref(0)
const charttableref = ref()
const getMaxHeight = () => {
  let width = document.documentElement.clientWidth
  maxWidth.value = width - 601
  if (charttableref.value && charttableref.value.clientHeight) {
    maxHeight.value = charttableref.value.clientHeight - 30
  }
}

onMounted(() => {
  init()
  getMaxHeight()
})
window.onresize = function () {
  getMaxHeight()
}
</script>

<style lang="scss" scoped>
.charttable {
  height: 100%;
}
:deep(.el-table-v2) {
  width: 100%;
  .el-table-v2__table {
    width: 100%;
    border: var(--el-table-border);
  }
}
</style>
