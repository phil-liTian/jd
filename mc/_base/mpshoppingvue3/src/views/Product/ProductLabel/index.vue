<template>
  <el-card  >
    <!-- 查询表单 -->
    <el-form ref="searchFormRef" :model="searchForm" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="活动名称：">
            <el-input v-model="searchForm.Name" placeholder="请输入活动名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="展示时间：">
            <el-date-picker v-model="timeRange" type="datetimerange" range-separator="至" start-placeholder="开始时间"
              end-placeholder="结束时间" format="YYYY-MM-DD HH:mm:ss" value-format="YYYY-MM-DD HH:mm:ss"
              @change="handleTimeRangeChange" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="关联标签：">
            <el-select v-model="searchForm.LabelId" placeholder="请选择关联标签" clearable filterable>
              <el-option label="全部" :value="0" />
              <el-option v-for="item in labelOptions" :key="item.Value" :label="item.Text" :value="item.Value" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="状态：">
            <el-select v-model="searchForm.Status" placeholder="请选择状态" clearable>
              <el-option label="全部" :value="null" />
              <el-option label="启用" :value="1" />
              <el-option label="禁用" :value="0" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button type="primary" plain round :icon="Search" @click="handleSearch">查询</el-button>
        <el-button type="primary" plain round :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-divider></el-divider>

    <!-- 操作按钮 -->
    <el-form-item label-width="0">
      <el-button type="primary" :icon="Plus" @click="handleAdd">新增</el-button>
      <el-button type="primary" :icon="Refresh" @click="handleRefresh">刷新</el-button>
    </el-form-item>

    <!-- 数据表格 -->
    <div v-loading="loading">
      <el-table :data="tableData" border stripe style="width: 100%">
        <el-table-column prop="Name" label="活动名称" align="center" min-width="200" show-overflow-tooltip />
        <el-table-column prop="LabelName" label="关联标签" align="center" width="150" />
        <el-table-column label="展示时间" align="center" min-width="300">
          <template #default="{ row }">
            {{ formatTimeRange(row.StartTime, row.EndTime) }}
          </template>
        </el-table-column>
        <el-table-column label="状态" align="center" width="120">
          <template #default="{ row }">
            <el-select v-model="row.Status" @change="handleStatusChange(row)" style="width: 100%">
              <el-option label="启用" :value="1" class="status-success" />
              <el-option label="禁用" :value="0" class="status-danger" />
            </el-select>
          </template>
        </el-table-column>
        <el-table-column label="操作" align="center" width="200" fixed="right">
          <template #default="{ row }">
            <el-space wrap style="margin:12px 0;">
              <el-button type="danger" plain size="small" :icon="Delete" @click="handleDelete(row)"> 删除 </el-button>
              <el-button plain size="small" :icon="Edit" @click="handleEdit(row)"> 编辑 </el-button>
            </el-space>
          </template>
        </el-table-column>
      </el-table>

      <!-- 分页 -->
      <el-pagination v-model:current-page="pagination.PageIndex" v-model:page-size="pagination.PageSize"
        :total="pagination.TotalCount" :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next, jumper"
        @size-change="handleSizeChange" @current-change="handlePageChange" />
    </div>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, RefreshLeft, Edit, Delete, Plus, Refresh } from '@element-plus/icons-vue'
import dayjs from 'dayjs'
import store from '@/store'
import * as API from './api'
import type { ProductLabelSearchForm, ProductLabelItem } from './etypes'
import router from '@/router'

const mallId = computed(() => store.getters.mallId)
const shopId = computed(() => store.getters.shopId)
const groupId = computed(() => store.getters.groupId)

// 状态选项
const statusOptions = ref([
  { label: '启用', value: 1 },
  { label: '禁用', value: 0 },
])

// 查询表单
const searchForm = reactive<ProductLabelSearchForm>({
  Name: '',
  StartTime: '',
  EndTime: '',
  LabelId: 0,
  Status: undefined,
  MallID: mallId.value,
  ShopID: shopId.value,
  PageIndex: 1,
  PageSize: 10,
})

// 时间范围
const timeRange = ref<[string, string] | null>(null)

// 列表数据
const loading = ref(false)
const tableData = ref<ProductLabelItem[]>([])
const pagination = reactive({
  PageIndex: 1,
  PageSize: 10,
  TotalCount: 0,
})

