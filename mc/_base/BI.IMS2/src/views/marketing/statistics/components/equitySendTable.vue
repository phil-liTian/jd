<template>
  <div class="eq-box">
    <div class="eq-head">
      <span>权益发放结果汇总</span>
      <div>
        <el-icon :class="{ 'is-loading': [1].includes(table.listLoadingIndex) }" @click="handleSearch(1)" style="margin-right: 20px">
          <Refresh />
        </el-icon>
        <el-icon v-if="checkPermission(13)" @click="exportHandle('all')"><Download /></el-icon>
      </div>
    </div>
    <div class="eq-body">
      <el-table :data="table.pageData" :height="maxHeight" ref="multipleTable" stripe border v-loading="[0, 1].includes(table.listLoadingIndex)">
        <el-table-column prop="msgType" label="权益类型" min-width="110"></el-table-column>
        <el-table-column label="推送成功（含补发）" min-width="110">
          <template v-slot="scope">
            <el-link type="primary" @click="handleLook(scope.row, 1)">{{ scope.row.success }}</el-link>
          </template>
        </el-table-column>
        <el-table-column label="推送失败" min-width="110">
          <template v-slot="scope">
            <el-link type="primary" @click="handleLook(scope.row, 2)">{{ scope.row.failure }}</el-link>
          </template>
        </el-table-column>
        <el-table-column label="未推送" min-width="110">
          <template v-slot="scope">
            <el-link type="primary" @click="handleLook(scope.row, 0)">{{ scope.row.missPush }}</el-link>
          </template>
        </el-table-column>
      </el-table>
    </div>
  </div>
  <div class="eq-box" v-for="(item, index) in planSendResultCountList" :key="index">
    <div class="eq-head">
      <span>{{ item.desc }}</span>
      <div>
        <el-icon :class="{ 'is-loading': [index + 2].includes(table.listLoadingIndex) }" @click="handleSearch" style="margin-right: 20px">
          <Refresh />
        </el-icon>
        <el-icon v-if="checkPermission(13)" @click="exportHandle(item.exportCode)">
          <Download />
        </el-icon>
      </div>
    </div>
    <div class="eq-body">
      <div class="eq-datas" :id="`qd_data_sr_${index}`" v-loading="[0, index + 2].includes(table.listLoadingIndex)"></div>
    </div>
  </div>
</template>
<script setup lang="ts">
import * as echarts from 'echarts/core'
import { LineChart, BarChart } from 'echarts/charts'
import { TitleComponent, TooltipComponent, GridComponent, DatasetComponent, TransformComponent, LegendComponent, DataZoomComponent } from 'echarts/components'
import { LabelLayout, UniversalTransition } from 'echarts/features'
import { CanvasRenderer } from 'echarts/renderers'

echarts.use([
  TitleComponent,
  TooltipComponent,
  GridComponent,
  DatasetComponent,
  TransformComponent,
  LineChart,
  LabelLayout,
  UniversalTransition,
  CanvasRenderer,
  LegendComponent,
  DataZoomComponent,
  BarChart,
])
const route = useRoute()
const router = useRouter()

const atype = ref(route.query.atype || '')

const props = defineProps<{
  maxHeight: number | string
  projectID: number | string
  mallID: number | string
  planID: number | string
  planDetail: any
  searchQuery: any
}>()

// 表格对象
const table = reactive({
  pageData: [],
  listLoading: false,
  listLoadingIndex: -1,
  bonusResult: [],
})
const planSendResultCountList = ref([])

let params: any = null
const emit = defineEmits<{
  exportHandle: any
}>()
const exportHandle = (module: any) => {
  emit('exportHandle', { ...params, module })
}
/**
 * 查询列表数据
 */
