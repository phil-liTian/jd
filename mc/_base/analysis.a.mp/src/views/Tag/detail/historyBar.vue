<template>
  <div class="history-bar">
    <h3>标签更新趋势</h3>
    <div class="temp-main">
      <div class="temp-main-head">
        <extDatetime
          :proptimeidx="0"
          :key="extDatetimeKey1"
          :propDate="chartTime"
          @timechange="
            item => {
              timechange(0, item)
            }
          "
        />
        <div class="head-r" v-if="barData.length > 0">
          <div class="actions">
            <distributionActions @pagingChange="pagingChange" @downExcel="downExcel" />
          </div>
        </div>
      </div>
      <div class="nodata dis_flex_center" v-if="barData.length == 0">
        <div>
          <img src="assets/images/nodata-bg.png" alt />
          <span>暂无数据</span>
        </div>
      </div>
      <div v-else-if="barData.length" style="height: 420px;padding-bottom:30px" :key="chartKey">
        <div ref="echartitem" style="width: 100%; height: calc(100% - 20px)"></div>
        <div class="drill" v-if="clickItem">
          <span class="card" @click="toCard">卡片</span>
          <span>></span>
          <span>{{ clickItem.name }}</span>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import { getTagHistoryResults } from '@/api/bi'
import { postLabelMirrorDistribution } from '@/api/tagtree'
import { downloadExcel_tagDetail } from '@/components/chartBox/downExcel.js'
import distributionActions from '@/views/Tag/components/distributionActions.vue'

