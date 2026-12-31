<template>
  <div class="product-label">
    <el-card>
      <!-- 搜索表单 -->
      <el-form :inline="true" :model="queryParams" class="search-form">
        <el-form-item label="活动名称">
          <el-input v-model="queryParams.activityName" placeholder="请输入活动名称" clearable />
        </el-form-item>
        <el-form-item label="展示时间">
          <el-date-picker
            v-model="dateRange"
            type="datetimerange"
            range-separator="至"
            start-placeholder="开始时间"
            end-placeholder="结束时间"
            value-format="YYYY-MM-DD HH:mm:ss"
          />
        </el-form-item>
        <el-form-item label="关联标签">
          <el-select v-model="queryParams.labelId" placeholder="请选择关联标签" clearable :filterable="true">
            <el-option
              v-for="label in labelOptions"
              :key="label.id"
              :label="label.name"
              :value="label.id"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="queryParams.status" placeholder="请选择状态" clearable>
            <el-option label="全部" :value="-1" />
            <el-option label="启用" :value="1" />
            <el-option label="禁用" :value="0" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
          <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
        </el-form-item>
      </el-form>

      <!-- 操作按钮 -->
      <div class="toolbar">
        <el-button type="primary" :icon="Plus" @click="handleAdd">新增</el-button>
        <el-button :icon="Refresh" @click="handleRefresh">刷新</el-button>
      </div>

      <!-- 数据表格 -->
      <el-table v-loading="loading" :data="tableData" border stripe>
        <el-table-column prop="activityName" label="活动名称" min-width="150" />
        <el-table-column prop="labelNames" label="关联标签" min-width="200" />
        <el-table-column label="展示时间" min-width="350">
          <template #default="{ row }">
            {{ row.startTime }} 至 {{ row.endTime }}
          </template>
        </el-table-column>
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status === 1 ? 'success' : 'info'">
              {{ row.status === 1 ? '启用' : '禁用' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="180" fixed="right">
          <template #default="{ row }">
            <el-space wrap style="margin:12px 0;">
            <el-space>
              <el-dropdown trigger="click" @command="(cmd) => handleStatusCommand(cmd, row)">
                <el-button plain size="small">
                  启用/禁用
                  <el-icon class="el-icon--right"><arrow-down /></el-icon>
                </el-button>
                <template #dropdown>
                  <el-dropdown-menu>
                    <el-dropdown-item command="enable">启用</el-dropdown-item>
                    <el-dropdown-item command="disable">禁用</el-dropdown-item>
                  </el-dropdown-menu>
                </template>
              </el-dropdown>
              <el-button plain size="small" :icon="Edit" @click="handleEdit(row)">编辑</el-button>
              <el-button plain size="small" type="danger" :icon="Delete" @click="handleDelete(row)">删除</el-button>
            </el-space>
            </el-space>
          </template>
        </el-table-column>
      </el-table>

      <!-- 分页 -->
      <el-pagination
        v-model:current-page="queryParams.pageIndex"
        v-model:page-size="queryParams.pageSize"
        :total="total"
        :page-sizes="[10, 20, 50, 100]"
        layout="total, sizes, prev, pager, next, jumper"
        @size-change="handleSearch"
        @current-change="handleSearch"
      />
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, watch } from 'vue'
import { useRouter } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, Refresh, RefreshLeft, Plus, Edit, Delete, ArrowDown } from '@element-plus/icons-vue'
import { ProductGetLabelActivityAPI, ProductUpdLabelActivityStatusAPI, LabelGetLabelsForSelectAPI } from './api'
import store from '@/store'

const router = useRouter()

// 查询参数
const queryParams = reactive({
  activityName: '',
  labelId: null,
  startTime: '',
  endTime: '',
  status: -1,
  shopId: store.getters.mallId,
  pageIndex: 1,
  pageSize: 10
})

// 日期范围
const dateRange = ref<[string, string] | null>(null)

// 监听日期范围变化
watch(dateRange, (newVal) => {
  if (newVal && newVal.length === 2) {
    queryParams.startTime = newVal[0]
    queryParams.endTime = newVal[1]
  } else {
    queryParams.startTime = ''
    queryParams.endTime = ''
  }
})

// 数据状态
const loading = ref(false)
const tableData = ref([])
const total = ref(0)
const labelOptions = ref([])

// 获取标签选项列表
const loadLabelOptions = async () => {
  try {
    const res: any = await LabelGetLabelsForSelectAPI(store.getters.mallId)
    if (res.Code === 1) {
      labelOptions.value = res.Data || []
    } else {
      ElMessage.error(res.Message || '获取标签列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取标签列表失败')
  }
}

// 获取列表数据
const loadList = async () => {
  loading.value = true
  try {
    const res: any = await ProductGetLabelActivityAPI(queryParams)
    if (res.Code === 1) {
      tableData.value = res.Data?.list || []
      total.value = res.Data?.totalCount || 0
    } else {
      ElMessage.error(res.Message || '获取标签活动列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取标签活动列表失败')
  } finally {
    loading.value = false
  }
}

// 查询
const handleSearch = () => {
  queryParams.pageIndex = 1
  loadList()
}

// 重置
const handleReset = () => {
  queryParams.activityName = ''
  queryParams.labelId = null
  queryParams.startTime = ''
  queryParams.endTime = ''
  queryParams.status = -1
  dateRange.value = null
  queryParams.pageIndex = 1
  loadList()
}

// 刷新
const handleRefresh = () => {
  loadList()
}

// 新增
const handleAdd = () => {
  router.push('/Product/ProductLabelEdit')
}

// 编辑
const handleEdit = (row: any) => {
  router.push(`/Product/ProductLabelEdit?id=${row.id}`)
}

// 删除
const handleDelete = (row: any) => {
  ElMessageBox.confirm('确定要删除该标签活动吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      const res: any = await ProductUpdLabelActivityStatusAPI({
        id: row.id,
        status: -1,
        shopId: store.getters.mallId
      })
      if (res.Code === 1) {
        ElMessage.success('删除成功')
        loadList()
      } else {
        ElMessage.error(res.Message || '删除失败')
      }
    } catch (error: any) {
      ElMessage.error(error?.message || '删除失败')
    }
  }).catch(() => {})
}

// 启用/禁用
const handleStatusCommand = async (command: string, row: any) => {
  const status = command === 'enable' ? 1 : 0
  try {
    const res: any = await ProductUpdLabelActivityStatusAPI({
      id: row.id,
      status: status,
      shopId: store.getters.mallId
    })
    if (res.Code === 1) {
      ElMessage.success(status === 1 ? '启用成功' : '禁用成功')
      loadList()
    } else {
      ElMessage.error(res.Message || '操作失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '操作失败')
  }
}

// 初始化
onMounted(() => {
  loadLabelOptions()
  loadList()
})
</script>

<style scoped lang="scss">
.product-label {
  .search-form {
    margin-bottom: 20px;
  }

  .toolbar {
    margin-bottom: 15px;
  }

  .el-pagination {
    margin-top: 20px;
    display: flex;
    justify-content: flex-end;
  }
}
</style>