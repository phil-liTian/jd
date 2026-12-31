<template>

  <el-card class="cardStyle">
    <template #header>
      <span>商品寄存服务列表</span>
    </template>

    <el-form :model="searchForm" :inline="true" class="search-form">
      <el-form-item label="按商户名称">
        <el-select v-model="searchForm.ShopID" placeholder="全部" clearable :filterable="true" style="width: 200px">
          <el-option label="全部" :value="0" />
          <el-option v-for="shop in shopList" :key="shop.ID" :label="shop.Name" :value="shop.ID" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-divider />

    <div class="action-buttons">
      <el-button type="primary" :icon="Plus" @click="handleAdd" v-if="checkPermission('JiuCustom')">
        新增
      </el-button>
      <el-button :icon="Refresh" @click="getList">刷新</el-button>
    </div>

    <el-table v-loading="loading" :data="tableData" border stripe style="width: 100%; margin-top: 20px">
      <el-table-column prop="ID" label="编号" width="80" align="center" />
      <el-table-column prop="ShopName" label="品牌店铺名称" min-width="150" />
      <el-table-column prop="EffectTime" label="寄存最长时效(年)" width="150" align="center" />
      <el-table-column prop="OverTimeDesc" label="超时处理方式" min-width="150" />
      <el-table-column prop="DepositDesc" label="寄存方式" min-width="150" />
      <el-table-column prop="Updator" label="操作人" width="120" />
      <el-table-column prop="UpdateTime" label="操作时间" width="160" />
      <el-table-column label="操作" width="200" align="center" fixed="right">
        <template #default="{ row }">
          <el-space wrap style="margin:12px 0;">
            <el-button v-if="checkPermission('JiuCustom')" plain size="small" :icon="Edit" @click="handleEdit(row)">
              编辑
            </el-button>
            <el-button icon="Setting" v-if="checkPermission('JiuCustom')" plain size="small"
              @click="handleSelectExpress(row)">
              快递选择
            </el-button>
          </el-space>
        </template>
      </el-table-column>
    </el-table>

    <el-pagination v-model:current-page="pagination.pageIndex" v-model:page-size="pagination.pageSize"
      :total="pagination.total" :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next, jumper"
      @size-change="handleSizeChange" @current-change="handlePageChange"
      style="margin-top: 20px; justify-content: flex-end" />
  </el-card>

  <el-dialog v-model="expressDialogVisible" title="物流方式选择" width="40%" :close-on-click-modal="false">
    <el-radio-group v-model="expressWay">
      <el-radio :label="1">顺丰</el-radio>
      <el-radio :label="2">京东</el-radio>
    </el-radio-group>
    <template #footer>
      <el-button @click="expressDialogVisible = false">取消</el-button>
      <el-button type="primary" @click="handleSaveExpressWay">确定</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, defineOptions } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Search, RefreshLeft, Plus, Edit, Refresh } from '@element-plus/icons-vue'
import { MallProductGetShopsAPI, DepositConfigGetListAPI, DepositConfigSaveExpressWayAPI } from './api'
import type { Shop, DepositConfigDto } from './etypes'
import store from '@/store'

defineOptions({
  name: 'DepositConfigIndex'
})

const router = useRouter()

const loading = ref(false)
const tableData = ref<DepositConfigDto[]>([])
const shopList = ref<Shop[]>([])
const expressDialogVisible = ref(false)
const expressWay = ref(1)
const currentConfigId = ref(0)

const searchForm = reactive({
  ShopID: 0
})

const pagination = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0
})


const getShopList = async () => {
  try {
    const mallId = store.getters.mallId
    const res: any = await MallProductGetShopsAPI(mallId, true, false)
    if (res.Code === 1) {
      shopList.value = res.Data || []
    } else {
      ElMessage.error(res.Message || '获取商户列表失败')
    }
  } catch (error) {
    ElMessage.error('获取商户列表失败')
  }
}

const getList = async () => {
  loading.value = true
  try {
    const mallId = store.getters.mallId
    const params = {
      PageIndex: pagination.pageIndex,
      PageSize: pagination.pageSize,
      MallID: mallId,
      ShopID: searchForm.ShopID
    }
    const res: any = await DepositConfigGetListAPI(params)
    if (res.Code === 1) {
      tableData.value = res.Data?.DepositConfigDtos || []
      pagination.total = res.Data?.TotalCount || 0
    } else {
      ElMessage.error(res.Message || '获取列表失败')
    }
  } catch (error) {
    ElMessage.error('获取列表失败')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  pagination.pageIndex = 1
  getList()
}

const handleReset = () => {
  searchForm.ShopID = 0
  pagination.pageIndex = 1
  getList()
}

const handleAdd = () => {
  const mallId = store.getters.mallId
  router.push({ name: 'DepositConfig-Edit', query: { mallID: mallId } })
}

const handleEdit = (row: DepositConfigDto) => {
  const mallId = store.getters.mallId
  router.push({
    name: 'DepositConfig-Edit',
    query: {
      mallID: mallId,
      id: row.ID
    }
  })
}

const handleSelectExpress = (row: DepositConfigDto) => {
  currentConfigId.value = row.ID
  expressWay.value = row.ExpressWay
  expressDialogVisible.value = true
}

const handleSaveExpressWay = async () => {
  try {
    const mallId = store.getters.mallId
    const res: any = await DepositConfigSaveExpressWayAPI(currentConfigId.value, expressWay.value, mallId)
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      expressDialogVisible.value = false
      getList()
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  }
}

const handleSizeChange = (val: number) => {
  pagination.pageSize = val
  pagination.pageIndex = 1
  getList()
}

const handlePageChange = (val: number) => {
  pagination.pageIndex = val
  getList()
}

onMounted(() => {
  getShopList()
  getList()
})
</script>

<style scoped>
.app-container {
  padding: 20px;
}

.cardStyle {
  margin-bottom: 20px;
}

.search-form {
  margin-bottom: 10px;
}

.action-buttons {
  margin-bottom: 10px;
  display: flex;
  gap: 10px;
}
</style>
