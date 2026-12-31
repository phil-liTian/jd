<template>
  <div>
    <div class="table-header">
      <h4>店铺汇总数据</h4>
    </div>
    <div class="table-container">
      <div v-if="loading" v-loading="loading" element-loading-text="加载中..." style="min-height: 200px"></div>
      <el-table v-else :data="tableData" border stripe style="width: 100%">
        <el-table-column prop="Key" label="项目" min-width="150" align="center" />
        <el-table-column prop="Value" label="数值" min-width="150" align="center" />
      </el-table>
      <pagination v-model:page="pagination.page" v-model:limit="pagination.limit" :total="pagination.total" @pagination="doPagination" />
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { getShopSummaryReportAPI } from '../api'

const props = defineProps<{
  dateRange: any[]
  refresh: Function
}>()

const emit = defineEmits<{
  loaded: []
}>()

const loading = ref(false)
const tableData = ref<any[]>([])
const pagination = reactive({
  page: 1,
  limit: 10,
  total: 0,
})

const emitLoaded = () => {
  emit('loaded')
}

const loadTableData = async () => {
  loading.value = true
  try {
    const params = {
      PageIndex: pagination.page,
      PageSize: pagination.limit,
      StartTime: props.dateRange[0] || undefined,
      EndTime: props.dateRange[1] || undefined,
    }

    tableData.value = []
    emitLoaded()
  } catch (error: any) {
    console.error('加载异常:', error)
  } finally {
    loading.value = false
  }
}

const refresh = () => {
  loadTableData()
}

const doPagination = (e: any) => {
  pagination.page = e.page
  pagination.limit = e.limit
  loadTableData()
}
</script>

<style scoped lang="scss">
.table-header {
  margin-bottom: 16px;
}

.table-container {
  min-height: 200px;
}
</style>
