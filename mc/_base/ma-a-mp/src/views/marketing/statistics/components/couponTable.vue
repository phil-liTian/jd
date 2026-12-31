<template>
  <div class="eq-box">
    <div class="eq-head">
      <span>卡券数据总览</span>
      <div>
        <el-icon :class="{ 'is-loading': [1].includes(table.listLoadingIndex) }" @click="handleSearch(1)" style="margin-right: 20px">
          <Refresh />
        </el-icon>
        <el-icon v-if="checkPermission(13)" @click="exportHandle('807')">
          <Download />
        </el-icon>
      </div>
    </div>
    <div class="eq-body">
      <el-table :data="table.couponOverviewData" :height="maxHeight" stripe border v-loading="[0, 1].includes(table.listLoadingIndex)">
        <el-table-column prop="project" label="统计指标"></el-table-column>
        <el-table-column prop="values" label="数值"></el-table-column>
      </el-table>
    </div>
  </div>
  <div class="eq-box">
    <div class="eq-head">
      <span>卡券领取/核销转化率</span>
      <div>
        <el-icon :class="{ 'is-loading': [2].includes(table.listLoadingIndex) }" @click="handleSearch(2)" style="margin-right: 20px">
          <Refresh />
        </el-icon>
        <el-icon v-if="checkPermission(13)" @click="exportHandle('808')">
          <Download />
        </el-icon>
      </div>
    </div>
    <div class="eq-body">
      <div class="colum-center-box" v-loading="[0, 2].includes(table.listLoadingIndex)">
        <span>营销计划卡券转化率</span>
        <span class="col large-s">{{ table.couponeConvertRateData.PlanConvertRate }}</span>
        <span
          >整场卡券转化率 <span class="col">{{ table.couponeConvertRateData.TotalConvertRate }}</span></span
        >
      </div>
    </div>
  </div>
  <div class="eq-box">
    <div class="eq-head">
      <span>发券数据</span>
      <div>
        <el-icon :class="{ 'is-loading': [3].includes(table.listLoadingIndex) }" @click="handleSearch(3)" style="margin-right: 20px">
          <Refresh />
        </el-icon>
        <el-icon v-if="checkPermission(13)" @click="exportHandle('809')">
          <Download />
        </el-icon>
      </div>
    </div>
    <div class="eq-body">
      <div class="eq-datas" id="qd_data_ct_1" v-loading="[0, 3].includes(table.listLoadingIndex)"></div>
    </div>
  </div>
  <div class="eq-box">
    <div class="eq-head">
      <span>核券数据</span>
      <div>
        <el-icon :class="{ 'is-loading': [4].includes(table.listLoadingIndex) }" @click="handleSearch(4)" style="margin-right: 20px">
          <Refresh />
        </el-icon>
        <el-icon v-if="checkPermission(13)" @click="exportHandle('810')">
          <Download />
        </el-icon>
      </div>
    </div>
    <div class="eq-body">
      <div class="eq-datas" id="qd_data_ct_2" v-loading="[0, 4].includes(table.listLoadingIndex)"></div>
    </div>
  </div>
  <div class="eq-box">
    <div class="eq-head">
      <span>券领取/券核销7日留存分析</span>
      <div>
        <el-icon :class="{ 'is-loading': [5].includes(table.listLoadingIndex) }" @click="handleSearch(5)" style="margin-right: 20px">
          <Refresh />
        </el-icon>
        <el-icon v-if="checkPermission(13)" @click="exportHandle('811')">
          <Download />
        </el-icon>
      </div>
    </div>
    <div class="eq-body">
      <el-table
        class="my-custom-table"
        :data="table.couponRemainDataListDisplay"
        :height="maxHeight"
        border
        v-loading="[0, 5].includes(table.listLoadingIndex)"
      >
        <el-table-column prop="rowstotal" label="领券人数" min-width="90" align="center"></el-table-column>
        <el-table-column
          v-for="(item, index) in table.couponRemainDataListDisplayColumns"
          :key="index"
          :prop="item.prop"
          :label="item.label"
          align="center"
          min-width="90"
        >
          <template v-slot="scope">
            <div
              :style="getColumnsStyle(table.couponRemainDataListDisplay[scope.$index][item.prop], table.couponRemainDataListDisplay[scope.$index].rowstotal)"
            >
              {{ scope.row[item.prop] }}
            </div>
          </template>
        </el-table-column>
      </el-table>
    </div>
  </div>
  <div class="eq-box">
    <div class="eq-head">
      <span>券核销-衍生会员消费</span>
      <div>
        <el-icon :class="{ 'is-loading': [6].includes(table.listLoadingIndex) }" @click="handleSearch(6)" style="margin-right: 20px">
          <Refresh />
        </el-icon>
        <el-icon v-if="checkPermission(13)" @click="exportHandle('812')">
          <Download />
        </el-icon>
      </div>
    </div>
    <div class="eq-body">
      <el-table :data="table.couponDerivedDataList" :height="maxHeight" stripe border v-loading="[0, 6].includes(table.listLoadingIndex)">
        <el-table-column prop="shop_shopname_dim" label="店铺名" show-overflow-tooltip></el-table-column>
        <el-table-column prop="user_number" label="人数"></el-table-column>
        <el-table-column prop="measure" label="会员消费金额"></el-table-column>
      </el-table>
    </div>
  </div>
