<template>
  <div class="page-main">
    <div class="page-content">
      <!-- 主要内容区域 -->
      <div class="main-content" v-loading="loading" element-loading-text="正在加载数据...">
        <div class="content-wrapper">
          <!-- 左侧图片区域 (70%) -->
          <div class="image-section">
            <ImageViewer :image-url="datasetDetail?.imageUrl" alt="检测图片" no-image-text="暂无图片" @image-error="handleImageError" />
          </div>

          <!-- 右侧操作区域 (30%) -->
          <div class="operation-section">
            <!-- 识别结果区域 -->
            <div class="result-container">
              <!-- 预测分数 -->
              <div class="score-header">
                <div class="score-label">预测分数</div>
                <div class="score-value">{{ datasetDetail?.score || 0 }}</div>
              </div>
              
              <!-- 识别结果内容 -->
              <div class="result-content-wrapper">
                <div v-if="datasetDetail?.airesultDesc" class="result-text">
                  {{ datasetDetail.airesultDesc }}
                </div>
                <div v-else class="no-result">
                  <div class="no-result-icon">📄</div>
                  <div class="no-result-text">暂无识别结果</div>
                </div>
              </div>
            </div>

            <!-- 操作按钮区域 -->
            <div class="action-section">
              <el-button 
                type="danger" 
                size="large" 
                class="action-btn reject-btn" 
                @click="handleReject" 
                :loading="rejectLoading"
                :disabled="!datasetDetail || isSubmitting"
              >
                错误
              </el-button>
              <el-button 
                type="success" 
                size="large" 
                class="action-btn approve-btn" 
                @click="handleApprove" 
                :loading="approveLoading"
                :disabled="!datasetDetail || isSubmitting"
              >
                正确
              </el-button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter, onBeforeRouteLeave } from 'vue-router'
import { ElMessage } from 'element-plus'
import ImageViewer from '@/components/imageViewer.vue'
import { getDetectDatasetDetail, annotateDataset, reviewDataset, checkDataset, goBack } from '@/api/detect'

/* ---------- 路由 & 基础数据 ---------- */
const route = useRoute()
const router = useRouter()

// 核心状态管理
const loading = ref(false)
const rejectLoading = ref(false)
const approveLoading = ref(false)
const isSubmitting = ref(false)

// 标记：由代码触发的自动路由跳转（用于跳过路由守卫的 handleGoBack）
const isAutoNavigating = ref(false)

// 数据存储
const datasetDetail = ref<any>(null)

/* ---------- 路由参数 ---------- */
const datasetId = computed(() => {
  const id = route.query.datasetId
  return Array.isArray(id) ? id[0] : id
})
const type = ref(parseInt(route.query.type as string) || 0)

/* ---------- 工具函数 ---------- */
const getPageTitle = (): string => {
  const typeMap: Record<number, string> = {
    0: '标注',
    2: '复核',
    4: '重标',
  }
  return typeMap[type.value] || '详情'
}

const handleImageError = (event: Event) => {
  console.error('图片加载失败:', event)
  ElMessage.error('图片加载失败')
}

/* ---------- 接口请求函数 ---------- */
// 获取检测数据详情
const fetchDatasetDetail = async () => {
  if (!datasetId.value) {
    ElMessage.error('缺少必要参数')
    return
  }

  try {
    loading.value = true
    const res: any = await getDetectDatasetDetail({
      datasetId: datasetId.value,
      type: type.value,
    })

    const responseData = res.data
    if (responseData) {
      datasetDetail.value = responseData
    } else {
      ElMessage.success('当前数据集已标注完成')
      // 无数据时自动跳转，标记以跳过路由守卫的 handleGoBack
      isAutoNavigating.value = true
      router.replace({ name: 'datasetDetectList' })
    }
  } catch (e: any) {
    ElMessage.error(e.message || '获取详情失败')
  } finally {
    loading.value = false
  }
}

/* ---------- 操作处理函数 ---------- */
// 错误操作
const handleReject = async () => {
  if (!datasetDetail.value) return ElMessage.warning('请先加载数据')
  if (isSubmitting.value) return

  try {
    isSubmitting.value = true
    rejectLoading.value = true
    const requestData = { ...datasetDetail.value }

    // 根据type设置不同的字段为false
    switch (type.value) {
      case 0: // 标注页面
        requestData.firstResult = false
        break
      case 2: // 复核页面
        requestData.secondResult = false
        break
      case 4: // 重标页面
        requestData.thirdResult = false
        break
      default:
        throw new Error('无效的页面类型')
    }

    let res: any
    // 根据type参数调用不同的接口
    switch (type.value) {
      case 0: // 标注页面
        res = await annotateDataset(requestData)
        break
      case 2: // 复核页面
        res = await reviewDataset(requestData)
        break
      case 4: // 重标页面
        res = await checkDataset(requestData)
        break
      default:
        throw new Error('无效的页面类型')
    }

    const responseData = res.data || {}
    if (responseData) {
      ElMessage.success('错误提交成功')
      await fetchDatasetDetail() // 重新获取数据
    } else {
      throw new Error('错误提交失败')
    }
  } catch (e: any) {
    ElMessage.error(e.message || '操作失败')
  } finally {
    rejectLoading.value = false
    isSubmitting.value = false
  }
}

