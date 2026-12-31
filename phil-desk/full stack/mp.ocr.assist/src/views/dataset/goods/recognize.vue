<template>
  <div class="page-main">
    <div class="page-content">
      <div class="annotate-container">
        <div class="image-section">
          <ImageViewer
            :image-url="datasetDetail?.imageUrl ? handleImageUrl(datasetDetail.imageUrl) : ''"
            alt="商品图片"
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

          <!-- 商品标注区域 -->
          <div class="form-section">
            <div class="goods-table-container" v-loading="loading">
              <!-- 空状态显示 -->
              <div v-if="goodsList.length === 0" class="empty-state">
                <el-empty description="暂无商品数据">
                  <template #default>
                    <el-button type="primary" @click="addGoodsRow()" size="large">
                      <el-icon><Plus /></el-icon>
                      添加商品
                    </el-button>
                  </template>
                </el-empty>
              </div>

              <!-- 商品表格 -->
              <el-table
                v-else
                ref="goodsTableRef"
                :data="goodsList"
                style="width: 100%"
                class="goods-table"
                row-key="id"
                :row-class-name="getRowClassName"
              >
                <!-- <el-table-column type="index" width="50" align="center" label="" /> -->

                <el-table-column prop="name" label="商品名称" min-width="300" show-overflow-tooltip>
                  <template #default="{ row, $index }">
                    <div style="display: flex; align-items: center; gap: 8px; width: 100%;">
                      <el-input v-model="row.name" placeholder="请输入商品名称" clearable @input="handleGoodsChange" style="flex: 1; width: 100%;" />
                    </div>
                  </template>
                </el-table-column>

                <el-table-column prop="count" label="数量" width="120" show-overflow-tooltip>
                  <template #default="{ row, $index }">
                    <el-input v-model="row.count" placeholder="数量" clearable @input="handleGoodsChange" style="width: 100%;" />
                  </template>
                </el-table-column>

                <el-table-column prop="unitPrice" label="单价" width="120" show-overflow-tooltip>
                  <template #default="{ row, $index }">
                    <el-input v-model="row.unitPrice" placeholder="单价" clearable @input="handleGoodsChange" style="width: 100%;" />
                  </template>
                </el-table-column>

                <el-table-column prop="price" label="金额" width="120" show-overflow-tooltip>
                  <template #default="{ row, $index }">
                    <el-input v-model="row.price" placeholder="金额" clearable @input="handleGoodsChange" style="width: 100%;" />
                  </template>
                </el-table-column>

                <el-table-column label="操作" width="160" align="center">
                  <template #default="{ $index, row }">
                    <div style="display: flex; gap: 5px; justify-content: center">
                      <el-button type="primary" size="small" @click="addGoodsRow($index)" class="add-btn">
                        <el-icon>
                          <Plus />
                        </el-icon>
                      </el-button>
                      <el-button type="danger" size="small" @click="deleteGoodsRow($index)">
                        <el-icon>
                          <Delete />
                        </el-icon>
                      </el-button>
                    </div>
                  </template>
                </el-table-column>
              </el-table>
            </div>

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
import { ref, reactive, computed, onMounted, nextTick } from 'vue'
import { useRoute, useRouter, onBeforeRouteLeave } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Plus, Delete, Refresh, Warning, CirclePlus } from '@element-plus/icons-vue'
import ImageViewer from '@/components/imageViewer.vue'
import { getDatasetById, getOne, recognizeAnnotate, recognizeReview, goBack, labelAnnotate, labelReview } from '@/api/goods'

interface GoodsItem {
  name: string
  count: string
  unitPrice: string
  price: string
  deleted: boolean
  isNew?: boolean // 标记是否为新增商品
  uuid?: string // 商品唯一标识
  recognizeResult: number
}

interface DatasetDetail {
  id: number
  datasetId: number
  imageUrl: string
  goodsAIForm: GoodsItem[]
  goodsManualForm: GoodsItem[] | null
  dealStatus: number
  labelStatus?: number
}

type RecognizeMode = 'annotate' | 'review'

const route = useRoute()
const router = useRouter()

