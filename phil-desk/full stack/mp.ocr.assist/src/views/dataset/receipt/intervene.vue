<template>
  <div class="page-main">
    <!-- 重置按钮  -->
    <div class="reset-button-wrapper" v-if="hasResetPermission">
      <el-button type="warning" size="small" @click="handleReset" :loading="interveneState.resetLoading" :icon="RefreshRight" plain class="reset-btn" :disabled="interveneState.isSubmitting || datasetInfo?.locked">
        重置
      </el-button>
    </div>

    <div class="page-content">
      <div class="annotate-container">
        <div class="image-section">
          <!-- 左导航按钮 -->
          <el-button type="default" @click="handleNavigatePrev" :icon="ArrowLeft" :disabled="!canNavigate" class="nav-btn left-nav-btn" circle></el-button>

          <ImageViewer
            :image-url="getImageUrl()"
            alt="小票图片"
            no-image-text="暂无图片"
            :show-controls="true"
            @image-error="handleImageError"
            @image-load="handleImageLoad"
          />

          <!-- 右导航按钮 -->
          <el-button type="default" @click="handleNavigateNext" :icon="ArrowRight" :disabled="!canNavigate" class="nav-btn right-nav-btn" circle></el-button>
        </div>

        <div class="content-section">
          <div class="labels-section">
            <div class="labels-container">
              <el-button
                v-for="label in LABEL_OPTIONS.filter((item) => item.value != 9)"
                :key="label.value"
                :type="interveneState.selectedLabel === label.value ? 'primary' : 'default'"
                size="small"
                class="label-btn"
                @click="handleLabelClick(label.value)"
                :loading="interveneState.labelLoading === label.value"
                :disabled="interveneState.isSubmitting || datasetInfo?.locked"
              >
                {{ label.label }}
              </el-button>
            </div>
          </div>

          <!-- 识别结果表单区域 -->
          <div class="form-section">
            <h3 class="form-title">{{ formTitle }}</h3>

            <!-- 表单 -->
            <el-form ref="formRef" :model="interveneState.formData" label-width="100px" class="annotate-form" v-loading="drawerState.loading">
              <el-form-item v-for="(value, key) in getDisplayFormFields()" :key="key" :label="getFieldLabel(key)" :prop="key" class="form-item-flex">
                <template #label>
                  <div class="custom-label">
                    <span v-if="isDifferentField(key)" class="diff-indicator" title="AI识别与人工标注不一致"> ! </span>
                    <span>{{ getFieldLabel(key) }}</span>
                  </div>
                </template>
                <div class="input-with-ai-result">
                  <el-input
                    v-model="interveneState.formData[key]"
                    clearable
                    placeholder=""
                    :disabled="drawerState.data && drawerState.data.dealStatus === 4"
                    class="form-input"
                  />
                  <div v-if="isDifferentField(key)" class="ai-result-display">
                    <span class="ai-label">AI:</span>
                    <span class="ai-value">{{ formatFieldValue(drawerState.data?.datasetAIForm[key]) }}</span>
                  </div>
                </div>
              </el-form-item>
            </el-form>

            <!-- 基本信息展示 -->
            <div class="basic-info-section">
              <div class="info-row">
                <div class="info-item">
                  <span class="info-label">ID:</span>
                  <span class="info-value">{{ drawerState.data?.id || '-' }}</span>
                </div>
                <div class="info-item">
                  <span class="info-label">标注人:</span>
                  <span class="info-value">{{ drawerState.data?.annotator || '-' }}</span>
                </div>
                <div class="info-item">
                  <span class="info-label">复核人:</span>
                  <span class="info-value">{{ drawerState.data?.reviewer || '-' }}</span>
                </div>
              </div>
            </div>

            <!-- 操作按钮 -->
            <div class="action-buttons" v-if="currentModePermission">
              <el-button
                type="danger"
                @click="handleIncorrectSubmit"
                :loading="interveneState.incorrectLoading"
                :disabled="!isFormModified || (drawerState.data && drawerState.data.dealStatus === 4) || interveneState.isSubmitting || datasetInfo?.locked"
                class="submit-btn incorrect-btn"
              >
                已修正
              </el-button>
              <el-button
                type="success"
                @click="handleCorrectSubmit"
                :loading="interveneState.correctLoading"
                :disabled="isFormModified || (drawerState.data && drawerState.data.dealStatus === 4) || interveneState.isSubmitting || datasetInfo?.locked"
                class="submit-btn correct-btn"
              >
                识别无误
              </el-button>
            </div>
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
import { ArrowLeft, ArrowRight, RefreshRight } from '@element-plus/icons-vue'
import { getDatasetDetailById, getDatasetById, labelAnnotate, labelReview, recognizeReview, recognizeAnnotate, getNext, getPre, reset } from '@/api/receipt'
import ImageViewer from '@/components/imageViewer.vue'
import storGlobal from '@/stores/global'