// 正确操作
const handleApprove = async () => {
  if (!datasetDetail.value) return ElMessage.warning('请先加载数据')
  if (isSubmitting.value) return

  try {
    isSubmitting.value = true
    approveLoading.value = true
    const requestData = { ...datasetDetail.value }

    // 根据type设置不同的字段为true
    switch (type.value) {
      case 0: // 标注页面
        requestData.firstResult = true
        break
      case 2: // 复核页面
        requestData.secondResult = true
        break
      case 4: // 重标页面
        requestData.thirdResult = true
        break
      default:
        throw new Error('无效的页面类型')
    }

    let res: any
    // 根据type参数调用不同的接口
    switch (type.value) {
      case 0: // 标注页面
        res = await annotateDataset(requestData)
        break
      case 2: // 复核页面
        res = await reviewDataset(requestData)
        break
      case 4: // 重标页面
        res = await checkDataset(requestData)
        break
      default:
        throw new Error('无效的页面类型')
    }

    const responseData = res.data || {}
    if (responseData) {
      ElMessage.success('正确提交成功')
      await fetchDatasetDetail() // 重新获取数据
    } else {
      throw new Error('正确提交失败')
    }
  } catch (e: any) {
    ElMessage.error(e.message || '操作失败')
  } finally {
    approveLoading.value = false
    isSubmitting.value = false
  }
}

/* ---------- 返回操作 ---------- */
const handleGoBack = async () => {
  await goBack(datasetDetail.value.id)
}

/* ---------- 路由守卫 ---------- */
// 在路由离开前调用handleGoBack
onBeforeRouteLeave(async (to, from, next) => {
  // 如果是由代码触发的无数据自动跳转，则直接放行
  if (isAutoNavigating.value) {
    return next()
  }
  if (datasetDetail.value?.id) {
    await handleGoBack()
  }
  next()
})

/* ---------- 页面初始化 ---------- */
onMounted(async () => {
  await fetchDatasetDetail()
})
</script>

<style lang="scss" scoped>
// 基础布局样式
.page-main {
  padding: 16px;
  background: #f5f7fa;
  min-height: calc(100vh - 120px);
  display: flex;
  flex-direction: column;
}

.page-content {
  width: 100%;
  flex: 1;
  display: flex;
  flex-direction: column;
  min-height: calc(100vh - 120px);
}

// 主要内容区域
.main-content {
  flex: 1;
  background: #ffffff;
  border-radius: 8px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);
  overflow: hidden;

  .content-wrapper {
    display: flex;
    height: calc(100vh - 152px);
    min-height: calc(100vh - 152px);
    gap: 16px;
    padding: 16px;
  }
}

// 左侧图片区域样式 (70%)
.image-section {
  flex: 0 0 70%;
  display: flex;
  flex-direction: column;
  background: #ffffff;
  border-radius: 8px;
  border: 1px solid #e8eaed;
  overflow: hidden;
}

// 右侧操作区域样式 (30%)
.operation-section {
  flex: 0 0 30%;
  display: flex;
  flex-direction: column;
  gap: 16px;
  padding-left: 8px;
}

// 识别结果容器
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

// 预测分数标题
.score-header {
  padding: 16px 20px;
  background: #f8f9fa;
  border-bottom: 1px solid #e8eaed;
  display: flex;
  align-items: center;
  justify-content: space-between;

  .score-label {
    font-size: 14px;
    color: #606266;
    font-weight: 500;
  }

  .score-value {
    font-size: 20px;
    color: #303133;
    font-weight: 600;
    font-family: 'SF Mono', 'Monaco', 'Courier New', monospace;
  }
}

// 识别结果内容区域
.result-content-wrapper {
  flex: 1;
  padding: 20px;
  display: flex;
  flex-direction: column;
  min-height: 0;
  overflow-y: auto;
}

// 识别结果文本
.result-text {
  flex: 1;
  font-size: 36px;
  color: #303133;
  line-height: 1.8;
  padding: 24px;
  background: #ffffff;
  word-break: break-word;
  font-weight: 500;
  display: flex;
  align-items: center;
  justify-content: center;
  text-align: center;
  min-height: 200px;
}

// 操作按钮区域
.action-section {
  flex-shrink: 0;
  display: flex;
  flex-direction: row;
  gap: 12px;
  padding-top: 8px;

  .action-btn {
    flex: 1;
    height: 48px;
    font-size: 16px;
    font-weight: 500;
    border-radius: 8px;
    transition: all 0.2s ease;

    &.reject-btn {
      background-color: #f56c6c;
      border-color: #f56c6c;
      color: #ffffff;

      &:hover:not(:disabled) {
        background-color: #f78989;
        border-color: #f78989;
      }
    }

    &.approve-btn {
      background-color: #67c23a;
      border-color: #67c23a;
      color: #ffffff;

      &:hover:not(:disabled) {
        background-color: #85ce61;
        border-color: #85ce61;
      }
    }
  }
}
</style>
