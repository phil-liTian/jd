<template>
  <div class="page-main">
    <div class="page-content">
      <pageTitle />
      <div class="pageManage">
        <!-- 筛选区域 -->
        <div class="page-search">
          <div class="ps_box">
            <el-form :model="formData" :inline="true" class="demo-form-inline" label-width="130px">
              <el-form-item label="处理状态">
                <el-select v-model="formData.dealStatus" placeholder="请选择处理状态" clearable class="form-control">
                  <el-option v-for="item in dealStatusOptions" :key="item.value" :label="item.label" :value="item.value" />
                </el-select>
              </el-form-item>
              <el-form-item label="标注人">
                <el-input v-model="formData.annotator" placeholder="请输入标注人" clearable class="form-control" />
              </el-form-item>
              <el-form-item label="复核人">
                <el-input v-model="formData.reviewer" placeholder="请输入复核人" clearable class="form-control" />
              </el-form-item>
              <el-form-item label="重标人">
                <el-input v-model="formData.checker" placeholder="请输入重标人" clearable class="form-control" />
              </el-form-item>
              <el-form-item label="人工识别结果">
                <el-select v-model="formData.finalResult" placeholder="请选择人工识别结果" clearable class="form-control">
                  <el-option label="正确" :value="true" />
                  <el-option label="错误" :value="false" />
                </el-select>
              </el-form-item>
              <el-form-item label="数据ID">
                <el-input v-model="formData.detailId" placeholder="请输入ID" clearable class="form-control" />
              </el-form-item>
              <el-form-item label="更新时间">
                <el-date-picker
                  v-model="dateRange"
                  type="datetimerange"
                  range-separator="至"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                  format="YYYY-MM-DD HH:mm:ss"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  @change="handleDateChange"
                  class="form-control"
                />
              </el-form-item>
            </el-form>
          </div>
        </div>
        <div style="padding-left: 156px">
          <el-button round type="primary" plain :icon="Search" @click="getDetailList">搜索</el-button>
          <el-button round @click="resetSearchForm">重置</el-button>
        </div>
        <div class="page-btns" v-if="hasExportPermission">
          <el-button type="primary" :icon="Download" @click="handleExport" :loading="exportLoading"> 导出 </el-button>
        </div>

        <!-- 表格区域 -->
        <div class="page-table">
          <div class="table-wrapper">
            <div class="table-container">
              <el-table
                ref="tableRef"
                :data="tableData"
                style="width: 100%"
                v-loading="loading"
                element-loading-text="正在加载详情数据..."
                :row-style="{ height: '60px' }"
                @sort-change="handleSortChange"
              >
                <el-table-column type="index" label="序号" width="80" header-align="center" align="center" />
                <el-table-column prop="dealStatus" label="处理状态" width="150" header-align="center" align="center">
                  <template #default="scope">
                      {{ getDealStatusText(scope.row.dealStatus) }}
                  </template>
                </el-table-column>
                <el-table-column prop="airesultDesc" label="AI识别结果" width="150" show-overflow-tooltip header-align="center" align="center" />
                <el-table-column prop="score" label="预测分数" width="120" header-align="center" align="center">
                  <template #default="scope">
                    <span v-if="scope.row.score !== undefined && scope.row.score !== null">
                      {{ Number(scope.row.score).toFixed(2) }}
                    </span>
                    <span v-else class="no-score">-</span>
                  </template>
                </el-table-column>
                <el-table-column label="人工识别结果" width="150" header-align="center" align="center">
                  <template #default="scope">
                    {{ getManualResult(scope.row) }}
                  </template>
                </el-table-column>
                <el-table-column prop="annotator" label="标注人" width="150" header-align="center" align="center" />
                <el-table-column prop="reviewer" label="复核人" width="150" header-align="center" align="center" />
                <el-table-column prop="checker" label="重标人" width="150" header-align="center" align="center" />
                <el-table-column prop="updateTime" label="最后更新时间" width="180" header-align="center" align="center" sortable="custom">
                  <template #default="scope">
                    {{ formatDate(scope.row.updateTime) }}
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="80" header-align="center" align="center" fixed="right">
                  <template #default="scope">
                    <el-button
                      v-if="hasInfoPermission"
                      type="primary"
                      link
                      size="large"
                      @click="handleIntervene(scope.row)"
                    >
                      查看
                    </el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </div>
          <!-- 分页 -->
          <div class="pagination-wrapper">
            <el-pagination
              v-model:current-page="pageing.page"
              v-model:page-size="pageing.size"
              :page-sizes="pageing.sizes"
              :total="pageing.total"
              layout="total, sizes, prev, pager, next, jumper"
              @size-change="handleSizeChange"
              @current-change="handleCurrentChange"
              class="pagination"
              :hide-on-single-page="false"
            />
          </div>
        </div>
      </div>
    </div>
  </div>


