<template>
  <div class="page-main">
    <div class="page-content">
      <pageTitle />
      <div class="pageManage">
        <div class="page-search">
          <ps_box>
            <el-form :inline="true" :model="formData" class="demo-form-inline" label-width="130px">
              <el-form-item label="商场ID" prop="mallId">
                <el-select v-model="formData.mallId" placeholder="输入请选择" clearable class="form-control" filterable>
                  <el-option :label="item.label" :value="item.value" v-for="(item, index) in mallOptions"
                    :key="index" />
                </el-select>
              </el-form-item>
              <el-form-item label="商户ID">
                <el-input v-model="formData.shopId" placeholder="请输入商户ID" clearable class="form-control"
                  @keyup.enter="getOfflineIdentifyTask" />
              </el-form-item>
              <el-form-item label="处理状态">
                <el-select v-model="formData.taskStatus" placeholder="请选择处理状态" class="form-control" clearable>
                  <el-option label="待处理" :value="0" />
                  <el-option label="处理中" :value="1" />
                  <el-option label="处理完成" :value="2" />
                  <el-option label="处理失败" :value="3" />
                </el-select>
              </el-form-item>
            </el-form>
          </ps_box>
        </div>
        <div style="padding-left: 156px">
          <el-button type="primary" plain :icon="Search" round @click="getOfflineIdentifyTask" :loading="loading">查询</el-button>
          <el-button round @click="resetSearchForm" :disabled="loading">重置</el-button>
        </div>
        <!-- 导出按钮区域 -->
        <div v-if="tableData.length > 0 && hasExportPermission">
          <el-button type="primary" :icon="Download" @click="handleExport" :loading="exportLoading"> 导出 </el-button>
        </div>

        <!-- 表格区域 -->
        <div class="page-table">
          <div class="table-container">
            <el-table :data="tableData" style="width: 100%" v-loading="loading" element-loading-text="正在加载识别任务列表..."
              :row-style="rowStyle">
              <el-table-column label="商场" width="250" show-overflow-tooltip>
                <template #default="scope">
                  [{{ scope.row.mallId }}] {{ scope.row.mallName }}
                </template>
              </el-table-column>
              <el-table-column label="商户" width="300" show-overflow-tooltip>
                <template #default="scope">
                  [{{ scope.row.shopId }}] {{ scope.row.shopName }}
                </template>
              </el-table-column>
              <el-table-column prop="taskStatus" label="处理状态" width="100">
                <template #default="scope">
                  {{ getTaskStatusText(scope.row.taskStatus) }}
                </template>
              </el-table-column>
              <el-table-column label="识别商场" width="200" show-overflow-tooltip>
                <template #default="scope">
                  {{ scope.row.contentModel?.shopBranch?.text || '-' }}
                </template>
              </el-table-column>
              <el-table-column label="识别商户" width="250" show-overflow-tooltip>
                <template #default="scope">
                  {{ scope.row.contentModel?.shop?.text || '-' }}
                </template>
              </el-table-column>
              <el-table-column label="交易单号" width="250" show-overflow-tooltip>
                <template #default="scope">
                  {{ scope.row.contentModel?.orderNbr?.text || '-' }}
                </template>
              </el-table-column>
              <el-table-column label="支付方式" width="150" show-overflow-tooltip>
                <template #default="scope">
                  {{ scope.row.contentModel?.payment?.text || '-' }}
                </template>
              </el-table-column>
              <el-table-column label="应付金额" width="150" show-overflow-tooltip>
                <template #default="scope">
                  {{ scope.row.contentModel?.dueAmount?.text || '-' }}
                </template>
              </el-table-column>
              <el-table-column label="实付金额" width="150" show-overflow-tooltip>
                <template #default="scope">
                  {{ scope.row.contentModel?.tradeAmount?.text || '-' }}
                </template>
              </el-table-column>
              <el-table-column label="交易日期" width="150" show-overflow-tooltip>
                <template #default="scope">
                  {{ scope.row.contentModel?.tradeDateOnly?.text || '-' }}
                </template>
              </el-table-column>
              <el-table-column label="交易时间" width="150" show-overflow-tooltip>
                <template #default="scope">
                  {{ scope.row.contentModel?.tradeTimeOnly?.text || '-' }}
                </template>
              </el-table-column>
              <el-table-column label="票据类型" width="150" show-overflow-tooltip>
                <template #default="scope">
                  {{ scope.row.categoryModel?.name || '-' }}
                </template>
              </el-table-column>
              <el-table-column label="备注" width="150" show-overflow-tooltip>
                <template #default="scope">
                  {{ scope.row.desc || '-' }}
                </template>
              </el-table-column>
              <el-table-column label="操作" fixed="right">
                <template #default="scope">
                  <div class="table-btns">
                    <el-button type="primary" link size="large" @click="viewImage(scope.row)">
                      查看
                    </el-button>
                  </div>
                </template>
              </el-table-column>
            </el-table>
          </div>

          <!-- 分页 -->
          <el-pagination v-model:current-page="pageing.page" v-model:page-size="pageing.size"
            :page-sizes="pageing.sizes" :total="pageing.total" layout="total, sizes, prev, pager, next, jumper"
            @size-change="handleSizeChange" @current-change="handleCurrentChange" class="pagination" />
        </div>
      </div>

      <!-- 图片查看弹窗 -->
      <el-dialog v-model="imageDialog.visible" title="查看图片" width="800px">
        <div style="height: 700px; width: 700px;">
          <image-viewer v-if="imageDialog.imageUrl" :image-url="imageDialog.imageUrl" :show-controls="true" />
          <div v-else style="display: flex; justify-content: center; align-items: center; height: 100%;">
            <el-empty description="暂无图片" />
          </div>
        </div>
      </el-dialog>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref, reactive, computed, getCurrentInstance } from 'vue'
