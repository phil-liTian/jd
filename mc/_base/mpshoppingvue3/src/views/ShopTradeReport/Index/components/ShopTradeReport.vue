<template>
  <el-card  >
    <h3>查询</h3>
    <el-divider />
    <el-form ref="formRef" :inline="true">
      <el-form-item label="查询时间范围：">
        <el-date-picker
          v-model="dateRange"
          type="daterange"
          range-separator="至"
          start-placeholder="开始时间"
          end-placeholder="结束时间"
          value-format="YYYY-MM-DD"
          style="width: 400px"
        />
      </el-form-item>

      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-divider></el-divider>

    <div class="action-bar">
      <el-button type="primary" :icon="Download" @click="handleExport">导出Excel</el-button>
      <el-button :icon="Refresh" @click="handleRefresh">刷新</el-button>
    </div>

    <div class="table-container">
      <div v-if="loading" v-loading="loading" element-loading-text="加载中..." style="min-height: 200px"></div>
      <div v-else id="divList"></div>
    </div>

    <pagination v-model:page="pagination.page" v-model:limit="pagination.limit" :total="pagination.total" @pagination="doPagination" />
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { getOrderTradeReportAPI, getOrderDatasAPI, getOrderStatusDatasAPI } from './api'

const props = defineProps<{
  refresh: Function
  dateRange: {
    type: Array as unknown
    default: () => []
  }
}>()

const emit = defineEmits<{
  loaded: []
}>()

const formRef = ref()
const loading = ref(false)
const dateRange = ref<string[]>([])

const pagination = reactive({
  page: 1,
  limit: 10,
  total: 0
})

const tableData = ref<any[]>([])

const fetchData = async () => {
  loading.value = true
  try {
    const params = {
      PageIndex: pagination.page,
      PageSize: pagination.limit,
      StartTime: props.dateRange[0] || undefined,
      EndTime: props.dateRange[1] || undefined
    }

    const result: any = await getOrderTradeReportAPI(params)

    if (result.Code === 1) {
      tableData.value = result.Data || []
      pagination.total = result.Data?.Count || 0
      emit('loaded')
    } else {
      ElMessage.error(result.Message || '查询失败')
      tableData.value = []
      pagination.total = 0
    }
  } catch (error: any) {
    console.error('查询异常:', error)
    ElMessage.error('查询异常')
    tableData.value = []
    pagination.total = 0
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  pagination.page = 1
  fetchData()
}

const handleReset = () => {
  dateRange.value = ['', '']
  pagination.page = 1
  fetchData()
}

const handleRefresh = () => {
  fetchData()
}

const handleExport = () => {
  ElMessage.info('导出Excel功能')
}

const doPagination = (e: any) => {
  pagination.page = e.page
  pagination.limit = e.limit
  fetchData()
}

watch(() => props.dateRange, () => {
  pagination.page = 1
  fetchData()
})
</script>

<style scoped lang="scss">
.action-bar {
  margin: 16px 0;
}

.table-container {
  min-height: 200px;
}
</style>
