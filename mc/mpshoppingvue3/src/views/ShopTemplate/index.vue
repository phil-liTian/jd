<template>
  <el-card  >
    <h3>查询</h3>
    <el-divider />
    <el-form ref="formRef" :inline="true">
      <el-form-item label="活动名称：">
        <el-input v-model="searchForm.Name" placeholder="请输入活动名称" clearable style="width: 400px" />
      </el-form-item>

      <el-form-item label="状态：">
        <el-select v-model="searchForm.Status" placeholder="请选择状态" clearable style="width: 400px">
          <el-option label="全部" value="" />
          <el-option label="进行中" :value="1" />
          <el-option label="已结束" :value="2" />
        </el-select>
      </el-form-item>

      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-divider></el-divider>

    <div class="action-bar">
      <el-button type="primary" :icon="Plus" @click="handleAddActivity">新增活动</el-button>
      <el-button type="primary" :icon="Plus" @click="handleAddFocusPhoto">新增焦点图</el-button>
      <el-button :icon="Refresh" @click="handleRefresh">刷新</el-button>
    </div>

    <div class="table-container">
      <div v-if="loading" v-loading="loading" element-loading-text="加载中..." style="min-height: 200px"></div>
      <el-table v-else :data="tableData" border stripe style="width: 100%">
        <el-table-column prop="Name" label="活动名称" min-width="150" align="center" />
        <el-table-column prop="StatusName" label="状态" width="100" align="center">
          <template #default="{ row }">
            <el-tag v-if="row.Status === 1" type="warning">进行中</el-tag>
            <el-tag v-else-if="row.Status === 2" type="success">已结束</el-tag>
            <el-tag v-else>未知</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="Sort" label="排序" width="80" align="center" />
        <el-table-column label="操作" width="300" align="center">
          <template #default="{ row }">
            <el-space wrap style="margin:12px 0;">
              <el-button type="primary" link icon="Edit" size="small" @click="handleEditActivity(row)">编辑</el-button>
              <el-button type="primary" link icon="Delete" size="small"
                @click="handleDeleteActivity(row)">删除</el-button>
            </el-space>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <pagination v-model:page="pagination.page" v-model:limit="pagination.limit" :total="pagination.total"
      @pagination="doPagination" />
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getActivityListAPI, getActivityAPI, addUpdateActivityAPI } from './api'
import type { ActivitySearch, ActivityModel, ActivityListResponse } from './etypes'

const formRef = ref()
const searchForm = reactive<ActivitySearch>({
  PageIndex: 1,
  PageSize: 10,
  Name: '',
  Status: null,
})

const tableData = ref<ActivityModel[]>([])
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
  searchForm.Name = ''
  searchForm.Status = null
  pagination.page = 1
  loadTableData()
}

const handleRefresh = () => {
  loadTableData()
}

const handleAddActivity = () => {
  ElMessage.info('新增活动功能（需进一步开发）')
}

const handleAddFocusPhoto = () => {
  ElMessage.info('新增焦点图功能（需进一步开发）')
}

const handleEditActivity = (row: ActivityModel) => {
  ElMessage.info(`编辑活动：${row.Name}`)
}

const handleDeleteActivity = (row: ActivityModel) => {
  ElMessageBox.confirm('确定要删除此活动吗？', '删除确认', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(() => {
      ElMessage.success('删除成功')
      loadTableData()
    })
    .catch(() => { })
}

const doPagination = (e: any) => {
  pagination.page = e.page
  pagination.limit = e.limit
  loadTableData()
}

const loadTableData = async () => {
  loading.value = true
  try {
    const result: any = await getActivityListAPI(searchForm)

    if (result.Code === 1) {
      tableData.value = result.Data?.Activities || []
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
