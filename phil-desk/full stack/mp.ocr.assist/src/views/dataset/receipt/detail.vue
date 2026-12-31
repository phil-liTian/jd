<template>
  <div class="page-main">
    <div class="page-content">
      <pageTitle />
      <div class="pageManage">
        <!-- 筛选区域 -->
        <div class="page-search">
          <div class="ps_box">
            <el-form :model="filterState" :inline="true" class="demo-form-inline" label-width="90px">
              <el-form-item label="处理状态">
                <el-select v-model="filterState.dealStatus" placeholder="请选择处理状态" clearable class="form-control">
                  <el-option label="待处理" :value="0" />
                  <el-option label="处理中" :value="1" />
                  <el-option label="标注完成" :value="2" />
                  <el-option label="复核完成" :value="3" />
                  <el-option label="已打标签" :value="4" />
                </el-select>
              </el-form-item>

              <el-form-item label="标注人">
                <el-input v-model="filterState.annotator" placeholder="请输入标注人" clearable class="form-control" />
              </el-form-item>

              <el-form-item label="复核人">
                <el-input v-model="filterState.reviewer" placeholder="请输入复核人" clearable class="form-control" />
              </el-form-item>
              <el-form-item label="更新时间">
                <el-date-picker
                  v-model="filterState.updateTimeRange"
                  type="datetimerange"
                  range-separator="至"
                  start-placeholder="开始"
                  end-placeholder="结束"
                  format="YYYY-MM-DD HH:mm:ss"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  class="form-control"
                />
              </el-form-item>

              <el-form-item label="识别结果">
                <el-select v-model="filterState.recognitionResult" placeholder="请选择识别结果" clearable class="form-control">
                  <el-option label="任意一项不一致" :value="17" />
                  <el-option label="识别无误" :value="18" />
                  <el-option label="商场名称不一致" :value="9" />
                  <el-option label="商户名称不一致" :value="10" />
                  <el-option label="交易单号不一致" :value="11" />
                  <el-option label="支付方式不一致" :value="12" />
                  <el-option label="应付金额不一致" :value="13" />
                  <el-option label="实付金额不一致" :value="14" />
                  <el-option label="交易日期不一致" :value="15" />
                  <el-option label="交易时间不一致" :value="16" />
                  <el-option label="打印日期不一致" :value="20" />
                  <el-option label="打印时间不一致" :value="21" />
                  <el-option label="发票金额不一致" :value="19" />
                  
                </el-select>
              </el-form-item>

              <el-form-item label="标签">
                <el-select v-model="filterState.labelStatus" placeholder="请选择标签" clearable class="form-control">
                  <el-option label="模糊" :value="1" />
                  <el-option label="遮挡" :value="2" />
                  <el-option label="手写篡改" :value="3" />
                  <el-option label="翻拍" :value="4" />
                  <el-option label="拼接" :value="5" />
                  <el-option label="假票" :value="6" />
                  <el-option label="有异议" :value="7" />
                  <el-option label="无票据" :value="10" />
                  <el-option label="重复样本" :value="8" />
                  <el-option label="任意标签" :value="9" />
                </el-select>
              </el-form-item>

              <el-form-item label="数据ID">
                <el-input v-model="filterState.datasetDetailId" placeholder="请输入数据ID" clearable class="form-control" />
              </el-form-item>
            </el-form>
          </div>
        </div>
        <div style="padding-left: 156px">
          <el-button type="primary" plain :icon="Search" round @click="getDetailList">搜索</el-button>
          <el-button round @click="handleResetFilter">重置</el-button>
        </div>
        <!-- 导出按钮区域 -->
        <div class="page-btns" v-if="tableState.data.length > 0 && hasExportPermission">
          <el-button type="primary" :icon="Download" @click="handleExport" :loading="tableState.exportLoading"> 导出 </el-button>
        </div>

        <div class="page-table">
          <div class="table-wrapper">
            <div class="table-container">
              <el-table
                ref="tableRef"
                :data="tableState.data"
                v-loading="tableState.loading"
                element-loading-text="正在加载数据集详情..."
                :row-style="{ height: '60px' }"
                @sort-change="handleSortChange"
              >
                <el-table-column type="index" label="序号" width="80" align="center" header-align="center">
                  <template #default="scope">
                    {{ calculateSerialNumber(scope.$index) }}
                  </template>
                </el-table-column>
                <el-table-column prop="dealStatus" label="处理状态" width="120" align="center" header-align="center" class="search-input" style="width: 150px">
                  <template #default="scope">
                    <span>{{ getStatusText(scope.row.dealStatus) }}</span>
                  </template>
                </el-table-column>
                <el-table-column prop="differentAttributes" label="识别结果"  align="center" header-align="center">
                  <template #default="scope">
                    <template v-if="scope.row.dealStatus === 0 || scope.row.dealStatus === 1 || scope.row.dealStatus == 4">
                      <span>无</span>
                    </template>
                    <template v-else>
                      <div v-if="scope.row.differentAttributes && scope.row.differentAttributes.length > 0">
                        <span v-for="attr in scope.row.differentAttributes" :key="attr" style="margin-right: 8px">
                          {{ getRecognitionResultText(attr) }}
                        </span>
                      </div>
                      <span v-else>识别无误</span>
                    </template>
                  </template>
                </el-table-column>
                <el-table-column prop="labelStatus" label="标签" align="center" header-align="center" clss="search-input" width="200">
                  <template #default="scope">
                    <template v-if="scope.row.dealStatus === 4 && scope.row.labelStatus">
                      <span>{{ getLabelText(scope.row.labelStatus) }}</span>
                    </template>
                    <template v-else>
                      <span>-</span>
                    </template>
                  </template>
                </el-table-column>

                <!-- 标注人列 -->
                <el-table-column prop="annotator" label="标注人" width="150" show-overflow-tooltip align="center" header-align="center">
                  <template #default="scope">
                    {{ scope.row.annotator || '-' }}
                  </template>
                </el-table-column>

                <el-table-column prop="reviewer" label="复核人" width="150" show-overflow-tooltip align="center" header-align="center">
                  <template #default="scope">
                    {{ scope.row.reviewer || '-' }}
                  </template>
                </el-table-column>

                <!-- 时间列 -->
                <el-table-column prop="lastUpdateTime" label="最后更新时间" width="180" align="center" header-align="center" sortable="custom">
                  <template #default="scope">
                    {{ formatDate(scope.row.lastUpdateTime) }}
                  </template>
                </el-table-column>

                <!-- 操作列 -->
                <el-table-column label="操作" width="70" fixed="right" align="center">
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
          <div class="pagination-wrapper">
            <el-pagination
              v-model:current-page="paginationState.currentPage"
              v-model:page-size="paginationState.pageSize"
              :page-sizes="[10, 20, 50, 100]"
              :total="paginationState.total"
              layout="total, sizes, prev, pager, next, jumper"
              @size-change="handlePageSizeChange"
              @current-change="handlePageNumChange"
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
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Warning, Download, Search } from '@element-plus/icons-vue'
import { getDatasetDetailList, exportDatasetDetail, getDatasetById } from '@/api/receipt'
import PageTitle from '@/components/pageTitle.vue'
import storGlobal from '@/stores/global'

