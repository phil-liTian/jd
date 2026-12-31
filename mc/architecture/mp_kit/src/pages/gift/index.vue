<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">礼品列表</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="100px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="状态：" prop="Status">
                <el-select v-model="searchForm.Status" placeholder="全部" style="width: 240px">
                  <el-option v-for="opt in GiftStatusOptions" :key="String(opt.value)" :label="opt.label" :value="opt.value" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="支付方式：" prop="PayType">
                <el-select v-model="searchForm.PayType" placeholder="全部" style="width: 240px">
                  <el-option v-for="opt in GiftPayTypeOptions" :key="String(opt.value)" :label="opt.label" :value="opt.value" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="库存来源：" prop="GiftType">
                <el-select v-model="searchForm.GiftType" placeholder="全部" style="width: 240px">
                  <el-option v-for="opt in GiftTypeOptions" :key="String(opt.value)" :label="opt.label" :value="opt.value" />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="关键字：" prop="Keyword">
                <el-input v-model="searchForm.Keyword" style="width: 240px" placeholder="礼品名称，编号" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="handleSearch">
              <el-icon><Search /></el-icon>&nbsp;&nbsp;查询
            </el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button plain type="primary" @click="handleAdd">
          <el-icon><Plus /></el-icon>&nbsp;&nbsp;新增
        </el-button>
        <el-button plain type="primary" @click="handleRefresh">
          <el-icon><Refresh /></el-icon>&nbsp;&nbsp;刷新
        </el-button>
        <el-button plain type="primary" @click="handleExport">
          <el-icon><Download /></el-icon>&nbsp;&nbsp;导出
        </el-button>
        <el-button plain type="primary" @click="handleBatchUpdateStatus(1)">
          <el-icon><MagicStick /></el-icon>&nbsp;&nbsp;批量启用
        </el-button>
        <el-button plain type="primary" @click="handleBatchUpdateStatus(0)">
          <el-icon><MagicStick /></el-icon>&nbsp;&nbsp;批量冻结
        </el-button>
      </div>
      <div class="mg-result-box">
        <el-table
          :data="tableData.list"
          v-loading="tableData.loading"
          stripe
          @sort-change="handleSortChange"
          @selection-change="handleSelectionChange"
        >
          <el-table-column type="selection" width="55" />
          <el-table-column prop="ID" label="编号" width="80" />
          <el-table-column prop="Name" label="礼品名称" min-width="160" show-overflow-tooltip />
          <el-table-column prop="GiftCategoryName" label="归属分类" width="120" />
          <el-table-column prop="PayTypeName" label="支付方式" width="110" />
          <el-table-column prop="GiftTypeName" label="库存来源" width="150" />
          <el-table-column prop="Bonus" label="所需积分" width="110" sortable="custom" />
          <el-table-column prop="CouponCount" label="剩余库存" width="110" sortable="custom" />
          <el-table-column prop="ExchangedCount" label="已兑换数" width="100" />
          <el-table-column prop="IsMPGift" label="客服台兑礼" width="100">
            <template #default="{ row }">{{ row.IsMPGift ? '是' : '否' }}</template>
          </el-table-column>
          <el-table-column label="状态" width="90" fixed="right">
            <template #default="{ row }">
              <el-tag :class="getStatusExtCss(row.StatusExt)" style="color: #fff; border-style: none">{{ row.StatusName }}</el-tag>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <el-pagination
          v-model:current-page="tableData.pageIndex"
          v-model:page-size="tableData.pageSize"
          :total="tableData.total"
          :page-sizes="[10, 20, 50]"
          layout="total, sizes, prev, pager, next"
          @change="getData"
        />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
definePage({
  meta: {
    title: '礼品列表',
    icon: 'Gift',
    permission: 'gift:list',
    requiresAuth: true,
  },
})

import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getGiftPageListApi } from '@/api/gift'
import { GiftStatusOptions, GiftPayTypeOptions, GiftTypeOptions } from '@/constants/gift'

const searchForm = reactive({
  Status: '' as number | string,
  PayType: '' as number | string,
  GiftType: '' as number | string,
  Keyword: '',
  SortBy: '',
  SortDirection: '',
})

const tableData = reactive({
  list: [] as any[],
  loading: false,
  pageIndex: 1,
  pageSize: 10,
  total: 0,
})

async function getData() {
  tableData.loading = true
  const res = await getGiftPageListApi({
    PageIndex: tableData.pageIndex,
    PageSize: tableData.pageSize,
    ...searchForm,
  }).finally(() => {
    tableData.loading = false
  })
  if (res.m === 1) {
    tableData.list = res.d ?? []
    tableData.total = res.c ?? 0
  } else {
    ElMessage.error(res.e || '请求失败')
    tableData.list = []
    tableData.total = 0
  }
}

function handleSearch() {
  tableData.pageIndex = 1
  getData()
}

function handleRefresh() {
  tableData.pageIndex = 1
  tableData.pageSize = 10
  getData()
}

function handleAdd() {
  // TODO: 新增礼品
}

function handleExport() {
  // TODO: 导出
}

const batchIds = ref<{ ID: number; Name: string }[]>([])

function handleSelectionChange(val: any[]) {
  batchIds.value = val.map((item) => ({ ID: item.ID, Name: item.Name }))
}

function handleBatchUpdateStatus(status: number) {
  if (!batchIds.value.length) {
    ElMessage.error('请选择礼品')
    return
  }
  const message = status === 1 ? '确认要启用当前选中礼品吗？' : '确认要冻结当前选中礼品吗？'
  ElMessageBox.confirm(message, '提示', { confirmButtonText: '确定', cancelButtonText: '取消', type: 'warning' })
    .then(() => {
      // TODO: 批量更新状态
    })
    .catch(() => {})
}

function handleSortChange({ prop, order }: { prop: string | null; order: string | null }) {
  searchForm.SortBy = prop ?? ''
  searchForm.SortDirection = order === 'descending' ? 'desc' : order === 'ascending' ? 'asc' : ''
  tableData.pageIndex = 1
  getData()
}

function getStatusExtCss(statusExt: number) {
  if (statusExt === 0) return 'label-warning'
  if (statusExt > 0) return 'label-success'
  return 'label-danger'
}

onMounted(getData)
</script>
