<template>
  <div class="distribution-bar">
    <h3>标签用户分布</h3>
    <div class="actions">
      <distributionActions @pagingChange="pagingChange" @downExcel="downExcel" />
    </div>
    <div ref="distributionBarChart" style="width: 100%; height: 500px;"></div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import * as echarts from 'echarts'
import { Behavior } from '@/script/drowChart/behavior'
import { postLabelDetalDistribution } from '@/api/tagtree'
import BI_config from '@/utils/config'
import { downloadExcel_tagDistribution } from '@/components/chartBox/downExcel.js'
import distributionActions from '@/views/Tag/components/distributionActions.vue'
import { selectChartTypes } from '../components/staticData'

let myChart = ''
export default {
  props: ['propinfo', 'chartColor'],
  data() {
    return {
      cardinfos: '',
      barData: [],
      chart: null,
      distributionData: [],
      chartoption: {
        chartSetting: {
          type: 'bar',
        },
      },
      defaultType: 'bar_vertical',
      chartData: {
        index: 0,
        option: null,
      },
      chartKey: 0,
    }
  },
  components: { distributionActions },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      pageunit: state => state.pageunit,
    }),
  },
  async created() {
    this.initDetalDistribution()
  },
  methods: {
    async initDetalDistribution(paging) {
      const param = {
        labelID: this.propinfo.id,
        paging: paging || {
          top: 25,
          alias: 'value',
          direction: 'asc',
        },
      }
      let res = await postLabelDetalDistribution(param)
      this.barData = res.data
      this.buildChartDataAndOption()
    },
    buildChartDataAndOption() {
      let groupvalue = '总人数'
      let columns = [
        { code: 'value', alias: 'value', fullAlias: 'value', usage: 'Group', title: '分组' },
        { code: 'count', alias: 'count', fullAlias: 'count', usage: 'Measure', title: groupvalue },
      ]
      this.chartoption.chartSetting = {
        type: selectChartTypes[this.defaultType].type,
        nameEN: '',
        styleSet: selectChartTypes[this.defaultType],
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
      if (this.chartData.option && this.chartData.option.tooltip) {
        this.chartData.option.tooltip.formatter = params => {
          let htmls = []
          let html = "<h3 style='font-weight:normal;padding:4px 5px;'>" + params[0].name + '</h3>'
          let span = "<span style='width:6px;height:6px;border-radius:4px;margin:8px 5px 0;float:left;background:" + params[0].color + ";'></span>"
          html += "<div style='padding:2px 0 3px;text-align:left;'>" + span + params[0].seriesName + ' : ' + params[0].value + '&nbsp&nbsp' + '</div>'
          htmls.push(html)

          let btns = ``
          if (this.$commonJs._point('BI_F1005')) {
            btns += `<div class='chart-tooltip-btns'><span class='btn' data-action='detail' data-name='${params[0].name}'>查看用户明细</span>`
          }
          if (this.$commonJs._point('BI_F1006')) {
            btns += `<span class='btn' data-action='portrait' data-name='${params[0].name}'>查看用户画像</span></div>`
          }
          if (this.$commonJs._point('BI_F1005') || this.$commonJs._point('BI_F1006')) {
            htmls.push(btns)
          }

          return "<div style='max-height:300px;overflow-y:auto;padding:5px;border-radius:4px;'>" + htmls.join('') + '</div>'
        }
      }
      this.chartoption.chartSetting.propSet = null

      this.chartHeight = this.barData.length == 0 ? '100px' : '300px'
      this.chartKey++
      setTimeout(() => {
        this.drawChart()
      }, 100)
    },
    onRedirectList(value) {
      let query = {
        group: this.propinfo.groupName,
        value: value,
        tagName: this.propinfo.nameCN,
        labelID: this.propinfo.id,
        checkAll: false,
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/tag/entityList/${this.$route.params.projectID}/${this.propinfo.actor}`,
        hash: this.$commonJs.setUrl(query),
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href)
    },
    onRedirectionInsight(value) {
      let query = {
        name: '',
        reference: 'tag',
        actor: 'user',
        rule: {
          group: this.propinfo.groupName,
          value: value,
          tagName: this.propinfo.nameCN,
          labelID: this.propinfo.id,
          checkAll: false,
        },
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/insight/detail/${this.$route.params.projectID}`,
        hash: this.$commonJs.setUrl(query),
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href)
    },
    initChart() {
      this.chart = echarts.init(this.$refs.distributionBarChart)

      const option = {
        grid: {
          top: 50,
          bottom: 50,
          right: 20,
          left: 100,
        },
        tooltip: {
          trigger: 'axis',
          axisPointer: {
            type: 'shadow',
          },
        },
        color: this.chartColor,
        xAxis: {
          type: 'category',
          data: this.distributionData.map(x => x.value),
          axisLabel: {
            color: '#444',
            lineStyle: {
              color: '#E9ECEF',
            },
            rotate: 0,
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
            show: false,
          },
        },
        yAxis: {
          type: 'value',
          splitLine: {
            show: false,
          },
        },
        barMaxWidth: 40,
        series: [
          {
            name: '总人数',
            type: 'bar',
            data: this.distributionData.map(x => x.count),
          },
        ],
      }
      this.chart.setOption(option)
    },
    handleResize() {
      if (this.chart) {
        this.chart.resize()
      }
    },
    drawChart() {
      // 基于准备好的dom，初始化echarts实例
      if (!this.$refs['distributionBarChart']) {
        return false
      }
      myChart = this.$echarts.init(this.$refs['distributionBarChart'], null, { renderer: 'svg' })
      // 绘制图表
      myChart.setOption(this.chartData.option)
    },

    pagingChange(paging) {
      this.initDetalDistribution(paging)
    },
    downExcel() {
      const showColumns = [
        { prop: 'value', label: '标签值' },
        { prop: 'count', label: '人数' },
      ]
      const showTableData = this.barData
      downloadExcel_tagDistribution('标签用户分布', showTableData, showColumns, '标签用户分布')
    },
    handleChartClick(event) {
      const valuename = event.target.getAttribute('data-name')
      if (event.target && event.target.classList.contains('btn')) {
        const action = event.target.getAttribute('data-action')
        if (action === 'detail') {
          this.onRedirectList(valuename)
        } else if (action === 'portrait') {
          this.onRedirectionInsight(valuename)
        }
      }
    },
  },
  mounted() {
    window.addEventListener('resize', this.handleResize)
    document.addEventListener('click', this.handleChartClick)
  },
  beforeDestroy() {
    let _this = this
    if (this.chart) {
      this.chart.dispose()
    }
    window.removeEventListener('resize', this.handleResize)
    document.removeEventListener('click', this.handleChartClick)
    _this.$nextTick(() => {
      _this.drawChart()
    })
  },
}
</script>

<style lang="scss" scoped>
.distribution-bar {
  width: 100%;
  height: 100%;
  position: relative;
  .actions {
    position: absolute;
    right: 0;
    top: 0;
  }
}
</style>
