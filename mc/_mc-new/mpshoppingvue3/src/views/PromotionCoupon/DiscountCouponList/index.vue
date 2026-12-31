<template>
  <el-card>
    <h3>优惠活动优惠券列表</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="券名称" prop="couponName">
            <el-input v-model="searchForm.couponName" placeholder="请输入券名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="券编号" prop="couponCode">
            <el-input v-model="searchForm.couponCode" placeholder="请输入券编号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="券类型" prop="couponType">
            <el-select v-model="searchForm.couponType" placeholder="请选择" clearable filterable>
              <el-option label="全部" :value="undefined" />
              <el-option label="代金券" :value="1" />
              <el-option label="折扣券" :value="2" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="券状态" prop="couponStatus">
            <el-select v-model="searchForm.couponStatus" placeholder="请选择" clearable filterable>
              <el-option label="全部" :value="undefined" />
              <el-option label="已上线" :value="1" />
              <el-option label="已下线" :value="2" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain type="primary" :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button type="primary" :icon="Plus" @click="handleAdd">新增</el-button>
        <el-button type="primary" :icon="Setting" @click="handlePutSetting">电商发券配置</el-button>
        <el-button type="primary" :icon="Refresh" @click="handleRefresh">刷新</el-button>
        <el-button type="primary" :icon="Download" @click="handleExportCoupon">导出Excel</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-tabs v-model="activeTab" @tab-change="handleTabChange" class="coupon-tabs">
          <el-tab-pane label="支持叠加使用" name="1" />
          <el-tab-pane label="不支持叠加使用" name="0" />
        </el-tabs>
      </el-form-item>
      <el-form-item label-width="0">

        <el-table ref="tableRef" :data="tableData" stripe style="width: 100%" :loading="loading"
          @selection-change="handleSelectionChange">
          <el-table-column type="selection" width="55" />
          <el-table-column prop="CouponName" label="券名称" width="250" show-overflow-tooltip />
          <el-table-column prop="CouponCode" label="券编号" width="250" show-overflow-tooltip />
          <el-table-column label="券类型" width="100">
            <template #default="{ row }">
              {{ row.CouponType === 1 ? '代金券' : '折扣券' }}
            </template>
          </el-table-column>
          <el-table-column prop="ExpDateStr" label="券有效期" width="220" show-overflow-tooltip />
          <el-table-column label="单人使用上限" width="120" align="center">
            <template #default="{ row }">
              {{ getJoinLimitValue(row, 1) }}
            </template>
          </el-table-column>
          <el-table-column v-if="isFold" label="单笔订单使用上限" width="140" align="center">
            <template #default="{ row }">
              {{ getJoinLimitValue(row, 2) }}
            </template>
          </el-table-column>
          <el-table-column label="当前状态" width="100" align="center">
            <template #default="{ row }">
              <el-tag :type="row.DiscountCouponStatus === 1 ? 'success' : 'danger'">
                {{ row.DiscountCouponStatus === 1 ? '已上线' : '已下线' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="280" align="center" fixed="right">
            <template #default="{ row }">
              <el-space wrap style="margin:12px 0;">
                <el-button icon="Edit" v-if="row.DiscountCouponStatus === 2" type="primary" size="small" plain
                  @click="handleEdit(row.ID)">
                  编辑
                </el-button>
                <el-button icon="View" v-if="row.DiscountCouponStatus === 1" type="primary" size="small" plain
                  @click="handleView(row.ID)">
                  查看
                </el-button>
                <el-button icon="Top" v-if="row.DiscountCouponStatus === 2" type="success" size="small" plain
                  @click="handleOnline(row)">
                  上线
                </el-button>
                <el-button icon="Bottom" v-if="row.DiscountCouponStatus === 1" type="warning" size="small" plain
                  @click="handleOffline(row)">
                  下线
                </el-button>
                <el-button icon="Delete" v-if="row.DiscountCouponStatus === 2" type="danger" size="small" plain
                  @click="handleDelete(row)">
                  删除
                </el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <div v-if="selectedRows.length > 0" class="batch-actions">
          <el-button type="success" :icon="Upload" @click="handleBatchOnline">
            批量上架
          </el-button>
          <el-button type="warning" :icon="Download" @click="handleBatchOffline">
            批量下架
          </el-button>
        </div>
      </el-form-item>
      <el-form-item label-width="0">
        <el-pagination v-model:current-page="pagination.pageIndex" v-model:page-size="pagination.pageSize"
          :total="pagination.total" :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next, jumper"
          @size-change="handleSizeChange" @current-change="handlePageChange" />
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, RefreshLeft, Plus, Setting, Refresh, Download, Upload } from '@element-plus/icons-vue'
import store from '@/store'
import {
  getCouponList,
  updateStatus,
  batchOnline,
  batchOffline,
  exportCoupon
} from './api'
import type { CouponListItem, JoinLimitItem } from './etypes'

const router = useRouter()

// 搜索表单
const searchForm = reactive({
  couponName: '',
  couponCode: '',
  couponType: undefined as number | undefined,
  couponStatus: undefined as number | undefined
})

// 表单引用
const formRef = ref()

// 表格数据
const tableRef = ref()
const loading = ref(false)
const tableData = ref<CouponListItem[]>([])
const selectedRows = ref<CouponListItem[]>([])

// 标签页和分页
const activeTab = ref('1')
const isFold = computed(() => activeTab.value === '1')
const pagination = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0
})

