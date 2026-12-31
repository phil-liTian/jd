<template>
  <div class="page-main">
    <div class="page-content">
      <pageTitle />
      <div class="pageManage">
        <!-- 操作栏 -->
        <div class="action-bar">
          <div class="left-actions">
            <span class="section-title">数据概览</span>
          </div>
          <div class="right-actions">
            <el-button type="primary" @click="handleExport" :loading="loading">
              <el-icon><Download /></el-icon>
              导出分析报告
            </el-button>
            <el-button type="primary" @click="handleRefresh" :loading="loading">
              <el-icon><Refresh /></el-icon>
              刷新分析数据
            </el-button>
          </div>
        </div>

        <!-- 统计概览区域 -->
        <div class="stats-overview">
          <el-row :gutter="24">
            <!-- 总数据量 -->
            <el-col :span="6">
              <div class="stat-card card-total">
                <div class="stat-content">
                  <div class="stat-label">总数据量</div>
                  <div class="stat-value">{{ statistics.totalCount }}</div>
                  <div class="sub-text">&nbsp;</div>
                </div>
                <div class="stat-icon-wrapper">
                  <el-icon><Document /></el-icon>
                </div>
              </div>
            </el-col>
            <!-- 识别正确 -->
            <el-col :span="6">
              <div class="stat-card card-success">
                <div class="stat-content">
                  <div class="stat-label">识别正确</div>
                  <div class="stat-value">{{ statistics.aiCorrectCount }}</div>
                  <div class="stat-rate">
                    占比 {{ statistics.aiCorrectRate }}%
                  </div>
                </div>
                <div class="stat-icon-wrapper">
                  <el-icon><CircleCheck /></el-icon>
                </div>
              </div>
            </el-col>
            <!-- 识别错误 -->
            <el-col :span="6">
              <div class="stat-card card-error">
                <div class="stat-content">
                  <div class="stat-label">识别错误</div>
                  <div class="stat-value">{{ statistics.errorCount }}</div>
                  <div class="stat-rate">
                    占比 {{ statistics.aiErrorRate }}%
                  </div>
                </div>
                <div class="stat-icon-wrapper">
                  <el-icon><Warning /></el-icon>
                </div>
              </div>
            </el-col>
            <!-- 标签 -->
            <el-col :span="6">
              <div class="stat-card card-info">
                <div class="stat-content">
                  <div class="stat-label">标签</div>
                  <div class="stat-value">{{ statistics.labelCount }}</div>
                  <div class="stat-rate">
                    占比 {{ statistics.labelRate }}%
                  </div>
                </div>
                <div class="stat-icon-wrapper">
                  <el-icon><DataLine /></el-icon>
                </div>
              </div>
            </el-col>
          </el-row>
        </div>

        <el-row :gutter="24" class="analysis-sections">
          <!-- 错误分析区域 -->
          <el-col :span="12">
            <div class="analysis-section">
              <div class="section-header error-header">
                <div class="header-left">
                  <span class="title">错误分析</span>
                </div>
              </div>
              
              <div class="data-list-container" v-if="errorAnalysisData.length > 0">
                <div 
                  v-for="(item, index) in errorAnalysisData" 
                  :key="item.attributeKey" 
                  class="data-list-item"
                  @click="viewIntervene(item)"
                >
                  <div class="item-index" :class="{
                    'top-1': index === 0,
                    'top-2': index === 1,
                    'top-3': index === 2
                  }">{{ index + 1 }}</div>
                  <div class="item-content">
                    <div class="content-header">
                      <span class="item-name">{{ item.attribute }}</span>
                      <div class="item-stats">
                        <span class="stat-count">{{ item.errorCount }} <span class="unit">张</span></span>
                        <span class="stat-rate error">{{ item.errorRate }}%</span>
                      </div>
                    </div>
                    <div class="progress-wrapper">
                      <el-progress
                        :percentage="item.errorRate > 100 ? 100 : item.errorRate"
                        :show-text="false"
                        :stroke-width="8"
                        color="#409EFF"
                      />
                    </div>
                  </div>
                  <div class="item-action">
                    <el-button type="primary" link>查看 <el-icon class="el-icon--right"><ArrowRight /></el-icon></el-button>
                  </div>
                </div>
              </div>
              <div v-else class="empty-block">
                <el-empty description="暂无错误数据" :image-size="100" />
              </div>
            </div>
          </el-col>

          <!-- 标签分析区域 -->
          <el-col :span="12">
            <div class="analysis-section">
              <div class="section-header label-header">
                <div class="header-left">
                  <span class="title">标签分析</span>
                </div>
              </div>

              <div class="data-list-container" v-if="labelAnalysisData.length > 0">
                <div 
                  v-for="(item, index) in labelAnalysisData" 
                  :key="item.labelValue" 
                  class="data-list-item"
                  @click="viewLabelIntervene(item)"
                >
                  <div class="item-index" :class="{
                    'top-1': index === 0,
                    'top-2': index === 1,
                    'top-3': index === 2
                  }">{{ index + 1 }}</div>
                  <div class="item-content">
                    <div class="content-header">
                      <span class="item-name">{{ item.label }}</span>
                      <div class="item-stats">
                        <span class="stat-count">{{ item.count }} <span class="unit">张</span></span>
                        <span class="stat-rate info">{{ item.rate }}%</span>
                      </div>
                    </div>
                    <div class="progress-wrapper">
                      <el-progress 
                        :percentage="item.rate > 100 ? 100 : item.rate" 
                        :show-text="false" 
                        :stroke-width="8" 
                        color="#409EFF"
                      />
                    </div>
                  </div>
                  <div class="item-action">
                    <el-button type="primary" link>查看 <el-icon class="el-icon--right"><ArrowRight /></el-icon></el-button>
                  </div>
                </div>
              </div>
              <div v-else class="empty-block">
                <el-empty description="暂无标签数据" :image-size="100" />
              </div>
            </div>
          </el-col>
        </el-row>

        <!-- 可视化分析区域 -->
        <div class="section-divider">
          <span class="divider-text">可视化分析</span>
        </div>
        <el-row :gutter="20" class="charts-row">
          <el-col :span="12">
            <el-card shadow="hover" class="chart-card">
              <template #header>
                <div class="card-header">
                  <span><el-icon><PieChart /></el-icon> 错误分析</span>
                  <el-radio-group v-model="errorChartType" size="small" @change="renderErrorChart">
                    <el-radio-button label="bar">柱状图</el-radio-button>
                    <el-radio-button label="pie">饼图</el-radio-button>
                  </el-radio-group>
                </div>
              </template>
              <div ref="errorChartRef" class="chart-container-medium"></div>
            </el-card>
          </el-col>
          <el-col :span="12">
            <el-card shadow="hover" class="chart-card">
              <template #header>
                <div class="card-header">
                  <span><el-icon><TrendCharts /></el-icon> 标签分析</span>
                  <el-radio-group v-model="labelChartType" size="small" @change="renderLabelChart">
                    <el-radio-button label="bar">柱状图</el-radio-button>
                    <el-radio-button label="pie">饼图</el-radio-button>
                  </el-radio-group>
                </div>
              </template>
              <div ref="labelChartRef" class="chart-container-medium"></div>
            </el-card>
          </el-col>
        </el-row>

      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed, nextTick } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Refresh, Document, Warning, CircleCheck, DataLine, PieChart, TrendCharts, ArrowRight, Download } from '@element-plus/icons-vue'