const recognizeMode = computed<RecognizeMode>(() => {
  const t = Number(route.query.type)
  return t === 2 ? 'review' : 'annotate'
})

const isReviewMode = computed(() => recognizeMode.value === 'review')

const loading = ref(false)
const correctLoading = ref(false)
const incorrectLoading = ref(false)
const labelLoading = ref<number | null>(null)
const selectedLabel = ref<number | null>(null)
const datasetDetail = ref<DatasetDetail | null>(null)
const datasetInfo = ref<any>(null)
const imageRetryKey = ref(0)
const isAutoNavigating = ref(false)
const isSubmitting = ref(false)
const goodsTableRef = ref<any>(null)

/* ---------- 商品列表相关 ---------- */
const goodsList = ref<GoodsItem[]>([])
const originalGoodsList = ref<GoodsItem[]>([])

// 判断表单是否修改 - 简化逻辑
const isFormModified = computed(() => {
  if (!datasetDetail.value) return false

  // 比较长度
  if (goodsList.value.length !== originalGoodsList.value.length) return true

  // 比较每个商品
  return goodsList.value.some((item, index) => {
    const original = originalGoodsList.value[index]
    if (!original) return true

    return item.name !== original.name || item.count !== original.count || item.unitPrice !== original.unitPrice || item.price !== original.price
  })
})

// 初始化表格（移除排序功能）
const initTable = async () => {
  await nextTick()
  // 表格初始化逻辑（如需要）
}

// 获取行类名
const getRowClassName = ({ row }: { row: GoodsItem }) => {
  return '' // 删除逻辑删除的样式
}

// 初始化商品列表
const initGoodsList = (sourceGoods: GoodsItem[]) => {
  goodsList.value = sourceGoods.map((item) => ({ ...item }))
  originalGoodsList.value = sourceGoods.map((item) => ({ ...item }))
}

// 添加商品行
const addGoodsRow = (index?: number) => {
  const newRow: GoodsItem = {
    name: '',
    count: '',
    unitPrice: '',
    price: '',
    deleted: false,
    recognizeResult: 3, // 新增商品标记为CREATED(3)
  }
  if (index !== undefined) {
    goodsList.value.splice(index + 1, 0, newRow)
  } else {
    goodsList.value.push(newRow)
  }
  handleGoodsChange()
}

// 删除商品行 - 统一物理删除
const deleteGoodsRow = (index: number) => {
  goodsList.value.splice(index, 1)
  handleGoodsChange()
}

// 商品数据变化处理
const handleGoodsChange = () => {
  if (datasetDetail.value) {
    datasetDetail.value.goodsManualForm = [...goodsList.value]
  }
}

/* ---------- 标签相关 ---------- */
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

/* ---------- 工具函数 ---------- */
// 过滤空商品（名称、数量、金额都为空）
const filterEmptyGoods = (goodsList: GoodsItem[]): GoodsItem[] => {
  return goodsList.filter((item) => {
    // 只有当名称、数量、单价、金额都为空时才过滤掉
    const isEmpty = !item.name?.trim() && !item.count?.trim() && !item.unitPrice?.trim() && !item.price?.trim()
    return !isEmpty
  })
}

const handleImageUrl = (url: string) => {
  if (!url) return ''
  const httpsUrl = url.startsWith('http://') ? url.replace('http://', 'https://') : url
  return `${httpsUrl}?t=${imageRetryKey.value}`
}

const handleImageError = (e: Event) => {
  ElMessage.error('图片加载失败')
}
const handleImageLoad = (e: Event) => {
  /* no-op */
}