// 获取数据
const fetchData = async () => {
  loading.value = true
  try {
    const res = await getCouponList({
      mallId: store.getters.mallId,
      isFold: isFold.value,
      pageIndex: pagination.pageIndex,
      pageSize: pagination.pageSize,
      couponName: searchForm.couponName || undefined,
      couponCode: searchForm.couponCode || undefined,
      couponType: searchForm.couponType,
      couponStatus: searchForm.couponStatus
    })
    if (res?.Code === 1) {
      tableData.value = res.Data?.List || []
      pagination.total = res.Data?.Count || 0
    } else {
      ElMessage.error(res?.Message || '获取数据失败')
    }
  } catch (error) {
    ElMessage.error('获取数据失败')
  } finally {
    loading.value = false
  }
}

// 获取使用限制值
const getJoinLimitValue = (row: CouponListItem, type: number) => {
  const limit = row.JoinLimitList?.find((item: JoinLimitItem) => item.JoinLimitType === type)
  return limit?.Quantity || '-'
}

// 搜索
const handleSearch = () => {
  pagination.pageIndex = 1
  fetchData()
}

// 重置
const handleReset = () => {
  searchForm.couponName = ''
  searchForm.couponCode = ''
  searchForm.couponType = undefined
  searchForm.couponStatus = undefined
  pagination.pageIndex = 1
  fetchData()
}

// 刷新
const handleRefresh = () => {
  fetchData()
}

// 新增
const handleAdd = () => {
  router.push({
    name: 'PromotionCoupon-CouponSetting',
    query: {
      mallId: store.getters.mallId
    }
  })
}

// 电商发券配置
const handlePutSetting = () => {
  router.push({
    name: 'PromotionCoupon-CouponPutSetting',
    query: {
      mallId: store.getters.mallId
    }
  })
}

// 编辑
const handleEdit = (id: number) => {
  router.push({
    name: 'PromotionCoupon-CouponSetting',
    query: {
      mallId: store.getters.mallId,
      id
    }
  })
}

// 查看
const handleView = (id: number) => {
  router.push({
    name: 'PromotionCoupon-CouponSetting',
    query: {
      mallId: store.getters.mallId,
      id
    }
  })
}

// 上线
const handleOnline = (row: CouponListItem) => {
  ElMessageBox.confirm('是否确认上线', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    await handleUpdateStatus(row.ID, 1, '上线成功')
  })
}

// 下线
const handleOffline = (row: CouponListItem) => {
  ElMessageBox.confirm(
    '下线后，用户将无法在线上核销此券，请谨慎操作',
    '提示',
    {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    }
  ).then(async () => {
    await handleUpdateStatus(row.ID, 2, '下线成功')
  })
}

// 删除
const handleDelete = (row: CouponListItem) => {
  ElMessageBox.confirm('是否确认删除', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    await handleUpdateStatus(row.ID, 99, '删除成功')
  })
}

// 更新状态
const handleUpdateStatus = async (id: number, status: number, successMsg: string) => {
  try {
    const res = await updateStatus({
      mallId: store.getters.mallId,
      id,
      status,
      userId: store.getters.userInfo?.ID,
      userName: store.getters.userInfo?.Name
    })
    if (res?.Code === 1) {
      ElMessage.success(successMsg)
      fetchData()
    } else {
      ElMessage.error(res?.Message || '操作失败')
    }
  } catch (error) {
    ElMessage.error('操作失败')
  }
}

// 选择变化
const handleSelectionChange = (rows: CouponListItem[]) => {
  selectedRows.value = rows
}

// 批量上架
const handleBatchOnline = () => {
  if (selectedRows.value.length === 0) {
    ElMessage.warning('请选择活动')
    return
  }
  ElMessageBox.confirm('是否确认批量上架', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      const res = await batchOnline({
        mallId: store.getters.mallId,
        actIDList: selectedRows.value.map((item) => item.ID)
      })
      if (res?.Code === 1) {
        ElMessage.success('批量上架成功')
        tableRef.value?.clearSelection()
        fetchData()
      } else {
        ElMessage.error(res?.Message || '操作失败')
      }
    } catch (error) {
      ElMessage.error('操作失败')
    }
  })
}

// 批量下架
const handleBatchOffline = () => {
  if (selectedRows.value.length === 0) {
    ElMessage.warning('请选择活动')
    return
  }
  ElMessageBox.confirm('是否确认批量下架', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      const res = await batchOffline({
        mallId: store.getters.mallId,
        actIDList: selectedRows.value.map((item) => item.ID)
      })
      if (res?.Code === 1) {
        ElMessage.success('批量下架成功')
        tableRef.value?.clearSelection()
        fetchData()
      } else {
        ElMessage.error(res?.Message || '操作失败')
      }
    } catch (error) {
      ElMessage.error('操作失败')
    }
  })
}

// 导出
const handleExportCoupon = async () => {
  const params = {
    mallId: store.getters.mallId,
    isFold: isFold.value,
    pageIndex: 1,
    pageSize: 1,
    couponName: searchForm.couponName || undefined,
    couponCode: searchForm.couponCode || undefined,
    couponType: searchForm.couponType,
    couponStatus: searchForm.couponStatus
  }
  const res: any = await exportCoupon(params)
  handlerExportCommon(res)
}

// 标签页切换
const handleTabChange = () => {
  pagination.pageIndex = 1
  fetchData()
}

// 分页变化
const handleSizeChange = (val: number) => {
  pagination.pageSize = val
  pagination.pageIndex = 1
  fetchData()
}

const handlePageChange = (val: number) => {
  pagination.pageIndex = val
  fetchData()
}

onMounted(() => {
  fetchData()
})
</script>

<style scoped lang="scss">
.batch-actions {
  display: flex;
  gap: 8px;
}
</style>