import * as echarts from 'echarts'
import { getAnalysis, analysisDataset } from '@/api/receipt'
import PageTitle from '@/components/pageTitle.vue'

const route = useRoute()
const router = useRouter()

// 数据集ID
const datasetId = computed(() => Number(route.query.datasetId))

// 加载状态
const loading = ref(false)

// 图表类型控制
const errorChartType = ref('bar')
const labelChartType = ref('bar')

// 统计数据
const statistics = reactive({
  totalCount: 0,
  aiCorrectCount: 0,
  aiCorrectRate: 0,
  errorCount: 0,
  aiErrorRate: 0,
  labelCount: 0,
  labelRate: 0,
})

// 标签映射配置
const LABEL_MAPPING = {
  1: '模糊',
  2: '遮挡',
  3: '手写篡改',
  4: '翻拍',
  5: '拼接',
  6: '假票',
  7: '有异议',
  8: '重复样本',
  9: '任意标签',
  10: '无票据'
} as const

// 属性映射配置
const ATTRIBUTE_MAPPING = {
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
} as const

// 属性识别结果映射配置
const RECOGNITION_RESULT_MAPPING = {
  mallName: 9,
  shopName: 10,
  tradeNo: 11,
  paymentType: 12,
  dueAmount: 13,
  actualPayAmount: 14,
  tradeDate: 15,
  tradeTime: 16,
  invoiceValue: 19,
  printDate: 20,
  printTime: 21,
} as const

