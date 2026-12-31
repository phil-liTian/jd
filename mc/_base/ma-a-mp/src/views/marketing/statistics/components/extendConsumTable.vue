<template>
  <div class="eq-box" style="width: 100%">
    <div class="eq-head">
      <span>会员消费数据</span>
    </div>
    <div class="eq-body">
      <el-table :data="table.memberDataDto" :height="maxHeight" stripe border v-loading="table.listLoading">
        <el-table-column
          v-for="(item, index) in table.memberDataDtoColumn"
          :key="index"
          :prop="item.prop"
          :label="item.label"
          sortable
          min-width="110"
        ></el-table-column>
      </el-table>
    </div>
  </div>
  <div class="eq-box">
    <div class="eq-head">
      <span>消费业态分布</span>
    </div>
    <div class="eq-body">
      <el-table :data="table.commercialDataListDto" :height="maxHeight" stripe border v-loading="table.listLoading">
        <el-table-column prop="commercial" label="消费业态" sortable min-width="110" show-overflow-tooltip></el-table-column>
        <el-table-column prop="pop" label="消费人数" sortable min-width="110"></el-table-column>
        <el-table-column prop="times" label="消费笔数" sortable min-width="110"></el-table-column>
        <el-table-column prop="amount" label="消费金额" sortable min-width="110"></el-table-column>
        <el-table-column prop="price" label="会员笔单价" sortable min-width="110"></el-table-column>
      </el-table>
    </div>
  </div>
  <div class="eq-box">
    <div class="eq-head">
      <span>消费店铺分布</span>
    </div>
    <div class="eq-body">
      <el-table :data="table.shopDataListDto" :height="maxHeight" stripe border v-loading="table.listLoading">
        <el-table-column prop="shopname" label="消费店铺" sortable min-width="110" show-overflow-tooltip></el-table-column>
        <el-table-column prop="pop" label="消费人数" sortable min-width="110"></el-table-column>
        <el-table-column prop="times" label="消费笔数" sortable min-width="110"></el-table-column>
        <el-table-column prop="amount" label="消费金额" sortable min-width="110"></el-table-column>
        <el-table-column prop="price" label="会员笔单价" sortable min-width="110"></el-table-column>
      </el-table>
    </div>
  </div>
  <div class="eq-box">
    <div class="eq-head">
      <span>停车缴费数据</span>
    </div>
    <div class="eq-body">
      <div class="eq-datas" id="qd_data_ect_1" v-loading="table.listLoading"></div>
    </div>
  </div>
  <div class="eq-box">
    <div class="eq-head">
      <span>线上活跃数据</span>
    </div>
    <div class="eq-body">
      <div class="eq-datas" id="qd_data_ect_2" v-loading="table.listLoading"></div>
    </div>
  </div>
</template>

<script lang="ts" setup>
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

const props = defineProps<{
  maxHeight: number | string
  projectID: number | string
  mallID: number | string
  planID: number | string
  planDetail: any
  searchQuery: any
}>()

