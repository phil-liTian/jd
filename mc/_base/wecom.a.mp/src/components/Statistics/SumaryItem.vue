<template>
  <div class="sumary-item">
    <div class="sumary-item-content">
      <div class="sumary-top">
        <div class="sumary-total mb-10">
          <span class="item-title">{{ settingData.title }}</span>
          <el-popover v-if="settingData.description" width="200" trigger="hover" :content="settingData.description">
            <template #reference>
              <span class="item-icontip"
                ><el-icon> <Warning /> </el-icon
              ></span>
            </template>
          </el-popover>
        </div>

        <div class="anysic-layout" v-if="loading">
          <div class="content-loading">
            <div class="el-loading-spinner">
              <svg viewBox="25 25 50 50" class="circular">
                <circle cx="50" cy="50" r="20" fill="none" class="path"></circle>
              </svg>
            </div>
          </div>
        </div>

        <div :hidden="loading">
          <div :hidden="noData">
            <div class="sumary-middle">
              <span class="sumary-number">{{ settingData.total }}</span
              ><span class="sumary-text">{{ settingData.unit }}</span>
            </div>

            <div class="sumary-desc" v-if="settingData.remark">{{ settingData.remark }}</div>

            <div class="sumary-chart-layout" :hidden="!settingData.showEchart">
              <div class="sumary-chart" id="wx-chart" ref="wx-chart"></div>
            </div>
          </div>

          <div class="sumary-chart sumary-chart-nodata" v-if="noData">
            <span>暂无数据</span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, onMounted, watch, nextTick, computed } from 'vue'
import { useRoute } from 'vue-router'
// 引入 echarts 核心模块，核心模块提供了 echarts 使用必须要的接口。
import * as echarts from 'echarts/core'
// 引入柱状图图表，图表后缀都为 Chart
import { BarChart, LineChart } from 'echarts/charts'
// 引入提示框，标题，直角坐标系组件，组件后缀都为 Component
import { TitleComponent, TooltipComponent, GridComponent } from 'echarts/components'
// 引入 Canvas 渲染器，注意引入 CanvasRenderer 或者 SVGRenderer 是必须的一步
import { CanvasRenderer } from 'echarts/renderers'
// 注册必须的组件
import { getStatisticsDataApi } from '@/api/wecom/statistics'
import { Warning } from '@element-plus/icons-vue'

echarts.use([TitleComponent, TooltipComponent, GridComponent, BarChart, LineChart, CanvasRenderer])

const route = useRoute()
const mallID = ref(route.query.mallID || 0)
const noData = ref(false)
const loading = ref(true)

interface Props {
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
})

const defaultData = [
  {
    type: 1,
    title: '企微用户总数',
    description: '',
    unit: '人',
    total: 0,
    calcWay: 1,
    remark: '已加入客户联系人',
    showEchart: true,
  },
  {
    type: 2,
    title: '企微用户新增',
    description: '',
    unit: '人',
    total: 0,
    calcWay: 2,
    remark: '已加入客户群',
    showEchart: true,
  },
  {
    type: 3,
    title: '企微用户流失',
    description: '',
    unit: '人',
    total: 0,
    calcWay: 2,
    remark: '',
    showEchart: true,
  },
  {
    type: 4,
    title: '客户净增长',
    description: '',
    unit: '人',
    total: 0,
    calcWay: 2,
    remark: '',
  },
  {
    type: 5,
    title: '注册用户开通企微用户数',
    // title: '企微会员数',
    description: '',
    unit: '人',
    total: 0,
    calcWay: 1,
    remark: '',
  },
  {
    type: 6,
    title: '企微付费会员数',
    description: '',
    unit: '人',
    total: 0,
    calcWay: 1,
    remark: '',
  },
  {
    type: 10,
    title: '企微客户群数',
    description: '',
    unit: '人',
    total: 0,
    calcWay: 1,
    remark: '',
  },
  {
    type: 11,
    title: '群成员数',
    description: '',
    unit: '人',
    total: 0,
    calcWay: 1,
    remark: '已添加客户联系人',
  },
  {
    type: 12,
    title: '群客户数',
    description: '',
    unit: '人',
    total: 0,
    calcWay: 1,
    remark: '',
  },
  {
    type: 13,
    title: '客户退群数', // 暂无
    description: '',
    unit: '人',
    total: 0,
    calcWay: 1,
    remark: '',
  },
  {
    type: 14,
    title: '客户入群人数',
    description: '',
    unit: '人',
    total: 0,
    calcWay: 2,
    remark: '',
  },
  // 额外参与计算
  {
    type: 121,
    title: '客户在群率',
    description: '',
    unit: '%',
    total: 0,
    calcWay: -1,
    remark: '',
  },
]

