<template>
  <div class="app-box">
    <div class="app-box-title anysic-box-title">
      <topBartit :page-data="{ tit: '趋势分析', index: 3 }" @chooseDate="handleDateChange"></topBartit>
    </div>
    <div class="app-box-con">
      <div class="anysic-box-con">
        <div class="anysic-tab">
          <span :class="type == item.type ? 'tab-item active' : 'tab-item'" v-for="(item, index) in tabs" :key="item.type" @click="tabsHandle(index)">
            {{ item.name }}
          </span>
        </div>
        <div class="anysic-tabcon">
          <div class="anysic-layout" v-if="loading">
            <div class="content-loading">
              <div class="el-loading-spinner">
                <svg viewBox="25 25 50 50" class="circular">
                  <circle cx="50" cy="50" r="20" fill="none" class="path"></circle>
                </svg>
              </div>
            </div>
          </div>
          <div class="anysic-layout" v-if="!hasData">
            <div class="content">
              <img src="/@pic/sp_mall/6aw3p678-6255-4f35-8a49-047c9536f6f0.png" />
              <div class="text">
                {{ msg }}
              </div>
            </div>
          </div>
          <div class="anysic-in" style="min-wdith: 100%; width: 100%" :hidden="!hasData">
            <div id="echartscontainer" ref="echartscontainer" style="width: 100%; height: 355px"></div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
// 引入 echarts 核心模块，核心模块提供了 echarts 使用必须要的接口。
import * as echarts from 'echarts/core'
// 引入柱状图图表，图表后缀都为 Chart
import { BarChart, LineChart } from 'echarts/charts'
// 引入提示框，标题，直角坐标系组件，组件后缀都为 Component
import { TitleComponent, TooltipComponent, GridComponent, LegendComponent } from 'echarts/components'
// 引入 Canvas 渲染器，注意引入 CanvasRenderer 或者 SVGRenderer 是必须的一步
import { CanvasRenderer } from 'echarts/renderers'

import { dayjs } from 'element-plus'

import { getStatisticsDataApi } from '@/api/wecom/statistics'
import topBartit from './topBartit.vue'