const table = reactive({
  activeDataDto: null,
  memberDataDto: null,
  memberDataDtoColumn: [],
  parkDataDto: null,
  commercialDataListDto: [],
  shopDataListDto: [],
  listLoading: false,
})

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
      bottom: 10,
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
        // name: options.yAxisName0,
        // nameTextStyle: {
        //   color: '#444',
        //   align: 'left',
        // },
        // nameLocation: 'middle',
        // nameRotate: 90,
        // nameGap: nameGap0,
        offset: 0,
        axisLabel: {
          show: true,
          color: '#444',
          formatter: function (value) {
            return formatterValue(value, option.series[0].data)
          },
        },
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
        // name: options.yAxisName1,
        // nameTextStyle: {
        //   color: '#444',
        //   align: 'left',
        // },
        // nameLocation: 'middle',
        // nameRotate: 90,
        // nameGap: nameGap1,
        offset: 0,
        axisLabel: {
          show: options.yAxisData1.length > 0,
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
          console.log('options.yAxisData1.length:', options.yAxisData1.length)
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

const getEchart1 = (options: any) => {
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
      right: nameGap0 + 20,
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
      show: false,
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
        offset: 0,
        axisLabel: {
          show: true,
          color: '#444',
          formatter: function (value) {
            return formatterValue(value, option.series[0].data)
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
    ],
    series: [
      {
        type: 'line',
        symbolSize: 8,
        smooth: true,
        name: options.yAxisName0,
        data: options.yAxisData0,
        lineStyle: {
          width: 2,
        },
        itemStyle: {
          color: '#3aa0ff',
        },
        areaStyle: {
          opacity: 1,
          color: {
            colorStops: [
              { offset: 0, color: 'rgba(64,158,255,0)' },
              { offset: 1, color: 'rgba(64,158,255,0.4)' },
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
  const yAxisName0 = keys[0]
  const yAxisName1 = keys[1]
  const legendData = [keys[0], keys[1]]
  const yAxisUnitName0 = options.config.yAxisUnitOne
  const yAxisUnitName1 = options.config.yAxisUnitTwo
  const yAxisData0 = dataDic[keys[0]]
  const yAxisData1 = dataDic[keys[1]]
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

const initEchart1 = (options: any) => {
  const { dataDic, timeDim } = options.data
  const keys = Object.keys(dataDic)
  const xAxisData = timeDim.map((m) => {
    let l = m.split('')
    l.splice(4, 0, '-')
    l.splice(7, 0, '-')
    return l.join('')
  })
  const yAxisName0 = keys[0]
  // const yAxisName1 = keys[0]
  const legendData: any = [] //keys[0]
  const yAxisUnitName0 = options.config.yAxisUnitOne
  // const yAxisUnitName1 = options.config.yAxisUnitTwo
  const yAxisData0 = dataDic[keys[0]]
  // const yAxisData1 = dataDic[keys[0]]
  return getEchart1({
    id: options.id,
    legendData,
    xAxisData,
    yAxisName0,
    // yAxisName1,
    yAxisUnitName0,
    // yAxisUnitName1,
    yAxisData0,
    // yAxisData1,
  })
}

const handleSearch = async () => {
  if (table.listLoading) return
  table.listLoading = true
  const { dateRange, type, guid } = props.searchQuery
  const para: any = {
    mallID: props.mallID,
    planID: props.planID,
    type,
    startDate: dateRange[0],
    endDate: dateRange[1],
    guid,
  }
  try {
    const res: any = await getConsumeExtends(para)
    const { activeDataDto, memberDataDto, parkDataDto, commercialDataListDto, shopDataListDto } = res?.data
    table.commercialDataListDto = commercialDataListDto || []
    table.shopDataListDto = shopDataListDto || []
    table.parkDataDto = parkDataDto || null
    table.activeDataDto = activeDataDto || null
    nextTick(() => {
      initParkData(parkDataDto)
      initActiveData(activeDataDto)
      initMemberData(memberDataDto)
    })
  } catch (e) {}

  table.listLoading = false
}

const initParkData = (data: any) => {
  if (!data) return
  myChart1 = initEchart({
    id: 'qd_data_ect_1',
    data,
    config: {
      yAxisUnitOne: '（人）',
      yAxisUnitTwo: '（元）',
    },
  })
}
const initActiveData = (data: any) => {
  if (!data) return
  myChart2 = initEchart1({
    id: 'qd_data_ect_2',
    data,
    config: {
      yAxisUnitOne: '（人）',
      yAxisUnitTwo: '',
    },
  })
}

const initMemberData = (data: any) => {
  if (!data) return
  const { dataDic, timeDim, columns } = data
  let result: any = []
  timeDim.forEach((item, index) => {
    let obj: any = {
      g0: item,
    }
    columns.forEach((item2, index2) => {
      obj[`m${index2}`] = dataDic[item2][index]
    })
    result.push(obj)
  })
  const columnsArr = columns.map((item, index) => {
    return {
      prop: `m${index}`,
      label: item,
    }
  })
  table.memberDataDtoColumn = columnsArr.length
    ? [
        {
          prop: 'g0',
          label: '事件发生时间',
        },
        ...columnsArr,
      ]
    : []

  table.memberDataDto = result
}

watch(
  () => props.searchQuery,
  (val) => {
    if (Object.keys(val).length) {
      handleSearch()
    }
  },
  {
    immediate: true,
  }
)
watch(
  () => props.mallID,
  () => {
    handleSearch()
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
.eq-datas-t {
  text-align: center;
}
</style>
