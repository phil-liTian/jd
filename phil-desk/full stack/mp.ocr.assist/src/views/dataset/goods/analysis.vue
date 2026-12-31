<template>
  <div class="page-main">
    <div class="page-content">
      <pageTitle />
      <div class="pageManage">
        <!-- 刷新按钮 -->
        <div class="refresh-section" style="margin-bottom: 20px; text-align: right;">
          <el-button type="primary" @click="handleRefresh" :loading="loading">
            <el-icon><Refresh /></el-icon>
            刷新分析数据
          </el-button>
        </div>

        <!-- 统计卡片区域 -->
        <div class="stats-cards">
          <el-row :gutter="20">
            <el-col :span="8">
              <el-card class="stat-card">
                <div class="stat-content">
                  <div class="stat-title">总数据量</div>
                  <div class="stat-value">{{ statistics.totalCount }}</div>
                </div>
              </el-card>
            </el-col>
            <el-col :span="8">
              <el-card class="stat-card">
                <div class="stat-content">
                  <div class="stat-title">识别正确数</div>
                  <div class="stat-value">{{ statistics.correctCount }}</div>
                </div>
              </el-card>
            </el-col>
            <el-col :span="8">
              <el-card class="stat-card">
                <div class="stat-content">
                  <div class="stat-title">识别正确率</div>
                  <div class="stat-value">{{ statistics.correctRate }}%</div>
                </div>
              </el-card>
            </el-col>
          </el-row>
        </div>

        <!-- 图表区域 -->
        <div class="charts-section">
          <!-- 第一行：识别结果分析图 -->
          <el-row :gutter="20" style="margin-bottom: 20px;">
            <el-col :span="24">
              <el-card>
                <template #header>
                  <span>识别结果分析图</span>
                </template>
                <div ref="recognizeResultChart" class="chart-container-large"></div>
              </el-card>
            </el-col>
          </el-row>
          <!-- 第二行：标签分析图 -->
          <el-row :gutter="20">
            <el-col :span="24">
              <el-card>
                <template #header>
                  <span>标签分析图</span>
                </template>
                <div ref="labelAnalysisChart" class="chart-container-large"></div>
              </el-card>
            </el-col>
          </el-row>
        </div>

        <div class="analysis-tables-section" style="margin-top: 20px">
          <el-row :gutter="20">
            <el-col :span="24">
              <el-card>
                <template #header>
                  <span>识别结果分析</span>
                </template>
                <el-table :data="recognizeAnalysisData" style="width: 100%">
                  <el-table-column prop="recognizeResult" label="识别结果" />
                  <el-table-column prop="count" label="数量" />
                  <el-table-column prop="rate" label="占比">
                    <template #default="scope"> {{ scope.row.rate }}% </template>
                  </el-table-column>
                  <el-table-column label="操作" width="100" fixed="right">
                    <template #default="scope">
                      <el-button type="primary" link size="large" @click="viewIntervene(scope.row)"> 查看 </el-button>
                    </template>
                  </el-table-column>
                </el-table>
              </el-card>
            </el-col>
          </el-row>

          <el-row :gutter="20" style="margin-top: 20px">
            <el-col :span="24">
              <el-card>
                <template #header>
                  <span>标签分析</span>
                </template>
                <el-table :data="labelAnalysisData" style="width: 100%">
                  <el-table-column prop="label" label="标签类型" />
                  <el-table-column prop="count" label="数量" />
                  <el-table-column prop="rate" label="占比">
                    <template #default="scope"> {{ scope.row.rate }}% </template>
                  </el-table-column>
                  <el-table-column label="操作" width="100" fixed="right">
                    <template #default="scope">
                      <el-button type="primary" link size="large" @click="viewLabelIntervene(scope.row)"> 查看 </el-button>
                    </template>
                  </el-table-column>
                </el-table>
              </el-card>
            </el-col>
          </el-row>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Refresh } from '@element-plus/icons-vue'
import * as echarts from 'echarts'
import { getAnalysis, analysisDataset } from '@/api/goods'
import PageTitle from '@/components/pageTitle.vue'

const route = useRoute()
const router = useRouter()

