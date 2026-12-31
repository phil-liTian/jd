<template>
  <el-card  >
    <h3>分销员统计</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="店员账号" prop="Distributor">
            <el-input
              v-model="searchForm.Distributor"
              placeholder="请输入分销店员账号"
              clearable
            />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="手机号" prop="Mobile">
            <el-input
              v-model="searchForm.Mobile"
              placeholder="请输入分销员手机号"
              clearable
            />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商户名称" prop="ShopID">
            <el-select
              v-model="searchForm.ShopID"
              placeholder="全部"
              clearable
              filterable
            >
              <el-option label="全部" :value="0" />
              <el-option
                v-for="shop in shopList"
                :key="shop.ID"
                :label="shop.Name"
                :value="shop.ID"
              />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">
          查询
        </el-button>
        <el-button round plain type="primary" :icon="RefreshLeft" @click="handleReset">
          重置
        </el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button type="primary" :icon="Download" @click="handleExport">
          导出Excel
        </el-button>
        <el-button type="primary" :icon="Refresh" @click="handleRefresh">
          刷新
        </el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table
          v-loading="loading"
          :data="tableData"
          stripe
          style="width: 100%"
        >
          <el-table-column
            prop="Distributor"
            label="分销员账号"
            width="180"
          />
          <el-table-column
            prop="DistributerType"
            label="分销员来源"
            width="180"
          >
            <template #default="{ row }">
              {{ getDistributerTypeText(row.DistributerType) }}
            </template>
          </el-table-column>
          <el-table-column
            prop="DistributerSourceName"
            label="来源名称"
            width="180"
          />
          <el-table-column
            prop="Mobile"
            label="分销员手机号"
            width="180"
          />
          <el-table-column
            prop="TotalCustomer"
            label="累计客户数"
            width="180"
            sortable
          >
            <template #default="{ row }">
              <el-button
                v-if="row.TotalCustomer > 0"
                type="primary"
                link
                @click="handleViewCustomer(row.DistributerNo)"
              >
                {{ row.TotalCustomer }}
              </el-button>
              <span v-else>0</span>
            </template>
          </el-table-column>
          <el-table-column
            prop="TotalDisProducts"
            label="分销商品数"
            width="180"
          />
          <el-table-column
            prop="TotalDisOrders"
            label="累计订单数"
            width="180"
            sortable
          >
            <template #default="{ row }">
              <el-button
                v-if="row.TotalDisOrders > 0"
                type="primary"
                link
                @click="handleViewOrder(row.DistributerNo)"
              >
                {{ row.TotalDisOrders }}
              </el-button>
              <span v-else>0</span>
            </template>
          </el-table-column>
          <el-table-column
            prop="TotalIncome"
            label="佣金总计"
            width="180"
            sortable
          />
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination
          v-model:page="searchForm.PageIndex"
          v-model:limit="searchForm.PageSize"
          :total="total"
          @pagination="doPagination"
        />
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Search, RefreshLeft, Download, Refresh } from '@element-plus/icons-vue'
import { getDistributerList, exportDistributerList, getShopList } from './api'
import type { DistributerModel, SearchForm, ShopModel } from './etypes'
import { DistributerTypeEnum } from './etypes'
import store from '@/store'

const router = useRouter()
const formRef = ref()

// 搜索表单
const searchForm = reactive<SearchForm>({
  Distributor: '',
  Mobile: '',
  ShopID: 0,
  MallID: store.getters.mallId,
  PageIndex: 1,
  PageSize: 10,
  sf: '',
  sd: ''
})

// 表格数据
const tableData = ref<DistributerModel[]>([])
const shopList = ref<ShopModel[]>([])
const total = ref(0)
const loading = ref(false)

// 获取分销员来源文本
const getDistributerTypeText = (type: number) => {
  switch (type) {
    case DistributerTypeEnum.Mall:
      return '商场'
    case DistributerTypeEnum.Shop:
      return '商户'
    case DistributerTypeEnum.User:
      return '用户'
    default:
      return ''
  }
}

// 加载商户列表
const loadShopList = async () => {
  try {
    const result = await getShopList(store.getters.mallId, true, false)
    if (result?.Code === 1) {
      shopList.value = result.Data || []
    }
  } catch (error) {
    console.error('加载商户列表失败:', error)
  }
}

// 加载数据
const loadData = async () => {
  loading.value = true
  try {
    const result = await getDistributerList(searchForm)
    if (result?.Code === 1) {
      tableData.value = result.Data?.Distributers || []
      total.value = result.Data?.TotalCount || 0
    } else {
      ElMessage.error(result?.Message || '查询失败')
    }
  } catch (error) {
    console.error('加载列表失败:', error)
    ElMessage.error('查询失败')
  } finally {
    loading.value = false
  }
}

// 搜索
const handleSearch = () => {
  searchForm.PageIndex = 1
  loadData()
}

// 重置
const handleReset = () => {
  formRef.value?.resetFields()
  searchForm.Distributor = ''
  searchForm.Mobile = ''
  searchForm.ShopID = 0
  searchForm.sf = ''
  searchForm.sd = ''
  searchForm.PageIndex = 1
  loadData()
}

// 刷新
const handleRefresh = () => {
  loadData()
}

// 导出
const handleExport = async () => {
  const exportData = {
    Distributor: searchForm.Distributor,
    Mobile: searchForm.Mobile,
    ShopID: searchForm.ShopID,
    MallID: searchForm.MallID
  }
  const result: any = await exportDistributerList(exportData)
  handlerExportCommon(result)
}

// 查看客户列表
const handleViewCustomer = (distributerNo: string) => {
  router.push({
    name: 'Distributer-DCIndex',
    query: { distributerNo,mallId: store.getters.mallId }
  })
}

// 查看订单列表
const handleViewOrder = (distributerNo: string) => {
  router.push({
    name: 'DisOrder-Index',
    query: { distributerNo,mallId: store.getters.mallId }
  })
}

// 分页改变
const doPagination = (e: any) => {
  searchForm.PageIndex = e.page
  searchForm.PageSize = e.limit
  loadData()
}

onMounted(() => {
  loadShopList()
  loadData()
})
</script>

<style scoped lang="scss">
</style>