</template>

<script lang="ts" setup>
import * as echarts from 'echarts/core'
import { LineChart, BarChart } from 'echarts/charts'
import { TitleComponent, TooltipComponent, GridComponent, DatasetComponent, TransformComponent, LegendComponent, DataZoomComponent } from 'echarts/components'
import { LabelLayout, UniversalTransition } from 'echarts/features'
import { CanvasRenderer } from 'echarts/renderers'
import { Refresh } from '@element-plus/icons-vue'

const instance = getCurrentInstance()
const { $commonJS } = instance?.appContext.config.globalProperties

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

const props = defineProps<{
  maxHeight: number | string
  projectID: number | string
  mallID: number | string
  planID: number | string
  planDetail: any
  searchQuery: any
}>()
let params: any = null
const exportHandle = async (module: any) => {
  let data = []
  let dataDic, timeDim
  switch (module) {
    case '807':
      data.push({
        consumeTotal: table.couponOverviewData[1].values,
        couponCountTotal: table.couponOverviewData[2].values,
        extendConsumeTotal: table.couponOverviewData[4].values,
        receiveTotal: table.couponOverviewData[0].values,
        shopCountTotal: table.couponOverviewData[3].values,
      })
      break
    case '808':
      data.push({
        planConvertRate: table.couponeConvertRateData.PlanConvertRate,
        totalConvertRate: table.couponeConvertRateData.TotalConvertRate,
      })
      break
    case '809':
      dataDic = table.couponRecieveData.dataDic
      timeDim = table.couponRecieveData.timeDim
      for (let i = 0; i < timeDim.length; i++) {
        let l = timeDim[i].split('')
        l.splice(4, 0, '-')
        l.splice(7, 0, '-')
        let ds = Object.keys(dataDic)
        data.push({
          dim: l.join(''),
          times: dataDic[ds[0]][i],
          pop: dataDic[ds[1]][i],
        })
      }
      break
    case '810':
      dataDic = table.couponUsedData.dataDic
      timeDim = table.couponUsedData.timeDim
      for (let i = 0; i < timeDim.length; i++) {
        let l = timeDim[i].split('')
        l.splice(4, 0, '-')
        l.splice(7, 0, '-')
        let ds = Object.keys(dataDic)
        data.push({
          dim: l.join(''),
          times: dataDic[ds[0]][i],
          pop: dataDic[ds[1]][i],
        })
      }
      break
    case '811':
      let _sum = table.couponRemainDataList.reduce((a, b) => b.popCount + a, 0)
      let obj = {
        total: _sum,
      }
      table.couponRemainDataList.sort((a, b) => a.duration - b.duration)
      for (let index = 0; index < table.couponRemainDataList.length; index++) {
        obj[`dim${index + 1}`] = table.couponRemainDataList[index].popCount
      }
      data.push(obj)
      break
    case '812':
      data = table.couponDerivedDataList.map((m) => ({
        shopName: m.shop_shopname_dim,
        userCount: m.user_number,
        consumeAmount: m.measure,
      }))
      break
    default:
      break
  }
  if (!data?.length) return
  let res: any = await exportCouponCon({ ...params, module, data: encodeURIComponent(JSON.stringify(data)) })
  if (res?.bizCode == 1) {
    ElMessageBox.confirm('任务生成成功, 是否前往下载中心?', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      roundButton: true,
      type: 'success',
    }).then(() => {
      window.open($commonJS.getDownLoadUrl(), '_blank')
    })
  } else {
    ElMessage.error(res.msg || '下载失败，请稍后重试！')
  }
}

const table = reactive<any>({
  couponOverviewData: [],
  listLoading: false,
  listLoadingIndex: -1,
  couponeConvertRateData: {
    PlanConvertRate: '',
    TotalConvertRate: '',
  },
  couponRecieveData: null,
  couponUsedData: null,
  couponRemainDataList: [],
  couponRemainDataListDisplay: [],
  couponRemainDataListDisplayColumns: [1, 2, 3, 4, 5, 6, 7].map((item, index) => {
    return {
      prop: `rows${index}`,
      label: `第${index + 1}天`,
    }
  }),
  couponDerivedDataList: [],
})

