<template>
  <div class="page-main">
    <!-- 重置按钮  -->
    <div class="reset-button-wrapper" v-if="hasResetPermission">
      <el-button type="warning" size="small" @click="handleReset" :loading="interveneState.resetLoading" :icon="RefreshRight" plain class="reset-btn" :disabled="interveneState.isSubmitting">
        重置
      </el-button>
    </div>
    <div class="page-content">
      <div class="annotate-container">
        <div class="image-section">
          <!-- 左导航按钮 -->
          <el-button type="default" @click="handleNavigatePrev" :icon="ArrowLeft" :disabled="!canNavigate" class="nav-btn left-nav-btn" circle></el-button>
          <ImageViewer :image-url="getImageUrl()" alt="检测图片" no-image-text="暂无图片"
            :show-controls="true" @image-error="handleImageError" @image-load="handleImageLoad" />
          <!-- 右导航按钮 -->
          <el-button type="default" @click="handleNavigateNext" :icon="ArrowRight" :disabled="!canNavigate" class="nav-btn right-nav-btn" circle></el-button>
        </div>

        <div class="content-section">
          <!-- 识别结果区域 -->
          <div class="result-container">
            <div class="score-header">
              <div class="score-row">
                <div class="score-label">预测分数</div>
                <div class="score-value">
                  {{
                    drawerState.data?.score !== undefined && drawerState.data?.score !== null
                      ? Number(drawerState.data.score).toFixed(2)
                      : '0.00'
                  }}
                </div>
              </div>
              <div class="score-row">
                <div class="score-label">数据ID</div>
                <div class="score-value">
                  {{
                    drawerState.data?.id !== undefined && drawerState.data?.id !== null
                      ? Number(drawerState.data.id)
                      : '未知ID'
                  }}
                </div>
              </div>
              <div class="score-row">
                <div class="score-label">人工识别结果</div>
                <div class="score-value">
                  {{
                    drawerState.data?.finalResult === true ? '正确' : drawerState.data?.finalResult === false ? '错误' : '无'
                  }}
                </div>
              </div>
            </div>
            
            <!-- 识别结果内容 -->
            <div class="result-content-wrapper">
              <div v-if="drawerState.data?.airesultDesc" class="result-text">
                {{ drawerState.data.airesultDesc }}
              </div>
              <div v-else class="no-result">
                <div class="no-result-icon">📄</div>
                <div class="no-result-text">暂无识别结果</div>
              </div>
            </div>
          </div>

          <!-- 操作按钮 -->
          <div class="action-buttons" v-if="currentModePermission">
            <el-button type="danger" @click="handleIncorrectSubmit" :loading="interveneState.incorrectLoading" class="submit-btn incorrect-btn" :disabled="interveneState.isSubmitting">
              错误
            </el-button>
            <el-button type="success" @click="handleCorrectSubmit" :loading="interveneState.correctLoading" class="submit-btn correct-btn" :disabled="interveneState.isSubmitting">
              正确
            </el-button>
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
import { getDetectDatasetDetail, annotateDataset, reviewDataset, checkDataset, getNext, getPre, reset, getDetailById } from '@/api/detect'
import ImageViewer from '@/components/imageViewer.vue'
import storGlobal from '@/stores/global'

/* ---------- 路由 & 基础数据 ---------- */
const route = useRoute()
const globalStore = storGlobal()

// 权限检查
const hasResetPermission = computed(() => globalStore.checkPermission('MC_DETECT_RESET'))
const hasAnnotatePermission = computed(() => globalStore.checkPermission('MC_DETECT_ANNOTATE'))
const hasReviewPermission = computed(() => globalStore.checkPermission('MC_DETECT_REVIEW'))
const hasCheckPermission = computed(() => globalStore.checkPermission('MC_DETECT_CHECK'))

