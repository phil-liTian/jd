<template>
  <div class="page-main">
    <div class="page-content">
      <div class="annotate-container">
        <!-- 左侧图片区域 -->
        <div class="image-section">
          <ImageViewer
            :image-url="datasetDetail?.datasetAIForm?.imageUrl ? handleImageUrl(datasetDetail.datasetAIForm.imageUrl) : ''"
            alt="小票图片"
            no-image-text="暂无图片"
            :show-controls="true"
            @image-error="handleImageError"
            @image-load="handleImageLoad"
          />
        </div>

        <!-- 右侧内容区域 -->
        <div class="content-section">
          <!-- 标签区域 -->
          <div class="labels-section">
            <div class="labels-container">
              <el-button
                v-for="label in labelOptions"
                :key="label.value"
                :type="selectedLabel === label.value ? 'primary' : 'default'"
                size="small"
                class="label-btn"
                @click="handleLabelClick(label.value)"
                :loading="labelLoading === label.value"
                :disabled="isSubmitting"
              >
                {{ label.label }}
              </el-button>
            </div>
          </div>

          <!-- 识别结果/复核结果表单区域 -->
          <div class="form-section">
            <h3 class="form-title">{{ formSectionTitle }}</h3>

            <el-form ref="formRef" :model="formData" label-width="120px" class="annotate-form" v-loading="loading">
              <el-form-item v-for="(value, key) in displayFormFields" :key="key" :label="getFieldLabel(key)" :prop="key" class="form-item-flex">
                <template #label>
                  <div class="custom-label">
                    <span v-if="isReviewMode && differentAttributes.includes(String(key))" class="diff-indicator" title="AI识别结果与人工修正不一致">!</span>
                    <span>{{ getFieldLabel(key) }}</span>
                  </div>
                </template>
                
                <!-- 商户名称和商场名称使用自动补全组件 -->
                <AutoCompleteInput
                  v-if="String(key) === 'shopName' || String(key) === 'mallName'"
                  v-model="formData[key]"
                  :placeholder="`请输入${getFieldLabel(key)}`"
                  :storage-key="String(key)"
                  :max-suggestions="8"
                  @change="handleFormChange"
                  clearable
                />
                
                <!-- 其他字段使用普通输入框 -->
                <el-input
                  v-else
                  v-model="formData[key]"
                  clearable
                  @input="handleFormChange"
                  class="form-input"
                />
                
                <div v-if="getFieldHint(key)" class="field-hint">{{ getFieldHint(key) }}</div>
              </el-form-item>
            </el-form>

            <!-- 操作按钮 -->
            <div class="action-buttons">
              <el-button
                type="danger"
                @click="handleIncorrectSubmit"
                :loading="incorrectLoading"
                :disabled="!datasetDetail || !isFormModified || isSubmitting"
                class="submit-btn incorrect-btn"
              >
                已修正
              </el-button>
              <el-button
                type="success"
                @click="handleCorrectSubmit"
                :loading="correctLoading"
                :disabled="!datasetDetail || isFormModified || isSubmitting"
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
import { useRoute, useRouter, onBeforeRouteLeave } from 'vue-router'
import { ElMessage } from 'element-plus'
import ImageViewer from '@/components/imageViewer.vue'
import AutoCompleteInput from '@/components/AutoCompleteInput.vue'
import { getDatasetById, getOne, recognizeAnnotate, labelAnnotate, recognizeReview, labelReview, goBack } from '@/api/receipt'

/* ---------- 模式枚举 ---------- */
type RecognizeMode = 'annotate' | 'review'

/* ---------- 路由 & 基础数据 ---------- */
const route = useRoute()
const router = useRouter()

// 模式判断（type: 0=标注, 2=复核）
const recognizeMode = computed<RecognizeMode>(() => {
  const typeParam = Number(route.query.type)
  return typeParam === 2 ? 'review' : 'annotate'
})

const isReviewMode = computed(() => recognizeMode.value === 'review')

// 核心状态管理
const loading = ref(false)
const correctLoading = ref(false)
const incorrectLoading = ref(false)
const labelLoading = ref<number | null>(null)
const selectedLabel = ref<number | null>(null)
const imageRetryKey = ref(0)
// 标记：由代码触发的自动路由跳转（用于跳过路由守卫的 handleGoBack）
const isAutoNavigating = ref(false)
// 标记：是否有任何提交操作正在进行（防止重复提交）
const isSubmitting = ref(false)

