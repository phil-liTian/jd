<template>
  <div class="page-main">
    <div class="page-content">
      <div class="annotate-container">
        <div class="image-section">
          <!-- 重置按钮  -->
          <div class="reset-button-wrapper" v-if="hasResetPermission">
            <el-button type="warning" size="small" @click="handleReset" :loading="interveneState.resetLoading" :icon="RefreshRight" plain class="reset-btn">
              重置
            </el-button>
          </div>
          <!-- 左导航按钮 -->
          <el-button type="default" @click="handleNavigatePrev" :icon="ArrowLeft" :disabled="!canNavigate" class="nav-btn left-nav-btn" circle></el-button>
          <ImageViewer :image-url="getImageUrl()" alt="商品图片" no-image-text="暂无图片"
            :show-controls="true"  @image-load="handleImageLoad" />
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
                :disabled="interveneState.isSubmitting"
              >
                {{ label.label }}
              </el-button>
            </div>
          </div>

          <!-- 商品识别结果区域 -->
          <div class="form-section">
            <h3 class="form-title">{{ formTitle }}</h3>
            <!-- 商品表格 -->
            <div class="goods-table-container" v-loading="drawerState.loading">
              <!-- 无商品展示 -->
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
              <el-table v-else ref="goodsTableRef" :data="goodsList" style="width: 100%"
                class="goods-table" row-key="id">
                <el-table-column prop="name" label="商品名称" min-width="300">
                  <template #default="{ row, $index }">
                    <div class="table-cell-container" :class="{ 'has-ai-result': hasAIResultDisplay(row) }">
                      <!-- 识别结果标识 -->
                      <span v-if="row.recognizeResult === 1" class="recognize-indicator recognize-error" title="识别结果不一致">
                        <el-icon color="#f56c6c"><Warning /></el-icon>
                      </span>
                      <span v-else-if="row.recognizeResult === 3" class="recognize-indicator recognize-created" title="新增商品">
                        <el-icon color="#67c23a"><CirclePlus /></el-icon>
                      </span>
                      <div class="input-wrapper">
                        <el-input v-model="row.name" placeholder="请输入商品名称" clearable
                          @input="handleGoodsChange"
                          :disabled="drawerState.data && drawerState.data.dealStatus === 4" />
                        <!-- AI识别结果不一致时直接显示AI结果 -->
                        <div
                          v-if="row.recognizeResult === 1 && row.uuid && getAIResultByUuid(row.uuid) && getDifferentFields(row).includes('name')"
                          class="ai-result-display"
                        >
                          <span class="ai-label">AI:</span>
                          <span class="ai-value">{{ getAIResultByUuid(row.uuid)?.name || '--' }}</span>
                        </div>
                      </div>
                    </div>
                  </template>
                </el-table-column>

                <el-table-column prop="count" label="数量" width="120">
                  <template #default="{ row, $index }">
                    <div class="table-cell-container" :class="{ 'has-ai-result': hasAIResultDisplay(row) }">
                      <div class="input-wrapper">
                        <el-input v-model="row.count" placeholder="数量" clearable
                          @input="handleGoodsChange"
                          :disabled="drawerState.data && drawerState.data.dealStatus === 4" />
                        <!-- AI识别结果不一致时直接显示AI结果 -->
                        <div
                          v-if="row.recognizeResult === 1 && row.uuid && getAIResultByUuid(row.uuid) && getDifferentFields(row).includes('count')"
                          class="ai-result-display"
                        >
                          <span class="ai-label">AI:</span>
                          <span class="ai-value">{{ getAIResultByUuid(row.uuid)?.count || '--' }}</span>
                        </div>
                      </div>
                    </div>
                  </template>
                </el-table-column>

                <el-table-column prop="unitPrice" label="单价" width="120">
                  <template #default="{ row, $index }">
                    <div class="table-cell-container" :class="{ 'has-ai-result': hasAIResultDisplay(row) }">
                      <div class="input-wrapper">
                        <el-input v-model="row.unitPrice" placeholder="单价" clearable
                          @input="handleGoodsChange"
                          :disabled="drawerState.data && drawerState.data.dealStatus === 4" />
                        <!-- AI识别结果不一致时直接显示AI结果 -->
                        <div
                          v-if="row.recognizeResult === 1 && row.uuid && getAIResultByUuid(row.uuid) && getDifferentFields(row).includes('unitPrice')"
                          class="ai-result-display"
                        >
                          <span class="ai-label">AI:</span>
                          <span class="ai-value">{{ getAIResultByUuid(row.uuid)?.unitPrice || '--' }}</span>
                        </div>
                      </div>
                    </div>
                  </template>
                </el-table-column>

                <el-table-column prop="price" label="金额" width="120">
                  <template #default="{ row, $index }">
                    <div class="table-cell-container" :class="{ 'has-ai-result': hasAIResultDisplay(row) }">
                      <div class="input-wrapper">
                        <el-input v-model="row.price" placeholder="金额" clearable
                          @input="handleGoodsChange"
                          :disabled="drawerState.data && drawerState.data.dealStatus === 4" />
                        <!-- AI识别结果不一致时直接显示AI结果 -->
                        <div
                          v-if="row.recognizeResult === 1 && row.uuid && getAIResultByUuid(row.uuid) && getDifferentFields(row).includes('price')"
                          class="ai-result-display"
                        >
                          <span class="ai-label">AI:</span>
                          <span class="ai-value">{{ getAIResultByUuid(row.uuid)?.price || '--' }}</span>
                        </div>
                      </div>
                    </div>
                  </template>
                </el-table-column>

                <el-table-column label="操作" width="160" align="center" v-if="hasOperationPermission">
                  <template #default="{ $index, row }">
                    <div style="display: flex; gap: 5px; justify-content: center;">
                      <el-button type="primary" size="small" @click="addGoodsRow($index)"
                        class="add-btn" :disabled="drawerState.data && drawerState.data.dealStatus === 4">
                        <el-icon><Plus /></el-icon>
                      </el-button>
                      <el-button type="danger" size="small"
                        @click="deleteGoodsRow($index)"
                        :disabled="drawerState.data && drawerState.data.dealStatus === 4">
                        <el-icon><Delete /></el-icon>
                      </el-button>
                    </div>
                  </template>
                </el-table-column>
              </el-table>
            </div>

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
            <div class="action-buttons" v-if="hasOperationPermission">
              <el-button
                type="danger"
                @click="handleIncorrectSubmit"
                :loading="interveneState.incorrectLoading"
                :disabled="!isFormModified || (drawerState.data && drawerState.data.dealStatus === 4) || interveneState.isSubmitting"
                class="submit-btn incorrect-btn"
              >
                已修正
              </el-button>
              <el-button
                type="success"
                @click="handleCorrectSubmit"
                :loading="interveneState.correctLoading"
                :disabled="isFormModified || (drawerState.data && drawerState.data.dealStatus === 4) || interveneState.isSubmitting"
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
import { ArrowLeft, ArrowRight, RefreshRight, Warning, CirclePlus } from '@element-plus/icons-vue'
import { getDatasetDetailById, getDatasetById, labelAnnotate, labelReview, recognizeReview, recognizeAnnotate, getNext, getPre, reset } from '@/api/goods'
import ImageViewer from '@/components/imageViewer.vue'
import storGlobal from '@/stores/global'

