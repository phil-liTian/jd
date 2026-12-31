<template>
  <el-card  >
    <h3>查询</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" :inline="true">
      <el-form-item label="商品组名称：">
        <el-select v-model="searchForm.GroupCode" placeholder="请选择商品组" clearable style="width: 400px">
          <el-option label="全部" value="-1" />
          <el-option v-for="item in jdGroups" :key="item.skuGroupCode" :label="item.name" :value="item.skuGroupCode" />
        </el-select>
      </el-form-item>

      <el-form-item label="导入状态：">
        <el-select v-model="searchForm.ImportJDProductStatus" placeholder="请选择导入状态" clearable style="width: 400px">
          <el-option label="全部" value="-1" />
          <el-option v-for="item in importStatusDict" :key="item.value" :label="item.label" :value="item.value" />
        </el-select>
      </el-form-item>

      <el-form-item label="导入时间：">
        <el-date-picker v-model="dateRange" type="daterange" range-separator="至" start-placeholder="开始时间"
          end-placeholder="结束时间" value-format="YYYY-MM-DD" style="width: 400px" />
      </el-form-item>

      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-divider></el-divider>

    <div class="action-bar">
      <el-button type="primary" :icon="Refresh" @click="handleRefresh">刷新</el-button>
    </div>

    <div class="table-container">
      <div v-if="loading" v-loading="loading" element-loading-text="加载中..." style="min-height: 200px"></div>
      <el-table v-else :data="tableData" border stripe style="width: 100%">
        <el-table-column prop="taskID" label="任务ID" width="180" align="center" />
        <el-table-column prop="taskName" label="任务名称" min-width="200" align="center" />
        <el-table-column prop="importStatus" label="导入状态" width="120" align="center">
          <template #default="{ row }">
            <el-tag :type="getStatusType(row.importStatus)">{{ getStatusText(row.importStatus) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="createTime" label="创建时间" width="180" align="center" />
        <el-table-column label="操作" width="200" align="center">
          <template #default="{ row }">
            <el-space wrap style="margin:12px 0;">
              <el-button type="primary" link :icon="View" size="small"
                @click="handleViewDetail(row.taskID)">查看详情</el-button>
              <el-button type="primary" link :icon="Refresh" size="small"
                @click="handleRetry(row.taskID)">重试</el-button>
            </el-space>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <pagination v-model:page="pagination.page" v-model:limit="pagination.limit" :total="pagination.total"
      @pagination="doPagination" />
  </el-card>

  <!-- 任务详情对话框 -->
  <el-dialog v-model="detailDialogVisible" title="导入任务详情" width="80%">
    <div v-if="currentTask">
      <el-descriptions :column="2" border>
        <el-descriptions-item label="任务ID">{{ currentTask.taskID }}</el-descriptions-item>
        <el-descriptions-item label="任务名称">{{ currentTask.taskName }}</el-descriptions-item>
        <el-descriptions-item label="导入状态">{{ getStatusText(currentTask.importStatus) }}</el-descriptions-item>
        <el-descriptions-item label="创建时间">{{ currentTask.createTime }}</el-descriptions-item>
      </el-descriptions>

      <h4 v-if="currentTask.FailedSkuList && currentTask.FailedSkuList.length > 0">导入失败的SKU</h4>
      <el-table :data="currentTask.FailedSkuList" border stripe max-height="300">
        <el-table-column prop="SkuID" label="SKU ID" width="200" align="center" />
        <el-table-column prop="FailReason" label="失败原因" min-width="300" align="center" />
      </el-table>
    </div>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, onMounted } from 'vue'
import { searchJDProductImportTaskAPI, getJDImportTaskAPI, importRetryAPI } from './api'
import type { JDProductImportTaskSearch, JDProductImportTaskDomain } from './etypes'

const formRef = ref()
const searchForm = ref<JDProductImportTaskSearch>({
  PageNo: 1,
  PageSize: 10,
  GroupCode: '-1',
  ImportJDProductStatus: -1,
})

const dateRange = ref<[string, string]>(['', ''])

const tableData = ref<JDProductImportTaskDomain[]>([])
const loading = ref(false)
const pagination = ref({
  page: 1,
  limit: 10,
  total: 0,
})

const jdGroups = ref<{ skuGroupCode: string; name: string }[]>([])
const importStatusDict = ref<{ value: number; label: string }[]>([])

const detailDialogVisible = ref(false)
const currentTask = ref<JDProductImportTaskDomain | null>(null)

const getStatusType = (status: number): string => {
  const statusMap: Record<number, string> = {
    '0': 'warning',
    '1': 'success',
    '2': 'danger',
  }
  return statusMap[status] || 'info'
}

const getStatusText = (status: number): string => {
  const item = importStatusDict.value.find((d) => d.value === status)
  return item ? item.label : status.toString()
}

const handleSearch = () => {
  pagination.value.page = 1
  loadTableData()
}

const handleReset = () => {
  searchForm.value = {
    PageNo: 1,
    PageSize: 10,
    GroupCode: '-1',
    ImportJDProductStatus: -1,
  }
  dateRange.value = ['', '']
  pagination.value.page = 1
  loadTableData()
}

const handleRefresh = () => {
  loadTableData()
}

const doPagination = (e: any) => {
  pagination.value.page = e.page
  pagination.value.limit = e.limit
  loadTableData()
}

const handleViewDetail = (taskID: string) => {
  getJDImportTaskAPI(taskID)
    .then((result: any) => {
      if (result.Code === 1) {
        currentTask.value = result.Data
        detailDialogVisible.value = true
      } else {
        console.error('获取任务详情失败:', result.Message)
      }
    })
    .catch((error: any) => {
      console.error('获取任务详情异常:', error)
    })
}

const handleRetry = (taskID: string) => {
  importRetryAPI(taskID)
    .then((result: any) => {
      if (result.Code === 1) {
        ElMessage.success('重试导入成功')
        loadTableData()
      } else {
        ElMessage.error(result.Message || '重试导入失败')
      }
    })
    .catch((error: any) => {
      console.error('重试导入异常:', error)
      ElMessage.error('重试导入异常')
    })
}

const loadTableData = async () => {
  loading.value = true
  try {
    const params = {
      ...searchForm.value,
      PageNo: pagination.value.page,
      PageSize: pagination.value.limit,
      StartTime: dateRange.value[0] || undefined,
      EndTime: dateRange.value[1] || undefined,
    }

    const result: any = await searchJDProductImportTaskAPI(params)

    if (result.Code === 1) {
      tableData.value = result.Data || []
      pagination.value.total = result.Data?.Count || 0
    } else {
      ElMessage.error(result.Message || '查询失败')
      tableData.value = []
      pagination.value.total = 0
    }
  } catch (error: any) {
    console.error('查询异常:', error)
    ElMessage.error('查询异常')
    tableData.value = []
    pagination.value.total = 0
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  loadJDGroups()
  loadImportStatusDict()
  loadTableData()
})

const loadJDGroups = () => {
  jdGroups.value = []
}

const loadImportStatusDict = () => {
  importStatusDict.value = [
    { value: -1, label: '全部' },
    { value: 0, label: '待导入' },
    { value: 1, label: '导入中' },
    { value: 2, label: '导入成功' },
    { value: 3, label: '导入失败' },
  ]
}
</script>

<style scoped lang="scss">
.action-bar {
  margin: 16px 0;
}

.table-container {
  min-height: 200px;
}
</style>