/* ---------- 路由 & 基础数据 ---------- */
const router = useRouter()
const route = useRoute()
const globalStore = storGlobal()

// 权限检查
const hasResetPermission = computed(() => globalStore.checkPermission('MC_RECEIPT_RESET'))
const hasAnnotatePermission = computed(() => globalStore.checkPermission('MC_RECEIPT_ANNOTATE'))
const hasReviewPermission = computed(() => globalStore.checkPermission('MC_RECEIPT_REVIEW'))

// 根据 query 参数判断当前模式的权限
const currentModePermission = computed(() => {
  const type = Number(route.query.type)
  if (type === 2) {
    return hasReviewPermission.value  // 复核模式
  } else {
    return hasAnnotatePermission.value  // 标注模式
  }
})

// 核心状态管理
const drawerState = reactive({
  loading: false,
  data: null as any,
})

const interveneState = reactive({
  isIntervening: false,
  formData: {} as Record<string, any>,
  originalData: {} as Record<string, any>,
  correctLoading: false,
  incorrectLoading: false,
  selectedLabel: null as number | null,
  labelLoading: null as number | null,
  resetLoading: false,
  isSubmitting: false,
})

const paginationState = reactive({
  currentPage: 1,
  pageSize: 50,
  sortDir: undefined as number | undefined,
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
  detailId: route.query.detailId,
})

// 数据集信息状态
const datasetInfo = ref<any>(null)

// 导航控制
const canNavigate = ref(true)

/* ---------- 常量配置 ---------- */
const defaultImage =
  'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMTAwJSIgaGVpZ2h0PSIxMDAlIiBmaWxsPSIjZjVmNWY1Ii8+PHRleHQgeD0iNTAlIiB5PSI1MCUiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZmlsbD0iIzk5OTk5OSIgdGV4dC1hbmNob3I9Im1pZGRsZSIgZHk9Ii4zZW0iPuWbvueJh+WKoOi9veWklez0pTwvdGV4dD48L3N2Zz4='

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
  { label: '翻拍', value: 4 },
  { label: '拼接', value: 5 },
  { label: '假票', value: 6 },
  { label: '有异议', value: 7 },
  { label: '无票据', value: 10 },
  { label: '重复样本', value: 8 },
  { label: '任意标签', value: 9 },
  { label: '手写篡改', value: 3 },
]

// 反向映射：从标签到字段名
const labelToFieldMap = computed(() => {
  const map: Record<string, string> = {}
  Object.entries(fieldLabels).forEach(([key, label]) => {
    map[label] = key
  })
  return map
})

/* ---------- 计算属性 ---------- */
const visibleAttributes = computed(() => {
  return datasetInfo.value?.attributes || []
})

// 动态标题：根据数据源显示不同标题
const formTitle = computed(() => {
  if (drawerState.data?.labelStatus) {
    return 'AI识别结果'
  }
  if (drawerState.data?.datasetManualForm) {
    return '人工识别结果'
  }
  if (drawerState.data?.datasetAIForm) {
    return 'AI识别结果'
  }
  return '识别结果'
})

// 表单修改检测
const isFormModified = computed(() => {
  if (!interveneState.isIntervening) return false

  const current = interveneState.formData
  const original = interveneState.originalData

  for (const key in current) {
    if (String(current[key] || '').trim() !== String(original[key] || '').trim()) {
      return true
    }
  }
  return false
})

/* ---------- 工具函数 ---------- */
// 格式化字段值
const formatFieldValue = (value: any): string => {
  if (value === null || value === undefined || value === '') {
    return '--'
  }
  return String(value)
}

// 获取字段显示标签
const getFieldLabel = (fieldName: string | number): string => {
  const key = String(fieldName)
  return fieldLabels[key] || key
}

