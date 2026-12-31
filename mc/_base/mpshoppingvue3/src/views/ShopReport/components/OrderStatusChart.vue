<template>
  <div ref="chartRef" style="min-width: 310px; height: 400px; margin: 0 auto"></div>
</template>

<script lang="ts" setup>
import { ref, onMounted, onBeforeUnmount } from 'vue'
import * as echarts from 'echarts'
import { ElMessage } from 'element-plus'
import { getOrderStatusReportAPI } from '../api'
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
    const result: any = await getOrderStatusReportAPI(params)

    if (result.Code === 1) {
      if (chartInstance) {
        chartInstance.dispose()
      }
      chartInstance = echarts.init(chartRef.value!)

      const reports = result.Data?.OrderStatusReports || []
      const data = reports.map((item: any) => ({
        name: item.Name,
        value: item.Rate,
      }))

      const option = {
        title: {
          text: '订单状态分布图',
          left: 'center',
        },
        tooltip: {
          trigger: 'item',
          formatter: '{a} <br/>{b}: {c} ({d}%)',
        },
        legend: {
          orient: 'vertical',
          left: 'left',
          data: data.map((item: any) => item.name),
        },
        series: [
          {
            name: '订单状态分布',
            type: 'pie',
            radius: '55%',
            center: ['50%', '60%'],
            data: data,
            emphasis: {
              itemStyle: {
                shadowBlur: 10,
                shadowOffsetX: 0,
                shadowColor: 'rgba(0, 0, 0, 0.5)',
              },
            },
            label: {
              formatter: '{b}: {d}%',
            },
          },
        ],
      }

      chartInstance.setOption(option)
    } else {
      ElMessage.error(result.Message || '加载订单状态图表失败')
    }
  } catch (error) {
    console.error('加载订单状态图表失败:', error)
    ElMessage.error('加载订单状态图表失败')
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