<template>
  <el-card  >
    <h3>查询</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" :inline="true">
      <el-form-item label="渠道名称：">
        <el-input v-model="searchForm.Name" placeholder="请输入渠道名称" clearable style="width: 400px" />
      </el-form-item>

      <el-form-item label="创建时间：">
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
      <el-button type="primary" :icon="Plus" @click="handleAdd">新增渠道</el-button>
      <el-button :icon="Wallet" @click="handleViewVOPBalance">查看VOP余额</el-button>
      <el-button :icon="Refresh" @click="handleRefresh">刷新</el-button>
    </div>

    <div class="table-container">
      <div v-if="loading" v-loading="loading" element-loading-text="加载中..." style="min-height: 200px"></div>
      <div v-else id="divList">
        <el-table :data="tableData" border stripe style="width: 100%">
          <el-table-column prop="Name" label="渠道名称" min-width="150" align="center" />
          <el-table-column prop="CompanyCode" label="公司编码" width="120" align="center" />
          <el-table-column prop="SourceTypeName" label="来源类型" width="120" align="center" />
          <el-table-column prop="CreatedOn" label="创建时间" width="180" align="center" />
          <el-table-column label="操作" width="300" align="center">
            <template #default="{ row }">
              <el-space wrap style="margin:12px 0;">
              <el-button type="primary" link icon="Edit" size="small" @click="handleEdit(row)">编辑</el-button>
              <el-button type="primary" link icon="Delete" size="small" @click="handleDelete(row)">删除</el-button>
              <el-button type="primary" link icon="View" size="small" @click="handleViewSettlement(row)">查看结算</el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>
  </el-card>

  <el-dialog v-model="addDialogVisible" title="新增渠道" width="50%">
    <AddChannelComponent @saved="loadChannelList" @cancel="addDialogVisible = false" />
  </el-dialog>

  <el-dialog v-model="editDialogVisible" title="编辑渠道" width="50%">
    <UpdateChannelComponent :channel-data="currentChannel" @saved="loadChannelList" @cancel="editDialogVisible = false" />
  </el-dialog>

  <el-dialog v-model="settlementDialogVisible" title="结算余额" width="70%">
    <SettlementListComponent :channel-id="currentChannelId" @close="settlementDialogVisible = false" />
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getChannelListAPI, deleteChannelAPI } from './api'
import type { ProductChannelSearch, ProductChannelDomain } from './etypes'
import AddChannelComponent from './components/AddChannel.vue'
import UpdateChannelComponent from './components/UpdateChannel.vue'
import SettlementListComponent from './components/SettlementList.vue'

const formRef = ref()
const searchForm = reactive<ProductChannelSearch>({
  PageIndex: 1,
  PageSize: 10,
  Name: '',
  CreatedOn_Start: '',
  CreatedOn_End: '',
})

const dateRange = ref<[string, string]>(['', ''])

const tableData = ref<ProductChannelDomain[]>([])
const loading = ref(false)

const addDialogVisible = ref(false)
const editDialogVisible = ref(false)
const settlementDialogVisible = ref(false)
const currentChannel = ref<ProductChannelDomain | null>(null)
const currentChannelId = ref(0)

const handleSearch = () => {
  loadChannelList()
}

const handleReset = () => {
  searchForm.Name = ''
  dateRange.value = ['', '']
  searchForm.PageIndex = 1
  loadChannelList()
}

const handleRefresh = () => {
  loadChannelList()
}

const handleAdd = () => {
  addDialogVisible.value = true
}

const handleEdit = (row: ProductChannelDomain) => {
  currentChannel.value = row
  editDialogVisible.value = true
}

const handleDelete = (row: ProductChannelDomain) => {
  ElMessageBox.confirm('确定要删除此渠道吗？', '删除确认', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(() => {
      deleteChannelAPI(row.ID, 0)
        .then((result: any) => {
          if (result.Code === 1) {
            ElMessage.success('删除成功')
            loadChannelList()
          } else {
            ElMessage.error(result.Message || '删除失败')
          }
        })
        .catch(() => {
          ElMessage.error('删除异常')
        })
    })
    .catch(() => {})
}

const handleViewSettlement = (row: ProductChannelDomain) => {
  currentChannelId.value = row.ID
  settlementDialogVisible.value = true
}

const handleViewVOPBalance = () => {
  ElMessageBox.prompt('请选择渠道类型', 'VOP余额', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    inputPattern: /^[1-2]$/,
    inputValue: '1',
  })
    .then(({ value }) => {
      if (value) {
        ElMessage.info(`查询VOP余额：${value}`)
      }
    })
    .catch(() => {})
}

const loadChannelList = async () => {
  loading.value = true
  try {
    const params = {
      ...searchForm.value,
      PageIndex: searchForm.PageIndex,
      PageSize: searchForm.PageSize,
      CreatedOn_Start: dateRange.value[0] || undefined,
      CreatedOn_End: dateRange.value[1] || undefined,
    }

    const result: any = await getChannelListAPI(params)

    if (result.Code === 1) {
      tableData.value = result.Data?.ProductChannels || []
    } else {
      ElMessage.error(result.Message || '查询失败')
      tableData.value = []
    }
  } catch (error: any) {
    console.error('查询异常:', error)
    ElMessage.error('查询异常')
    tableData.value = []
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