// 数据集ID
const datasetId = computed(() => Number(route.query.datasetId))

// 加载状态
const loading = ref(false)

// 统计数据
const statistics = reactive({
  totalCount: 0,
  correctCount: 0,
  incorrectCount: 0,
  deletedCount: 0,
  createdCount: 0,
  correctRate: 0,
  errorRate: 0,
  labelCount: 0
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

// 识别结果映射配置
const RECOGNIZE_RESULT_MAPPING = {
  0: '识别无误',
  1: '有修改',
  2: '有删除',
  3: '有新增'
} as const

// 图表引用
const recognizeResultChart = ref<HTMLElement>()
const labelAnalysisChart = ref<HTMLElement>()

// 后端返回的分析数据
const analysisData = ref<any>(null)

// 识别结果分析表格数据
const recognizeAnalysisData = ref<any[]>([])

// 标签分析表格数据
const labelAnalysisData = ref<any[]>([])

// 获取分析数据
const fetchAnalysisData = async () => {
  try {
    const res: any = await getAnalysis(datasetId.value)
    if (res.data) {
      analysisData.value = res.data
      updateStatistics()
      generateRecognizeAnalysisTable()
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
  
  // 从recognizeCountMap获取各状态数量
  const recognizeCountMap = analysisData.value.recognizeCountMap || {}
  statistics.correctCount = recognizeCountMap[0] || 0
  statistics.incorrectCount = recognizeCountMap[1] || 0
  statistics.deletedCount = recognizeCountMap[2] || 0
  statistics.createdCount = recognizeCountMap[3] || 0
  
  // 计算标签数量总和
  let labelTotalCount = 0
  if (analysisData.value.labelCountMap) {
    labelTotalCount = Object.values(analysisData.value.labelCountMap).reduce((sum: number, count: any) => sum + Number(count), 0)
  }
  statistics.labelCount = labelTotalCount
  
  // 计算正确率（识别无误占比）
  if (statistics.totalCount > 0) {
    statistics.correctRate = Number(((statistics.correctCount / statistics.totalCount) * 100).toFixed(2))
  } else {
    statistics.correctRate = 0
  }
  
  // 计算错误率（非识别无误的占比）
  const errorCount = statistics.totalCount - statistics.correctCount
  if (statistics.totalCount > 0) {
    statistics.errorRate = Number(((errorCount / statistics.totalCount) * 100).toFixed(2))
  } else {
    statistics.errorRate = 0
  }
}

// 生成识别结果分析表格数据
const generateRecognizeAnalysisTable = () => {
  if (!analysisData.value || !analysisData.value.recognizeCountMap) {
    recognizeAnalysisData.value = []
    return
  }

  const recognizeCountMap = analysisData.value.recognizeCountMap
  const totalCount = statistics.totalCount

  recognizeAnalysisData.value = Object.entries(recognizeCountMap).map(([key, count]: [string, any]) => {
    const recognizeValue = Number(key)
    const recognizeName = RECOGNIZE_RESULT_MAPPING[recognizeValue as keyof typeof RECOGNIZE_RESULT_MAPPING] || `状态${key}`
    const rate = totalCount > 0 ? Number(((count / totalCount) * 100).toFixed(2)) : 0
    return {
      recognizeResult: recognizeName,
      count: count,
      rate: rate,
      recognizeValue: recognizeValue
    }
  })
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
}

// 渲染图表
const renderCharts = () => {
  renderRecognizeResultChart()
  renderLabelAnalysisChart()
}

// 识别结果分析柱状图
const renderRecognizeResultChart = () => {
  if (!recognizeResultChart.value || !analysisData.value || !analysisData.value.recognizeCountMap) return

  const recognizeCountMap = analysisData.value.recognizeCountMap
  // 将识别结果值转换为中文名称用于显示
  const recognizeResults = Object.keys(recognizeCountMap).map(key => {
    const recognizeValue = Number(key)
    return RECOGNIZE_RESULT_MAPPING[recognizeValue as keyof typeof RECOGNIZE_RESULT_MAPPING] || `状态${key}`
  })
  const counts = Object.values(recognizeCountMap)

  const chart = echarts.init(recognizeResultChart.value)
  const option = {
    title: {
      text: '识别结果分布',
      left: 'center',
    },
    tooltip: {
      trigger: 'axis',
      axisPointer: {
        type: 'shadow',
      },
    },
    xAxis: {
      type: 'category',
      data: recognizeResults,
      axisLabel: {
        interval: 0,
        rotate: 0,
      },
    },
    yAxis: {
      type: 'value',
      name: '数量',
    },
    series: [
      {
        name: '数量',
        type: 'bar',
        data: counts,
        itemStyle: {
          color: function (params: any) {
            const colors = ['#5470c6', '#91cc75', '#fac858', '#ee6666', '#73c0de', '#3ba272', '#fc8452', '#9a60b4', '#ea7ccc']
            return colors[params.dataIndex % colors.length]
          },
        },
      },
    ],
  }

  chart.setOption(option)
}

// 标签分析柱状图
const renderLabelAnalysisChart = () => {
  if (!labelAnalysisChart.value || !analysisData.value || !analysisData.value.labelCountMap) return

  const labelCountMap = analysisData.value.labelCountMap
  // 将标签值转换为中文标签名用于显示
  const labels = Object.keys(labelCountMap).map(key => {
    const labelValue = Number(key)
    return LABEL_MAPPING[labelValue as keyof typeof LABEL_MAPPING] || `标签${labelValue}`
  })
  const counts = Object.values(labelCountMap)

  const chart = echarts.init(labelAnalysisChart.value)
  const option = {
    title: {
      text: '标签分布',
      left: 'center',
    },
    tooltip: {
      trigger: 'axis',
      axisPointer: {
        type: 'shadow',
      },
    },
    xAxis: {
      type: 'category',
      data: labels,
      axisLabel: {
        interval: 0,
        rotate: 45,
      },
    },
    yAxis: {
      type: 'value',
      name: '标签数量',
    },
    series: [
      {
        name: '标签数量',
        type: 'bar',
        data: counts,
        itemStyle: {
          color: function (params: any) {
            const colors = ['#5470c6', '#91cc75', '#fac858', '#ee6666', '#73c0de', '#3ba272', '#fc8452', '#9a60b4', '#ea7ccc']
            return colors[params.dataIndex % colors.length]
          },
        },
      },
    ],
  }

  chart.setOption(option)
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

// 查看介入处理页面（识别结果）
const viewIntervene = (row: any) => {
  if (!analysisData.value || !analysisData.value.recognizeIdMap) {
    ElMessage.warning('未找到对应的数据ID')
    return
  }

  const recognizeIdMap = analysisData.value.recognizeIdMap
  const detailId = recognizeIdMap[row.recognizeValue]

  if (!detailId) {
    ElMessage.warning('未找到该识别结果的数据')
    return
  }

  // 跳转到介入处理页面
  const routeUrl = router.resolve({
    name: 'datasetGoodsIntervene',
    query: {
      datasetId: datasetId.value,
      detailId: detailId,
      pageIndex: 1,
      pageSize: 50,
      recognizeResult: row.recognizeValue,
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
    name: 'datasetGoodsIntervene',
    query: {
      datasetId: datasetId.value,
      detailId: detailId,
      pageIndex: 1,
      pageSize: 50,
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
  padding-top: 60px;
}

.refresh-section {
  margin-bottom: 20px;
}

.stats-cards {
  margin-bottom: 20px;
}

.stat-card {
  text-align: center;
}

.stat-content {
  padding: 20px 0;
}

.stat-title {
  font-size: 14px;
  color: #909399;
  margin-bottom: 10px;
}

.stat-value {
  font-size: 28px;
  font-weight: bold;
  color: #303133;
}

.charts-section {
  margin-top: 20px;
}

.chart-container {
  width: 100%;
  height: 300px;
}

.chart-container-large {
  width: 100%;
  height: 400px;
}

.detail-table-section {
  margin-top: 20px;
}

.label-table-section {
  margin-top: 20px;
}

.analysis-tables-section {
  margin-top: 20px;
}

:deep(.el-card__header) {
  font-weight: bold;
  color: #303133;
}
</style>