const handleSearch = async (index) => {
  if (table.listLoading) return
  table.listLoading = true
  table.listLoadingIndex = index
  const { dateRange = [], type, guid } = props.searchQuery
  const para: any = {
    mallID: props.mallID,
    planID: props.planID,
    type,
    startDate: dateRange[0],
    endDate: dateRange[1],
    guid,
  }
  params = para
  try {
    const res: any = await getEquitySendList(para)
    planSendResultCountList.value = res?.data?.planSendResultCountList || []
    nextTick(() => {
      planSendResultCountList.value.forEach((f: any, i: number) => {
        initChartData(f.planSendResultCountDtoList, i)
      })
    })
    table.pageData = res?.data?.resultList || []
  } catch (e) {}
  table.listLoading = false
  table.listLoadingIndex = -1
}

const handleLook = (item: any, type: number) => {
  let title = item.msgType
  let appText = ''
  switch (type) {
    case 1:
      appText = '推送成功'
      break
    case 2:
      appText = '推送失败'
      break
    case 0:
      appText = '未推送'
      break
  }
  title += appText + '明细'
  const { dateRange } = props.searchQuery
  const { categoryID, subCategoryID } = route.query
  const routeData = router.resolve({
    name: 'statisticsDetail',
    query: {
      projectID: props.projectID,
      planID: props.planID,
      categoryID,
      subCategoryID,
      atype: atype.value,
      mallID: props.mallID,
      resourceType: item.msgCode,
      resultType: type,
      startDate: dateRange[0],
      endDate: dateRange[1],
      ruleId: '',
      title,
      type: props.planDetail.planGroup.type,
    },
  })
  window.open(routeData.href, '_blank')
}
const chartOptions = {
  tooltip: {
    trigger: 'axis',
  },
  color: ['#409eff', '#faef85'],
  dataZoom: [
    {
      textStyle: {
        color: '#8392A5',
      },
      handleIcon:
        'path://M10.7,11.9v-1.3H9.3v1.3c-4.9,0.3-8.8,4.4-8.8,9.4c0,5,3.9,9.1,8.8,9.4v1.3h1.3v-1.3c4.9-0.3,8.8-4.4,8.8-9.4C19.5,16.3,15.6,12.2,10.7,11.9z M13.3,24.4H6.7V23h6.6V24.4z M13.3,19.6H6.7v-1.4h6.6V19.6z',
      dataBackground: {
        areaStyle: {
          color: '#8392A5',
        },
        lineStyle: {
          opacity: 0.8,
          color: '#8392A5',
        },
      },
      brushSelect: true,
      height: 10,
    },
    {
      type: 'inside',
    },
  ],
  yAxis: {
    type: 'value',
    axisTick: {
      length: 0,
    },
    axisLabel: {
      color: '#444',
    },
    axisLine: {
      show: true,
      lineStyle: {
        color: '#E9ECEF',
      },
    },
  },
}
const initChartData = (list: any, index: number) => {
  if (!list?.length) return
  const ele = document.getElementById(`qd_data_sr_${index}`)
  if (!ele) return
  const myChart = echarts.init(ele)
  myChart.setOption(
    Object.assign(chartOptions, {
      legend: {
        data: ['成功', '失败'],
      },
      xAxis: {
        type: 'category',
        data: list.map((m) => {
          let l = m.dim.split('')
          l.splice(4, 0, '-')
          l.splice(7, 0, '-')
          return l.join('')
        }),
        axisTick: {
          length: 0,
        },
        axisLabel: {
          color: '#444',
        },
        axisLine: {
          lineStyle: {
            color: '#E9ECEF', // 设置 x 轴线条颜色
          },
        },
      },
      series: ['成功', '失败'].map((m, i) => {
        return {
          type: 'line',
          name: m,
          data: i === 0 ? list.map((f) => f.successCount) : list.map((f) => f.failureCount),
        }
      }),
    })
  )
}

// 监听父组建传递的查询条件变化重新查询表格
watch(
  () => props.searchQuery,
  (val) => {
    if (Object.keys(val).length) {
      handleSearch(0)
    }
  },
  {
    immediate: true,
  }
)
// 监听父组建传递的项目ID变化重新查询表格
watch(
  () => props.mallID,
  () => {
    handleSearch(0)
  }
)

onMounted(() => {})
</script>

<style lang="scss" scoped></style>