// 图表引用
const errorChartRef = ref<HTMLElement>()
const labelChartRef = ref<HTMLElement>()

// 后端返回的分析数据
const analysisData = ref<any>(null)

// 错误分析表格数据
const errorAnalysisData = ref<any[]>([])

// 标签分析表格数据
const labelAnalysisData = ref<any[]>([])

// 获取分析数据
const fetchAnalysisData = async () => {
  try {
    const res: any = await getAnalysis(datasetId.value)
    if (res.data) {
      analysisData.value = res.data
      updateStatistics()
      generateErrorAnalysisTable()
      generateLabelAnalysisTable()
      renderCharts()
    }
  } catch (error) {
    console.error('获取分析数据失败:', error)
    ElMessage.error('获取分析数据失败，请重试')
  }
}

// 更新统计数据
const updateStatistics = () => {
  if (!analysisData.value) return
  
  statistics.totalCount = analysisData.value.totalCount || 0
  statistics.errorCount = analysisData.value.incorrectCount || 0
  
  // 计算标签数量总和
  let labelTotalCount = 0
  if (analysisData.value.labelCountMap) {
    labelTotalCount = Object.values(analysisData.value.labelCountMap).reduce((sum: number, count: any) => sum + Number(count), 0)
  }
  
  // 设置标签数
  statistics.labelCount = labelTotalCount
  
  // 计算标签率，保留两位小数
  if (statistics.totalCount > 0) {
    statistics.labelRate = Number(((statistics.labelCount / statistics.totalCount) * 100).toFixed(2))
  } else {
    statistics.labelRate = 0
  }
  
  // 计算正确数：总数据量 - 错误数 - 标签数量
  statistics.aiCorrectCount = statistics.totalCount - statistics.errorCount - labelTotalCount
  
  // 确保正确数不为负数
  if (statistics.aiCorrectCount < 0) {
    statistics.aiCorrectCount = 0
  }
  
  // 计算正确率，保留两位小数
  if (statistics.totalCount > 0) {
    statistics.aiCorrectRate = Number(((statistics.aiCorrectCount / statistics.totalCount) * 100).toFixed(2))
  } else {
    statistics.aiCorrectRate = 0
  }
  
  // 计算错误率，保留两位小数
  if (statistics.totalCount > 0) {
    statistics.aiErrorRate = Number(((statistics.errorCount / statistics.totalCount) * 100).toFixed(2))
  } else {
    statistics.aiErrorRate = 0
  }
}

// 生成错误分析表格数据
const generateErrorAnalysisTable = () => {
  if (!analysisData.value || !analysisData.value.attributeCountMap) {
    errorAnalysisData.value = []
    return
  }

  const attributeCountMap = analysisData.value.attributeCountMap
  const totalCount = statistics.totalCount

  errorAnalysisData.value = Object.entries(attributeCountMap)
    .map(([key, count]: [string, any]) => {
      const errorRate = totalCount > 0 ? Number(((count / totalCount) * 100).toFixed(2)) : 0
      // 将英文属性名翻译成中文
      const chineseAttributeName = getAttributeName(key)
      return {
        attribute: chineseAttributeName,
        errorCount: count,
        errorRate: errorRate,
        attributeKey: key
      }
    })
    .sort((a, b) => b.errorCount - a.errorCount) // 按错误数量降序排序
}