</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed } from 'vue'
import pageTitle from '@/components/pageTitle.vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, Download } from '@element-plus/icons-vue'
import { getDetectDetailList, exportData, getDatasetById } from '@/api/detect'
import ImageViewer from '@/components/imageViewer.vue'
import storGlobal from '@/stores/global'

const router = useRouter()
const route = useRoute()
const datasetId = route.query.datasetId
const datasetInfo = ref<any>(null)
const globalStore = storGlobal()

// 权限检查
const hasExportPermission = computed(() => globalStore.checkPermission('MC_DETECT_EXPORT'))
const hasInfoPermission = computed(() => globalStore.checkPermission('MC_DETECT_INFO'))

// 初始搜索表单数据
const initialFormData = {
  dealStatus: undefined as number | undefined,
  annotator: '',
  reviewer: '',
  checker: '',
  finalResult: undefined as boolean | undefined,
  detailId: undefined as number | undefined,
}

// 搜索表单数据
const formData = reactive({ ...initialFormData })

// 日期范围
const dateRange = ref<string[]>([])

// 分页配置
const pageing = reactive({
  page: 1,
  size: 50,
  sizes: [10, 20, 50, 100],
  total: 0,
  lastId: 0,
  prePageIndex: 1,
  sortDir: undefined as number | undefined, // 排序方向: 0-正序，1-倒序
})

// 表格数据相关
const tableData = ref([])
const loading = ref(false)
const exportLoading = ref(false)

// 处理状态选项
const dealStatusOptions = [
  { value: 0, label: '待处理' },
  { value: 1, label: '处理中' },
  { value: 2, label: '标注完成' },
  { value: 3, label: '复核完成' },
  { value: 4, label: '需要重标' },
  { value: 5, label: '重标完成' },
]

// 页面挂载时初始化
onMounted(() => {
  fetchDatasetInfo()
  getDetailList()
})

// 重置搜索表单
const resetSearchForm = () => {
  Object.assign(formData, initialFormData)
  dateRange.value = []
  pageing.page = 1
  pageing.prePageIndex = 1
  pageing.lastId = 0
  pageing.sortDir = undefined
  getDetailList()
}

// 获取详情列表
const getDetailList = async () => {
  // 构造请求参数
  const requestParams = {
    datasetId: Number(datasetId),
    pageIndex: pageing.page,
    pageSize: pageing.size,
    lastId: pageing.lastId,
    prePageIndex: pageing.page > 1 ? pageing.page - 1 : 0,
    ...formData,
    startTime: dateRange.value[0] || undefined,
    endTime: dateRange.value[1] || undefined,
    ...(pageing.sortDir !== undefined && { sortDir: pageing.sortDir }),
  }

  // 过滤空值参数
  const filteredParams = Object.entries(requestParams).reduce((acc, [key, value]) => {
    if (value !== undefined && value !== null && value !== '') {
      acc[key] = value
    }
    return acc
  }, {} as any)

  try {
    loading.value = true
    const res: any = await getDetectDetailList(filteredParams)

    const responseData = res.data || {}
    const list = responseData.data || []
    const total = responseData.totalCount || 0

    tableData.value = list
    pageing.total = total
  } catch (error) {
    console.error('获取详情数据失败:', error)
    ElMessage.error('获取数据失败，请重试')
  } finally {
    loading.value = false
  }
}

