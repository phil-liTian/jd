<template>

  <el-card class="search-card">
    <el-form ref="searchFormRef" :model="searchForm" :inline="true">
      <el-form-item label="商品名称/编号">
        <el-input v-model="searchForm.Keyword" placeholder="请输入商品名称/编号" clearable />
      </el-form-item>
      <el-form-item label="商户">
        <el-select v-model="searchForm.ShopID" placeholder="全部" clearable filterable>
          <el-option label="全部" value="" />
          <el-option v-for="shop in shopList" :key="shop.ID" :label="`[${shop.ID}]${shop.ShopName}`"
            :value="String(shop.ID)" />
        </el-select>
      </el-form-item>
      <el-form-item label="商品库">
        <el-select v-model="searchForm.ProductChannelId" placeholder="全部" clearable filterable>
          <el-option label="全部" value="" />
          <el-option v-for="channel in channelList" :key="channel.ID" :label="channel.Name"
            :value="String(channel.ID)" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>
  </el-card>

  <el-card class="table-card">
    <template #header>
      <div class="card-header">
        <span>商品模块</span>
      </div>
    </template>

    <el-table v-loading="loading" :data="tableData" stripe border>
      <el-table-column prop="ProductCode" label="商品编号" width="120" align="center" />
      <el-table-column prop="ProductName" label="商品名称" width="220" align="center" show-overflow-tooltip />
      <el-table-column prop="ShopName" label="商户名称" width="140" align="center" />
      <el-table-column prop="ChannelName" label="商品库" width="120" align="center" />
      <el-table-column label="划线价" width="120" align="center">
        <template #default="{ row }">
          {{ row.Price }}
        </template>
      </el-table-column>
      <el-table-column label="销售价" width="120" align="center">
        <template #default="{ row }">
          {{ row.Price }}
        </template>
      </el-table-column>
      <el-table-column prop="StoreCount" label="库存" width="100" align="center" />
      <el-table-column prop="StatusName" label="状态" width="100" align="center" />
      <el-table-column label="操作" width="120" align="center">
        <template #default="{ row }">
          <el-space wrap style="margin:12px 0;">
            <el-button plain size="small" :icon="Check" @click="handleSelect(row)">选择</el-button>
          </el-space>
        </template>
      </el-table-column>
    </el-table>

    <el-pagination v-model:current-page="pagination.pageIndex" v-model:page-size="pagination.pageSize"
      :total="pagination.total" :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next, jumper"
      @size-change="handleSearch" @current-change="handleSearch" />
  </el-card>
</template>

<script setup lang="ts">
defineOptions({
  name: 'ProductModule',
})

import { ref, reactive } from 'vue'
import { ElMessage } from 'element-plus'
import { Search, RefreshLeft, Check } from '@element-plus/icons-vue'
import store from '@/store'
import { ProductModuleListViewAPI } from './api'
import type { SearchForm, ProductModuleItem, ShopOption, ChannelOption } from './etypes'

declare global {
  function chooseProduct(product: ProductModuleItem): void
}

const searchForm = reactive<SearchForm>({
  MallID: 0,
  Keyword: '',
  ShopID: '',
  ProductChannelId: '',
  PageIndex: 1,
  PageSize: 10,
})

const tableData = ref<ProductModuleItem[]>([])
const loading = ref(false)
const pagination = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
})

const shopList = ref<ShopOption[]>([])
const channelList = ref<ChannelOption[]>([])

const searchFormRef = ref()

const initForm = () => {
  searchForm.MallID = store.getters.mallId
  searchForm.Keyword = ''
  searchForm.ShopID = ''
  searchForm.ProductChannelId = ''
  searchForm.PageIndex = 1
  searchForm.PageSize = 10
  pagination.pageIndex = 1
  pagination.pageSize = 10
}

const handleSearch = async () => {
  loading.value = true
  searchForm.PageIndex = pagination.pageIndex
  searchForm.PageSize = pagination.pageSize
  searchForm.MallID = store.getters.mallId

  try {
    const res: any = await ProductModuleListViewAPI(searchForm)
    if (res.Code === 1) {
      tableData.value = res.Data || []
      pagination.total = res.Count || 0
    } else {
      ElMessage.error(res.Message || '获取列表失败')
    }
  } catch (error) {
    ElMessage.error('获取列表失败')
  } finally {
    loading.value = false
  }
}

const handleReset = () => {
  initForm()
  handleSearch()
}

const handleSelect = (row: ProductModuleItem) => {
  if (typeof chooseProduct === 'function') {
    chooseProduct(row)
  }
}

initForm()
handleSearch()
</script>

<style scoped>
.app-container {
  padding: 20px;
}

.search-card {
  margin-bottom: 20px;
}

.table-card {
  margin-bottom: 20px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
</style>