// 生成标签分析表格数据
const generateLabelAnalysisTable = () => {
  if (!analysisData.value || !analysisData.value.labelCountMap) {
    labelAnalysisData.value = []
    return
  }

  const labelCountMap = analysisData.value.labelCountMap
  const totalCount = statistics.totalCount

  labelAnalysisData.value = Object.entries(labelCountMap)
    .map(([labelValue, count]: [string, any]) => {
      const labelName = LABEL_MAPPING[Number(labelValue) as keyof typeof LABEL_MAPPING] || `标签${labelValue}`
      const rate = totalCount > 0 ? Number(((count / totalCount) * 100).toFixed(2)) : 0
      return {
        label: labelName,
        count: count,
        rate: rate,
        labelValue: Number(labelValue)
      }
    })
    .filter(item => item.count > 0) // 只显示数量大于0的标签
    .sort((a, b) => b.count - a.count) // 按标签数量降序排序
}

// 渲染图表
const renderCharts = () => {
  nextTick(() => {
    renderErrorChart()
    renderLabelChart()
  })
}

// 渲染错误分析图表
const renderErrorChart = () => {
  if (!errorChartRef.value) return
  
  const chart = echarts.getInstanceByDom(errorChartRef.value) || echarts.init(errorChartRef.value)
  const isPie = errorChartType.value === 'pie'
  
  const option = {
    tooltip: {
      trigger: isPie ? 'item' : 'axis',
      formatter: isPie ? '{b}: {c} ({d}%)' : undefined,
      axisPointer: { type: 'shadow' }
    },
    toolbox: {
      feature: {
        saveAsImage: { title: '保存图片' },
      }
    },
    legend: isPie ? { bottom: 0, left: 'center' } : undefined,
    grid: isPie ? undefined : {
      left: '3%',
      right: '4%',
      bottom: '3%',
      top: '10%',
      containLabel: true
    },
    xAxis: isPie ? undefined : {
      type: 'category',
      data: errorAnalysisData.value.map(item => item.attribute),
      axisLabel: { interval: 0, rotate: 30 }
    },
    yAxis: isPie ? undefined : { type: 'value', name: '数量' },
    series: [
      {
        name: '错误数量',
        type: isPie ? 'pie' : 'bar',
        radius: isPie ? ['40%', '70%'] : undefined,
        data: errorAnalysisData.value.map((item) => ({
          value: item.errorCount,
          name: item.attribute,
          itemStyle: { color: isPie ? undefined : '#F56C6C' }
        })),
        barWidth: '60%',
        label: {
          show: true,
          position: isPie ? 'outside' : 'top',
          formatter: isPie ? '{b}: {d}%' : '{c}'
        }
      }
    ]
  }
  
  chart.clear() // 清除旧配置，确保类型切换顺畅
  chart.setOption(option)
  window.addEventListener('resize', () => chart.resize())
}

// 渲染标签分析图表
const renderLabelChart = () => {
  if (!labelChartRef.value) return
  
  const chart = echarts.getInstanceByDom(labelChartRef.value) || echarts.init(labelChartRef.value)
  const isPie = labelChartType.value === 'pie'
  
  const option = {
    tooltip: {
      trigger: isPie ? 'item' : 'axis',
      formatter: isPie ? '{b}: {c} ({d}%)' : undefined,
      axisPointer: { type: 'shadow' }
    },
    toolbox: {
      feature: {
        saveAsImage: { title: '保存图片' },
      }
    },
    legend: isPie ? { bottom: 0, left: 'center' } : undefined,
    grid: isPie ? undefined : {
      left: '3%',
      right: '4%',
      bottom: '3%',
      top: '10%',
      containLabel: true
    },
    xAxis: isPie ? undefined : {
      type: 'category',
      data: labelAnalysisData.value.map(item => item.label),
      axisLabel: { interval: 0, rotate: 30 }
    },
    yAxis: isPie ? undefined : { type: 'value', name: '标签数量' },
    series: [
      {
        name: '标签数量',
        type: isPie ? 'pie' : 'bar',
        radius: isPie ? ['40%', '70%'] : undefined,
        data: labelAnalysisData.value.map((item) => ({
          value: item.count,
          name: item.label,
          itemStyle: { color: isPie ? undefined : '#409EFF' }
        })),
        barWidth: '60%',
        label: {
          show: true,
          position: isPie ? 'outside' : 'top',
          formatter: isPie ? '{b}: {d}%' : '{c}'
        }
      }
    ]
  }
  chart.clear() // 清除旧配置，确保类型切换顺畅
  chart.setOption(option)
  window.addEventListener('resize', () => chart.resize())
}