// 判断是否为差异字段
const isDifferentField = (fieldName: string): boolean => {
  if (drawerState.data?.differentAttributes?.length) {
    return drawerState.data.differentAttributes.includes(fieldName)
  }

  if (!drawerState.data?.datasetAIForm || !drawerState.data?.datasetManualForm) {
    return false
  }

  const aiValue = drawerState.data.datasetAIForm[fieldName]
  const manualValue = drawerState.data.datasetManualForm[fieldName]

  const normalizeValue = (value: any): string => {
    if (value === null || value === undefined || value === '') {
      return ''
    }
    return String(value).trim()
  }

  return normalizeValue(aiValue) !== normalizeValue(manualValue)
}

// 根据 visibleAttributes 筛选表单字段
const filterFieldsByAttributes = (formObject: Record<string, any> | null | undefined): Record<string, any> => {
  if (!formObject) return {}

  const { imageUrl, ...rest } = formObject

  if (visibleAttributes.value.length === 0) {
    return rest
  }

  const filtered: Record<string, any> = {}
  visibleAttributes.value.forEach((label: string) => {
    const fieldKey = labelToFieldMap.value[label]
    if (fieldKey && rest.hasOwnProperty(fieldKey)) {
      filtered[fieldKey] = rest[fieldKey]
    }
  })
  return filtered
}

/* ---------- 接口请求函数 ---------- */
// 获取数据集信息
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

// 重置
const handleReset = async () => {
  if (!drawerState.data) return ElMessage.warning('请先加载数据')
  if (interveneState.isSubmitting) return

  try {
    interveneState.isSubmitting = true
    await ElMessageBox.confirm(
      '确认重置该条数据吗？重置后数据将恢复到初始状态。<br><span style="color: red;">只有【标注】错误的数据需要重置，【复核】错误的数据请直接在本页面修改</span>',
      '重置确认',
      {
        confirmButtonText: '确认重置',
        cancelButtonText: '取消',
        type: 'warning',
        dangerouslyUseHTMLString: true,
      }
    )

    interveneState.resetLoading = true
    const res: any = await reset(Number(drawerState.data.id))
    const responseData = res.data || {}

    if (responseData) {
      ElMessage.success('重置成功')
      loadDetailById(Number(drawerState.data?.id))
    } else {
      throw new Error('重置失败')
    }
  } catch (error: any) {
    // if (error.message !== 'cancel') {
    //   ElMessage.error(error.message || '重置失败，请重试')
    // }
  } finally {
    interveneState.resetLoading = false
    interveneState.isSubmitting = false
  }
}