// 数据存储
const datasetDetail = ref<any>(null)
const datasetInfo = ref<any>(null)

/* ---------- 表单相关 ---------- */
const formRef = ref()
const formData = reactive<Record<string, string>>({})
const originalFormData = ref<Record<string, string>>({})

/* ---------- 标签 & 字段映射 ---------- */
const labelOptions = [
  { label: '模糊', value: 1 },
  { label: '遮挡', value: 2 },
  { label: '翻拍', value: 4 },
  { label: '拼接', value: 5 },
  { label: '假票', value: 6 },
  { label: '有异议', value: 7 },
  { label: '无票据', value: 10 },
  { label: '重复样本', value: 8 },
  { label: '手写篡改', value: 3 },
]

// 字段与显示标签映射（与后端实体属性对应）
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

// 属性标签到字段的反向映射（用于筛选显示字段）
const fieldToLabelMap = computed(() => {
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

const formSectionTitle = computed(() => {
  return isReviewMode.value ? '识别结果' : '识别结果'
})

// 获取要显示的表单来源（标注模式用AI表单，复核模式用人工表单）
const sourceFormData = computed(() => {
  if (isReviewMode.value) {
    return datasetDetail.value?.datasetManualForm || {}
  }
  return datasetDetail.value?.datasetAIForm || {}
})

// 动态过滤需要显示的表单字段
const displayFormFields = computed(() => {
  const sourceForm = sourceFormData.value
  if (!sourceForm) return {}

  const { imageUrl, ...rest } = sourceForm
  const attributes = visibleAttributes.value

  // 无属性配置时显示全部字段
  if (attributes.length === 0) return rest

  // 根据数据集配置的attributes筛选字段
  const filteredFields: Record<string, any> = {}
  const fieldMap = fieldToLabelMap.value

  attributes.forEach((attrLabel: string) => {
    const fieldKey = fieldMap[attrLabel]
    if (fieldKey && rest.hasOwnProperty(fieldKey)) {
      filteredFields[fieldKey] = rest[fieldKey]
    }
  })

  return filteredFields
})

// 判断表单是否修改
const isFormModified = computed(() => {
  return Object.keys(originalFormData.value).some((key) => formData[key] !== originalFormData.value[key])
})

// 计算：找出 AI 识别与人工标注不一致的字段（仅复核模式有效）
const differentAttributes = computed(() => {
  if (!isReviewMode.value || !datasetDetail.value?.datasetAIForm || !datasetDetail.value?.datasetManualForm) {
    return []
  }
  const aiForm = datasetDetail.value.datasetAIForm
  const manualForm = datasetDetail.value.datasetManualForm
  const diffs: string[] = []

  // 遍历人工表单的字段
  for (const key in displayFormFields.value) {
    // 检查 AI 表单中是否存在该字段，并且值不相等
    if (Object.prototype.hasOwnProperty.call(aiForm, key) && String(aiForm[key] ?? '') !== String(manualForm[key] ?? '')) {
      diffs.push(key)
    }
  }
  return diffs
})

/* ---------- 工具函数 ---------- */
// 获取字段提示文本
const getFieldHint = (fieldKey: string): string => {
  switch (fieldKey) {
    case 'tradeDate':
      return '优先级：交易日期-结账日期-支付日期-结束日期-销售日期-下单日期'
    case 'tradeTime':
      return '优先级：交易时间-结账时间-支付时间-结束时间-销售时间-下单时间'
    case 'printDate':
      return '打印日期，没有取空'
    case 'printTime':
      return '打印时间，没有取空'
    default:
      return ''
  }
}

// 处理图片URL（补全HTTPS、添加重试参数）
const handleImageUrl = (url: string) => {
  if (!url) return ''
  const httpsUrl = url.startsWith('http://') ? url.replace('http://', 'https://') : url
  return `${httpsUrl}?t=${imageRetryKey.value}`
}

// 图片加载失败处理
const handleImageError = (event: Event) => {
  console.error('图片加载失败:', event)
  ElMessage.error('图片加载失败')
}

// 图片加载成功处理
const handleImageLoad = (event: Event) => {
  console.log('图片加载成功:', event)
}

/* ---------- 表单初始化 ---------- */
const initFormData = (sourceForm: any) => {
  // 清空原有数据
  Object.keys(formData).forEach((k) => delete formData[k])
  // 初始化表单数据（跳过imageUrl）
  Object.entries(sourceForm).forEach(([k, v]) => {
    if (k === 'imageUrl') return
    formData[k] = v === null ? '' : String(v)
  })
  // 保存原始数据用于对比修改状态
  originalFormData.value = { ...formData }
}

// 表单数据变化时同步到datasetDetail
const handleFormChange = () => {
  if (datasetDetail.value) {
    datasetDetail.value.datasetManualForm = { ...formData }
  }
}

/* ---------- 接口请求函数 ---------- */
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

// 获取待标注/待复核数据
const fetchRemainData = async () => {
  try {
    const datasetId = Number(route.query.datasetId)
    const type = Number(route.query.type)

    loading.value = true
    const res: any = await getOne(datasetId, type)

    const responseData = res.data
    if (responseData) {
      datasetDetail.value = responseData
      imageRetryKey.value = 0
      // 标注模式用 AI 表单初始化，复核模式用人工表单初始化
      const initSource = isReviewMode.value ? responseData.datasetManualForm : responseData.datasetAIForm
      initFormData(initSource)
      selectedLabel.value = responseData.labelStatus ?? null
    } else {
      const message = isReviewMode.value ? '当前数据集已完成所有复核' : '当前数据集已完成所有标注'
      ElMessage.success(message)
      // 无数据时自动跳转，标记以跳过路由守卫的 handleGoBack
      isAutoNavigating.value = true
      router.replace({ name: 'datasetReceiptList' })
    }
  } catch (e: any) {
    ElMessage.error(e.message || '获取数据失败')
  } finally {
    loading.value = false
  }
}

/* ---------- 标签操作 ---------- */
const handleLabelClick = async (val: number) => {
  if (!datasetDetail.value) return ElMessage.warning('请先加载数据')
  if (isSubmitting.value) return

  try {
    isSubmitting.value = true
    labelLoading.value = val
    datasetDetail.value.labelStatus = val

    // 根据模式调用不同的 API
    const labelApi = isReviewMode.value ? labelReview : labelAnnotate
    const res: any = await labelApi(datasetDetail.value)
    const responseData = res.data || {}

    if (responseData) {
      ElMessage.success('标签提交成功')
      await fetchRemainData() // 加载下一条数据
    } else {
      throw new Error('标签提交失败')
    }
  } catch (e: any) {
    ElMessage.error(e.message || '标签提交失败')
  } finally {
    labelLoading.value = null
    isSubmitting.value = false
  }
}

/* ---------- 提交操作 ---------- */
// 识别无误提交
const handleCorrectSubmit = async () => {
  if (!datasetDetail.value) return ElMessage.warning('请先加载数据')
  if (isSubmitting.value) return

  try {
    isSubmitting.value = true
    correctLoading.value = true

    // 标注模式：未修改时，人工表单数据与AI识别数据一致
    if (!isReviewMode.value) {
      datasetDetail.value.datasetManualForm = { ...datasetDetail.value.datasetAIForm }
    }
    // 复核模式：未修改时，人工表单数据保持不变

    // 根据模式调用不同的 API
    const recognizeApi = isReviewMode.value ? recognizeReview : recognizeAnnotate
    const res: any = await recognizeApi(datasetDetail.value)
    const responseData = res.data || {}

    if (responseData) {
      ElMessage.success('提交成功')
      await fetchRemainData() // 加载下一条
    } else {
      throw new Error('提交失败')
    }
  } catch (e: any) {
    ElMessage.error(e.message || '提交失败')
  } finally {
    correctLoading.value = false
    isSubmitting.value = false
  }
}

// 修正后提交
const handleIncorrectSubmit = async () => {
  if (!datasetDetail.value) return ElMessage.warning('请先加载数据')
  if (isSubmitting.value) return

  try {
    isSubmitting.value = true
    incorrectLoading.value = true

    // 已修改时，使用当前表单数据（保留图片URL）
    const sourceForm = isReviewMode.value ? datasetDetail.value.datasetManualForm : datasetDetail.value.datasetAIForm
    datasetDetail.value.datasetManualForm = {
      ...formData,
      imageUrl: sourceForm.imageUrl,
    }

    // 根据模式调用不同的 API
    const recognizeApi = isReviewMode.value ? recognizeReview : recognizeAnnotate
    const res: any = await recognizeApi(datasetDetail.value)
    const responseData = res.data || {}

    if (responseData) {
      ElMessage.success('修正提交成功')
      await fetchRemainData() // 加载下一条
    } else {
      throw new Error('提交失败')
    }
  } catch (e: any) {
    ElMessage.error(e.message || '提交失败')
  } finally {
    incorrectLoading.value = false
    isSubmitting.value = false
  }
}

/* ---------- 返回操作 ---------- */
const handleGoBack = async () => {
  await goBack(datasetDetail.value?.id)
}

/* ---------- 路由守卫 ---------- */
// 在路由离开前调用handleGoBack
onBeforeRouteLeave(async (to, from, next) => {
  // 如果是由代码触发的无数据自动跳转，则直接放行
  if (isAutoNavigating.value) {
    return next()
  }
  // 用户主动跳转时，保留原有逻辑
  if (datasetDetail.value?.id) {
    await handleGoBack()
  }
  next()
})

/* ---------- 页面初始化 ---------- */
onMounted(async () => {
  await fetchDatasetInfo()
  await fetchRemainData()
})

// 辅助函数：获取字段显示标签
const getFieldLabel = (field: string | number) => {
  const key = String(field)
  return fieldLabels[key] || key
}
</script>

<style lang="scss" scoped>
.annotate-container {
  display: flex;
  height: calc(100vh - 120px);
  gap: 24px;
  padding: 0;
}

.image-section {
  flex: 0 0 60%;
  min-width: 400px;
  border-radius: 16px;
  overflow: hidden;
  background: var(--el-bg-color-page);
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.04);
}

.content-section {
  flex: 0 0 40%;
  min-width: 400px;
  display: flex;
  flex-direction: column;
  height: calc(100vh - 120px);
  gap: 20px;
}

.labels-section,
.form-section {
  background: var(--el-bg-color-page);
  border-radius: 16px;
  padding: 24px;
}

.labels-section {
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

        &:hover {
          border-color: var(--el-color-primary-light-7);
          transform: translateY(-1px);
          box-shadow: 0 4px 12px rgba(64, 158, 255, 0.12);
        }
      }
    }
  }
}