// 获取属性名称
const getAttributeName = (attr: string): string => {
  return ATTRIBUTE_MAPPING[attr as keyof typeof ATTRIBUTE_MAPPING] || attr
}

const getRecognitionResultByAttribute = (attr: string): number => {
  return RECOGNITION_RESULT_MAPPING[attr as keyof typeof RECOGNITION_RESULT_MAPPING] || 0
}

// 处理刷新按钮点击
const handleRefresh = async () => {
  loading.value = true
  try {
    // 先触发全量分析
    const analysisRes: any = await analysisDataset(datasetId.value)
    if (analysisRes.data) {
      ElMessage.success('分析任务已提交，正在处理中...')
      // 等待一段时间后重新获取分析数据
      setTimeout(() => {
        fetchAnalysisData()
      }, 2000)
    }
  } catch (error) {
    console.error('全量分析失败:', error)
    ElMessage.error('全量分析失败，请重试')
  } finally {
    loading.value = false
  }
}

// 导出分析报告
const handleExport = () => {
  if (!analysisData.value) {
    ElMessage.warning('暂无分析数据，无法导出')
    return
  }

  try {
    let csvContent = '\uFEFF' // 添加BOM头，防止Excel乱码

    // 1. 总体统计数据
    csvContent += '数据概览\n'
    csvContent += '总数据量,识别正确,正确率,识别错误,错误率,标签,标签率\n'
    csvContent += `${statistics.totalCount},${statistics.aiCorrectCount},${statistics.aiCorrectRate}%,${statistics.errorCount},${statistics.aiErrorRate}%,${statistics.labelCount},${statistics.labelRate}%\n\n`

    // 2. 错误分析数据
    csvContent += '错误分析\n'
    csvContent += '字段名称,数量,占比\n'
    errorAnalysisData.value.forEach(item => {
      csvContent += `${item.attribute},${item.errorCount},${item.errorRate}%\n`
    })
    csvContent += '\n'

    // 3. 标签分析数据
    csvContent += '标签分析\n'
    csvContent += '标签名称,数量,占比\n'
    labelAnalysisData.value.forEach(item => {
      csvContent += `${item.label},${item.count},${item.rate}%\n`
    })

    // 创建下载链接
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8' })
    const link = document.createElement('a')
    link.href = URL.createObjectURL(blob)
    link.download = `分析报告_${new Date().toLocaleDateString()}.csv`
    link.click()
    URL.revokeObjectURL(link.href)
    
    ElMessage.success('导出成功')
  } catch (error) {
    console.error('导出失败:', error)
    ElMessage.error('导出失败')
  }
}

// 查看介入处理页面（属性错误）
const viewIntervene = (row: any) => {
  if (!analysisData.value || !analysisData.value.attributeIdMap) {
    ElMessage.warning('未找到对应的数据ID')
    return
  }

  const attributeIdMap = analysisData.value.attributeIdMap
  // row.attributeKey 是原始的英文属性名，用作Map的key
  const detailId = attributeIdMap[row.attributeKey]

  if (!detailId) {
    ElMessage.warning('未找到包含该属性的错误数据')
    return
  }

  const recognitionResult = getRecognitionResultByAttribute(row.attributeKey)

  // 跳转到介入处理页面
  const routeUrl = router.resolve({
    name: 'datasetReceiptIntervene',
    query: {
      datasetId: datasetId.value,
      detailId: detailId,
      pageIndex: 1,
      pageSize: 1,
      recognitionResult: recognitionResult,
    },
  })

  window.open(routeUrl.href, '_blank')
}

