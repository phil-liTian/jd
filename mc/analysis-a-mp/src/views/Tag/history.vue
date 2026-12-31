<template>
  <div class="history" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="home-top dis_flex" :style="{ width: '100% ' }">
      <h2>标签历史数据</h2>
    </div>
    <div class="body" v-if="tag">
      <div class="card card_result">
        <h2>{{ name }}</h2>
        <div v-if="tag.labelStage == 'Success'">
          <span class="tag_result" @click="redirectToEntityList({})">{{ tagvalue }}</span>
          <span>更新时间：{{ tag.lastExecution }}</span>
        </div>
        <div v-if="tag.labelStage == 'Failure'">
          <span class="tag_error">更新失败</span>
        </div>
        <div v-if="tag.labelStage == 'Executing'">
          <span>更新中</span>
        </div>
      </div>
      <div class="card card_echart">
        <h2>标签更新趋势</h2>
        <div>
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
          <div v-if="this.barData.length > 0" class="exportExcel">
            <i class="el-icon-download" @click="downExcel" title="导出 Excel"></i>
          </div>
        </div>
        <div class="nodata dis_flex_center" v-if="this.barData.length == 0">
          <div>
            <img src="@/assets/images/nodata-bg.png" alt />
            <span>暂无数据</span>
          </div>
        </div>
        <div v-else :style="{ height: chartHeight }">
          <chartItem v-if="chartData.option" :resdata="chartData" :chartoption="chartoption" :key="chartKey" />
        </div>
      </div>
      <div class="card card_table">
        <h2>标签更新明细</h2>
        <div style="margin-bottom: 5px;">
          <extDatetime
            :key="extDatetimeKey2"
            :proptimeidx="0"
            :propDate="chartTime2"
            @timechange="
              item => {
                timechange2(0, item)
              }
            "
          />
          <div v-if="this.totalTableData.length > 0" class="exportExcel">
            <i class="el-icon-download" @click="downExcel" title="导出 Excel"></i>
          </div>
        </div>
        <div class="nodata dis_flex_center" v-if="this.totalTableData.length == 0">
          <div>
            <img src="@/assets/images/nodata-bg.png" alt />
            <span>暂无数据</span>
          </div>
        </div>
        <div v-else>
          <el-table border :data="tableData" style="width: 100%" @sort-change="onSort">
            <el-table-column sortable prop="cycleDay">
              <template slot="header">
                <span class="custom_header">标签数据更新截止日期</span>
                <el-popover popper-class="wenhao-pop" placement="bottom-start" title="" width="400" trigger="hover">
                  指标签更新的数据截止日期，如标签更新完成时间为今天的03:45:00，则标签更新的数据截止日期为昨日，具体截止时间为昨日的24:00:00。
                  <i class="wenhao iconfont iconwenhao4" slot="reference"></i>
                </el-popover>
              </template>
            </el-table-column>
            <el-table-column prop="count" sortable label="标签明细">
              <template slot-scope="scope">
                <el-button type="text" size="medium" v-if="scope.row.labelState == 'Success'" @click="redirectToHistoryEntityList(scope.row)">{{
                  scope.row.count
                }}</el-button>
                <span v-if="scope.row.labelState == 'Failure'" class="tag_error">更新失败</span>
                <span style="margin-left: 18px" v-if="scope.row.labelState == 'Executing'">更新中</span>
              </template>
            </el-table-column>
            <el-table-column prop="showupdatetime" sortable label="标签更新完成时间"> </el-table-column>
          </el-table>
          <el-pagination
            :current-page="paging.index"
            :page-sizes="paging.sizes"
            :page-size="paging.size"
            layout="total, sizes, prev, pager, next, jumper"
            :total="paging.total"
            @size-change="handleSizeChange"
            @current-change="handleCurrentChange"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import chartItem from '@/components/chartBox/chartItem'
