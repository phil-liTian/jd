<template>
  <div class="item">
    <template v-if="charttype == 'table'">
      <div class="chart-item-top">
        <h3>推送汇总</h3>
        <div class="toolbox">
          <i @click="refresh" class="iconfont iconshuaxin1"><b>刷新</b></i>
          <i @click="download" class="iconfont iconxiazai1"><b>下载</b></i>
        </div>
      </div>
      <el-table :data="showTable" size="small" border>
        <el-table-column prop="channel" label="推送渠道">
          <template slot-scope="scope">
            <span v-if="scope.row.channel == 'Mobile'">短信</span>
            <span v-if="scope.row.channel == 'Email'">邮件</span>
            <span v-if="scope.row.channel == 'WeChat'">微信模板消息</span>
          </template>
        </el-table-column>
        <el-table-column prop="userCount" label="推送人数"> </el-table-column>
        <el-table-column prop="success" label="推送成功次数"></el-table-column>
        <el-table-column prop="failure" label="推送失败次数"> </el-table-column>
      </el-table>
    </template>
    <template v-if="charttype != 'table'">
      <div :ref="'echartitem'" style="width: 100%; height: 100%;"></div>
    </template>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import { downExcel } from './downExcel'

let myChart = ''
export default {
  props: ['charttype', 'chartdata'],
  data() {
    return {
      showTable: [],
      chartOption: {},
    }
  },
  created() {
    this.init()
  },
  computed: {
    ...mapState({}),
  },
  methods: {
    drawChart() {
      // 基于准备好的dom，初始化echarts实例
      if (!this.$refs['echartitem']) {
        return false
      }
      myChart = this.$echarts.init(this.$refs['echartitem'], null, { renderer: 'canvas' })
      myChart.setOption(this.chartOption)
    },
    init() {
      const titles = {
        mobile: '短信',
        email: '邮件',
        weChat: '微信模板消息',
      }
      if (this.charttype == 'table') {
        this.showTable = this.chartdata
      } else {
        let xAxis = []
        let success = []
        let fail = []
        this.chartdata.forEach(item => {
          xAxis.push(item.date)
          success.push(item.success)
          fail.push(item.failure)
        })
        const series = [
          {
            name: '成功',
            type: 'line',
            data: success,
            label: {
              show: true,
            },
          },
          {
            name: '失败',
            type: 'line',
            data: fail,
            label: {
              show: true,
            },
          },
        ]

        const legend = [
          {
            name: '成功',
            itemStyle: {
              color: '#56b9f2',
            },
          },
          {
            name: '失败',
            itemStyle: {
              color: '#f8e71d',
            },
          },
        ]

        const config = {
          title: titles[this.charttype],
          legend,
          xAxis,
          series,
        }

        this.getOption(config)
      }
    },
    getOption(config) {
      const _this = this
      this.chartOption = {
        title: {
          text: config.title,
          left: 10,
        },
        tooltip: {
          trigger: 'axis',
        },
        legend: {
          bottom: '10',
          left: 'center',
          icon: 'rect',
          data: config.legend,
        },
        toolbox: {
          show: true,
          right: 15,
          itemSize: 14,
          // showTitle: false,
          feature: {
            myRestore: {
              title: '刷新',
              icon:
                'M3.8,33.4 M47,18.9h9.8V8.7 M56.3,20.1 C52.1,9,40.5,0.6,26.8,2.1C12.6,3.7,1.6,16.2,2.1,30.6 M13,41.1H3.1v10.2 M3.7,39.9c4.2,11.1,15.8,19.5,29.5,18 c14.2-1.6,25.2-14.1,24.7-28.5',
              onclick: () => {
                _this.refresh()
              },
            },
            saveAsImage: {
              title: '保存图片',
              type: 'png',
              onclick: () => {
                // _this.download()
              },
            },
          },
        },
        xAxis: {
          type: 'category',
          boundaryGap: false,
          data: config.xAxis,
        },
        yAxis: {
          type: 'value',
        },
        series: config.series,
      }
    },

    refresh() {
      this.$emit('refresh')
    },
    download() {
      const column = ['推送渠道', '推送人数', '推送成功次数', '推送失败次数']
      const props = ['channel', 'userCount', 'success', 'failure']
      downExcel(column, props, this.showTable)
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
      if (_this.$refs['echartitem']) {
        _this.drawChart()
      }
    })
  },
  destroyed() {
    window.onresize = null
  },
}
</script>

<style lang="scss" scoped>
.item {
  width: 100%;
  height: 100%;
  .chart-item-top {
    display: flex;
    h3 {
      flex: 1;
      font-size: 18px;
      padding-left: 15px;
      margin-bottom: 10px;
    }
    .toolbox {
      flex-shrink: 0;
      width: 60px;
      i {
        font-size: 16px;
        margin-left: 7px;
        color: #000;
        cursor: pointer;
        position: relative;
        &:hover {
          b {
            display: block;
          }
        }
        b {
          position: absolute;
          bottom: -20px;
          left: -12px;
          display: none;
          width: 40px;
          text-align: center;
          font-weight: normal;
          font-size: 12px;
          color: #1676cd;
        }
      }
    }
  }
  .el-table {
    width: calc(100% - 30px);
    margin: 0 15px;
  }
}
</style>