/* ---------- 路由 & 基础数据 ---------- */
const router = useRouter()
const route = useRoute()
const globalStore = storGlobal()

// 权限检查
const hasExportPermission = computed(() => globalStore.checkPermission('MC_RECEIPT_EXPORT'))
const hasInfoPermission = computed(() => globalStore.checkPermission('MC_RECEIPT_INFO'))

// 核心状态管理
const tableState = reactive({
  data: [] as any[],
  loading: false,
  exportLoading: false,
})

const paginationState = reactive({
  currentPage: 1,
  pageSize: 50,
  total: 0,
  sortDir: undefined as number | undefined, // 排序方向: 0-正序，1-倒序
})

const filterState = reactive({
  dealStatus: null as number | null,
  annotator: '',
  reviewer: '',
  updateTimeRange: null as [string, string] | null,
  datasetDetailId: '',
  recognitionResult: null as number | null,
  labelStatus: null as number | null,
})

const pageParams = reactive({
  datasetId: route.query.datasetId,
})

// 数据集信息状态
const datasetInfo = ref<any>(null)

// DOM 引用
const tableRef = ref()

/* ---------- 常量配置 ---------- */
const defaultImage =
  'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMTAwJSIgaGVpZ2h0PSIxMDAlIiBmaWxsPSIjZjVmNWY1Ii8+PHRleHQgeD0iNTAlIiB5PSI1MCUiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZmlsbD0iIzk5OTk5OSIgdGV4dC1hbmNob3I9Im1pZGRsZSIgZHk9Ii4zZW0iPuWbvueJh+WKoOi9veWksei0pTwvdGV4dD48L3N2Zz4='

// 字段与显示标签映射
const fieldLabels: Record<string, string> = {
  mallName: '商场名称',
  shopName: '商户名称',
  tradeNo: '交易单号',
  paymentMethod: '支付方式',
  dueAmount: '应付金额',
  actualPayAmount: '实付金额',
  tradeDate: '交易日期',
  tradeTime: '交易时间',
  printDate: '打印日期',
  printTime: '打印时间',
  invoiceValue: '发票金额',
}