// 标签选项
const labelOptions = ref<any[]>([])

// 格式化时间
const formatTime = (time: string) => {
  if (!time) return ''
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 格式化时间范围
const formatTimeRange = (startTime: string, endTime: string) => {
  return `${formatTime(startTime)} 至 ${formatTime(endTime)}`
}

// 时间范围变化
const handleTimeRangeChange = (val: [string, string] | null) => {
  if (val) {
    searchForm.StartTime = val[0]
    searchForm.EndTime = val[1]
  } else {
    searchForm.StartTime = ''
    searchForm.EndTime = ''
  }
}

// 加载标签列表
const loadLabelList = async () => {
  try {
    const res: any = await API.getLabelListAPI({
      MallID: mallId.value,
      ShopID: shopId.value,
    })
    if (res.Code === 1) {
      labelOptions.value = res.Data || []
    }
  } catch (error: any) {
    ElMessage.error(error.message || '加载标签列表失败')
  }
}

// 获取列表数据
const getList = async () => {
  loading.value = true
  try {
    const params = {
      ...searchForm,
      MallID: mallId.value,
      ShopID: shopId.value,
      GroupId: groupId.value,
    }

    const res: any = await API.getProductLabelListAPI(params)

    if (res.Code === 1) {
      tableData.value = res.Data || []
      pagination.TotalCount = res.Data?.Count || 0
    } else {
      ElMessage.error(res.Message || '获取列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取列表失败')
  } finally {
    loading.value = false
  }
}

// 查询
const handleSearch = () => {
  pagination.PageIndex = 1
  getList()
}

// 重置
const handleReset = () => {
  searchForm.Name = ''
  searchForm.StartTime = ''
  searchForm.EndTime = ''
  searchForm.LabelId = 0
  searchForm.Status = undefined
  timeRange.value = null
  handleSearch()
}

// 刷新
const handleRefresh = () => {
  getList()
}

// 新增
const handleAdd = () => {
  router.push({
    name: 'Product-ProductLabelEdit',
    query: { shopID: shopId.value, mallId: mallId.value },
  })
}

// 编辑
const handleEdit = (row: ProductLabelItem) => {
  router.push({
    name: 'Product-ProductLabelEdit',
    query: { id: row.ID, shopID: shopId.value, mallID: mallId.value },
  })
}

// 状态切换
const handleStatusChange = async (row: ProductLabelItem) => {
  const status = row.Status
  const actionText = status === 1 ? '启用' : '禁用'

  try {
    await ElMessageBox.confirm(`确定要${actionText}该商品标签吗?`, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const res: any = await API.updateProductLabelStatusAPI({
      id: row.ID,
      status: status,
      shopId: shopId.value,
      groupId: groupId.value,
      mallId: mallId.value,
    })

    if (res.Code === 1 || res.success) {
      ElMessage.success(`${actionText}成功`)
      getList()
    } else {
      ElMessage.error(res.Message || `${actionText}失败`)
      // 如果失败，恢复原来的状态
      row.Status = status === 1 ? 0 : 1
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || `${actionText}失败`)
    }
    // 如果取消或出错，恢复原来的状态
    row.Status = status === 1 ? 0 : 1
  }
}

// 删除
const handleDelete = async (row: ProductLabelItem) => {
  try {
    await ElMessageBox.confirm('确定要删除该商品标签吗?', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const res: any = await API.updateProductLabelStatusAPI({
      id: row.ID,
      status: -1,
      shopId: shopId.value,
      groupId: groupId.value,
      mallId: mallId.value,
    })

    if (res.Code === 1 || res.success) {
      ElMessage.success('删除成功')
      getList()
    } else {
      ElMessage.error(res.Message || '删除失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '删除失败')
    }
  }
}

// 分页变化
const handleSizeChange = (size: number) => {
  pagination.PageSize = size
  getList()
}

const handlePageChange = (page: number) => {
  pagination.PageIndex = page
  getList()
}

onMounted(() => {
  loadLabelList()
  getList()
})
</script>

<style scoped lang="scss">
.el-pagination {
  margin-top: 20px;
  display: flex;
  justify-content: flex-end;
}

:deep(.el-select-dropdown__item.status-success) {
  color: #67c23a;
}

:deep(.el-select-dropdown__item.status-danger) {
  color: #f56c6c;
}
</style>