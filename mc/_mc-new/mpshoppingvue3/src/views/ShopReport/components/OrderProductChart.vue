<template>
  <div ref="chartRef" style="min-width: 310px; height: 400px; margin: 0 auto"></div>
</template>

<script lang="ts" setup>
import { ref, onMounted, onBeforeUnmount } from 'vue'
import * as echarts from 'echarts'
import { ElMessage } from 'element-plus'
import { getOrderProductReportAPI } from '../api'
import store from '@/store'

const props = defineProps<{
  dateRange: [string, string]
  shopId?: number
  mallId?: number
}>()

const chartRef = ref<HTMLDivElement>()
let chartInstance: echarts.ECharts | null = null

const handleResize = () => {
  chartInstance?.resize()
}

const loadChartData = async () => {
  try {
    const params = {
      StartTime: props.dateRange?.[0] || null,
      EndTime: props.dateRange?.[1] || null,
      ShopID: props.shopId,
      MallID: props.mallId || store.getters.mallId,
    }
    const result: any = await getOrderProductReportAPI(params)

    if (result.Code === 1) {
      if (chartInstance) {
        chartInstance.dispose()
      }
      chartInstance = echarts.init(chartRef.value!)

      const reports = result.Data?.ProductReports || []
      const categories = reports.map((item: any) => item.Name)
      const values = reports.map((item: any) => item.Quantity)

      const option = {
        title: {
          text: '已售产品',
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
          data: categories,
          axisLabel: {
            rotate: -45,
            fontSize: 13,
          },
        },
        yAxis: {
          type: 'value',
          min: 0,
          name: '产品数量',
        },
        series: [
          {
            name: '已售数量',
            type: 'bar',
            data: values,
            label: {
              show: true,
              position: 'top',
            },
          },
        ],
      }

      chartInstance.setOption(option)
    } else {
      ElMessage.error(result.Message || '加载商品销售图表失败')
    }
  } catch (error) {
    console.error('加载商品销售图表失败:', error)
    ElMessage.error('加载商品销售图表失败')
  }
}

onMounted(() => {
  loadChartData()
  window.addEventListener('resize', handleResize)
})

onBeforeUnmount(() => {
  window.removeEventListener('resize', handleResize)
  if (chartInstance) {
    chartInstance.dispose()
    chartInstance = null
  }
})
</script>