// 标签选项配置
const LABEL_OPTIONS = [
  { label: '模糊', value: 1 },
  { label: '遮挡', value: 2 },
  { label: '手写篡改', value: 3 },
  { label: '翻拍', value: 4 },
  { label: '拼接', value: 5 },
  { label: '假票', value: 6 },
  { label: '有异议', value: 7 },
  { label: '无票据', value: 10 },
  { label: '重复样本', value: 8 },
  { label: '任意标签', value: 9 },
]

// 识别结果映射配置
const recognitionResultMap: Record<string, string> = {
  mallName: '商场名称不一致',
  shopName: '商户名称不一致',
  tradeNo: '交易单号不一致',
  paymentMethod: '支付方式不一致',
  dueAmount: '应付金额不一致',
  actualPayAmount: '实付金额不一致',
  tradeDate: '交易日期不一致',
  tradeTime: '交易时间不一致',
  printDate: '打印日期不一致',
  printTime: '打印时间不一致',
  invoiceValue: '发票金额不一致',
}

/* ---------- 工具函数 ---------- */
// 格式化日期
const formatDate = (dateString: string): string => {
  if (!dateString) return '-'
  const date = new Date(dateString)
  return isNaN(date.getTime())
    ? '-'
    : date.toLocaleString('zh-CN', {
        year: 'numeric',
        month: '2-digit',
        day: '2-digit',
        hour: '2-digit',
        minute: '2-digit',
      })
}

// 计算表格序号
const calculateSerialNumber = (index: number): number => {
  return (paginationState.currentPage - 1) * paginationState.pageSize + index + 1
}

// 获取状态文本
const getStatusText = (status: number): string => {
  const statusMap: Record<number, string> = {
    0: '待处理',
    1: '处理中',
    2: '标注完成',
    3: '复核完成',
    4: '已打标签',
  }
  return statusMap[status] || '未知状态'
}


// 获取识别结果文本
const getRecognitionResultText = (attribute: string): string => {
  return recognitionResultMap[attribute] || attribute
}

// 获取标签文本
const getLabelText = (labelValue: number): string => {
  const labelOption = LABEL_OPTIONS.find((option) => option.value === labelValue)
  return labelOption ? labelOption.label : '未知标签'
}

// 获取标签标签类型
const getLabelTagType = (labelValue: number): string => {
  return 'danger'
}

/* ---------- 接口请求函数 ---------- */

const fetchDatasetInfo = async () => {
  try {
    const datasetId = Number(pageParams.datasetId)
    if (!datasetId) {
      ElMessage.error('数据集ID无效')
      return
    }

    const res: any = await getDatasetById(datasetId)
    const responseData = res.data || {}

    if (responseData) {
      datasetInfo.value = responseData
    } else {
      ElMessage.error('获取数据集信息失败')
    }
  } catch (error) {
    console.error('获取数据集信息失败:', error)
    ElMessage.error('获取数据集信息失败，请重试')
  }
}

// 获取数据集详情列表
const getDetailList = async () => {
  try {
    const datasetId = Number(pageParams.datasetId)
    if (!datasetId) {
      ElMessage.error('数据集ID无效')
      return
    }

    tableState.loading = true
    const requestParams = {
      datasetId,
      lastId: 0,
      prePageIndex: paginationState.currentPage > 1 ? paginationState.currentPage - 1 : 0,
      pageIndex: paginationState.currentPage,
      pageSize: paginationState.pageSize,
      ...(filterState.dealStatus !== null && { dealStatus: filterState.dealStatus }),
      ...(filterState.annotator && { annotator: filterState.annotator }),
      ...(filterState.reviewer && { reviewer: filterState.reviewer }),
      ...(filterState.datasetDetailId && { datasetDetailId: filterState.datasetDetailId }),
      ...(filterState.recognitionResult !== null && { recognitionResult: filterState.recognitionResult }),
      ...(filterState.labelStatus !== null && { labelStatus: filterState.labelStatus }),
      ...(filterState.updateTimeRange && {
        startTime: filterState.updateTimeRange[0],
        endTime: filterState.updateTimeRange[1],
      }),
      ...(paginationState.sortDir !== undefined && { sortDir: paginationState.sortDir }),
    }

    const res: any = await getDatasetDetailList(requestParams)
    const responseData = res.data || {}

    if (responseData.data) {
      tableState.data = responseData.data || []
      paginationState.total = responseData.totalCount
    } else {
      tableState.data = []
      ElMessage.error('获取数据失败')
    }
  } catch (error) {
    console.error('获取数据集详情列表失败:', error)
    ElMessage.error('获取数据失败，请重试')
    tableState.data = []
  } finally {
    tableState.loading = false
  }
}