// 注册必须的组件
echarts.use([TitleComponent, TooltipComponent, GridComponent, BarChart, LineChart, CanvasRenderer, LegendComponent])
export default {
  name: 'Anysic',
  components: {
    topBartit,
  },
  props: {
    tabs: {
      type: Array,
      default: () => {
        return []
      },
    },
  },
  data() {
    return {
      loading: false,
      // tabs: [],
      options: {
        color: ['#409EFF', '#91cc75'],
        tooltip: {
          trigger: 'axis',
          axisPointer: {
            // 坐标轴指示器，坐标轴触发有效
            type: 'line', // 默认为直线，可选为：'line' | 'shadow'
          },
          label: {
            backgroundColor: '#6a7985',
          },
        },
        legend: {
          top: 30,
          data: [],
        },
        grid: {
          top: 80,
          bottom: 50,
        },
        xAxis: {
          type: 'category',
          data: [],
          boundaryGap: false, //两边留白
          axisLine: {
            show: false,
          },
        },
        yAxis: {
          type: 'value',
          boundaryGap: false, //两边留白
          axisLine: {
            show: false,
          },
        },
        series: [
          {
            name: '',
            data: [],
            type: 'line',
            smooth: true,
            areaStyle: {
              color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
                {
                  offset: 0,
                  color: '#cceafe',
                },
                {
                  offset: 1,
                  color: '#fff',
                },
              ]),
            },
          },
        ],
      },
      cloneOptions: {},
      type: -1,
      startTime: '',
      endTime: '',
      hasData: false,
      isHasPermission: true,
      msg: '暂无数据',
      mallId: 0,
    }
  },
  created() {
    this.mallId = this.$route.query.mallID
    this.tabsHandle(0)
  },
  methods: {
    handleDateChange(e) {
      this.startTime = e[0]
      this.endTime = e[1]
      this.getStatisticsDataApiData()
    },
    async getStatisticsDataApiData() {
      if (!this.startTime || !this.endTime) return

      this.loading = true
      const res = await getStatisticsDataApi({ mallId: this.mallId, type: this.type, startTime: this.startTime, endTime: this.endTime })
      if (res.bizCode == 1) {
        let result = res.data
        if (result.rows?.length) {
          this.hasData = true
          let rows = result.rows
          let columns = result.columns
          let data = []
          let xdata = []
          let legendData = columns[1]?.title
          rows.forEach((item, index) => {
            xdata.push(item.g0)
            data.push(item.m0)
          })

          var cloneOption = JSON.parse(JSON.stringify(this.options))
          cloneOption.xAxis.data = xdata
          cloneOption.legend.data = []
          cloneOption.legend.data.push(legendData)
          cloneOption.series[0].name = legendData
          cloneOption.series[0].data = data
          this.cloneOptions = cloneOption
          setTimeout(() => {
            var myChart = echarts.init(document.getElementById('echartscontainer'))
            var options = JSON.parse(JSON.stringify(this.cloneOptions))
            myChart.clear()
            myChart.setOption(options)
            this.loading = false
          }, 100)

          // if (this.type == 1) {
          //   debugger
          //   var cloneOption = JSON.parse(JSON.stringify(this.options))
          //   cloneOption.xAxis.data = xdata
          //   cloneOption.legend.data = []
          //   cloneOption.legend.data.push(legendData)
          //   cloneOption.series[0].name = legendData
          //   cloneOption.series[0].data = data
          //   this.cloneOptions = cloneOption
          //   setTimeout(() => {
          //     var myChart = echarts.init(document.getElementById('echartscontainer'))
          //     var options = JSON.parse(JSON.stringify(this.cloneOptions))
          //     console.log(options)
          //     myChart.clear()
          //     myChart.setOption(options)
          //     this.loading = false
          //   }, 100)
          // } else if (this.type == 2) {
          //   var cloneOption = JSON.parse(JSON.stringify(this.cloneOptions))
          //   cloneOption.legend.data.push(legendData)
          //   let xAxisData = cloneOption.xAxis.data
          //   let newXAxisData = []
          //   xAxisData.forEach((item) => {
          //     let newItem = parseInt(item.replace('-', '').replace('-', ''))
          //     newXAxisData.push(newItem)
          //   })
          //   xdata.forEach((item) => {
          //     let newItem = parseInt(item.replace('-', '').replace('-', ''))
          //     newXAxisData.push(newItem)
          //   })

          //   let newArr = [...new Set(newXAxisData)]
          //   let newArrSort = newArr.sort()
          //   let newSeries = []
          //   let seriesData = cloneOption.series[0].data
          //   newArrSort.forEach((item, index) => {
          //     let t = false
          //     let i = 0
          //     xAxisData.forEach((item2, index2) => {
          //       let newItem = parseInt(item2.replace('-', '').replace('-', ''))
          //       if (item == newItem) {
          //         t = true
          //         i = index2
          //       }
          //     })
          //     if (t) {
          //       newSeries.push(seriesData[i])
          //     } else {
          //       newSeries.push(0)
          //     }
          //   })

          //   let newSeriesXdata = []
          //   newArrSort.forEach((item, index) => {
          //     let t = false
          //     let i = 0
          //     xdata.forEach((item2, index2) => {
          //       let newItem = parseInt(item2.replace('-', '').replace('-', ''))
          //       if (item == newItem) {
          //         t = true
          //         i = index2
          //       }
          //     })
          //     if (t) {
          //       newSeriesXdata.push(data[i])
          //     } else {
          //       newSeriesXdata.push(0)
          //     }
          //   })
          //   console.log(newSeriesXdata)
          //   let newArrSortFomart = []
          //   newArrSort.forEach((item) => {
          //     let newItem = item.toString()
          //     let newStr = newItem.substr(0, 4) + '-' + newItem.substr(4, 2) + '-' + newItem.substr(6, 2)
          //     newArrSortFomart.push(newStr)
          //   })
          //   cloneOption.xAxis.data = newArrSortFomart
          //   cloneOption.series[0].data = newSeries
          //   let o = JSON.parse(JSON.stringify(cloneOption.series[0]))
          //   o.name = legendData
          //   o.data = newSeriesXdata
          //   cloneOption.series.push(o)
          //   this.cloneOptions = cloneOption
          //   setTimeout(() => {
          //     var myChart = echarts.init(document.getElementById('echartscontainer'))
          //     var options = JSON.parse(JSON.stringify(this.cloneOptions))
          //     console.log(options)
          //     myChart.clear()
          //     myChart.setOption(options)
          //     this.loading = false
          //   }, 100)
          // } else {
          //   var cloneOption = JSON.parse(JSON.stringify(this.options))
          //   cloneOption.xAxis.data = xdata
          //   cloneOption.legend.data = []
          //   cloneOption.legend.data.push(legendData)
          //   cloneOption.series[0].name = legendData
          //   cloneOption.series[0].data = data
          //   this.cloneOptions = cloneOption
          //   setTimeout(() => {
          //     var myChart = echarts.init(document.getElementById('echartscontainer'))
          //     var options = JSON.parse(JSON.stringify(this.cloneOptions))
          //     console.log(options)
          //     myChart.clear()
          //     myChart.setOption(options)
          //     this.loading = false
          //   }, 100)
          // }
        } else {
          this.loading = false
          this.hasData = false
        }
      } else {
        this.loading = false
        this.hasData = false
      }
    },
    tabsHandle(index) {
      this.type = this.tabs[index].type
      this.getStatisticsDataApiData()
    },
  },
}
</script>
<style scoped lang="scss">
.anysic-titleleft {
  font-size: 16px;
}

.anysic-box-title {
  line-height: 40px;
  border-bottom: 0 none;
  padding: 0px 15px;

  .title-item {
    color: #303133;
    font-size: 14px;
    margin: 0px 10px;
    cursor: pointer;
  }

  .date-item {
    margin-right: 0px;
  }

  .active {
    color: #409eff;
  }
}

.anysic-box-con {
  display: flex;
  border: 1px solid #e4e7ed;
  border-radius: 4px !important;
  flex: 1;

  .anysic-tab {
    min-width: 90px;

    .tab-item {
      display: block;
      width: 140px;
      min-height: 30px;
      text-align: center;
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 14px;
      color: #303133;
      margin: 14px 10px;
      word-break: break-all;
      padding: 5px 10px;
      cursor: pointer;

      &.active {
        color: #fff;
        background: #409eff;
        border-radius: 18px !important;
      }
    }
  }

  .anysic-tabcon {
    border-left: 1px solid #e4ede7;
    flex-grow: 1;
    height: 355px;
    overflow: hidden;
  }
}

.anysic-layout {
  width: 100%;
  height: 355px;

  .content {
    text-align: center;
    margin: 0 auto;
    padding-top: 120px;

    .text {
      margin-top: 10px;
      color: #999;
    }
  }

  .content-loading {
    position: relative;
    height: 335px;
  }
}

.anysic-in div {
  width: 100% !important;
}

.hidden {
  visibility: hidden;
}

:deep .el-range-separator {
  width: 8% !important;
}

.app-box-con {
  padding: 20px 15px;
}
</style>