interface GoodsItem {
  name: string
  count: string
  unitPrice: string
  price: string
  deleted: boolean
  isNew?: boolean
  uuid?: string
  recognizeResult: number
}

interface DatasetDetail {
  id: number
  datasetId: number
  imageUrl: string
  goodsAIForm: GoodsItem[]
  goodsManualForm: GoodsItem[] | null
  dealStatus: number
  annotator?: string
  reviewer?: string
  labelStatus?: number
  recognizeResult: number
}

/* ---------- 路由 & 基础数据 ---------- */
const router = useRouter()
const route = useRoute()
const globalStore = storGlobal()

// 权限检查
const hasResetPermission = computed(() => globalStore.checkPermission('MC_GOODS_RESET'))
const hasAnnotatePermission = computed(() => globalStore.checkPermission('MC_GOODS_ANNOTATE'))
const hasReviewPermission = computed(() => globalStore.checkPermission('MC_GOODS_REVIEW'))

// 操作权限检查（根据type参数判断）
const hasOperationPermission = computed(() => {
  const type = route.query.type as string
  if (type === 'review') {
    return hasReviewPermission.value
  } else {
    return hasAnnotatePermission.value
  }
})

// 根据 query 参数判断当前模式的权限
const currentModePermission = computed(() => {
  const type = Number(route.query.type)
  if (type === 2) {
    return hasReviewPermission.value  // 复核权限
  } else {
    return hasAnnotatePermission.value  // 标注权限
  }
})

