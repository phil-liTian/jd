<template>
  <div class="update-trend">
    <div class="title">
      <h2>
        分群更新趋势
        <el-popover popper-class="wenhao-pop" placement="top-start" title="" width="500" trigger="click">
          <div>
            <p>分群执行方式如果是“例行”更新，则该柱图显示最近100次更新的数据（ 最多100个柱子 ）</p>
          </div>
          <i
            class="wenhao iconfont iconwenhao4"
            slot="reference"
            style="margin-left: 5px;margin-right: 0;font-size: 14px;cursor: pointer;font-weight: normal;"
          ></i>
        </el-popover>
      </h2>
    </div>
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
        <div v-if="barData.length > 0 && $commonJs._point('BI_F1008')" class="exportExcel">
          <i class="el-icon-download" @click="downExcel" title="导出 Excel"></i>
        </div>
      </div>
      <div class="nodata dis_flex_center" v-if="barData.length == 0">
        <div>
          <img src="@/assets/images/nodata-bg.png" alt />
          <span>暂无数据</span>
        </div>
      </div>
      <div v-else-if="barData.length" style="height: 400px" :key="chartKey">
        <div ref="echartitem" style="width: 100%; height: 100%;"></div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import { postCdpSegmentMirrorList } from '@/api/cdpapi'
import { Behavior } from '@/script/drowChart/behavior'
import BI_config from '@/utils/config'
import { downloadExcel } from '@/components/chartBox/downExcel.js'