.form-section {
  flex: 1;
  display: flex;
  flex-direction: column;
  min-height: 0;
  overflow: hidden;

  .form-title {
    margin: 0 0 20px 0;
  }

  .annotate-form {
    flex: 1;
    max-width: 640px;
    margin: 0 auto;
    width: 100%;
    overflow-y: auto;
    padding-right: 8px;

    .el-form-item {
      margin-bottom: 24px;
      &.form-item-flex {
        align-items: center;
      }

      .form-input :deep(.el-input__wrapper) {
        border-radius: 10px;
        height: 44px;
        padding: 0 16px;
        transition: all 0.25s cubic-bezier(0.4, 0, 0.2, 1);
        box-shadow: 0 1px 3px rgba(0, 0, 0, 0.04);
        border: 1px solid var(--el-border-color-light);

        &.is-focus {
          box-shadow: 0 0 0 2px rgba(var(--el-color-primary-rgb), 0.1);
        }
      }
    }
  }
}

.action-buttons {
  display: flex;
  gap: 80px;
  justify-content: center;
  padding-top: 24px;
  margin-top: auto;
  border-top: 1px solid var(--el-border-color-lighter);

  .submit-btn {
    min-width: 160px;
    height: 44px;
    font-size: 15px;
    font-weight: 600;
    border-radius: 10px;
    transition: all 0.25s cubic-bezier(0.4, 0, 0.2, 1);
    letter-spacing: 0.5px;

    &:hover:not(:disabled) {
      transform: translateY(-2px);
      box-shadow: 0 6px 20px rgba(0, 0, 0, 0.15);
    }

    &:active:not(:disabled) {
      transform: translateY(0);
    }

    &.incorrect-btn:hover:not(:disabled) {
      box-shadow: 0 6px 20px rgba(245, 108, 108, 0.35);
    }

    &.correct-btn:hover:not(:disabled) {
      box-shadow: 0 6px 20px rgba(103, 194, 58, 0.35);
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

.field-hint {
  font-size: 12px;
  color: #909399;
  margin-top: 4px;
  line-height: 1.4;
}
</style>
