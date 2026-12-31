<template>
  <el-card  >
    <h3>西瓜优惠券列表</h3>
    <el-divider />
    <el-form ref="formRef" :inline="true">
      <el-form-item label="优惠券名称：">
        <el-input v-model="searchForm.Name" placeholder="请输入优惠券名称" clearable style="width: 400px" />
      </el-form-item>

      <el-form-item label="状态：">
        <el-select v-model="searchForm.Status" placeholder="请选择状态" clearable style="width: 400px">
          <el-option label="全部" value="" />
          <el-option label="待上架" value="0" />
          <el-option label="上架中" value="1" />
          <el-option label="已结束" value="2" />
          <el-option label="删除" value="-1" />
        </el-select>
      </el-form-item>

      <el-form-item label="商户选择：">
        <ShopSelect v-model="selectedShops" :shopIDs="shopIDs" placeholder="请选择商户" />
      </el-form-item>

      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-divider></el-divider>

    <div class="action-bar">
      <el-button type="primary" :icon="Plus" @click="handleAdd">新增</el-button>
      <el-button type="primary" :icon="Download" @click="handleExport">导出Excel</el-button>
      <el-button :icon="Refresh" @click="handleRefresh">刷新</el-button>
    </div>

    <div class="table-container">
      <div v-if="loading" v-loading="loading" element-loading-text="加载中..." style="min-height: 200px"></div>
      <div v-else>
        <el-table :data="tableData" border stripe style="width: 100%">
          <el-table-column type="selection" width="55" align="center" />
          <el-table-column prop="Name" label="优惠券名称" min-width="150" align="center" />
          <el-table-column prop="Code" label="优惠券编码" width="150" align="center" />
          <el-table-column prop="CouponCode" label="优惠券编码" width="180" align="center" />
          <el-table-column prop="StartTime" label="开始时间" width="180" align="center" />
          <el-table-column prop="EndTime" label="结束时间" width="180" align="center" />
          <el-table-column prop="Status" label="状态" width="100" align="center">
            <template #default="{ row }">
              <el-tag :type="getStatusType(row.Status)">
                {{ getStatusText(row.Status) }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="ShopName" label="所属商户" min-width="120" align="center" />
          <el-table-column prop="ShopsName" label="使用商户" min-width="200" align="center" />
          <el-table-column label="操作" width="250" align="center">
            <template #default="{ row }">
              <el-space wrap style="margin:12px 0;">
                <el-button type="primary" link icon="Edit" size="small" @click="handleEdit(row)">编辑</el-button>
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
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getXiGuaCouponAPI, saveXiGuaCouponAPI, getShopPickUpAPI } from './api'
import ShopSelect from '@/components/ShopSelect/index.vue'
import type { XiGuaCouponSearch, XiGuaCouponModel, ShopPickUpModel } from './etypes'

const formRef = ref()
const searchForm = reactive<XiGuaCouponSearch>({
  PageIndex: 1,
  PageSize: 10,
  Name: '',
  Status: '',
  MallID: undefined,
})

const selectedShops = ref<number[]>([])
const shopIDs = ref<number[]>([])
const tableData = ref<XiGuaCouponModel[]>([])
const loading = ref(false)
const pagination = reactive({
  page: 1,
  limit: 10,
  total: 0,
})

const getStatusType = (status: number): string => {
  const statusMap: Record<number, string> = {
    '-1': 'danger',
    '0': 'warning',
    '1': 'success',
    '2': 'info',
  }
  return statusMap[status] || 'info'
}

const getStatusText = (status: number): string => {
  const textMap: Record<number, string> = {
    '-1': '已删除',
    '0': '待上架',
    '1': '上架中',
    '2': '已结束',
  }
  return textMap[status] || '未知'
}

const handleSearch = () => {
  pagination.page = 1
  loadTableData()
}

const handleReset = () => {
  searchForm.Name = ''
  searchForm.Status = ''
  pagination.page = 1
  loadTableData()
}

const handleRefresh = () => {
  loadTableData()
}

const handleAdd = () => {
  ElMessage.info('新增功能（需进一步开发）')
}

const handleEdit = (row: XiGuaCouponModel) => {
  ElMessage.info(`编辑优惠券：${row.Name}`)
}

const handleView = (row: XiGuaCouponModel) => {
  ElMessage.info(`查看详情：${row.Name}`)
}

const handleDelete = (row: XiGuaCouponModel) => {
  ElMessageBox.confirm('确定要删除此优惠券吗？', '删除确认', {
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

const handleExport = () => {
  ElMessage.info('导出Excel功能（需进一步开发）')
}

const doPagination = (e: any) => {
  pagination.page = e.page
  pagination.limit = e.limit
  loadTableData()
}

const handleShopChange = (shops: any[]) => {
  selectedShops.value = shops.map((s: any) => s.id)
}

const handleShopConfirm = (shops: any[]) => {
  shopIDs.value = shops.map((s: any) => s.id)
}

const loadTableData = async () => {
  loading.value = true
  try {
    const params = {
      PageIndex: pagination.page,
      PageSize: pagination.limit,
      MallID: searchForm.MallID,
      Name: searchForm.Name,
      Status: searchForm.Status,
    }

    const result: any = await getXiGuaCouponAPI(params)

    if (result.Code === 1) {
      tableData.value = result.Data?.List || []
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