// 核心状态管理
const drawerState = reactive({
  loading: false,
  data: null as DatasetDetail | null,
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
  detailId: '',
  recognizeResult: null as number | null,
  labelStatus: null as number | null,
  hasGoods: null as boolean | null,
})

const pageParams = reactive({
  datasetId: route.query.datasetId,
  detailId: route.query.detailId,
})

// 数据集信息状态
const datasetInfo = ref<any>(null)

// 导航控制
const canNavigate = ref(true)

/* ---------- 商品列表相关 ---------- */
const goodsList = ref<GoodsItem[]>([])
const originalGoodsList = ref<GoodsItem[]>([])
const goodsTableRef = ref<any>(null)

// 判断表单是否修改
const isFormModified = computed(() => {
  if (!drawerState.data) return false
  
  // 比较长度
  if (goodsList.value.length !== originalGoodsList.value.length) return true
  
  // 比较每个商品
  return goodsList.value.some((item, index) => {
    const original = originalGoodsList.value[index]
    if (!original) return true
    
    return item.name !== original.name ||
           item.count !== original.count ||
           item.unitPrice !== original.unitPrice ||
           item.price !== original.price
  })
})

/* ---------- 常量配置 ---------- */
const defaultImage =
  'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMTAwJSIgaGVpZ2h0PSIxMDAlIiBmaWxsPSIjZjVmNWY1Ii8+PHRleHQgeD0iNTAlIiB5PSI1MCUiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZmlsbD0iIzk5OTk5OSIgdGV4dC1hbmNob3I9Im1pZGRsZSIgZHk9Ii4zZW0iPuWbvueJh+WKoOi9veWklez0pTwvdGV4dD48L3N2Zz4='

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
  { label: '手写篡改', value: 3 },
  { label: '任意标签', value: 9 },
]

/* ---------- 计算属性 ---------- */
// 动态标题：根据数据源显示不同标题
const formTitle = computed(() => {
  if (drawerState.data?.goodsManualForm) {
    return '人工识别结果'
  } else {
    return 'AI识别结果'
  }
})

// 根据uuid获取AI识别结果
const getAIResultByUuid = computed(() => {
  return (uuid: string) => {
    if (!drawerState.data?.goodsAIForm) return null
    return drawerState.data.goodsAIForm.find((item: GoodsItem) => item.uuid === uuid)
  }
})

// 获取不一致的字段
const getDifferentFields = computed(() => {
  return (row: GoodsItem) => {
    const aiResult = getAIResultByUuid.value(row.uuid || '')
    if (!aiResult || row.recognizeResult !== 1) return []
    
    const differences = []
    if (row.name !== aiResult.name) differences.push('name')
    if (row.count !== aiResult.count) differences.push('count')
    if (row.unitPrice !== aiResult.unitPrice) differences.push('unitPrice')
    if (row.price !== aiResult.price) differences.push('price')
    
    return differences
  }
})

// 判断某一行是否有AI识别结果显示
const hasAIResultDisplay = computed(() => {
  return (row: GoodsItem) => {
    if (row.recognizeResult !== 1 || !row.uuid) return false
    
    const aiResult = getAIResultByUuid.value(row.uuid)
    if (!aiResult) return false
    
    const differentFields = getDifferentFields.value(row)
    return differentFields.length > 0
  }
})

/* ---------- 工具函数 ---------- */
// 过滤空商品（名称、数量、单价、金额都为空）
const filterEmptyGoods = (goodsList: GoodsItem[]): GoodsItem[] => {
  return goodsList.filter(item => {
    // 只有当名称、数量、单价、金额都为空时才过滤掉
    const isEmpty = !item.name?.trim() && !item.count?.trim() && !item.unitPrice?.trim() && !item.price?.trim()
    return !isEmpty
  })
}