let myChart = ''
export default {
  props: ['propinfo', 'chartColor'],
  data() {
    return {
      barData: [],
      extDatetimeKey1: 0,
      chartTime: [{ start: '', end: '', mode: 'Absolute' }],
      chartData: {
        option: null,
      },
      chartKey: 0,
      clickItem: '',

      paging: {
        top: 25,
        alias: 'value',
        direction: 'asc',
      },
    }
  },
  components: { distributionActions },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      pageunit: state => state.pageunit,
    }),
    showColumns() {
      const tags = new Set()
      tags.add({ prop: 'tagvalue', label: '标签值' })
      this.barData.forEach(item => {
        tags.add({ prop: item.cycleDay, label: item.cycleDay })
      })
      return Array.from(tags)
    },
    showTableData() {
      let list = []
      this.barData.forEach(x => {
        x.tags.forEach(c => {
          const tagvalue = c.group == c.value ? c.group : c.group + ':' + c.value
          let findItem = list.find(t => t.tagvalue == tagvalue)
          if (findItem) {
            findItem[x.cycleDay] = c.count
            findItem[x.cycleDay + '_userCoverage'] = c.userCoverage
          } else {
            let newItem = { tagvalue }
            newItem[x.cycleDay] = c.count
            newItem[x.cycleDay + '_userCoverage'] = c.userCoverage
            list.push(newItem)
          }
        })
      })

      return list
    },
  },
  async created() {
    this.initChartTime()
    this.getHistoryResults()
  },
  methods: {
    initChartTime() {
      let timerange = { end: this.moment().format('YYYY-MM-DD'), mode: 'Absolute' }
      if (this.propinfo.mirroredOn) {
        timerange.end = this.moment(this.propinfo.mirroredOn).format('YYYY-MM-DD')
      }
      if (!this.propinfo.triggerRule.triggerOn) {
        timerange.start = this.moment(timerange.end)
          .add(-14, 'day')
          .format('YYYY-MM-DD')
      } else if (this.propinfo.triggerRule.triggerOn.unit == 'day') {
        timerange.start = this.moment(timerange.end)
          .add(-14, 'day')
          .format('YYYY-MM-DD')
      } else if (this.propinfo.triggerRule.triggerOn.unit == 'week') {
        timerange.start = this.moment(timerange.end)
          .add(-3, 'month')
          .format('YYYY-MM-DD')
      } else if (this.propinfo.triggerRule.triggerOn.unit == 'month') {
        timerange.start = this.moment(timerange.end)
          .add(-12, 'month')
          .format('YYYY-MM-DD')
      } else if (this.propinfo.triggerRule.triggerOn.unit == 'year') {
        timerange.start = this.moment(timerange.end)
          .add(-3, 'year')
          .format('YYYY-MM-DD')
      }
      this.chartTime[0] = timerange
    },
    async getHistoryResults() {
      const param = {
        labelID: this.propinfo.id,
        start: '2024-12-10',
        end: '2024-12-25',
        actor: this.propinfo.actor,
        paging: this.paging,
      }

      if (this.chartTime && this.chartTime[0].mode == 'Absolute') {
        param.start = this.chartTime[0].start
        param.end = this.chartTime[0].end
      } else {
        let showtime = this.$commJs1.getshowdata(this, this.chartTime[0]).split('~')
        param.start = showtime[0]
        param.end = showtime[1]
      }

      this.$emit('time-change', { chartTime: [param.start, param.end], paging: this.paging, checkAll: true })

      let res = await getTagHistoryResults(param)
      let list = res.data
      let totalTableData = list
      totalTableData.forEach(x => {
        x.showupdatetime = x.updateTime
        if (x.stage != 'Success') {
          x.count = 0
          x.showupdatetime = ''
        }
      })
      this.loading = false
      this.barData = totalTableData
      this.buildChartDataAndOption()
    },
    async timechange(idx, item) {
      this.chartTime[idx] = item
      this.extDatetimeKey1++
      this.getHistoryResults()
    },
    buildChartDataAndOption() {
      const xAxisData = this.barData.map(x => x.cycleDay)
      const allTags = [...new Set(this.barData.flatMap(item => item.tags.map(tag => tag.group)))]

      const series = allTags.map(tagValue => {
        return {
          name: tagValue,
          type: 'bar',
          stack: 'total',
          data: this.barData.map(item => {
            const tag = item.tags.find(t => t.group === tagValue)
            return tag ? tag.count : 0
          }),
        }
      })

      this.chartData.option = {
        grid: {
          top: 50,
          bottom: 50,
          right: 20,
          left: 100,
        },
        legend: {
          show: false,
          top: 10,
          type: 'scroll',
        },
        tooltip: {
          trigger: 'axis',
          axisPointer: {
            type: 'shadow',
          },
        },
        barMaxWidth: 40,
        color: this.chartColor,
        xAxis: {
          show: true,
          type: 'category',
          data: xAxisData,
          axisLabel: {
            color: '#444',
            overflow: 'truncate',
          },
          axisLine: {
            show: true,
            lineStyle: {
              color: '#E9ECEF',
            },
          },
          axisTick: {
            show: false,
          },
        },
        yAxis: {
          show: true,
          type: 'value',
          axisLabel: {
            show: true,
            color: '#444',
          },
          axisLine: {
            show: true,
            lineStyle: {
              color: '#E9ECEF',
            },
          },
          axisTick: {
            show: false,
          },
          splitLine: {
            show: true,
            lineStyle: {
              type: 'dotted',
              color: '#E9ECEF',
            },
          },
        },
        series: series,
      }

      this.chartHeight = this.barData.length == 0 ? '100px' : '400px'
      this.chartKey++
      this.$nextTick(() => {
        this.drawChart()
      })
    },
    buildChartDataAndOption2() {
      const xAxisData = this.barData.map(x => x.value)
      const series = {
        type: 'bar',
        data: this.barData.map(x => {
          return x.count || 0
        }),
      }
      this.chartData.option = {
        grid: {
          top: 50,
          bottom: 50,
          right: 20,
          left: 100,
        },
        legend: {
          show: false,
          top: 10,
          type: 'scroll',
        },
        tooltip: {
          trigger: 'axis',
          axisPointer: {
            type: 'shadow',
          },
        },
        barMaxWidth: 40,
        color: this.chartColor,
        xAxis: {
          show: true,
          type: 'category',
          data: xAxisData,
          axisLabel: {
            color: '#444',
            overflow: 'truncate',
          },
          axisLine: {
            show: true,
            lineStyle: {
              color: '#E9ECEF',
            },
          },
          axisTick: {
            show: false,
          },
        },
        yAxis: {
          show: true,
          type: 'value',
          axisLabel: {
            show: true,
            color: '#444',
          },
          axisLine: {
            show: true,
            lineStyle: {
              color: '#E9ECEF',
            },
          },
          axisTick: {
            show: false,
          },
          splitLine: {
            show: true,
            lineStyle: {
              type: 'dotted',
              color: '#E9ECEF',
            },
          },
        },
        series: series,
      }

      this.chartHeight = this.barData.length == 0 ? '100px' : '400px'
      this.chartKey++
      this.$nextTick(() => {
        this.drawChart()
      })
    },
    onRedirectList(row) {
      let query = {
        id: this.propinfo.id,
        reference: 'cdp_segment_mirror',
        cycleDay: row.cycleDay,
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/cdp/entityList/${this.$route.params.projectID}/${this.propinfo.actor}`,
        hash: this.$commonJs.setUrl(query),
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href)
    },
    onRedirectionInsight(row) {},
    async getHistoryMirrorResults({ cycleDay }) {
      const param = {
        labelID: this.propinfo.id,
        cycleDay: cycleDay,
        paging: this.paging,
      }

      const clickRow = {
        group: this.clickItem.seriesName,
      }
      this.$emit('time-change', { chartTime: [cycleDay, cycleDay], paging: this.paging, checkAll: false, clickRow })
      let res = await postLabelMirrorDistribution(param)
      let list = res.data
      let totalTableData = list

      this.loading = false
      this.barData = totalTableData
      this.buildChartDataAndOption2()
    },
    async timechange(idx, item) {
      this.chartTime[idx] = item
      this.extDatetimeKey1++
      this.getHistoryResults()
    },
    drawChart() {
      if (!this.$refs['echartitem']) {
        return false
      }
      if (myChart) {
        myChart.dispose()
      }
      myChart = this.$echarts.init(this.$refs['echartitem'], null, { renderer: 'svg' })
      myChart.setOption(this.chartData.option)
      myChart.on('click', params => {
        if (params && params.event && params.event.type == 'click' && !this.clickItem) {
          // 点击钻取
          this.clickItem = params
          this.getHistoryMirrorResults({ cycleDay: params.name })
        }
      })
      myChart.resize()
    },
    handleResize() {
      if (myChart) {
        myChart.resize()
      }
    },
    toCard() {
      this.clickItem = ''
      this.getHistoryResults()
    },

    async pagingChange(paging) {
      this.paging = paging
      if (this.clickItem) {
        this.getHistoryMirrorResults({ cycleDay: this.clickItem.name })
      } else {
        this.getHistoryResults()
      }
    },
    downExcel() {
      if (this.clickItem) {
        const tableData = this.barData
        const columns = [
          { prop: 'value', label: '标签值' },
          { prop: 'count', label: '覆盖人数' },
        ]
        downloadExcel_tagDetail('标签更新趋势', tableData, columns, '标签更新趋势')
      } else {
        downloadExcel_tagDetail('标签更新趋势', this.showTableData, this.showColumns, '标签更新趋势')
      }
    },
  },
  mounted() {
    window.addEventListener('resize', this.handleResize)
  },
  beforeDestroy() {
    window.removeEventListener('resize', this.handleResize)
    if (myChart) {
      myChart.dispose()
    }
  },
}
</script>

<style lang="scss" scoped>
.history-bar {
  margin-bottom: 20px;
  padding: 15px;
  .title {
    display: flex;
    align-items: center;
    h2 {
      font-size: 18px;
      color: #244159;
    }
  }
  .temp-main {
    height: 400px;
    .temp-main-head {
      display: flex;
      justify-content: space-between;
      .exportExcel {
        i {
          font-size: 18px;
          padding: 5px;
          margin-right: 5px;
          display: inline-block;
          background: #f2f6fc;
          @include high_color1($highcolor-cheng);
          cursor: pointer;
        }
        .export-excel-wrapper {
          display: inline-block;
        }
      }
    }
  }
  .nodata {
    width: 100%;
    height: calc(100% - 50px);
    text-align: center;
    img {
      display: block;
      width: 80px;
    }
    span {
      display: inline-block;
      padding-left: 15px;
      font-size: 14px;
      margin-top: 5px;
      color: #7b829e;
    }
  }
}
.drill {
  display: flex;
  align-items: center;
  span {
    margin-right: 5px;
  }
  .card {
    @include high_color1($highcolor-cheng);
    cursor: pointer;
  }
}
</style>
<style lang="scss">
.chart-tooltip-btns {
  margin-top: 10px;
  text-align: left;
  display: flex;
  border-top: 1px solid #ccc;
  .btn {
    padding: 10px;
    cursor: pointer;
    &:first-of-type {
      border-right: 1px solid #ccc;
    }
    &:hover {
      @include high_color1($highcolor-cheng);
    }
  }
}
</style>