/* ---------- 接口请求函数 ---------- */
const fetchDatasetInfo = async () => {
  try {
    const datasetId = Number(route.query.datasetId)
    if (!datasetId) throw new Error('数据集ID无效')
    loading.value = true
    const res: any = await getDatasetById(datasetId)
    const r = res.data || {}
    datasetInfo.value = r
  } catch (e: any) {
    ElMessage.error(e.message || '获取数据集信息失败')
  } finally {
    loading.value = false
  }
}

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

      // 标注阶段：使用goodsAIForm；复核阶段：使用goodsManualForm
      const initSource = recognizeMode.value === 'review' ? responseData.goodsManualForm || [] : responseData.goodsAIForm || []

      initGoodsList(initSource)
      selectedLabel.value = responseData.labelStatus ?? null

      // 初始化表格
      await initTable()
    } else {
      const message = recognizeMode.value === 'review' ? '当前数据集已完成所有复核' : '当前数据集已完成所有标注'
      ElMessage.success(message)
      isAutoNavigating.value = true
      router.replace({ name: 'datasetGoodsList' })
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

    // 根据当前模式选择对应的标签API
    const api = recognizeMode.value === 'review' ? labelReview : labelAnnotate
    const res: any = await api(datasetDetail.value)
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
const handleCorrectSubmit = async () => {
  if (!datasetDetail.value) return ElMessage.warning('请先加载数据')
  try {
    correctLoading.value = true
    // 过滤空商品后再提交
    const filteredGoods = filterEmptyGoods(goodsList.value)
    datasetDetail.value.goodsManualForm = filteredGoods

    const api = recognizeMode.value === 'review' ? recognizeReview : recognizeAnnotate
    const res: any = await api(datasetDetail.value)
    const r = res.data || {}
    if (r) {
      ElMessage.success('提交成功')
      await fetchRemainData()
    } else {
      throw new Error('提交失败')
    }
  } catch (e: any) {
    ElMessage.error(e.message || '提交失败')
  } finally {
    correctLoading.value = false
  }
}

const handleIncorrectSubmit = async () => {
  if (!datasetDetail.value) return ElMessage.warning('请先加载数据')
  try {
    incorrectLoading.value = true
    // 过滤空商品后再提交
    const filteredGoods = filterEmptyGoods(goodsList.value)
    datasetDetail.value.goodsManualForm = filteredGoods

    const api = recognizeMode.value === 'review' ? recognizeReview : recognizeAnnotate
    const res: any = await api(datasetDetail.value)
    const r = res.data || {}
    if (r) {
      ElMessage.success('修正提交成功')
      await fetchRemainData()
    } else {
      throw new Error('提交失败')
    }
  } catch (e: any) {
    ElMessage.error(e.message || '提交失败')
  } finally {
    incorrectLoading.value = false
  }
}

const handleGoBack = async () => {
  await goBack(datasetDetail.value?.id)
}

onBeforeRouteLeave(async (to, from, next) => {
  if (isAutoNavigating.value) return next()
  if (datasetDetail.value?.id) await handleGoBack()
  next()
})

onMounted(async () => {
  await fetchDatasetInfo()
  await fetchRemainData()
})
</script>

<style lang="scss" scoped>
.annotate-container {
  display: flex;
  height: calc(100vh - 120px);
  gap: 24px;
  padding: 0;
}

.image-section {
  flex: 0 0 50%;
  min-width: 400px;
  border-radius: 16px;
  overflow: hidden;
  background: var(--el-bg-color-page);
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.04);
}

.content-section {
  flex: 0 0 50%;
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

.form-section {
  flex: 1;
  display: flex;
  flex-direction: column;
  min-height: 0;
  overflow: hidden;

  .form-title {
    margin: 0 0 20px 0;
  }
}

.goods-table-container {
  flex: 1;
  display: flex;
  flex-direction: column;
  min-height: 0;
  overflow: hidden;

  .goods-table {
    flex: 1;
    border-radius: 8px;
    overflow: hidden;

    :deep(.el-table__cell) {
      padding: 8px;
    }
    
    :deep(.el-table-column--selection .cell) {
      padding-left: 14px;
    }
    
    :deep(.el-input__inner) {
      padding: 4px 8px;
      font-size: 13px;
    }
    
    :deep(.el-textarea__inner) {
      font-size: 13px;
      line-height: 1.4;
    }
    
    :deep(.el-table__body .el-table__cell) {
      line-height: 1.4;
      word-wrap: break-word;
      white-space: normal;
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

    &.incorrect-btn:hover:not(:disabled) {
      box-shadow: 0 6px 20px rgba(245, 108, 108, 0.35);
    }

    &.correct-btn:hover:not(:disabled) {
      box-shadow: 0 6px 20px rgba(103, 194, 58, 0.35);
    }
  }
}
</style>