// 初始化商品列表
const initGoodsList = (sourceGoods: GoodsItem[]) => {
  goodsList.value = sourceGoods.map(item => ({ ...item }))
  originalGoodsList.value = sourceGoods.map(item => ({ ...item }))
}

// 获取要显示的商品数据源
const getGoodsDataSource = computed(() => {
  if (!drawerState.data) return []
  
  // 如果人工识别结果为空，并且recognizeResult = 4，说明是无商品，返回空数组
  const hasManualGoods = drawerState.data.goodsManualForm && drawerState.data.goodsManualForm.length > 0
  
  if (!hasManualGoods && drawerState.data.recognizeResult === 4) {
    return []
  }
  
  // 如果人工识别结果为空，并且recognizeResult也为空，说明没识别过，展示AI识别结果
  if (!hasManualGoods && !drawerState.data.recognizeResult) {
    return drawerState.data.goodsAIForm || []
  }
  
  // 优先使用人工识别结果
  return drawerState.data.goodsManualForm || drawerState.data.goodsAIForm || []
})

// 添加商品行
const addGoodsRow = (index?: number) => {
  const newRow: GoodsItem = {
    name: '',
    count: '',
    unitPrice: '',
    price: '',
    deleted: false,
    recognizeResult: 3 // 新增商品标记为CREATED(3)
  }
  if (index !== undefined) {
    goodsList.value.splice(index + 1, 0, newRow)
  } else {
    goodsList.value.push(newRow)
  }
}

// 删除商品行
const deleteGoodsRow = (index: number) => {
  goodsList.value.splice(index, 1)
}

// 商品数据变化处理
const handleGoodsChange = () => {
  if (drawerState.data) {
    drawerState.data.goodsManualForm = [...goodsList.value]
  }
}

const handleImageLoad = (e: Event) => { 
  /* no-op */ 
}