// 根据 query 参数判断当前模式的权限
const currentModePermission = computed(() => {
  const type = Number(route.query.type)
  if (type === 2) {
    return hasCheckPermission.value  // 重标模式
  } else if (type === 1) {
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
  correctLoading: false,
  incorrectLoading: false,
  resetLoading: false,
  isSubmitting: false,
})

const filterState = reactive({
  dealStatus: undefined as number | undefined,
  annotator: '',
  reviewer: '',
  checker: '',
  finalResult: undefined as boolean | undefined,
  startTime: undefined as string | undefined,
  endTime: undefined as string | undefined,
})

const pageParams = reactive({
  datasetId: route.query.datasetId,
  detailId: route.query.detailId,
  pageIndex: route.query.pageIndex ? Number(route.query.pageIndex) : 1,
  pageSize: route.query.pageSize ? Number(route.query.pageSize) : 50,
  sortDir: route.query.sortDir ? Number(route.query.sortDir) : undefined,
})

// 导航控制
const canNavigate = ref(true)

/* ---------- 常量配置 ---------- */
const defaultImage =
  'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMTAwJSIgaGVpZ2h0PSIxMDAlIiBmaWxsPSIjZjVmNWY1Ii8+PHRleHQgeD0iNTAlIiB5PSI1MCUiIGZvbnQtZmFtaWx5PSJBcmlhbCIgZm9udC1zaXplPSIxNCIgZmlsbD0iIzk5OTk5OSIgdGV4dC1hbmNob3I9Im1pZGRsZSIgZHk9Ii4zZW0iPuWbvueJh+WKoOi9veWklez0pTwvdGV4dD48L3N2Zz4='

/* ---------- 工具函数 ---------- */

// 获取图片URL
const getImageUrl = (): string => {
  if (!drawerState.data) return defaultImage
  if (drawerState.data.imageUrl) return drawerState.data.imageUrl
  return defaultImage
}

// 处理图片加载错误
const handleImageError = (event: Event) => {
  console.warn('图片加载失败:', event)
  // 不显示错误消息，因为图片可能确实不存在或加载中
}

// 处理图片加载成功
const handleImageLoad = () => {
  console.log('图片加载成功')
}

/* ---------- 数据刷新函数 ---------- */

// 刷新当前数据
const refreshCurrentData = async () => {
  if (!drawerState.data?.id) return
  
  drawerState.loading = true
  try {
    const res: any = await getDetailById(Number(drawerState.data.id))
    if (res.data) {
      drawerState.data = res.data
    } else {
      ElMessage.error('刷新数据失败')
    }
  } catch (error) {
    console.error('刷新数据失败:', error)
    ElMessage.error('刷新数据失败，请重试')
  } finally {
    drawerState.loading = false
  }
}

/* ---------- 导航函数 ---------- */
// 构建导航请求参数
const buildNavigateRequest = () => {
  const request: any = {
    detailId: drawerState.data?.id,
    datasetId: Number(pageParams.datasetId),
    lastId: 0,
    prePageIndex: pageParams.pageIndex > 1 ? pageParams.pageIndex - 1 : 0,
    pageIndex: pageParams.pageIndex,
    pageSize: pageParams.pageSize,
    ...(filterState.dealStatus !== undefined && { dealStatus: filterState.dealStatus }),
    ...(filterState.annotator && { annotator: filterState.annotator }),
    ...(filterState.reviewer && { reviewer: filterState.reviewer }),
    ...(filterState.checker && { checker: filterState.checker }),
    ...(filterState.finalResult !== undefined && { finalResult: filterState.finalResult }),
    ...(filterState.startTime && { startTime: filterState.startTime }),
    ...(filterState.endTime && { endTime: filterState.endTime }),
  }
  return request
}

// 上一条导航
const handleNavigatePrev = async () => {
  if (!drawerState.data || drawerState.loading) return
  
  drawerState.loading = true
  try {
    const request = buildNavigateRequest()
    const res: any = await getPre(request)
    const responseData = res.data || {}
    console.log(responseData)
    
    if (Object.keys(responseData).length > 0) {
      drawerState.data = responseData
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

// 下一条导航
const handleNavigateNext = async () => {
  if (!drawerState.data || drawerState.loading) return
  
  drawerState.loading = true
  try {
    const request = buildNavigateRequest()
    const res: any = await getNext(request)
    const responseData = res.data || {}
    
    if (Object.keys(responseData).length > 0) {
      drawerState.data = responseData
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

/* ---------- 提交操作 ---------- */

// 错误提交
const handleIncorrectSubmit = async () => {
  if (!drawerState.data) return
  if (interveneState.isSubmitting) return

  interveneState.isSubmitting = true
  interveneState.incorrectLoading = true
  try {
    const requestData = { ...drawerState.data }
    let response: any

    // 根据annotator和reviewer状态决定调用哪个接口
    if (!requestData.annotator) {
      // 如果annotator为空，调用标注接口
      requestData.firstResult = false
      response = await annotateDataset(requestData)
    } else if (!requestData.reviewer || requestData.dealStatus === 3) {
      // 如果reviewer为空，调用复核接口
      requestData.secondResult = false
      response = await reviewDataset(requestData)
    } else {
      // 否则调用重标接口
      requestData.thirdResult = false
      response = await checkDataset(requestData)
    }

    if (response) {
      ElMessage.success('错误提交成功')
      // 提交成功后刷新当前数据
      await refreshCurrentData()
    }
  } catch (error) {
    console.error('错误提交失败:', error)
    ElMessage.error('操作失败，请重试')
  } finally {
    interveneState.incorrectLoading = false
    interveneState.isSubmitting = false
  }
}

// 正确提交
const handleCorrectSubmit = async () => {
  if (!drawerState.data) return
  if (interveneState.isSubmitting) return

  interveneState.isSubmitting = true
  interveneState.correctLoading = true
  try {
    const requestData = { ...drawerState.data }
    let response: any

    // 根据annotator和reviewer状态决定调用哪个接口
    if (!requestData.annotator) {
      // 如果annotator为空，调用标注接口
      requestData.firstResult = true
      response = await annotateDataset(requestData)
    } else if (!requestData.reviewer || requestData.dealStatus === 3) {
      // 如果reviewer为空，调用复核接口
      requestData.secondResult = true
      response = await reviewDataset(requestData)
    } else {
      // 否则调用重标接口
      requestData.thirdResult = true
      response = await checkDataset(requestData)
    }

    if (response) {
      ElMessage.success('正确提交成功')
      // 提交成功后刷新当前数据
      await refreshCurrentData()
    }
  } catch (error) {
    console.error('正确提交失败:', error)
    ElMessage.error('操作失败，请重试')
  } finally {
    interveneState.correctLoading = false
    interveneState.isSubmitting = false
  }
}

// 重置
const handleReset = async () => {
  if (!drawerState.data) return ElMessage.warning('请先加载数据')
  if (interveneState.isSubmitting) return

  try {
    interveneState.isSubmitting = true
    await ElMessageBox.confirm(
      '确认重置该条数据吗？重置后数据将恢复到初始状态。<br><span style="color: red;">只有【标注】错误的数据需要重置，【复核】或【重标】错误的数据请直接在本页面修改</span>',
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
    } else {
      throw new Error('重置失败')
    }
  } catch (error: any) {
    if (error.message && error.message !== 'cancel') {
      ElMessage.error(error.message || '重置失败，请重试')
    }
  } finally {
    interveneState.resetLoading = false
    interveneState.isSubmitting = false
  }
}

/* ---------- 页面初始化 ---------- */
onMounted(async () => {
  if (!pageParams.datasetId || !pageParams.detailId) {
    ElMessage.error('缺少必要参数')
    return
  }

  // 从查询参数中读取筛选条件
  if (route.query.dealStatus) {
    filterState.dealStatus = Number(route.query.dealStatus)
  }
  if (route.query.annotator) {
    filterState.annotator = String(route.query.annotator)
  }
  if (route.query.reviewer) {
    filterState.reviewer = String(route.query.reviewer)
  }
  if (route.query.checker) {
    filterState.checker = String(route.query.checker)
  }
  if (route.query.finalResult) {
    filterState.finalResult = route.query.finalResult === 'true'
  }
  
  // 从查询参数中读取时间范围
  if (route.query.startTime && route.query.endTime) {
    // 这里可以根据需要处理时间范围，暂时存储在filterState中
    filterState.startTime = String(route.query.startTime)
    filterState.endTime = String(route.query.endTime)
  }

  // 第一次渲染页面时使用URL中的detailId调用getDetailById接口获取初始数据
  drawerState.loading = true
  try {
    const res: any = await getDetailById(Number(pageParams.detailId))

    if (res.data) {
      drawerState.data = res.data
    } else {
      ElMessage.error('获取数据失败')
    }
  } catch (error) {
    console.error('获取详情失败:', error)
    ElMessage.error('获取详情失败，请重试')
  } finally {
    drawerState.loading = false
  }
})
</script>

<style lang="scss" scoped>
//重置按钮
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

//导航按钮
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

.annotate-container {
  display: flex;
  gap: 20px;
  padding: 20px;
  overflow: hidden;
  height: calc(100vh - 120px);
}

.image-section {
  flex: 0 0 60%;
  min-width: 400px;
  border-radius: 16px;
  overflow: hidden;
  background: var(--el-bg-color-page);
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.04);
  position: relative;
}

.content-section {
  flex: 0 0 35%;
  display: flex;
  flex-direction: column;
  gap: 12px;
  overflow: hidden;
}

.result-container {
  flex: 1;
  display: flex;
  flex-direction: column;
  background: #ffffff;
  border-radius: 8px;
  border: 1px solid #e8eaed;
  overflow: hidden;
  min-height: 0;
}

.score-header {
  padding: 16px 20px;
  background: #f8f9fa;
  border-bottom: 1px solid #e8eaed;
  display: flex;
  flex-direction: column;
  gap: 12px;

  .score-row {
    display: flex;
    align-items: center;
    justify-content: space-between;

    .score-label {
      font-size: 14px;
      color: #606266;
      font-weight: 500;
    }

    .score-value {
      font-size: 18px;
      color: #303133;
      font-weight: 600;
    }
  }
}

.result-content-wrapper {
  flex: 1;
  padding: 20px;
  display: flex;
  flex-direction: column;
  min-height: 0;
  overflow-y: auto;
}

.result-text {
  flex: 1;
  font-size: 36px;
  color: #303133;
  line-height: 1.8;
  word-break: break-word;
  display: flex;
  align-items: center;
  justify-content: center;
  text-align: center;
  min-height: 100px;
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