const settingData: any = ref({})

const searchData = computed({
  get() {
    return props.modelValue
  },
  set() {},
})

const options = {
  tooltip: {
    trigger: 'axis',
    axisPointer: {
      type: 'cross',
      label: {
        backgroundColor: '#6a7985',
      },
    },
  },
  grid: {
    left: '0',
    right: '0',
  },
  xAxis: [
    {
      type: 'category',
      boundaryGap: false,
      data: [],
      axisLine: {
        show: false,
      },
    },
  ],
  yAxis: {
    type: 'value',
    splitLine: { show: false },
    axisLabel: {
      show: false,
    },
  },
  series: [
    {
      name: 'Line 1',
      type: 'line',
      stack: '总量',
      smooth: true,
      lineStyle: {
        color: '#409EFF',
      },
      showSymbol: false,
      areaStyle: {
        color: '#cceafe',
      },
      emphasis: {
        focus: 'series',
      },
      data: [1, 200, 3, 57, 1],
    },
  ],
}

const filterNumber = (num: any) => {
  let reg = /\d{1,3}(?=(\d{3})+$)/g
  return (num + '').replace(reg, '$&,')
}
const areaColor: any = {
  1: '#3BA1FF',
  2: '#A36DEE',
  3: '#43E0CD',
}
const setEchartsData = (data: any) => {
  if (data?.length) {
    options.series[0].data = data
    options.series[0].areaStyle.color = areaColor[searchData.value.type]
    options.series[0].lineStyle.color = areaColor[searchData.value.type]
    const sumOptions = JSON.parse(JSON.stringify(options))
    const wxChart = echarts.init(document.getElementById('wx-chart'))
    wxChart.setOption(sumOptions)
    noData.value = false
  } else {
    noData.value = true
  }
}

// 渲染图表
const getData = async (type: number) => {
  if (!searchData.value.date.length) return

  loading.value = true

  const d = JSON.parse(JSON.stringify(defaultData))
  let targetItem = d.find((item: any) => item.type == type)

  // 额外参与计算
  if (type == 121) {
    // 客户在群率 = 群客户数 / 企微用户总数
    const v1: number = await getCalcData(12)
    const v2: number = await getCalcData(1)
    const v3 = v1 && v2 ? Math.floor(v1 / v2) : 0
    targetItem.total = `${v3}`
    settingData.value = targetItem
    if (v1 && v2) {
      noData.value = false
    } else {
      noData.value = true
    }
  } else {
    const res: any = await getStatisticsDataApi({
      mallId: mallID.value,
      type,
      startTime: searchData.value.date[0],
      endTime: searchData.value.date[1],
    })

    if (res?.bizCode === 1) {
      const result = res.data || {}
      const data: any = []
      result?.rows?.forEach((item, index) => {
        data.push(Math.abs(item.m0))
      })
      // 设置标题
      if (result.settings?.nameCN) {
        targetItem.title = result.settings.nameCN
      }

      // 设置描述
      if (result.description) {
        targetItem.description = result.description
      }

      if (data?.length) {
        let total = 0
        if (targetItem.calcWay === 1) {
          // 取最后一条
          total = data[data.length - 1]
        } else if (targetItem.calcWay === 2) {
          // 累加
          total = data.reduce((prev: any, cur: any) => {
            return prev + cur
          }, 0)
        }
        targetItem.total = filterNumber(total)
        noData.value = false
      } else {
        noData.value = true
      }

      // 计算率(%)
      if (type === 1) {
        // 已加入客户联系人 = 群客户数 / 群成员数
        const v1: number = await getCalcData(12)
        const v2: number = await getCalcData(11)
        const v3 = (v1 && v2 ? Math.floor(v1 / v2) : 0) + '%'
        targetItem.remark = `${v3}${targetItem.remark}`
      } else if (type === 2) {
        // 已加入客户群 = 客户入群数 / 企微用户新增
        const v1: number = await getCalcData(14)
        const v2: number = await getCalcData(2)
        const v3 = (v1 && v2 ? Math.floor(v1 / v2) : 0) + '%'
        targetItem.remark = `${v3}${targetItem.remark}`
      } else if (type === 11) {
        // 已添加客户联系人 = 群客户数 / 群成员数
        const v1: number = await getCalcData(12)
        const v2: number = await getCalcData(11)
        const v3 = (v1 && v2 ? Math.floor(v1 / v2) : 0) + '%'
        targetItem.remark = `${v3}${targetItem.remark}`
      }
      if (targetItem?.showEchart) {
        setEchartsData(data)
      }
      settingData.value = targetItem
    } else {
      noData.value = true
    }
  }
  loading.value = false
}