// 获取图片地址
const getImageUrl = (): string => {
  if (!drawerState.data) return defaultImage
  return drawerState.data.imageUrl || defaultImage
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
    if (error !== 'cancel') {
      ElMessage.error(error.message || '重置失败，请重试')
    }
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

    // 过滤空商品后再提交
    const filteredGoods = filterEmptyGoods(goodsList.value)
    const submitData = {
      ...drawerState.data,
      dealStatus: drawerState.data.dealStatus,
      goodsManualForm: filteredGoods,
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

    // 过滤空商品后再提交
    const filteredGoods = filterEmptyGoods(goodsList.value)
    const submitData = {
      ...drawerState.data,
      dealStatus: drawerState.data.dealStatus,
      goodsManualForm: filteredGoods,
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

/* ---------- 导航功能 ---------- */
// 通过 detailId 加载详情并初始化商品列表
const loadDetailById = async (detailId: number) => {
  try {
    const res: any = await getDatasetDetailById(Number(detailId))
    const responseData = res.data || {}

    if (responseData) {
      drawerState.data = responseData
      interveneState.selectedLabel = responseData.labelStatus || null

      // 初始化商品列表
      const goodsSource = getGoodsDataSource.value
      initGoodsList(goodsSource)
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
      interveneState.selectedLabel = responseData.labelStatus || null
      
      // 初始化商品列表
      const goodsSource = getGoodsDataSource.value
      initGoodsList(goodsSource)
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
      interveneState.selectedLabel = responseData.labelStatus || null
      
      // 初始化商品列表
      const goodsSource = getGoodsDataSource.value
      initGoodsList(goodsSource)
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
    detailId: drawerState.data?.id,
    datasetId: Number(pageParams.datasetId),
    lastId: 0,
    prePageIndex: paginationState.currentPage > 1 ? paginationState.currentPage - 1 : 0,
    pageIndex: paginationState.currentPage,
    pageSize: paginationState.pageSize,
    ...(filterState.dealStatus !== null && { dealStatus: filterState.dealStatus }),
    ...(filterState.annotator && { annotator: filterState.annotator }),
    ...(filterState.reviewer && { reviewer: filterState.reviewer }),
    ...(filterState.recognizeResult !== null && { recognizeResult: filterState.recognizeResult }),
    ...(filterState.labelStatus !== null && { labelStatus: filterState.labelStatus }),
    ...(filterState.hasGoods !== null && { hasGoods: filterState.hasGoods }),
    ...(filterState.updateTimeRange && {
      startTime: filterState.updateTimeRange[0],
      endTime: filterState.updateTimeRange[1],
    }),
    ...(paginationState.sortDir !== undefined && { sortDir: paginationState.sortDir }),
  }
  return request
}

/* ---------- 页面初始化 ---------- */
onMounted(async () => {
  await fetchDatasetInfo()
  
  // 如果有detailId参数，加载指定数据
  if (pageParams.detailId) {
    await loadDetailById(Number(pageParams.detailId))
  }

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
  if (route.query.recognizeResult) {
    filterState.recognizeResult = Number(route.query.recognizeResult)
  }
  if (route.query.labelStatus) {
    filterState.labelStatus = Number(route.query.labelStatus)
  }
  if (route.query.hasGoods) {
    filterState.hasGoods = route.query.hasGoods === 'true'
  }
  if (route.query.startTime && route.query.endTime) {
    filterState.updateTimeRange = [String(route.query.startTime), String(route.query.endTime)]
  }
})
</script>

<style lang="scss" scoped>
.page-main {
  position: relative;
}

.reset-button-wrapper {
  position: absolute;
  top: 20px;
  left: 20px;
  z-index: 100;
}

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
  position: relative;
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
      height: auto;
      vertical-align: top; // 确保内容从顶部对齐
      padding: 8px;
    }
    
    :deep(.cell) {
      white-space: normal !important;
      word-break: break-all !important;
      overflow: visible !important;
      text-overflow: clip !important;
      display: block !important;
      line-height: 1.4 !important;
      padding: 0 !important;
    }
  }
}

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

// 导航按钮样式
.nav-btn {
  position: absolute;
  top: 50%;
  transform: translateY(-50%);
  z-index: 10;
  background: rgba(255, 255, 255, 0.9);
  border: 1px solid var(--el-border-color-light);
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);

  &:hover {
    background: rgba(255, 255, 255, 1);
    box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  }

  &:disabled {
    opacity: 0.5;
    cursor: not-allowed;
  }
}

.left-nav-btn {
  left: 20px;
}

.right-nav-btn {
  right: 20px;
}

// 识别结果标识样式
.recognize-indicator {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 20px;
  height: 20px;
  border-radius: 50%;
  background: rgba(255, 255, 255, 0.8);
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  
  &.recognize-error {
    background: rgba(245, 108, 108, 0.1);
  }
  
  &.recognize-created {
    background: rgba(103, 194, 58, 0.1);
  }
}

// AI识别结果弹窗样式
.ai-result-popover {
  padding: 8px 12px;
  font-size: 13px;
  color: var(--el-text-color-primary);
}

// 表格单元格容器样式 - 动态高度调整
.table-cell-container {
  display: flex;
  align-items: flex-start;
  gap: 8px;
  width: 100%;
  min-height: 40px; // 基础高度，没有AI结果时的最小高度
  
  // 当行有AI识别结果显示时，增加最小高度
  &.has-ai-result {
    min-height: 64px;
  }
  
  .input-wrapper {
    flex: 1;
    display: flex;
    flex-direction: column;
    gap: 4px;
    min-width: 0;
    
    // 确保输入框高度一致
    .el-input {
      height: 32px;
      
      .el-input__inner {
        height: 32px;
        line-height: 32px;
      }
    }
  }
}

// AI结果显示样式（参考收据文件的样式）
.ai-result-display {
  display: flex;
  align-items: center;
  gap: 6px;
  margin-top: 2px;
  font-size: 12px;
  line-height: 1.2;
  min-height: 14px; // 更紧凑的AI结果显示区域高度

  .ai-label {
    font-weight: 600;
    color: var(--el-color-primary);
    white-space: nowrap;
  }

  .ai-value {
    color: var(--el-text-color-regular);
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    flex: 1;
  }
}
</style>