// 查看介入处理页面（标签分析）
const viewLabelIntervene = (row: any) => {
  if (!analysisData.value || !analysisData.value.labelIdMap) {
    ElMessage.warning('未找到对应的数据ID')
    return
  }

  const labelIdMap = analysisData.value.labelIdMap
  const detailId = labelIdMap[row.labelValue]

  if (!detailId) {
    ElMessage.warning('未找到包含该标签的数据')
    return
  }

  // 跳转到介入处理页面
  const routeUrl = router.resolve({
    name: 'datasetReceiptIntervene',
    query: {
      datasetId: datasetId.value,
      detailId: detailId,
      pageIndex: 1,
      pageSize: 1,
      labelStatus: row.labelValue,
    },
  })

  window.open(routeUrl.href, '_blank')
}

// 页面挂载时初始化
onMounted(() => {
  if (datasetId.value) {
    // 初始加载分析数据（如果有的话）
    fetchAnalysisData()
  } else {
    ElMessage.error('缺少数据集ID参数')
  }
})
</script>

<style lang="scss" scoped>
.pageManage {
  padding-top: 40px;
}

.action-bar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 24px;
  background-color: #fff;
  padding: 16px 24px;
  border-radius: 8px;
  box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.05);

  .section-title {
    font-size: 18px;
    font-weight: bold;
    color: #303133;
    border-left: 4px solid #409EFF;
    padding-left: 12px;
  }
}

