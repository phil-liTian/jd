<template>
  <el-card  >
    <h3>查询</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" :inline="true">
      <el-form-item label="所属渠道：">
        <el-select v-model="searchForm.ChannelID" placeholder="请选择渠道" clearable style="width: 400px" filterable>
          <el-option label="全部" value="" />
          <el-option v-for="item in channels" :key="item.ID" :label="item.Name" :value="item.ID" />
        </el-select>
      </el-form-item>

      <el-form-item label="是否上架：">
        <el-select v-model="searchForm.OnSaleStatus" placeholder="请选择" clearable style="width: 400px">
          <el-option label="全部" value="" />
          <el-option label="已上架" :value="1" />
          <el-option label="下架" :value="3" />
        </el-select>
      </el-form-item>

      <el-form-item label="状态：">
        <el-select v-model="searchForm.Status" placeholder="请选择" clearable style="width: 400px">
          <el-option label="全部" value="" />
        </el-select>
      </el-form-item>

      <el-form-item label="商品标题：">
        <el-input v-model="searchForm.Name" placeholder="请输入商品标题" clearable style="width: 400px" />
      </el-form-item>

      <el-form-item label="商品编码：">
        <el-input v-model="searchForm.Code" placeholder="请输入商品编码" clearable style="width: 400px" />
      </el-form-item>

      <el-form-item label="商品Sku编码：">
        <el-input v-model="searchForm.SkuCode" placeholder="请输入商品Sku编码" clearable style="width: 400px" />
      </el-form-item>

      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-divider></el-divider>

    <div class="action-bar">
      <el-button type="primary" :icon="Plus" @click="handleAdd">新增</el-button>
      <el-button :icon="Wallet" @click="handleChannelScale">渠道价管理</el-button>
      <el-button :icon="Upload" @click="handleTax">税率配置</el-button>
      <el-button :icon="Download" @click="handleExport">导出</el-button>
      <el-button :icon="Refresh" @click="handleRefresh">刷新</el-button>
    </div>

    <div class="table-container">
      <div v-if="loading" v-loading="loading" element-loading-text="加载中..." style="min-height: 200px"></div>
      <div v-else id="divList">
        <el-table :data="tableData" border stripe style="width: 100%">
          <el-table-column type="selection" width="55" align="center" />
          <el-table-column prop="Name" label="商品标题" min-width="200" align="center" />
          <el-table-column prop="Code" label="商品编码" width="120" align="center" />
          <el-table-column prop="SkuCode" label="商品Sku编码" width="150" align="center" />
          <el-table-column prop="StatusName" label="状态" width="100" align="center" />
          <el-table-column prop="ChannelName" label="渠道" width="120" align="center" />
          <el-table-column prop="OnSaleName" label="上架状态" width="100" align="center" />
          <el-table-column label="操作" width="350" align="center">
            <template #default="{ row }">
              <el-space wrap style="margin:12px 0;">
                <el-button type="primary" link icon="Edit" size="small" @click="handleEdit(row)">编辑</el-button>
                <el-button type="primary" link icon="View" size="small" @click="handleViewDetail(row)">查看</el-button>
                <el-button type="primary" link icon="Delete" size="small" @click="handleDelete(row)">删除</el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>

    <pagination v-model:page="pagination.page" v-model:limit="pagination.limit" :total="pagination.total"
      @pagination="doPagination" />
  </el-card>

  <!-- 渠道价管理对话框 -->
  <el-dialog v-model="channelScaleDialogVisible" title="渠道价管理" width="50%">
    <ChannelScaleComponent @close="channelScaleDialogVisible = false" />
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import {
  getChannelsAPI,
  batchChange3TPPriceAPI,
  getCustomerCategorySearchListAPI,
  findWareGroupsAPI,
  findSkusByGroupCodeAPI,
  saveTaxAPI,
  getJDSkuListViewAPI,
  getProductsListAPI,
} from './api'
import type { ProductSearchRequest, ProductChannelModel, WareGroupResponse, FindSkusResponse } from './etypes'
import ChannelScaleComponent from './components/ChannelScale.vue'

const formRef = ref()
const searchForm = reactive<ProductSearchRequest>({
  PageNo: 1,
  PageSize: 20,
  ChannelID: '',
  OnSaleStatus: '',
  Status: '',
  Name: '',
  Code: '',
  SkuCode: '',
})

const tableData = ref<any[]>([])
const loading = ref(false)
const channels = ref<ProductChannelModel[]>([])
const channelScaleDialogVisible = ref(false)
const pagination = reactive({
  page: 1,
  limit: 20,
  total: 0,
})

const handleSearch = () => {
  pagination.page = 1
  loadTableData()
}

const handleReset = () => {
  searchForm.ChannelID = ''
  searchForm.OnSaleStatus = ''
  searchForm.Status = ''
  searchForm.Name = ''
  searchForm.Code = ''
  searchForm.SkuCode = ''
  pagination.page = 1
  loadTableData()
}

const handleRefresh = () => {
  loadTableData()
}

const handleAdd = () => {
  ElMessage.info('请点击"新增商品"功能进行操作')
}

const handleEdit = (row: any) => {
  ElMessage.info(`编辑商品：${row.Name}`)
}

const handleViewDetail = (row: any) => {
  ElMessage.info(`查看商品：${row.Name}`)
}

const handleDelete = (row: any) => {
  ElMessageBox.confirm('确定要删除此商品吗？', '删除确认', {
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

const handleChannelScale = () => {
  channelScaleDialogVisible.value = true
}

const handleTax = () => {
  ElMessage.info('税率配置功能')
}

const handleExport = () => {
  ElMessage.info('导出功能')
}

const doPagination = (e: any) => {
  pagination.page = e.page
  pagination.limit = e.limit
  loadTableData()
}

const loadTableData = async () => {
  loading.value = true
  try {
    const result: any = await getProductsListAPI(searchForm)

    if (result.Code === 1) {
      tableData.value = result.Data?.ProductList || []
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

const loadChannels = async () => {
  try {
    const result: any = await getChannelsAPI(0)

    if (result.Code === 1) {
      channels.value = result.Data || []
    } else {
      channels.value = []
    }
  } catch (error: any) {
    console.error('加载渠道失败:', error)
    channels.value = []
  }
}

onMounted(() => {
  loadChannels()
  loadTableData()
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