const getColumnsStyle = (current, total) => {
  if (!current || !total) return {}
  const opacity = current / total
  let styleObj = { background: `rgba(22, 118, 205, ${opacity})` }
  if (opacity > 0.35) {
    styleObj.color = '#fff'
  }
  return styleObj
}

const handleSearch = async (index) => {
  if (table.listLoading) return
  table.listLoading = true
  table.listLoadingIndex = index
  const { dateRange, type, guid } = props.searchQuery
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
    const res: any = await getCouponSummary(para)
    const { couponOverviewData, couponeConvertRateData, couponRecieveData, couponUsedData, couponRemainDataList, couponDerivedDataList } = res?.data
    const { consumeTotal, couponCountTotal, extendConsumeTotal, receiveTotal, shopCountTotal } = couponOverviewData || {}
    table.couponOverviewData = couponOverviewData
      ? [
          { project: '领取卡券总人数', values: receiveTotal },
          { project: '核销卡券总人数', values: consumeTotal },
          { project: '核销卡券总量', values: couponCountTotal },
          { project: '核销卡券店铺数', values: shopCountTotal },
          { project: '卡券衍生消费金额', values: extendConsumeTotal },
        ]
      : []
    table.couponDerivedDataList = couponDerivedDataList || []
    const { planConvertRate, totalConvertRate } = couponeConvertRateData || {}
    table.couponeConvertRateData.PlanConvertRate = planConvertRate ? planConvertRate + '%' : '0%'
    table.couponeConvertRateData.TotalConvertRate = totalConvertRate ? totalConvertRate + '%' : '0%'

    table.couponRecieveData = couponRecieveData || null
    table.couponUsedData = couponUsedData || null
    table.couponRemainDataList = couponRemainDataList || []
    nextTick(() => {
      initReceiveData(couponRecieveData)
      initUsedData(couponUsedData)
      initRemainData(couponRemainDataList)
    })
  } catch (e) {}

  table.listLoading = false
  table.listLoadingIndex = -1
}

const echartsResize = ref(null)

let myChart1: any = null
let myChart2: any = null

const getEchart = (options: any) => {
  const ele = document.getElementById(options.id)
  if (!ele) return
  const myChart = echarts.init(ele)

  function findLongestNumberWidth(numbers, averageCharWidth) {
    let longestWidth = 0

    for (let number of numbers) {
      const currentWidth = String(number).length * averageCharWidth
      if (currentWidth > longestWidth) {
        longestWidth = currentWidth
      }
    }

    return longestWidth
  }

  const nameGap0 = findLongestNumberWidth(options.yAxisData0, 12) || 50
  const nameGap1 = findLongestNumberWidth(options.yAxisData1, 12) || 50

  const formatterValue = (value, allValues) => {
    if (value === 0) return 0
    // 然后，检查是否有一个数超过 10000
    const hasLargeValue = allValues.some((item) => item > 10000)
    // 根据检查结果，决定如何格式化当前值
    if (hasLargeValue) {
      return (value / 10000).toFixed(1) + 'w'
    } else {
      return value
    }
  }

  const option = {
    grid: {
      left: nameGap0 + 20,
      right: nameGap1 + 20,
    },
    tooltip: {
      trigger: 'axis',
      axisPointer: {
        type: 'none',
      },
      backgroundColor: 'rgba(50,50,50,0.7)',
      borderColor: 'transparent',
      borderWidth: 1,
      textStyle: {
        color: 'white',
      },
    },
    legend: {
      data: options.legendData,
    },
    xAxis: {
      type: 'category',
      data: options.xAxisData,
      axisTick: {
        length: 0,
      },
      axisLabel: {
        color: '#444',
      },
      axisLine: {
        color: '#444',
        lineStyle: {
          color: '#E9ECEF',
        },
      },
    },
    yAxis: [
      {
        type: 'value',
        name: options.yAxisName0,
        nameTextStyle: {
          color: '#444',
          align: 'left',
        },
        nameLocation: 'middle',
        axisLabel: {
          show: true,
          color: '#444',
          formatter: function (value) {
            return formatterValue(value, option.series[0].data)
          },
        },
        nameRotate: 90,
        nameGap: nameGap0,
        offset: 0,
        axisLine: {
          show: true,
          color: '#444',
          lineStyle: {
            color: '#E9ECEF',
          },
        },
        axisTick: {
          show: true,
        },
        splitLine: {
          show: false,
        },
      },
      {
        type: 'value',
        name: options.yAxisName1,
        nameTextStyle: {
          color: '#444',
          align: 'left',
        },
        nameLocation: 'middle',
        nameRotate: 90,
        nameGap: nameGap1,
        offset: 0,
        axisLabel: {
          show: true,
          color: '#444',
          formatter: function (value) {
            return formatterValue(value, option.series[1].data)
          },
        },
        axisLine: {
          show: true,
          lineStyle: {
            color: '#E9ECEF',
          },
        },
        splitLine: {
          show: false,
        },
        min: 0,
        max: () => {
          if (options.yAxisData1.length) {
            return Math.max(...options.yAxisData1)
          } else {
            return 0
          }
        },
      },
      {
        type: 'value',
        name: options.yAxisUnitName0,
        nameLocation: 'end',
        position: 'left',
        nameGap: 15,
        nameTextStyle: { color: '#444', align: 'right' },
        axisLine: { show: false },
        axisTick: { show: false },
        splitLine: { show: false },
      },
      {
        type: 'value',
        name: options.yAxisUnitName1,
        nameLocation: 'end',
        position: 'right',
        nameGap: 15,
        nameTextStyle: { color: '#444', align: 'left' },
        axisLine: { show: false },
        axisTick: { show: false },
        splitLine: { show: false },
      },
    ],
    series: [
      {
        yAxisIndex: 0,
        type: 'bar',
        name: options.yAxisName0,
        data: options.yAxisData0,
        barMaxWidth: 30,
        itemStyle: {
          color: '#409eff',
        },
      },
      {
        yAxisIndex: 1,
        type: 'line',
        symbolSize: 8,
        smooth: true,
        name: options.yAxisName1,
        data: options.yAxisData1,
        lineStyle: {
          width: 2,
        },
        itemStyle: {
          color: '#81a650',
        },
        areaStyle: {
          opacity: 1,
          color: {
            colorStops: [
              { offset: 0, color: 'rgba(129,166,80,0)' },
              { offset: 1, color: 'rgba(129,166,80,0.4)' },
            ],
            x: 0,
            y: 1,
            x2: 0,
            y2: 0,
            type: 'linear',
            global: false,
          },
        },
      },
    ],
  }

  myChart.setOption(option)
  return myChart
}