import pageTitle from '@/components/pageTitle.vue'
import ImageViewer from '@/components/imageViewer.vue'
import { useRouter, useRoute } from 'vue-router'
import { Search, Download } from '@element-plus/icons-vue'
import { getOfflineIdentifyTask as getOfflineIdentifyTaskAPI, exportOfflineIdentifyTask } from '@/api/receiptrecognition'
import { ElMessage } from 'element-plus'
import { getMallSimpleList } from '@/api/projects'
import storGlobal from '@/stores/global'

const router = useRouter()
const route = useRoute()
const globalStore = storGlobal()

// 权限检查
const hasExportPermission = computed(() => globalStore.checkPermission('MC_OFFLINE_IDENTIFY_TASK'))

// 获取路由参数
const formId = ref<string | null>(null)

// 初始搜索表单数据
const initialFormData = {
  mallId: null as number | null,
  shopId: null as number | null,
  taskStatus: null as number | null,
}

// 搜索表单数据
const formData = reactive({ ...initialFormData })

// 分页配置
const pageing = reactive({
  page: 1,
  size: 20,
  sizes: [10, 20, 50, 100],
  total: 0,
  lastId: 0,
  prePageIndex: 1,
})

// 表格数据相关
const tableData = ref([])
const loading = ref(false)
const exportLoading = ref(false)

// 详情弹窗
const detailDialog = reactive({
  visible: false,
  data: null as any,
})

// 图片查看弹窗
const imageDialog = reactive({
  visible: false,
  imageUrl: '',
})

// 表格动态高度计算
let maxHeight = ref()
const getMaxHeight = () => {
  const height = document.documentElement.clientHeight
  maxHeight.value = height - 315
}

// 页面挂载时初始化
onMounted(() => {
  getMaxHeight()
  formId.value = route.query.formId as string
  if (formId.value) {
    getOfflineIdentifyTask()
  } else {
    ElMessage.error('缺少识别单ID参数')
    goBack()
  }
  getMallOptions('')
})

// 重置搜索表单
const resetSearchForm = () => {
  Object.assign(formData, initialFormData)
  getOfflineIdentifyTask()
}

// 获取离线识别任务列表
const getOfflineIdentifyTask = async () => {
  if (!formId.value) {
    ElMessage.error('缺少识别单ID参数')
    return
  }

  // 构造请求参数
  const requestParams = {
    pageIndex: pageing.page,
    pageSize: pageing.size,
    lastId: 0,
    prePageIndex: pageing.page > 1 ? pageing.page - 1 : 0,
    formId: parseInt(formId.value),
    mallId: formData.mallId ?? undefined,
    shopId: formData.shopId ?? undefined,
    taskStatus: formData.taskStatus ?? undefined,
  }

  try {
    loading.value = true
    const res: any = await getOfflineIdentifyTaskAPI(requestParams)

    const responseData = res.data || {}
    const list = responseData.data || []
    const total = responseData.totalCount || 0

    tableData.value = list
    pageing.total = total
  } catch (error) {
    console.error('获取离线识别任务列表失败:', error)
    ElMessage.error('获取数据失败，请重试')
  } finally {
    loading.value = false
  }
}

// 表格行样式
const rowStyle = () => {
  return {
    height: '60px',
    lineHeight: '40px',
  }
}

// 获取任务状态文本
const getTaskStatusText = (status: number) => {
  const statusMap: Record<number, string> = {
    0: '待处理',
    1: '处理中',
    2: '处理成功',
    3: '处理失败',
  }
  return statusMap[status] || '未知'
}

// 查看任务详情
const viewTaskDetail = (row: any) => {
  detailDialog.data = row
  detailDialog.visible = true
}

// 查看图片
const viewImage = (row: any) => {
  imageDialog.imageUrl = row.imageUrl || ''
  imageDialog.visible = true
}

// 日期格式化
const formatDate = (dateString: string) => {
  if (!dateString) return '-'
  const date = new Date(dateString)
  return date.toLocaleString('zh-CN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
  })
}

// 分页大小变化
const handleSizeChange = (size: number) => {
  pageing.size = size
  getOfflineIdentifyTask()
}

// 页码变化
const handleCurrentChange = (page: number) => {
  pageing.page = page
  getOfflineIdentifyTask()
}

// 返回上一页
const goBack = () => {
  router.back()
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

// 生成Excel文件名
const generateFileName = (): string => {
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

  return `离线识别任务_${currentTime}.xlsx`
}

// 处理导出
const handleExport = async () => {
  if (exportLoading.value) return
  
  if (!formId.value) {
    ElMessage.error('缺少识别单ID参数')
    return
  }

  try {
    exportLoading.value = true
    
    // 构造请求参数，根据当前筛选条件
    const requestParams = {
      formId: parseInt(formId.value),
      mallId: formData.mallId ?? undefined,
      shopId: formData.shopId ?? undefined,
      taskStatus: formData.taskStatus ?? undefined,
      lastId: 0,
      prePageIndex: 0,
      pageIndex: 1,
      pageSize: 9999,
    }

    const res: any = await exportOfflineIdentifyTask(requestParams)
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
    exportLoading.value = false
  }
}

const mallOptions = ref<any>([])
const getMallOptions = async (value) => {
  const res_malls = await getMallSimpleList({ searchKey: value })
  mallOptions.value = res_malls?.length
    ? res_malls.map((m) => {
      return {
        value: m.mallId,
        label: `[${m.mallId}]${m.mallName}`,
      }
    })
    : []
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
</style>