/* ---------- 介入处理功能 ---------- */
// 介入处理
const handleIntervene = (row: any) => {
  const baseUrl = window.location.origin
  const queryParams = new URLSearchParams()

  queryParams.append('datasetId', String(pageParams.datasetId))
  queryParams.append('detailId', String(row.id))
  queryParams.append('pageIndex', String(paginationState.currentPage))
  queryParams.append('pageSize', String(paginationState.pageSize))

  if (filterState.dealStatus !== null) {
    queryParams.append('dealStatus', String(filterState.dealStatus))
  }
  if (filterState.annotator) {
    queryParams.append('annotator', filterState.annotator)
  }
  if (filterState.reviewer) {
    queryParams.append('reviewer', filterState.reviewer)
  }
  if (filterState.recognitionResult !== null) {
    queryParams.append('recognitionResult', String(filterState.recognitionResult))
  }
  if (filterState.labelStatus !== null) {
    queryParams.append('labelStatus', String(filterState.labelStatus))
  }
  if (filterState.updateTimeRange) {
    queryParams.append('startTime', filterState.updateTimeRange[0])
    queryParams.append('endTime', filterState.updateTimeRange[1])
  }

  const path = `/a/console/ocrassist/dataset/receipt/intervene?${queryParams.toString()}`
  window.open(`${baseUrl}${path}`, '_blank')
}

/* ---------- 导出功能 ---------- */
// 生成Excel文件名
const generateFileName = (): string => {
  const datasetName = datasetInfo.value?.datasetName || '数据集'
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

  return `人工识别结果_${datasetName}_${currentTime}.xlsx`
}

// Base64转Blob
const base64ToBlob = (base64: string, mimeType: string = 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'): Blob => {
  const byteCharacters = atob(base64)
  const byteNumbers = new Array(byteCharacters.length)

  for (let i = 0; i < byteCharacters.length; i++) {
    byteNumbers[i] = byteCharacters.charCodeAt(i)
  }

  const byteArray = new Uint8Array(byteNumbers)
  return new Blob([byteArray], { type: mimeType })
}

// 下载Excel文件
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

// 处理导出
const handleExport = async () => {
  if (tableState.exportLoading) return
  
  try {
    tableState.exportLoading = true
    const requestParams = {
      datasetId: route.query.datasetId,
      lastId: 0,
      prePageIndex: paginationState.currentPage > 1 ? paginationState.currentPage - 1 : 0,
      pageIndex: paginationState.currentPage,
      pageSize: 9999,
      ...(filterState.dealStatus !== null && { dealStatus: filterState.dealStatus }),
      ...(filterState.annotator && { annotator: filterState.annotator }),
      ...(filterState.reviewer && { reviewer: filterState.reviewer }),
      ...(filterState.datasetDetailId && { datasetDetailId: filterState.datasetDetailId }),
      ...(filterState.recognitionResult !== null && { recognitionResult: filterState.recognitionResult }),
      ...(filterState.labelStatus !== null && { labelStatus: filterState.labelStatus }),
      ...(filterState.updateTimeRange && {
        startTime: filterState.updateTimeRange[0],
        endTime: filterState.updateTimeRange[1],
      }),
      ...(paginationState.sortDir !== undefined && { sortDir: paginationState.sortDir }),
    }

    const res: any = await exportDatasetDetail(requestParams)
    const responseData = res.data || {}

    if (responseData) {
      const fileName = generateFileName()
      downloadExcelFile(responseData, fileName)
      ElMessage.success('导出成功！')
    } else {
      ElMessage.error('导出数据为空')
    }
  } catch (error) {
    console.error('导出失败:', error)
    ElMessage.error('导出失败，请重试')
  } finally {
    tableState.exportLoading = false
  }
}

/* ---------- 筛选操作 ---------- */
// 重置筛选条件
const handleResetFilter = () => {
  filterState.dealStatus = null
  filterState.annotator = ''
  filterState.reviewer = ''
  filterState.updateTimeRange = null
  filterState.datasetDetailId = ''
  filterState.recognitionResult = null
  filterState.labelStatus = null
  paginationState.currentPage = 1
  paginationState.sortDir = undefined
  getDetailList()
}

/* ---------- 分页操作 ---------- */
// 分页大小改变
const handlePageSizeChange = (size: number) => {
  paginationState.pageSize = size
  getDetailList()
}

// 当前页改变
const handlePageNumChange = (page: number) => {
  paginationState.currentPage = page
  getDetailList()
}

// 处理排序变化
const handleSortChange = (data: any) => {
  if (data.prop === 'lastUpdateTime') {
    if (data.order === 'ascending') {
      paginationState.sortDir = 0 // 正序
    } else if (data.order === 'descending') {
      paginationState.sortDir = 1 // 倒序
    } else {
      paginationState.sortDir = undefined // 取消排序
    }
    paginationState.currentPage = 1
    getDetailList()
  }
}

/* ---------- 页面初始化 ---------- */
onMounted(async () => {
  if (!pageParams.datasetId) {
    ElMessage.error('缺少数据集ID参数')
    router.back()
    return
  }
  fetchDatasetInfo()
  getDetailList()
})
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