// 获取当前数据集详情
const fetchDatasetInfo = async () => {
  try {
    const datasetId = Number(route.query.datasetId)
    if (!datasetId) throw new Error('数据集ID无效')

    loading.value = true
    const res: any = await getDatasetById(datasetId)

    const responseData = res.data || {}
    if (responseData) {
      datasetInfo.value = responseData
    } else {
      throw new Error('未找到指定数据集')
    }
  } catch (e: any) {
    ElMessage.error(e.message || '获取数据集信息失败')
  } finally {
    loading.value = false
  }
}

// 工具函数
const formatDate = (dateString: string) => {
  if (!dateString) return '-'
  const date = new Date(dateString)
  return date.toLocaleString('zh-CN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
    second: '2-digit',
  })
}

const getDealStatusText = (status: number): string => {
  const statusMap: Record<number, string> = {
    0: '待处理',
    1: '处理中',
    2: '标注完成',
    3: '复核完成',
    4: '需要重标',
    5: '重标完成',
  }
  return statusMap[status] || '未知状态'
}

const getManualResult = (row: any): string => {
  if (row.finalResult !== undefined && row.finalResult !== null) {
    return row.finalResult ? '正确' : '错误'
  }
  return '-'
}

// 导出相关函数
const base64ToBlob = (base64: string, mimeType: string = 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'): Blob => {
  const byteCharacters = atob(base64)
  const byteNumbers = new Array(byteCharacters.length)

  for (let i = 0; i < byteCharacters.length; i++) {
    byteNumbers[i] = byteCharacters.charCodeAt(i)
  }

  const byteArray = new Uint8Array(byteNumbers)
  return new Blob([byteArray], { type: mimeType })
}

const downloadExcelFile = (base64Data: string, fileName: string) => {
  try {
    const blob = base64ToBlob(base64Data)
    const url = window.URL.createObjectURL(blob)
    const link = document.createElement('a')

    link.href = url
    link.download = fileName
    link.style.display = 'none'

    document.body.appendChild(link)
    link.click()
    document.body.removeChild(link)

    window.URL.revokeObjectURL(url)
  } catch (error) {
    console.error('下载文件失败:', error)
    ElMessage.error('下载文件失败，请重试')
  }
}

const generateFileName = (): string => {
  const modelName = datasetInfo.value?.modelName
  const version = datasetInfo.value?.version
  const currentTime = new Date()
    .toLocaleString('zh-CN', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit',
    })
    .replace(/[\/\s:]/g, '')

  return `人工识别结果_${modelName}_${version}_${currentTime}.xlsx`
}

const handleExport = async () => {
  if (exportLoading.value) return
  
  try {
    exportLoading.value = true
    const requestParams = {
      datasetId: Number(datasetId),
      pageIndex: pageing.page,
      pageSize: 9999,
      lastId: pageing.lastId,
      prePageIndex: pageing.page > 1 ? pageing.page - 1 : 0,
      ...formData,
      startTime: dateRange.value[0] || undefined,
      endTime: dateRange.value[1] || undefined,
      ...(pageing.sortDir !== undefined && { sortDir: pageing.sortDir }),
    }

    // 过滤空值参数
    const filteredParams = Object.entries(requestParams).reduce((acc, [key, value]) => {
      if (value !== undefined && value !== null && value !== '') {
        acc[key] = value
      }
      return acc
    }, {} as any)

    const res: any = await exportData(filteredParams)

    if (res.data && typeof res.data === 'string') {
      const fileName = generateFileName()
      downloadExcelFile(res.data, fileName)
      ElMessage.success('导出成功!')
    } else {
      ElMessage.error('导出数据为空')
    }
  } catch (error) {
    console.error('导出失败:', error)
    ElMessage.error('导出失败，请重试')
  } finally {
    exportLoading.value = false
  }
}