// 获取值
const getCalcData = (type: number) => {
  return new Promise(async (resolve, reject) => {
    const d = JSON.parse(JSON.stringify(defaultData))
    const targetItem = d.find((item: any) => item.type == type)
    const res: any = await getStatisticsDataApi({
      mallId: mallID.value,
      type,
      startTime: searchData.value.date[0],
      endTime: searchData.value.date[1],
    })
    if (res?.bizCode === 1) {
      const result = res.data || {}
      const data = result?.rows?.map((item: any) => Math.abs(item.m0))
      if (data?.length) {
        let total = 0
        if (targetItem.calcWay === 1) {
          // 取最后一条
          total = data[data.length - 1]
        } else if (targetItem.calcWay === 2) {
          // 累加
          total = data.reduce((prev: any, cur: any) => {
            return prev + cur
          }, 0)
        }
        resolve(total)
      } else {
        resolve(0)
      }
    } else {
      resolve(0)
    }
  })
}

watch(
  () => searchData.value,
  async (value) => {
    await nextTick()
    getData(value.type)
  },
  {
    immediate: true,
    deep: true,
  }
)

onMounted(() => {})
</script>

<style lang="scss" scoped>
.anysic-layout {
  width: 100%;
  height: 130px;

  .content {
    text-align: center;
    margin: 0 auto;

    .text {
      margin-top: 10px;
      color: #999;
    }
  }

  .content-loading {
    position: relative;
    height: 130px;
  }
}

.sumary-middle {
  margin-top: 5px;
}

.sumary-desc {
  margin-top: 5px;
  font-size: 14px;
  color: #909399;
}

.sumary-item {
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  flex: 1;
  padding: 20px 30px;
  border: 1px solid #e4e7ed;
  border-radius: 4px !important;
  margin-left: 14px;
  margin-bottom: 20px;
  min-width: 200px;

  .sumary-item-content {
    height: 160px;
    overflow: hidden;
  }

  .sumary-total {
    display: flex;
    justify-content: space-between;
  }

  .sumary-chart-layout {
    overflow: hidden;
    margin-top: 16px;
  }

  .sumary-chart {
    width: 302px;
    height: 70px;
  }

  .sumary-chart-nodata {
    text-align: center;
    color: #909399;
    margin: auto;

    span {
      margin-top: 40px;
      display: inline-block;
      padding-top: 40px;
      background: transparent url(/@pic/sp_mall/66x32f60-0cc7-44f0-84a7-abecd5897233.png) no-repeat center top;
      background-size: 47px 33px;
      font-size: 10px;
    }
  }

  .item-tip {
    display: inline-block;
    width: 16px;
    height: 16px;
    text-align: center;
    line-height: 14px;
    border: 1px solid #c0c4cc;
    color: #c0c4cc;
    cursor: pointer;
    font-size: 13px;
    border-radius: 50% !important;
  }

  .item-icontip {
    color: #c0c4cc;
    cursor: pointer;
    font-size: 18px;
  }

  .item-title {
    color: #909399;
    font-size: 14px;
  }

  .sumary-number {
    font-size: 28px;
    color: #303133;
    margin-right: 5px;
    font-weight: bold;
  }

  .sumary-percent {
    display: flex;
    justify-content: space-between;
    align-items: center;

    .bottom-line {
      display: flex;
      align-items: center;

      .line-text {
        font-size: 14px;
        color: #909399;
      }

      .line-number {
        font-size: 14px;
        color: #303133;
        margin-left: 2px;
      }
    }
  }

  .sumary-text {
    font-size: 14px;
    color: #303133;
  }

  .line-greenicon {
    display: inline-block;
    width: 0;
    height: 0;
    margin-top: 6px;
    border-width: 5px;
    border-style: solid;
    border-color: #67c23a transparent transparent transparent;
  }

  .line-redicon {
    display: inline-block;
    width: 0;
    height: 0;
    margin-top: 6px;
    border-width: 5px;
    border-style: solid;
    border-color: #f56c6c transparent transparent transparent;
  }
}

.hidden {
  visibility: hidden;
}
</style>