const initEchart = (options: any) => {
  const { dataDic, timeDim } = options.data
  const keys = Object.keys(dataDic)
  const xAxisData = timeDim.map((m) => {
    let l = m.split('')
    l.splice(4, 0, '-')
    l.splice(7, 0, '-')
    return l.join('')
  })
  const yAxisName0 = keys[1]
  const yAxisName1 = keys[0]
  const legendData = [keys[1], keys[0]]
  const yAxisUnitName0 = options.config.yAxisUnitOne
  const yAxisUnitName1 = options.config.yAxisUnitTwo
  const yAxisData0 = dataDic[keys[1]]
  const yAxisData1 = dataDic[keys[0]]
  return getEchart({
    id: options.id,
    legendData,
    xAxisData,
    yAxisName0,
    yAxisName1,
    yAxisUnitName0,
    yAxisUnitName1,
    yAxisData0,
    yAxisData1,
  })
}

const initReceiveData = (data: any) => {
  if (!data) return
  myChart1 = initEchart({
    id: 'qd_data_ct_1',
    data,
    config: {
      yAxisUnitOne: '（人）',
      yAxisUnitTwo: '（次）',
    },
  })
}

const initUsedData = (data: any) => {
  if (!data) return
  myChart2 = initEchart({
    id: 'qd_data_ct_2',
    data,
    config: {
      yAxisUnitOne: '（人）',
      yAxisUnitTwo: '（次）',
    },
  })
}
const initRemainData = (couponRemainDataList: any) => {
  if (!couponRemainDataList?.length) return
  const rowsData = {}
  couponRemainDataList.sort((a, b) => a.duration - b.duration)
  couponRemainDataList.forEach((item, index) => {
    rowsData['rows' + index] = item.popCount
  })
  rowsData['rowstotal'] = couponRemainDataList.reduce((total, cur) => {
    return total + cur.popCount
  }, 0)
  table.couponRemainDataListDisplay = [rowsData]
}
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

watch(
  () => props.mallID,
  () => {
    handleSearch(0)
  }
)

onMounted(() => {
  echartsResize.value = function () {
    myChart1?.resize()
    myChart2?.resize()
  }
  window.addEventListener('resize', echartsResize.value)
})

onUnmounted(() => {
  if (echartsResize.value) {
    window.removeEventListener('resize', echartsResize.value)
  }
})
</script>

<style lang="scss">
.colum-center-box {
  height: 100%;
  text-align: center;
  display: flex;
  flex-direction: column;
  justify-content: center;

  span {
    font-size: 14px;
    color: #666;
  }

  .col {
    color: var(--el-color-primary);
  }

  .large-s {
    font-size: 40px;
  }
}
.eq-datas {
  height: 100%;
}

.my-custom-table {
  .cell {
    line-height: inherit !important;
    padding: 0;
  }
}
</style>