const handleSizeChange = (size: number) => {
  pageing.size = size
  pageing.page = 1
  pageing.prePageIndex = 1
  pageing.lastId = 0
  getDetailList()
}

const handleCurrentChange = (page: number) => {
  pageing.page = page
  getDetailList()
}

const handleDateChange = (dates: string[]) => {
  dateRange.value = dates || []
}

// 处理排序变化
const handleSortChange = (data: any) => {
  if (data.prop === 'updateTime') {
    if (data.order === 'ascending') {
      pageing.sortDir = 0 // 正序
    } else if (data.order === 'descending') {
      pageing.sortDir = 1 // 倒序
    } else {
      pageing.sortDir = undefined // 取消排序
    }
    pageing.page = 1
    pageing.prePageIndex = 1
    pageing.lastId = 0
    getDetailList()
  }
}

const goBack = () => {
  router.replace({ name: 'datasetDetectList' })
}

const handleImageError = (event: Event) => {
  console.error('图片加载失败:', event)
  ElMessage.error('图片加载失败')
}



// 介入处理函数
const handleIntervene = (row: any) => {
  const baseUrl = window.location.origin
  const queryParams = new URLSearchParams()

  // 必要参数
  queryParams.append('datasetId', String(datasetId))
  queryParams.append('detailId', String(row.id))
  
  // 分页条件
  queryParams.append('pageIndex', String(pageing.page))
  queryParams.append('pageSize', String(pageing.size))

  // 筛选条件
  if (formData.dealStatus !== undefined) {
    queryParams.append('dealStatus', String(formData.dealStatus))
  }
  if (formData.annotator) {
    queryParams.append('annotator', formData.annotator)
  }
  if (formData.reviewer) {
    queryParams.append('reviewer', formData.reviewer)
  }
  if (formData.checker) {
    queryParams.append('checker', formData.checker)
  }
  if (formData.finalResult !== undefined) {
    queryParams.append('finalResult', String(formData.finalResult))
  }
  
  // 时间范围筛选条件
  if (dateRange.value && dateRange.value.length === 2) {
    queryParams.append('startTime', dateRange.value[0])
    queryParams.append('endTime', dateRange.value[1])
  }

  const path = `/a/console/ocrassist/dataset/detect/intervene?${queryParams.toString()}`
  window.open(`${baseUrl}${path}`, '_blank')
}
</script>

<style lang="scss" scoped>
.pageManage {
  padding-top: 60px;
}

.demo-form-inline {
  .el-form-item {
    margin-right: 10px;
    --font-size: 14px;
    --el-form-label-font-size: var(--font-size);
    height: 30px;
    width: calc(33.33% - 10px);
    display: inline-flex;
    vertical-align: middle;
    margin-bottom: 18px;
  }

  .form-control {
    width: 270px;
    height: 30px;
  }
}

.ps_box {
  position: relative;

  &.show {
    border-bottom: 1px solid var(--el-border-color);
    margin-bottom: 10px;
  }

  .ps_box_ell {
    position: absolute;
    z-index: 1;
    color: #666;
    font-size: 12px;
    border: 1px solid var(--el-border-color);
    border-top-color: #fff;
    bottom: -24px;
    cursor: pointer;
    left: 50%;
    line-height: 24px;
    height: 24px;
    background-color: #fff;
    padding: 0 8px;
    transform: translateX(-50%);
    user-select: none;

    .el-icon {
      transition: all 0.3s ease;
    }

    &.show {
      .el-icon {
        transform: rotate(180deg);
      }
    }
  }
}
</style>