import { getTag, getTagHistoryResults } from '@/api/bi'
import { Behavior } from '@/script/drowChart/behavior'
import { downloadExcel } from '@/components/chartBox/downExcel.js'
import BI_config from '@/utils/config'
import bi_echarts from '@cdp/bi-echarts'
const Table = bi_echarts.Table
export default {
  name: 'History',
  components: { chartItem },
  data() {
    let vm = this
    return {
      loading: false,
      loadingText: '',
      query: {},
      labelID: vm.$route.params.tagID,
      name: '',
      tag: null,
      tagvalue: '',
      chartTime: [{ start: '', end: '', mode: 'Absolute' }],
      chartTime2: [{ start: '', end: '', mode: 'Absolute' }],
      chartoption: {
        chartSetting: {
          type: 'bar',
        },
      },
      chartData: {
        index: 0,
        option: null,
      },
      barData: [],
      orginTableData: [],
      totalTableData: [],
      tableData: [],
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
      chartKey: 0,
      chartHeight: '300px',
      extDatetimeKey1: 0,
      extDatetimeKey2: 0,
      sortcolumn: null,
    }
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
      basicInfo: state => state.basicInfo,
      pageunit: state => state.pageunit,
    }),
  },
  watch: {
    'basicInfo.project.mainColor': function() {
      this.buildChartDataAndOption()
    },
  },
  methods: {
    downExcel() {
      let opts = {
        styleSet: this.chartoption.chartSetting.styleSet,
      }
      let columns = [
        { code: 'cycleDay', alias: 'cycleDay', usage: '', title: '标签数据更新截止日期' },
        { code: 'count', alias: 'count', usage: 'Measure', title: '标签明细' },
        { code: 'updateTime', alias: 'updateTime', usage: '', title: '标签更新完成时间' },
      ]
      let rows = this.totalTableData.map(x => {
        let item = Object.assign({}, x)
        if (item.labelState == 'Executing') {
          item.count = '更新中'
        } else if (item.labelState == 'Failure') {
          item.count = '更新失败'
        }
        return item
      })
      let tableObj = new Table({
        opts,
        columns: columns,
        result: rows,
      })
      let tableInitData = tableObj.init()
      let col = tableInitData.thead
      let tableData = tableInitData.tbody
      downloadExcel(this.name, opts, tableData, col, tableObj, {})
    },

    redirectToEntityList(row) {
      let query = {
        group: this.query.groupName,
        value: this.query.groupValue,
        tagName: this.query.tagName,
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/tag/entityList/${this.$route.params.projectID}/${this.query.actor}`,
        hash: this.$commonJs.setUrl(query),
      })
      window.open(routes.href)
    },

    redirectToHistoryEntityList(row) {
      let query = {
        group: this.query.groupName,
        value: this.query.groupValue,
        tagName: this.query.tagName,
        cycleDay: row.cycleDay,
        labelID: this.labelID,
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/tagmirror/entityList/${this.$route.params.projectID}/${this.query.actor}`,
        hash: this.$commonJs.setUrl(query),
      })
      window.open(routes.href)
    },

    onSort(column) {
      this.paging.index = 1
      if (column && column.order) {
        this.sortcolumn = column
      } else {
        this.sortcolumn = { prop: 'cycleDay', order: 'descending' }
      }
      column = this.sortcolumn
      function sortbycount(a, b) {
        var value1 = a[column.prop]
        var value2 = b[column.prop]
        return column.order == 'ascending' ? value1 - value2 : value2 - value1
      }
      function sortbydate(a, b) {
        var value1 = `${a[column.prop]}`
        var value2 = `${b[column.prop]}`
        return column.order == 'ascending' ? value1.localeCompare(value2) : value2.localeCompare(value1)
      }
      if (column.prop == 'count') {
        this.totalTableData = [...this.orginTableData].sort(sortbycount)
      } else {
        this.totalTableData = [...this.orginTableData].sort(sortbydate)
      }
      this.pagingData()
    },

    async timechange(idx, item) {
      this.chartTime[idx] = item
      this.extDatetimeKey1++
      this.barData = await this.getTagHistoryResult(this.chartTime)
      this.buildChartDataAndOption()
    },

    async timechange2(idx, item) {
      this.chartTime2[idx] = item
      this.extDatetimeKey2++
      let data = await this.getTagHistoryResult(this.chartTime2)
      this.totalTableData = [...data]
      this.orginTableData = [...data]
      this.paging.total = data.length
      this.onSort(this.sortcolumn)
    },

    async getTag() {
      let res = await getTag(this.labelID)
      this.tag = res.data
      if (this.tag.executionResults) {
        this.tagvalue = this.tag.executionResults.find(x => x.value == this.query.groupValue)?.count ?? 0
      } else {
        this.tagvalue = 0
      }
      this.initChartTime()
    },

    initChartTime() {
      let timerange = { end: this.moment().format('YYYY-MM-DD'), mode: 'Absolute' }
      if (this.tag.mirroredOn) {
        timerange.end = this.moment(this.tag.mirroredOn).format('YYYY-MM-DD')
      }
      if (!this.tag.triggerRule.triggerOn) {
        timerange.start = this.moment(timerange.end)
          .add(-14, 'day')
          .format('YYYY-MM-DD')
      } else if (this.tag.triggerRule.triggerOn.unit == 'day') {
        timerange.start = this.moment(timerange.end)
          .add(-14, 'day')
          .format('YYYY-MM-DD')
      } else if (this.tag.triggerRule.triggerOn.unit == 'week') {
        timerange.start = this.moment(timerange.end)
          .add(-3, 'month')
          .format('YYYY-MM-DD')
      } else if (this.tag.triggerRule.triggerOn.unit == 'month') {
        timerange.start = this.moment(timerange.end)
          .add(-12, 'month')
          .format('YYYY-MM-DD')
      } else if (this.tag.triggerRule.triggerOn.unit == 'year') {
        timerange.start = this.moment(timerange.end)
          .add(-3, 'year')
          .format('YYYY-MM-DD')
      }
      this.chartTime[0] = timerange
      this.chartTime2[0] = Object.assign({}, timerange)
    },

    buildChartDataAndOption() {
      let groupName = this.query.groupName
      let groupvalue = this.query.groupValue
      let columns = [
        { code: 'cycleDay', alias: 'cycleDay', fullAlias: 'cycleDay', usage: 'Group', title: '更新周期' },
        { code: 'value', alias: 'value', fullAlias: 'value', usage: 'Group', title: '标签value' },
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
          enableStack: true,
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
        this.chartData.option.tooltip.formatter = null
      }
      this.chartoption.chartSetting.propSet = null

      this.chartHeight = this.barData.length == 0 ? '100px' : '300px'
      this.chartKey++
    },

    pagingData() {
      this.tableData = this.totalTableData.slice((this.paging.index - 1) * this.paging.size, this.paging.index * this.paging.size)
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.pagingData()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.pagingData()
    },

    async getTagHistoryResult(chartTime) {
      this.loading = true
      let self = this
      let start
      let end
      if (chartTime[0].mode == 'Absolute') {
        start = chartTime[0].start
        end = chartTime[0].end
      } else {
        let showtime = self.$commJs1.getshowdata(self, chartTime[0]).split('~')
        start = showtime[0]
        end = showtime[1]
      }
      let res = await getTagHistoryResults({ labelID: self.labelID, start, end, actor: this.query.actor })
      // let groupvalue = this.query.groupValue
      // let groupName = this.query.groupName
      let list = []
      res.data.forEach(x => {
        list.push(
          ...x.tags.map(y => ({
            id: x.id,
            labelState: x.labelState,
            cycleDay: x.cycleDay,
            updateTime: x.updateTime || this.objectIdToTime(x.id),
            count: y.count,
            value: y.value,
            group: y.group,
          }))
        )
        if (!x.tags || x.tags.length == 0) {
          list.push({
            id: x.id,
            labelState: x.labelState,
            cycleDay: x.cycleDay,
            updateTime: x.updateTime || this.objectIdToTime(x.id),
            count: 0,
            value: groupvalue,
            group: groupName,
          })
        }
      })

      // let totalTableData = list.filter(x => (x.value && x.value == groupvalue) || (!x.value && x.group == groupName))
      let totalTableData = list
      totalTableData.forEach(x => {
        x.showupdatetime = x.updateTime
        if (x.labelState != 'Success') {
          x.count = 0
          x.showupdatetime = ''
        }
      })
      this.loading = false
      return totalTableData
    },

    objectIdToTime(id) {
      let date = new Date(parseInt(id.toString().substring(0, 8), 16) * 1000)
      return this.moment(date).format('YYYY-MM-DD HH:mm:ss')
    },
  },

  async created() {
    this.loading = true
    this.paging.size = this.paging.sizes[0]
    let hash = this.$route.hash
    this.query = this.$commonJs.getUrl(hash)
    if (!this.query.groupValue || this.query.groupValue == this.query.groupName) {
      this.name = this.query.groupName
    } else {
      this.name = `${this.query.groupName}:${this.query.groupValue}`
    }
    await this.getTag()
    let data = await this.getTagHistoryResult(this.chartTime)
    this.barData = [...data]
    this.totalTableData = [...data]
    this.orginTableData = [...data]
    this.paging.total = data.length
    this.onSort()
    this.buildChartDataAndOption()
    this.loading = false

    this.$trackView({ system: 'BI', module: '标签管理', pageName: '标签历史数据查看', path: this.$route.path })
  },
}
</script>
<style lang="scss" scoped>
.history {
  width: 100%;
  span {
    cursor: pointer;
    color: #adb5bd;
  }
  .custom_header {
    color: #244159;
    font-weight: normal;
    margin-right: 4px;
  }
  .wenhao {
    margin-right: 0px;
  }
  .el-button {
    margin-left: 15px;
    border-radius: 20px;
  }
  .body {
    margin-bottom: 20px;
    padding-top: 10px;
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
    .card {
      &:nth-of-type(1) {
        margin-top: 56px;
      }
      margin-top: 15px;
      background: #fff;
      z-index: 22;
      padding: 0 15px 10px 20px;
      transition: 0.3s ease-in-out;
      display: block;
      align-items: center;
      h2 {
        padding: 10px 0 8px 0;
      }
    }
    .card_result {
      span {
        display: block;
      }
      .tag_result {
        font-size: 24px;
        @include high_color1($highcolor-cheng);
        margin-bottom: 5px;
      }
      .tag_error {
        color: red;
      }
    }
    .card_echart {
      & > div {
        &:nth-of-type(1) {
          display: flex;
          justify-content: space-between;
        }
      }
    }
    .card_table {
      & > div {
        &:nth-of-type(1) {
          display: flex;
          justify-content: space-between;
        }
      }

      ::v-deep .el-table {
        td {
          .cell {
            line-height: 36px;
          }
        }
      }
      .el-pagination {
        margin-top: 8px;
      }
      .tag_error {
        color: red;
      }
    }
  }
}
</style>