.stats-overview {
  margin-bottom: 24px;

  .stat-card {
    background: #fff;
    border-radius: 12px;
    padding: 24px;
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
    position: relative;
    overflow: hidden;
    cursor: default;
    box-shadow: 0 4px 16px rgba(0, 0, 0, 0.04);
    border: 1px solid rgba(0, 0, 0, 0.02);

    &:hover {
      transform: translateY(-4px);
      box-shadow: 0 12px 24px rgba(0, 0, 0, 0.08);
    }

    .stat-content {
      display: flex;
      flex-direction: column;
      z-index: 1;
    }

    .stat-label {
      font-size: 15px;
      color: #909399;
      margin-bottom: 8px;
    }

    .stat-value {
      font-size: 36px;
      font-weight: 700;
      color: #303133;
      line-height: 1.2;
      font-family: DINAlternate-Bold, "Helvetica Neue", Helvetica, sans-serif;
    }

    .stat-rate {
      font-size: 15px;
      margin-top: 8px;
      display: flex;
      align-items: center;
      opacity: 0.9;
      font-weight: 500;
    }

    .stat-icon-wrapper {
      width: 56px;
      height: 56px;
      border-radius: 16px;
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 28px;
      transition: all 0.3s;
    }

    // Themes
    &.card-total {
      .stat-icon-wrapper {
        background: rgba(64, 158, 255, 0.1);
        color: #409EFF;
      }
      &:hover .stat-icon-wrapper {
        background: #409EFF;
        color: #fff;
      }
    }

    &.card-success {
      .stat-rate { color: #67C23A; }
      .stat-icon-wrapper {
        background: rgba(103, 194, 58, 0.1);
        color: #67C23A;
      }
      &:hover .stat-icon-wrapper {
        background: #67C23A;
        color: #fff;
      }
    }

    &.card-error {
      .stat-rate { color: #F56C6C; }
      .stat-icon-wrapper {
        background: rgba(245, 108, 108, 0.1);
        color: #F56C6C;
      }
      &:hover .stat-icon-wrapper {
        background: #F56C6C;
        color: #fff;
      }
    }

    &.card-info {
      .stat-rate { color: #909399; }
      .stat-icon-wrapper {
        background: rgba(144, 147, 153, 0.1);
        color: #909399;
      }
      &:hover .stat-icon-wrapper {
        background: #909399;
        color: #fff;
      }
    }
  }
}

.analysis-sections {
  margin-bottom: 24px;
}

.analysis-section {
  background: #fff;
  border-radius: 12px;
  padding: 24px;
  box-shadow: 0 4px 16px rgba(0, 0, 0, 0.04);
  height: 100%;
  border: 1px solid rgba(0, 0, 0, 0.02);
  display: flex;
  flex-direction: column;

  .section-header {
    margin-bottom: 20px;
    padding-bottom: 16px;
    border-bottom: 1px solid #f0f2f5;

    .title {
      font-size: 18px;
      font-weight: 700;
      color: #303133;
    }
  }

  .data-list-container {
    flex: 1;
    overflow-y: auto;
    max-height: 500px;
    padding-right: 8px;

    &::-webkit-scrollbar {
      width: 6px;
    }
    
    &::-webkit-scrollbar-thumb {
      background: #e4e7ed;
      border-radius: 3px;
    }
  }

  .data-list-item {
    display: flex;
    align-items: center;
    padding: 16px;
    border-radius: 8px;
    background: #f8fafc;
    margin-bottom: 12px;
    cursor: pointer;
    transition: all 0.3s;
    border: 1px solid transparent;

    &:hover {
      background: #fff;
      box-shadow: 0 4px 12px rgba(0, 0, 0, 0.05);
      border-color: #ebeef5;
      transform: translateX(4px);

      .item-action {
        opacity: 1;
        transform: translateX(0);
      }
    }

    .item-index {
      width: 28px;
      height: 28px;
      display: flex;
      align-items: center;
      justify-content: center;
      font-weight: 700;
      color: #909399;
      background: transparent;
      border-radius: 4px;
      margin-right: 16px;
      font-family: DINAlternate-Bold;
      font-size: 16px;
      font-style: italic;

      &.top-3 {
        color: #409EFF;
        font-size: 18px;
      }
      
      &.top-1 {
        color: #F56C6C;
        font-size: 20px;
      }

      &.top-2 {
        color: #E6A23C;
        font-size: 19px;
      }
    }

    .item-content {
      flex: 1;
      margin-right: 16px;

      .content-header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 8px;

        .item-name {
          font-size: 15px;
          font-weight: 600;
          color: #303133;
        }

        .item-stats {
          display: flex;
          align-items: center;
          gap: 12px;

          .stat-count {
            font-size: 14px;
            color: #606266;
            
            .unit {
              font-size: 12px;
              color: #909399;
            }
          }

          .stat-rate {
            font-size: 13px;
            font-weight: 600;
            padding: 2px 8px;
            border-radius: 4px;

            &.error, &.info {
              background: rgba(64, 158, 255, 0.1);
              color: #409EFF;
            }
          }
        }
      }
    }

    .item-action {
      opacity: 0;
      transform: translateX(10px);
      transition: all 0.3s;
    }
  }
}

.empty-block {
  display: flex;
  justify-content: center;
  align-items: center;
  padding: 40px 0;
  height: 100%;
}

.charts-row {
  margin-bottom: 24px;
}

.chart-card {
  height: 100%;
}

.chart-container-medium {
  width: 100%;
  height: 300px;
}

.section-divider {
  display: flex;
  align-items: center;
  margin: 30px 0 20px;
  
  &::before, &::after {
    content: '';
    flex: 1;
    height: 1px;
    background: #EBEEF5;
  }
  
  .divider-text {
    padding: 0 20px;
    font-size: 16px;
    font-weight: bold;
    color: #606266;
    background: #f0f2f5;
    border-radius: 20px;
  }
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  
  span {
    display: flex;
    align-items: center;
    gap: 8px;
    font-weight: bold;
  }
}

:deep(.el-card__header) {
  padding: 15px 20px;
  border-bottom: 1px solid #ebeef5;
  background-color: #fafafa;
}

</style>
