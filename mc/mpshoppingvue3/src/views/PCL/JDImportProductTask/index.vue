<template>
  <el-card  >
    <el-form ref="formRef" :model="searchForm" label-width="100px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="商品组名称">
            <el-select v-model="searchForm.GroupCode" placeholder="全部" clearable filterable>
              <el-option label="全部" :value="-1" />
              <el-option
                v-for="group in jdGroups"
                :key="group.skuGroupCode"
                :label="group.name"
                :value="group.skuGroupCode"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="导入状态">
            <el-select v-model="searchForm.ImportJDProductStatus" placeholder="全部" clearable>
              <el-option label="全部" :value="-1" />
              <el-option
                v-for="(value, key) in importStatusDict"
                :key="key"
                :label="value"
                :value="key"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="导入时间">
            <el-date-picker
              v-model="dateRange"
              type="daterange"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
        </el-col>
      </el-row>

      <!-- 查询/重置 -->
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain type="primary" :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>

      <el-divider />

      <!-- 表格 -->
      <el-form-item label-width="0">
        <el-table :data="tableData" v-loading="loading" border style="width: 100%">
          <el-table-column prop="ID" label="序号" align="center" width="240" />
          <el-table-column prop="Updator" label="操作人" align="center" width="120" />
          <el-table-column prop="SkuGroupName" label="商品组" align="center" width="200" show-overflow-tooltip />
          <el-table-column prop="ImportJDProductStatus" label="导入状态" align="center" width="200">
            <template #default="{ row }">
              <template v-if="row.ImportJDProductStatus === ImportJDProductStatus.Failed">
                <el-link type="danger" @click="handleViewFailList(row.ID)" style="margin-right: 8px">
                  {{ importStatusDict[row.ImportJDProductStatus] || '--' }}
                </el-link>
                <el-button type="primary" size="small" plain @click="handleImportRetry(row.ID)">
                  <el-icon><Refresh /></el-icon>重试
                </el-button>
              </template>
              <template v-else>
                {{ importStatusDict[row.ImportJDProductStatus] || '--' }}
              </template>
            </template>
          </el-table-column>
          <el-table-column prop="Message" label="描述" align="center" min-width="200" show-overflow-tooltip />
          <el-table-column prop="CreateTime" label="导出时间" align="center" width="180">
            <template #default="{ row }">
              {{ formatTime(row.CreateTime) }}
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>

      <!-- 分页 -->
      <el-form-item label-width="0">
        <pagination
          v-model:page="searchForm.PageNo"
          v-model:limit="searchForm.PageSize"
          :total="total"
          @pagination="handlePagination"
        />
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 导入异常弹窗 -->
  <el-dialog v-model="failListVisible" title="查看导入异常" width="50%">
    <el-table :data="failList" border max-height="400">
      <el-table-column prop="SkuID" label="SKU编码" width="150" />
      <el-table-column prop="FailReason" label="失败原因" />
    </el-table>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, RefreshLeft, Refresh } from '@element-plus/icons-vue'
import dayjs from 'dayjs'
import { getJDGroups, getJDImportTaskList, importRetry, getJDImportTask } from './api'
import { ImportJDProductStatus } from './etypes'
import type { JDGroup, JDImportTask } from './etypes'

// 权限
const permission = ['JD_ProductImport']

const formRef = ref()

// 搜索表单
const searchForm = reactive({
  GroupCode: -1,
  ImportJDProductStatus: -1,
  StartTime: '',
  EndTime: '',
  PageNo: 1,
  PageSize: 20
})

// 表格数据
const tableData = ref<JDImportTask[]>([])
const loading = ref(false)
const total = ref(0)

// 商品组列表
const jdGroups = ref<JDGroup[]>([])

// 导入状态字典
const importStatusDict: Record<ImportJDProductStatus, string> = {
  [ImportJDProductStatus.None]: '未创建',
  [ImportJDProductStatus.Created]: '已创建',
  [ImportJDProductStatus.Processing]: '处理中',
  [ImportJDProductStatus.Failed]: '导入失败',
  [ImportJDProductStatus.Completed]: '导入成功'
}

// 异常列表
const failListVisible = ref(false)
const failList = ref<any[]>([])

// 日期范围
const dateRange = ref<[string, string] | null>(null)

// 格式化时间
const formatTime = (time: string) => {
  if (!time) return ''
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 获取商品组列表
const loadJDGroups = async () => {
  try {
    const res = await getJDGroups(1, 100)
    if (res.Code === 1 && res.Data) {
      jdGroups.value = res.Data
    }
  } catch (error) {
    console.error('获取商品组失败:', error)
  }
}

// 搜索
const handleSearch = async () => {
  loading.value = true
  try {
    searchForm.StartTime = dateRange.value?.[0] || ''
    searchForm.EndTime = dateRange.value?.[1] || ''
    const res: any = await getJDImportTaskList(searchForm)
    if (res.Code === 1 && res.Data) {
      tableData.value = res.Data.JDProductImportTasks || []
      total.value = res.Data.Count || 0
    }
  } catch (error) {
    console.error('获取导入任务列表失败:', error)
    ElMessage.error('获取导入任务列表失败')
  } finally {
    loading.value = false
  }
}

// 重置
const handleReset = () => {
  searchForm.GroupCode = -1
  searchForm.ImportJDProductStatus = -1
  searchForm.StartTime = ''
  searchForm.EndTime = ''
  searchForm.PageNo = 1
  dateRange.value = null
  handleSearch()
}

// 分页
const handlePagination = (e: { page: number; limit: number }) => {
  searchForm.PageNo = e.page
  searchForm.PageSize = e.limit
  handleSearch()
}

// 导入重试
const handleImportRetry = async (taskId: string) => {
  try {
    await ElMessageBox.confirm(
      '我们会根据您上次选择的商品sku，重新导入（已经导入的SKU，将会进行更新）',
      '确定重试',
      {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }
    )
    const res = await importRetry(taskId)
    if (res.Code === 1) {
      ElMessage.success('重试成功')
      handleSearch()
    } else {
      ElMessage.error(res.Message || '重试失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('导入重试失败:', error)
      ElMessage.error('导入重试失败')
    }
  }
}

// 查看异常列表
const handleViewFailList = async (taskId: string) => {
  try {
    const res = await getJDImportTask(taskId)
    if (res.Code === 1 && res.Data) {
      failList.value = res.Data.FailedSkuList || []
      failListVisible.value = true
    } else {
      ElMessage.error(res.Message || '获取异常列表失败')
    }
  } catch (error) {
    console.error('获取异常列表失败:', error)
    ElMessage.error('获取异常列表失败')
  }
}

// 初始化
onMounted(() => {
  loadJDGroups()
  handleSearch()
})
</script>

<style scoped lang="scss">
</style>