// 识别无误提交
const handleCorrectSubmit = async () => {
  if (!drawerState.data) return ElMessage.warning('请先加载数据')
  if (interveneState.isSubmitting) return

  try {
    interveneState.isSubmitting = true
    interveneState.correctLoading = true
    const hasAnnotator = drawerState.data.annotator && drawerState.data.annotator.trim() !== ''

    const submitData = {
      ...drawerState.data,
      dealStatus: drawerState.data.dealStatus,
      datasetManualForm: {
        ...drawerState.data.datasetAIForm,
        ...interveneState.formData,
        imageUrl: drawerState.data.datasetAIForm.imageUrl,
      },
    }

    const res: any = hasAnnotator ? await recognizeReview(submitData) : await recognizeAnnotate(submitData)
    const responseData = res.data || {}

    if (responseData) {
      ElMessage.success('识别无误提交成功')
      loadDetailById(Number(drawerState.data?.id))
    } else {
      throw new Error('提交失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '提交失败，请重试')
  } finally {
    interveneState.correctLoading = false
    interveneState.isSubmitting = false
  }
}

// 已修正提交
const handleIncorrectSubmit = async () => {
  if (!drawerState.data) return ElMessage.warning('请先加载数据')
  if (interveneState.isSubmitting) return

  try {
    interveneState.isSubmitting = true
    interveneState.incorrectLoading = true
    const hasAnnotator = drawerState.data.annotator && drawerState.data.annotator.trim() !== ''

    const submitData = {
      ...drawerState.data,
      dealStatus: drawerState.data.dealStatus,
      datasetManualForm: {
        ...drawerState.data.datasetAIForm,
        ...interveneState.formData,
        imageUrl: drawerState.data.datasetAIForm.imageUrl,
      },
    }

    const res: any = hasAnnotator ? await recognizeReview(submitData) : await recognizeAnnotate(submitData)
    const responseData = res.data || {}

    if (responseData) {
      ElMessage.success('修正提交成功')
      loadDetailById(Number(drawerState.data?.id))
    } else {
      throw new Error('提交失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '提交失败，请重试')
  } finally {
    interveneState.incorrectLoading = false
    interveneState.isSubmitting = false
  }
}

// 标签点击处理
const handleLabelClick = async (labelValue: number) => {
  if (!drawerState.data) return ElMessage.warning('请先加载数据')
  if (interveneState.isSubmitting) return

  try {
    interveneState.isSubmitting = true
    interveneState.labelLoading = labelValue
    const hasAnnotator = drawerState.data.annotator && drawerState.data.annotator.trim() !== ''

    const labelData = {
      ...drawerState.data,
      labelStatus: labelValue,
    }

    const res: any = hasAnnotator ? await labelReview(labelData) : await labelAnnotate(labelData)
    const responseData = res.data || {}

    if (responseData) {
      ElMessage.success('标签提交成功')
      interveneState.selectedLabel = labelValue
      loadDetailById(Number(drawerState.data?.id))
    } else {
      throw new Error('标签提交失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '标签提交失败，请重试')
  } finally {
    interveneState.labelLoading = null
    interveneState.isSubmitting = false
  }
}

/* ---------- 图片处理 ---------- */
// 图片加载错误处理
const handleImageError = (event: Event) => {
  console.warn('图片加载失败:', event)
}

// 图片加载完成处理
const handleImageLoad = (event: Event) => {
  console.log('图片加载成功:', event)
}

// 获取图片地址
const getImageUrl = (): string => {
  if (!drawerState.data) return defaultImage

  const aiImageUrl = drawerState.data.datasetAIForm?.imageUrl
  if (aiImageUrl) return aiImageUrl

  const manualImageUrl = drawerState.data.datasetManualForm?.imageUrl
  if (manualImageUrl) return manualImageUrl

  return defaultImage
}

// 通过 detailId 加载详情并初始化表单
const loadDetailById = async (detailId: number) => {
  try {
    const res: any = await getDatasetDetailById(Number(detailId))
    const responseData = res.data || {}

    if (responseData) {
      drawerState.data = responseData
      const manualForm = responseData.datasetManualForm || {}
      const initialForm = Object.keys(manualForm).length > 0 ? manualForm : responseData.datasetAIForm || {}

      interveneState.originalData = { ...initialForm }
      interveneState.formData = filterFieldsByAttributes(initialForm)

      delete interveneState.formData.imageUrl
      delete interveneState.originalData.imageUrl

      interveneState.selectedLabel = responseData.labelStatus || null
    } else {
      throw new Error('未获取到详情数据')
    }
  } catch (error) {
    console.error('加载详情失败:', error)
    ElMessage.error('加载详情失败')
  }
}

// 左右导航
const handleNavigatePrev = async () => {
  if (!drawerState.data || drawerState.loading) return

  drawerState.loading = true
  try {
    const request = buildNavigateRequest()
    const res: any = await getPre(request)
    const responseData = res.data || {}

    if (Object.keys(responseData).length > 0) {
      drawerState.data = responseData

      const manualForm = responseData.datasetManualForm || {}
      const initialForm = Object.keys(manualForm).length > 0 ? manualForm : responseData.datasetAIForm || {}

      interveneState.originalData = { ...initialForm }
      interveneState.formData = filterFieldsByAttributes(initialForm)

      delete interveneState.formData.imageUrl
      delete interveneState.originalData.imageUrl

      interveneState.selectedLabel = responseData.labelStatus || null
    } else {
      ElMessage.warning('已是第一条')
    }
  } catch (error) {
    console.error('获取上一条数据失败:', error)
    ElMessage.error('获取上一条数据失败')
  } finally {
    drawerState.loading = false
  }
}

const handleNavigateNext = async () => {
  if (!drawerState.data || drawerState.loading) return

  drawerState.loading = true
  try {
    const request = buildNavigateRequest()
    const res: any = await getNext(request)
    const responseData = res.data || {}

    if (Object.keys(responseData).length > 0) {
      drawerState.data = responseData

      const manualForm = responseData.datasetManualForm || {}
      const initialForm = Object.keys(manualForm).length > 0 ? manualForm : responseData.datasetAIForm || {}

      interveneState.originalData = { ...initialForm }
      interveneState.formData = filterFieldsByAttributes(initialForm)

      delete interveneState.formData.imageUrl
      delete interveneState.originalData.imageUrl

      interveneState.selectedLabel = responseData.labelStatus || null
    } else {
      ElMessage.warning('已是最后一条')
    }
  } catch (error) {
    console.error('获取下一条数据失败:', error)
    ElMessage.error('获取下一条数据失败')
  } finally {
    drawerState.loading = false
  }
}

// 构建导航请求参数
const buildNavigateRequest = () => {
  const request: any = {
    datasetDetailId: drawerState.data?.id,
    datasetId: Number(pageParams.datasetId),
    lastId: 0,
    prePageIndex: paginationState.currentPage > 1 ? paginationState.currentPage - 1 : 0,
    pageIndex: paginationState.currentPage,
    pageSize: paginationState.pageSize,
    ...(filterState.dealStatus !== null && { dealStatus: filterState.dealStatus }),
    ...(filterState.annotator && { annotator: filterState.annotator }),
    ...(filterState.reviewer && { reviewer: filterState.reviewer }),
    ...(filterState.recognitionResult !== null && { recognitionResult: filterState.recognitionResult }),
    ...(filterState.labelStatus !== null && { labelStatus: filterState.labelStatus }),
    ...(filterState.updateTimeRange && {
      startTime: filterState.updateTimeRange[0],
      endTime: filterState.updateTimeRange[1],
    }),
    ...(paginationState.sortDir !== undefined && { sortDir: paginationState.sortDir }),
  }
  return request
}

/* ---------- 数据处理 ---------- */
// 获取要显示的表单字段（优先人工识别结果，如果为null则使用AI识别结果）
const getDisplayFormFields = (): Record<string, any> => {
  // 优先使用人工识别结果，如果为null则使用AI识别结果
  const formData = drawerState.data?.datasetManualForm || drawerState.data?.datasetAIForm
  if (!formData) return {}

  const { imageUrl, ...rest } = formData

  if (visibleAttributes.value.length === 0) {
    return rest
  }

  const filteredFields: Record<string, any> = {}
  const fieldMap = labelToFieldMap.value

  visibleAttributes.value.forEach((attrLabel: string) => {
    const fieldKey = fieldMap[attrLabel]
    if (fieldKey && rest.hasOwnProperty(fieldKey)) {
      filteredFields[fieldKey] = rest[fieldKey]
    }
  })

  return filteredFields
}

/* ---------- 页面初始化 ---------- */
onMounted(async () => {
  if (!pageParams.datasetId) {
    ElMessage.error('缺少数据集ID参数')
    router.back()
    return
  }

  // 从query参数中恢复筛选条件
  if (route.query.pageIndex) {
    paginationState.currentPage = Number(route.query.pageIndex)
  }
  if (route.query.pageSize) {
    paginationState.pageSize = Number(route.query.pageSize)
  }
  if (route.query.dealStatus) {
    filterState.dealStatus = Number(route.query.dealStatus)
  }
  if (route.query.annotator) {
    filterState.annotator = String(route.query.annotator)
  }
  if (route.query.reviewer) {
    filterState.reviewer = String(route.query.reviewer)
  }
  if (route.query.recognitionResult) {
    filterState.recognitionResult = Number(route.query.recognitionResult)
  }
  if (route.query.labelStatus) {
    filterState.labelStatus = Number(route.query.labelStatus)
  }
  if (route.query.startTime && route.query.endTime) {
    filterState.updateTimeRange = [String(route.query.startTime), String(route.query.endTime)]
  }
  if (route.query.sortDir) {
    paginationState.sortDir = Number(route.query.sortDir)
  }

  // 先获取数据集信息，再加载详情
  await fetchDatasetInfo()
  drawerState.loading = true
  try {
    if (pageParams.detailId) {
      await loadDetailById(Number(pageParams.detailId))
    } else {
      ElMessage.error('缺少详情ID参数')
      router.back()
      return
    }
    interveneState.isIntervening = true
  } finally {
    drawerState.loading = false
  }
})
</script>

<style lang="scss" scoped>
// 重置按钮
.reset-button-wrapper {
  position: absolute;
  top: 20px;
  left: 24px;
  z-index: 10;

  .reset-btn {
    border-radius: 8px;
    font-weight: 500;
    background-color: var(--el-color-warning);
    color: white;
    border: none;
    transition: all 0.25s cubic-bezier(0.4, 0, 0.2, 1);
    box-shadow: 0 2px 8px rgba(var(--el-color-warning-rgb), 0.2);
  }
}

.annotate-container {
  display: flex;
  height: calc(100vh - 120px);
  gap: 24px;
  padding: 0;
}

// 图片区域
.image-section {
  flex: 0 0 60%;
  min-width: 400px;
  border-radius: 16px;
  overflow: hidden;
  background: var(--el-bg-color-page);
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.04);
  position: relative;
}

// 导航按钮
.nav-btn {
  position: absolute;
  top: 50%;
  z-index: 10;
  width: 44px;
  height: 44px;
  padding: 0;
  border-radius: 50%;

  &.left-nav-btn {
    left: 12px;
  }

  &.right-nav-btn {
    right: 12px;
  }
}

// 右侧内容区域
.content-section {
  flex: 0 0 40%;
  min-width: 400px;
  display: flex;
  flex-direction: column;
  height: 100%;
  gap: 20px;
}

//标签区域
.labels-section {
  background: var(--el-bg-color-page);
  border-radius: 16px;
  padding: 24px;
  flex-shrink: 0;

  .labels-container {
    display: flex;
    flex-wrap: wrap;
    gap: 10px;

    .label-btn {
      transition: all 0.25s cubic-bezier(0.4, 0, 0.2, 1);
      border-radius: 20px;
      height: 38px;
      font-weight: 500;
      font-size: 14px;
      padding: 8px 22px;
      border: 1px solid var(--el-border-color-light);

      &.el-button--default {
        background: #ffffff;
        color: var(--el-text-color-regular);

        &:hover {
          background: var(--el-color-primary-light-9);
          color: var(--el-color-primary);
          border-color: var(--el-color-primary-light-7);
          transform: translateY(-1px);
          box-shadow: 0 4px 12px rgba(64, 158, 255, 0.12);
        }
      }
    }
  }
}

// 表单区域
.form-section {
  flex: 1;
  background: var(--el-bg-color-page);
  border-radius: 16px;
  padding: 24px;
  display: flex;
  flex-direction: column;
  min-height: 0;
  overflow: hidden;

  .form-title {
    margin: 0 0 20px 0;
    font-size: 16px;
    font-weight: 600;
    color: var(--el-text-color-primary);
  }
}

// 识别结果表单
.annotate-form {
  flex: 1;
  max-width: 640px;
  margin: 0 auto;
  width: 100%;
  overflow-y: auto;
  padding-right: 8px;

  .el-form-item {
    margin-bottom: 24px;

    :deep(.el-form-item__label) {
      padding: 0 12px 0 0;
      line-height: 44px;
      text-align: left;
    }

    .form-input :deep(.el-input__wrapper) {
      border-radius: 10px;
      height: 44px;
      padding: 0 16px;
      transition: all 0.25s cubic-bezier(0.4, 0, 0.2, 1);
      box-shadow: 0 1px 3px rgba(0, 0, 0, 0.04);
      border: 1px solid var(--el-border-color-light);

      &.is-focus {
        border-color: var(--el-color-primary);
        box-shadow: 0 0 0 2px rgba(var(--el-color-primary-rgb), 0.1);
      }
    }
  }
}

.input-with-ai-result {
  display: flex;
  align-items: center;
  gap: 12px;
  width: 100%;

  .form-input {
    flex: 1;
  }

  .ai-result-display {
    .ai-label {
      font-weight: 600;
      color: var(--el-color-primary);
      font-size: 12px;
      white-space: nowrap;
    }

    .ai-value {
      color: var(--el-text-color-regular);
      font-size: 12px;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
      flex: 1;
    }
  }
}

.custom-label {
  display: flex;
  align-items: center;
  gap: 8px;

  .diff-indicator {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    width: 20px;
    height: 20px;
    background: linear-gradient(135deg, #ff6b6b, #ee5a52);
    color: white;
    border-radius: 50%;
    font-size: 12px;
    font-weight: 600;
  }
}

// 基本信息展示
.basic-info-section {
  margin-bottom: 16px;
  padding: 12px 16px;
  background: rgba(var(--el-color-primary-rgb), 0.05);
  border-radius: 8px;
  border-left: 3px solid var(--el-color-primary);

  .info-row {
    display: flex;
    gap: 45px;
    flex-wrap: wrap;
  }
}

.action-buttons {
  display: flex;
  gap: 80px;
  justify-content: center;
  padding-top: 24px;

  .submit-btn {
    min-width: 160px;
    height: 44px;
    font-size: 15px;
    font-weight: 600;
    border-radius: 10px;
    transition: all 0.25s cubic-bezier(0.4, 0, 0.2, 1);

    &.incorrect-btn:hover:not(:disabled) {
      box-shadow: 0 6px 20px rgba(245, 108, 108, 0.35);
    }

    &.correct-btn:hover:not(:disabled) {
      box-shadow: 0 6px 20px rgba(103, 194, 58, 0.35);
    }
  }
}
</style>
