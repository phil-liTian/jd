<template>
  <el-card  >
    <h3>查询</h3>
    <el-divider />
    <el-form ref="formRef" :inline="true">
      <el-form-item label="商场ID：">
        <el-input v-model="searchForm.MallID" placeholder="请输入商场ID" clearable style="width: 400px" />
      </el-form-item>

      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-divider></el-divider>

    <div class="action-bar">
      <el-button type="primary" :icon="Plus" @click="handleAdd">新增配置</el-button>
      <el-button :icon="Refresh" @click="handleRefresh">刷新</el-button>
    </div>

    <!-- 配置列表 -->
    <div class="table-container">
      <div v-if="loading" v-loading="loading" element-loading-text="加载中..." style="min-height: 200px"></div>
      <div v-else id="divList">
        <el-table :data="tableData" border stripe style="width: 100%">
          <el-table-column prop="MallName" label="商场名称" min-width="150" align="center" />
          <el-table-column prop="ShopName" label="商户名称" min-width="150" align="center" />
          <el-table-column prop="AccountTypeDesc" label="账户类型" width="150" align="center" />
          <el-table-column prop="BrokerageScale" label="分账比例" width="100" align="center" />
          <el-table-column prop="OpenBudgetControl" label="预算控制" width="120" align="center">
            <template #default="{ row }">
              <el-tag :type="row.OpenBudgetControl ? 'success' : 'info'">
                {{ row.OpenBudgetControl ? '启用' : '禁用' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="350" align="center">
            <template #default="{ row }">
              <el-space wrap style="margin:12px 0;">
                <el-button type="primary" link icon="Edit" size="small" @click="handleEdit(row)">编辑</el-button>
                <el-button type="primary" link icon="View" size="small" @click="handleManageShop(row)">管理商户</el-button>
                <el-button type="primary" link icon="Setting" size="small"
                  @click="handleManageBudget(row)">预算控制</el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getConfigListAPI, updateConfigAPI, getNotShopIdListAPI, getSharePayAccountByMallAPI } from './api'
import type { PlatformBrokerageConfigSearch, PlatformBrokerageConfigModel } from './etypes'

const formRef = ref()
const searchForm = reactive<PlatformBrokerageConfigSearch>({
  MallID: '',
  PageIndex: 1,
  PageSize: 10,
})

const tableData = ref<PlatformBrokerageConfigModel[]>([])
const loading = ref(false)
const pagination = reactive({
  page: 1,
  limit: 10,
  total: 0,
})

const handleSearch = () => {
  pagination.page = 1
  loadTableData()
}

const handleReset = () => {
  searchForm.MallID = ''
  pagination.page = 1
  loadTableData()
}

const handleRefresh = () => {
  loadTableData()
}

const handleAdd = () => {
  ElMessage.info('点击"新增配置"功能进行操作')
}

const handleEdit = (row: PlatformBrokerageConfigModel) => {
  ElMessage.info(`编辑配置：${row.MallName}`)
}

const handleManageShop = (row: PlatformBrokerageConfigModel) => {
  ElMessage.info(`管理商户：${row.MallName}`)
}

const handleManageBudget = (row: PlatformBrokerageConfigModel) => {
  ElMessage.info(`预算控制：${row.MallName}`)
}

const loadTableData = async () => {
  loading.value = true
  try {
    const result: any = await getConfigListAPI(searchForm)

    if (result.Code === 1) {
      tableData.value = result.Data || []
      pagination.total = result.Data?.Count || 0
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
</script>

<style scoped lang="scss">
.action-bar {
  margin: 16px 0;
}

.table-container {
  min-height: 200px;
}
</style>