let myChart = ''
export default {
  props: ['detailInfo'],
  name: 'updateTrend',
  data() {
    return {
      barData: [],
      extDatetimeKey1: 0,
      chartTime: [{ start: '', end: '', mode: 'Absolute' }],
      chartoption: {
        chartSetting: {
          type: 'bar',
        },
      },
      chartData: {
        index: 0,
        option: null,
      },
      chartKey: 0,
    }
  },
  components: {},
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      pageunit: state => state.pageunit,
    }),
  },
  async created() {
    this.init()
    this.initChartTime()
    this.barData = await this.getTagHistoryResults(this.chartTime)
    this.buildChartDataAndOption()
  },
  methods: {
    init() {},
    initChartTime() {
      let timerange = { end: this.moment().format('YYYY-MM-DD'), mode: 'Absolute' }
      if (this.detailInfo.mirroredOn) {
        timerange.end = this.moment(this.detailInfo.mirroredOn).format('YYYY-MM-DD')
      }
      if (!this.detailInfo.triggerRule.triggerOn) {
        timerange.start = this.moment(timerange.end)
          .add(-14, 'day')
          .format('YYYY-MM-DD')
      } else if (this.detailInfo.triggerRule.triggerOn.unit == 'day') {
        timerange.start = this.moment(timerange.end)
          .add(-14, 'day')
          .format('YYYY-MM-DD')
      } else if (this.detailInfo.triggerRule.triggerOn.unit == 'week') {
        timerange.start = this.moment(timerange.end)
          .add(-3, 'month')
          .format('YYYY-MM-DD')
      } else if (this.detailInfo.triggerRule.triggerOn.unit == 'month') {
        timerange.start = this.moment(timerange.end)
          .add(-12, 'month')
          .format('YYYY-MM-DD')
      } else if (this.detailInfo.triggerRule.triggerOn.unit == 'year') {
        timerange.start = this.moment(timerange.end)
          .add(-3, 'year')
          .format('YYYY-MM-DD')
      }
      this.chartTime[0] = timerange
    },
    async getTagHistoryResults(chartTime) {
      const param = {
        segmentID: this.$route.params.bookmarkId,
        startDate: '2024-12-10',
        endDate: '2024-12-25',
        paging: {
          size: 10000,
          index: 0,
        },
      }

      if (chartTime[0].mode == 'Absolute') {
        param.startDate = chartTime[0].start
        param.endDate = chartTime[0].end
      } else {
        let showtime = this.$commJs1.getshowdata(this, chartTime[0]).split('~')
        param.startDate = showtime[0]
        param.endDate = showtime[1]
      }
      let res = await postCdpSegmentMirrorList(param)
      let list = res.data.list

      let totalTableData = list
      totalTableData.forEach(x => {
        x.showupdatetime = x.updateTime
        if (x.stage != 'Success') {
          x.count = 0
          x.showupdatetime = ''
        }
      })
      this.loading = false
      return totalTableData
    },
    async timechange(idx, item) {
      this.chartTime[idx] = item
      this.extDatetimeKey1++
      this.barData = await this.getTagHistoryResults(this.chartTime)
      this.buildChartDataAndOption()
    },
    buildChartDataAndOption() {
      let _this = this
      let groupvalue = '总人数'
      let columns = [
        { code: 'cycleDay', alias: 'cycleDay', fullAlias: 'cycleDay', usage: 'Group', title: '更新截止日期' },
        { code: 'count', alias: 'count', fullAlias: 'count', usage: 'Measure', title: groupvalue },
      ]
      this.chartoption.chartSetting = {
        type: 'bar',
        nameEN: '',
        styleSet: {
          direction: 'vertical',
          showXAxis: true,
          enableOptimizexAxis: true,
          showYAxis: true,
          enableSlider: true,
          enableLable: true,
          yAxisLine: true,
          areaYAxis: ['', ''],
          gridLine: 'none',
        },
        themeSet: { chartMainColor: '0', categoryColor: '0' },
        filterSet: {},
        propSet: {
          props: [
            {
              alias: 'count',
              fullAlias: 'count',
              title: groupvalue,
              format: { thousands: false, percent: false, digit: 2 },
            },
          ],
        },
      }

      this.chartData.option = this.barData.length == 0 ? null : Behavior(this, { columns, rows: this.barData }, this.chartoption.chartSetting, {})
      if (this.chartData.option) {
        this.chartData.option.series.forEach(serie => {
          serie.label.formatter = null
        })
        this.chartData.option.yAxis.forEach(yAxis => {
          if (yAxis.axisLabel) {
            yAxis.axisLabel.formatter = null
          }
        })
        this.chartData.option.xAxis.forEach(xAxis => {
          if (xAxis.axisLabel) {
            xAxis.axisLabel.formatter = null
          }
        })
        this.chartData.option.tooltip.formatter = params => {
          let htmls = []
          let html = "<h3 style='font-weight:normal;padding:4px 5px;'>" + params[0].name + '</h3>'
          let span = "<span style='width:6px;height:6px;border-radius:4px;margin:8px 5px 0;float:left;background:" + params[0].color + ";'></span>"
          html += "<div style='padding:2px 0 3px;text-align:left;'>" + span + params[0].seriesName + ' : ' + params[0].value + '&nbsp&nbsp' + '</div>'
          htmls.push(html)

          let btns = ``
          if (this.$commonJs._point('BI_F1005')) {
            btns += `<div class='chart-tooltip-btns'><span class='btn' data-action='detail'>查看用户明细</span>`
          }
          if (this.$commonJs._point('BI_F1006')) {
            btns += `<span class='btn' data-action='portrait'>查看用户画像</span></div>`
          }
          if (this.$commonJs._point('BI_F1005') || this.$commonJs._point('BI_F1006')) {
            htmls.push(btns)
          }

          return "<div style='max-height:300px;overflow-y:auto;padding:5px;border-radius:4px;'>" + htmls.join('') + '</div>'
        }

        // 使用原生JavaScript添加事件监听器
        document.addEventListener('click', event => {
          if (event.target && event.target.classList.contains('btn') && event.target.getAttribute('data-action') === 'detail') {
            this.onRedirectList()
          }
          if (event.target && event.target.classList.contains('btn') && event.target.getAttribute('data-action') === 'portrait') {
            this.onRedirectionInsight()
          }
        })
      }
      this.chartoption.chartSetting.propSet = null

      this.chartHeight = this.barData.length == 0 ? '100px' : '300px'
      this.chartKey++
      setTimeout(() => {
        this.drawChart()
      }, 100)
    },
    onRedirectList() {
      let query = {
        id: this.detailInfo.id,
        reference: 'cdp_segment_mirror',
        // cycleDay: row.cycleDay,
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/cdp/entityList/${this.$route.params.projectID}/${this.detailInfo.actor}`,
        hash: this.$commonJs.setUrl(query),
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href)
    },
    onRedirectionInsight(row) {},
    downExcel() {
      const opts = {
        styleSet: {
          enablePivot: 'close',
          aggregation: 'none',
        },
      }
      const col = [
        {
          label: '分群数据更新截止日期',
          prop: 'cycleDay',
        },
        {
          label: '分群明细',
          prop: 'count',
        },
        {
          label: '分群更新完成时间',
          prop: 'updateTime',
        },
      ]
      const setting = {
        propSet: {
          props: [],
        },
      }
      downloadExcel('分群明细导出', opts, this.barData, col, {}, setting, 1, '分群明细导出')
    },

    drawChart() {
      // 基于准备好的dom，初始化echarts实例
      if (!this.$refs['echartitem']) {
        return false
      }
      myChart = this.$echarts.init(this.$refs['echartitem'], null, { renderer: 'svg' })
      // 绘制图表
      myChart.setOption(this.chartData.option)
    },
  },
  mounted() {
    let _this = this
    window.onresize = () => {
      if (_this.$refs['echartitem']) {
        _this.$echarts.init(_this.$refs['echartitem']).resize()
      }
    }
    _this.$nextTick(() => {
      _this.drawChart()
    })
  },
}
</script>

<style lang="scss" scoped>
.update-trend {
  margin-bottom: 20px;
  padding: 15px;
  border: 1px solid #d4dced;
  border-radius: 10px;
  .title {
    display: flex;
    align-items: center;
    h2 {
      font-size: 18px;
      color: #244159;
    }
  }
  .temp-main {
    height: 450px;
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
