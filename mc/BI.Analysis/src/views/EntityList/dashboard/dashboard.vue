<template>
  <div class="dashboardList" :class="{ attrdashboard: prefetype == 'attrTag' }">
    <gridHead v-if="prefetype !== 'attrTag'" :key="gridheadkey" @changealltime="changeAlltime" />
    <div class="conditions">
      <div class="condition" v-if="malls.length > 1 && prefetype == 'attrTag'">
        <el-select v-model="currentMallId" size="small" @change="onMallChange()" type="text" placeholder="请选择">
          <el-option v-for="item in malls" :key="item.id" :label="item.name" :value="item.id"> </el-option>
        </el-select>
        <i style="margin-left:10px" class="wenhao iconfont iconwenhao4"
          ><span
            >多商场项目中，用户的部分属性与单商场绑定，如“如是否有车”、“是否关注微信”、“最近一次消费”等，因此用户属性分布中展示的数据基于所选商场展示。</span
          ></i
        >
      </div>
    </div>
    <div class="grildList" v-if="gridData.length > 0">
      <grid-layout
        :layout.sync="gridData"
        :responsive="true"
        :breakpoints="{ lg: 1100, md: 996, sm: 768, xs: 480, xxs: 0 }"
        :col-num="12"
        :row-height="40"
        :is-draggable="false"
        :is-resizable="false"
        :is-mirrored="false"
        :vertical-compact="true"
        :margin="[15, 15]"
        :use-css-transforms="true"
        @layout-created="layoutCreatedEvent"
        @layout-updated="layoutUpdatedEvent"
        @layout-ready="layoutReadyEvent"
      >
        <grid-item
          v-for="item in gridData"
          :key="item.i"
          v-loading="chartData[item.i].loading"
          :element-loading-spinner="'cardloading loading' + basicInfo.project.mainColor"
          element-loading-background="rgba(0, 0, 0, 0)"
          :x="item.x"
          :y="item.y"
          :w="item.w"
          :h="item.h"
          :i="item.i"
          :minW="2"
          :minH="1"
          @resize="resizeEvent"
          @resized="resizedEvent"
          :class="{ full: fullchartidx == item.i }"
        >
          <div class="signFull">
            <h2>{{ chartData[item.i].reqObj.title }}</h2>
            <span @click="signFull(item.i)">退出全屏</span>
          </div>
          <div class="setChart dis_flex">
            <span class="openfull" @click="fullchart(item.i)">
              <i class="iconfont iconquanping"></i>
            </span>
            <div class="setbox">
              <span>
                <i class="el-icon-s-tools"></i>
              </span>
              <div class="hoverul">
                <ul>
                  <li @click="searchchange(item.i, chartData[item.i].reqObj, '', 'refresh')"><i class="iconfont iconshuaxin"></i>刷新</li>
                  <li v-if="chartData[item.i].excelsObj" @click="downExcel(item.i)"><i class="iconfont icondaochu"></i>导出 Excel</li>
                </ul>
              </div>
            </div>
          </div>
          <div class="gridBar">
            <div
              class="gridtitle"
              :title="chartData[item.i].reqObj.title + '\n备注: ' + (chartData[item.i].reqObj.content ? chartData[item.i].reqObj.content : '')"
            >
              {{ chartData[item.i].reqObj.title }}
            </div>
            <div class="gridoption clearfix">
              <div
                v-if="chartData[item.i].timeRange"
                class="set-time"
                :style="{
                  'max-width':
                    chartData[item.i].timeRange[1] && (chartData[item.i].reqObj.contrastType == 'contrast' || chartData[item.i].searchCode == 'contrast')
                      ? '530px'
                      : '370px',
                }"
              >
                <div class="timebox dis_flex" v-if="chartData[item.i].timeRange">
                  <extDatetime
                    :key="JSON.stringify(chartData[item.i].timeRange[0])"
                    :proptimeidx="0"
                    :propitemidx="item.i"
                    :propDate="chartData[item.i].timeRange"
                    @timechange="time => gettimeRange(time, chartData[item.i], item.i)"
                    class="lefttime"
                  />
                  <el-select
                    class="set-contrast"
                    popper-class="thmemBottomMenu"
                    v-if="chartData[item.i].reqObj.contrastType && !chartData[item.i].reqObj.top"
                    v-model="chartData[item.i].reqObj.contrastType"
                    size="mini"
                    @change="searchchange(item.i, chartData[item.i].reqObj, chartData[item.i].reqObj.contrastType, 'contrast')"
                  >
                    <el-option v-for="t in contrastoptions" :key="t.value" :label="t.label" :value="t.value"></el-option>
                  </el-select>
                  <el-popover popper-class="wenhao-pop" placement="bottom-start" title="" width="400" trigger="click">
                    <ul>
                      <li><b>环比：</b></li>
                      <li>指选择时间段与上一周期时间段的数据对比。</li>
                      <li>举例，“2020-10-01 至 2020-10-07” 的环比时间为</li>
                      <li>2020-09-24 至 2020-09-30”；</li>
                      <li><b>同比：</b></li>
                      <li>指选择时间段的去年同期时间段的数据对比。</li>
                      <li>举例，“2020-10-01 至 2020-10-07” 的同比时间为</li>
                      <li>“2019-10-01 至 2019-10-07”；</li>
                      <li class="mini">
                        <b>特别说明：</b>
                        <p>若分组方式中设置了“事件发生时间”的分组粒度大于用户所选时间范围，则系统自动按分组的时间粒度计算数据。</p>
                        <p>举例，时间控件选择的时间为“2020-10-01 至 2020-10-07” ，分析维度中“事件发生时间”按“月”分组。则：</p>
                        <p>1）基准数据为“2020-10-01 至 2020-10-31”的数据；</p>
                        <p>2）环比数据为“2020-09-01 至 2020-09-30”的数据；</p>
                        <p>3）同比数据为“2019-10-01 至 2019-10-31”的数据。</p>
                      </li>
                    </ul>
                    <i class="wenhao iconfont iconwenhao4" slot="reference"></i>
                  </el-popover>
                  <extDatetime
                    v-if="chartData[item.i].timeRange[1] && (chartData[item.i].reqObj.contrastType == 'contrast' || chartData[item.i].searchCode == 'contrast')"
                    :key="JSON.stringify(chartData[item.i].timeRange[1])"
                    :proptimeidx="1"
                    :propitemidx="item.i"
                    :propDate="chartData[item.i].timeRange"
                    @timechange="time => gettimeRange2(time, chartData[item.i], item.i)"
                    class="righttime"
                  />
                  <div
                    class="set-slot"
                    v-if="chartData[item.i].otherset.slot && slotshowarr.includes(chartData[item.i].otherset.slot) && !chartData[item.i].reqObj.top"
                  >
                    <el-select
                      v-model="chartData[item.i].otherset.slot"
                      popper-class="thmemBottomMenu"
                      size="mini"
                      @change="searchchange(item.i, chartData[item.i].reqObj, chartData[item.i].otherset.slot, 'slot')"
                    >
                      <el-option v-for="t in slotoptions" :key="t.value" :label="t.label" :value="t.value"></el-option>
                    </el-select>
                  </div>
                </div>
              </div>
            </div>
          </div>
          <div
            class="charts-box"
            v-if="chartData[item.i].option"
            :style="{ height: fullchartidx == item.i ? 'calc(100% - 70px)' : chartData[item.i].timeRange ? 'calc(100% - 65px)' : 'calc(100% - 41px)' }"
            :key="chartfullkey"
          >
            <template v-if="chartData[item.i].option && chartData[item.i].option.noData">
              <div class="nodata dis_flex_center">
                <div>
                  <img src="~@/assets/images/nodata-bg.png" alt />
                  <span>暂无数据</span>
                </div>
              </div>
            </template>
            <template v-else-if="chartData[item.i].option">
              <vue-bi-echarts
                v-if="chartData[item.i].cardinfos"
                :ref="'chart' + item.i"
                :key="'bicardkey' + item.i"
                :cardinfos="chartData[item.i].cardinfos"
                :rowheight="
                  fullchartidx == item.i ? 0 : chartData[item.i].timeRange ? item.h * 40 + (item.h - 1) * 15 - 101 : item.h * 40 + (item.h - 1) * 15 - 82
                "
                :style="{
                  height:
                    fullchartidx == item.i || !['table', 'table_hotmap'].includes(chartData[item.i].reqObj.mode)
                      ? '100%'
                      : chartData[item.i].option.opts && chartData[item.i].option.opts.enablePivot == 'full'
                      ? 'calc(100% - 100px)'
                      : (chartData[item.i].timeRange ? item.h * 40 + (item.h - 1) * 15 - 91 : item.h * 40 + (item.h - 1) * 15 - 72) + 'px',
                }"
                :dontclickable="true"
                @changesort="td => changesort(td, item.i)"
              ></vue-bi-echarts>
            </template>
          </div>
        </grid-item>
      </grid-layout>
    </div>
  </div>
</template>
<script>
import { mapState } from 'vuex'
// import VueGridLayout from 'vue-grid-layout'
import VueGridLayout from '@/script/npmjs/vue-grid-layout.common.js'
import gridHead from './gridHead'
import echartItem from '@/components/chartBox/chartItem'
import jsondata from '@/jsondatas/staticdata.js'
import dashdb from './dashbd'
import { downloadExcel } from '@/components/chartBox/downExcel'
import common from '@/components/chartBox/common.js'
import { dashboardExport, postbzlog, getdataexportmode } from '@/api/bi'
import BI_config from '@/utils/config'
export default {
  props: ['prefedata', 'uniqueID', 'prefetype', 'extendCodes'],
  components: {
    gridHead,
    GridLayout: VueGridLayout.GridLayout,
    GridItem: VueGridLayout.GridItem,
    echartItem,
  },
  data() {
    return {
      source: '',
      gridheadkey: 0,
      bookmarks: null,
      gridData: [],
      chartData: [],
      fullchartidx: -1,
      chartfullkey: 0,

      contrastoptions: [
        { value: 'current', label: '无对比' },
        { value: 'contrast', label: '对比' },
        { value: 'last', label: '同比' },
        { value: 'circle', label: '环比' },
        { value: 'lastandcircle', label: '同环比' },
      ],
      alltime: '',
      allslot: 'day',
      slotoptions: [
        { value: 'hour', label: '按小时' },
        { value: 'day', label: '按天' },
        { value: 'week', label: '按周' },
        { value: 'month', label: '按月' },
        { value: 'quarter', label: '按季度' },
      ],
      slotshowarr: ['hour', 'day', 'week', 'month', 'quarter'],
      datatimekey: 1,

      resizetimer: '',
      currentMallId: null,
      malls: [],
    }
  },
  computed: {
    ...mapState(['basicInfo', 'projectMalls']),
  },
  async created() {
    this.malls = this.projectMalls
    this.source = this.$route.params.analysisType
    this.bookmarks = this.prefedata
    common.getWeatherAndFestivalData()
    await this.getProjectMalls()
    dashdb.initdata(this, this.bookmarks)
  },
  methods: {
    fullchart(idx) {
      this.fullchartidx = idx
      this.chartData[idx].cardinfos.cardkey = this.chartData[idx].cardinfos.cardkey + 1
      // this.resizedEvent(idx)
      // if (this.chartData[idx].searchCode === 'combination') {
      //   setTimeout(() => {
      //     // this.debouncefuc(idx)
      //   }, 20)
      // } else {
      //   this.chartfullkey++
      // }
    },
    signFull(idx) {
      this.fullchartidx = -1
      this.chartData[idx].cardinfos.cardkey = this.chartData[idx].cardinfos.cardkey + 1
      // this.resizeEvent(idx, true)
      // this.resizedEvent(idx)
      // this.chartData.forEach((x, i) => {
      //   if (x.searchCode === 'combination') {
      //     setTimeout(() => {
      //       this.debouncefuc(i)
      //     }, 20)
      //   }
      // })
    },
    layoutCreatedEvent() {},
    layoutUpdatedEvent() {},
    layoutReadyEvent() {},
    resizeEvent(i, issign) {
      const _this = this
      const time = issign ? 50 : 300
      clearTimeout(this.resizetimer)
      this.resizetimer = setTimeout(() => {
        // _this.debouncefuc(i)
      }, time)
    },
    debouncefuc(i) {
      //多图组合重新绘制
      if (this.chartData.length > 0 && this.chartData[i] && this.$refs[`carddashboard${i}`] && this.$refs[`carddashboard${i}`][0]) {
        // this.chartData[i].cardkey ++
        this.$refs[`carddashboard${i}`][0] && this.$refs[`carddashboard${i}`][0].repaint()
      } else if (this.chartData.length > 0 && this.chartData[i] && this.chartData[i].option && this.$refs[`chartmap${i}`]) {
        //热力图也需要重新绘制
        this.chartData[i].mapkey = this.chartData[i].mapkey + 1
      } else if (this.chartData.length > 0 && this.chartData[i] && this.chartData[i].option && this.$refs[`chart${i}`] && this.$refs[`chart${i}`][0]) {
        let mychart = this.$echarts.init(this.$refs && this.$refs[`chart${i}`][0].$refs[`echartitem${i}`])
        mychart.setOption(this.chartData[i].option, true)
        mychart.resize()
      }
    },
    resizedEvent(i, newH, newW, newHPx, newWPx) {
      const _this = this
      clearTimeout(this.resizetimer)
      this.resizetimer = setTimeout(() => {
        // _this.debouncefuc(i)
      }, 50)
      //拖拽大小后表格重新渲染
      setTimeout(() => {
        if (_this.chartData.length > 0 && _this.chartData[i] && _this.chartData[i].option && _this.$refs[`charttable${i}`] && _this.$refs[`eltable${i}`]) {
          let resizedidx = _this.chartData[i].resizedidx + 1
          _this.$set(_this.chartData[i], 'resizedidx', resizedidx)
          _this.$refs[`eltable${i}`][0] && _this.$refs[`eltable${i}`][0].getMaxHeight()
        }
      }, 10)
    },
    gettimeRange(time, el, idx) {
      let newitem = {}
      newitem.v2time = [time]
      newitem.index = idx
      newitem.item = el
      if (el.searchCode === 'combination') {
        cardinitMark.gettimeRange(this, newitem, BI_config, '')
      } else {
        dashdb.gettimeRange(this, newitem, '')
      }

      this.datatimekey++
    },
    gettimeRange2(time, el, idx) {
      let newitem = {}
      newitem.v2time = [time]
      newitem.index = idx
      newitem.item = el
      dashdb.gettimeRange(this, newitem, '', 'contrast')
      this.datatimekey++
    },
    cardMainColor(item) {
      let col = []
      let colors = ''
      if (item.rdMainColor == 0) {
        col = jsondata.allColor['color' + this.basicInfo.project.mainColor]
      } else {
        col = jsondata.allColor['color' + (item.rdMainColor - 1)]
      }

      colors = col[item.rdChartColor]
      let numberFontSize = item.option.numberFontSize
      let size = numberFontSize == 'auto' ? '' : numberFontSize
      let fontsize = size ? 'font-size:' + size : ''
      let sty = fontsize ? 'color:' + colors[0] + ';' + fontsize : 'color:' + colors[0]
      return sty
    },
    cardchange(i, item) {
      this.$set(this.chartData[i], 'curcardlabel', item)
      const curcard = this.chartData[i].option.arr.find(x => x.label === item)
      this.$set(this.chartData[i], 'curcard', curcard)
    },

    searchchange(idx, req, item, type) {
      this.chartData[idx].option = null
      dashdb.searchchange(this, idx, req, item, type)
    },

    async downExcel(idx) {
      let chart = this.chartData[idx]
      if (this.canOfflineExport(chart)) {
        let params = {
          injection: chart.injectsearchparam,
          fileName: chart.reqObj.title,
        }
        await dashboardExport(params)
        msgbox()
      } else {
        let res = await getdataexportmode()
        let dataExportMode = res.data
        this.download(chart, dataExportMode)
        if (dataExportMode == 2) {
          msgbox()
        }
      }
      postbzlog({
        operation: 'export_excel',
        collection: this.prefetype == 'attrTag' ? 'EntityList_Attr_Export' : 'EntityList_Prefer_Export',
        content: {
          url: window.location.href,
          bookmarkID: chart.id,
          name: chart.reqObj.title,
        },
      })
      let _this = this
      function msgbox() {
        setTimeout(() => {
          const h = _this.$createElement
          _this.$msgbox({
            title: '提示',
            message: h('div', null, [h('div', null, '下载任务创建成功，稍后请在下载中心查看！ '), h('div', null, '(超过Excel行数上限自动导出CSV格式)')]),
            confirmButtonText: '确定',
            type: 'warning',
            callback: () => {
              window.open(BI_config.bigmanage + `${BI_config.manageProxy}/manage/downCenter/${_this.basicInfo.project.id}`)
            },
          })
        }, 500)
      }
    },

    canOfflineExport(chart) {
      if (!chart.data) return false
      if (!chart.searchCode) return false
      if (chart.searchCode == 'Scatter') return false
      //离线导出仅支持事件和属性分析 其它分析开发中
      //'template' advance
      if (!['behavior', 'attribute', 'segment', 'advance'].includes(chart.searchCode)) return false
      return chart.data.actualLength > 10000
    },
    changesort(item, idx) {
      this.chartData[idx].sorttable = item
    },

    download(chart, dataExportMode) {
      const filename = chart.reqObj.title
      let taskType = '分析模型导出'
      if (dataExportMode == 2) {
        if (chart.searchCode == 'behavior') {
          taskType = '事件分析导出'
        } else if (chart.searchCode == 'attribute') {
          taskType = '属性分析导出'
        } else if (chart.searchCode == 'advance') {
          taskType = '聚合分析导出'
        } else if (chart.searchCode == 'combination') {
          taskType = '卡片组合导出'
        } else if (chart.searchCode == 'template' || (this.analysisType && this.analysisType.category == 'template')) {
          taskType = '模板分析导出'
        }
      }
      // 模板
      if (chart.searchCode == 'template') {
        chart.settings.analysisType = {
          category: 'template',
          usage: chart.cardinfos.parameter.usage,
        }
      }
      if (!chart.version && chart.searchCode == 'funnel') {
        downloadExcel(filename, chart.settings, chart.excelsObj.tbody, chart.excelsObj.thead, chart.excelsObj.tableObj, {}, dataExportMode, taskType)
      } else {
        const thead_orig = chart.inittableObj.thead_orig
        const sorttable = chart.sorttable ? chart.sorttable : chart.inittableObj.tbody
        const tbody_orig = chart.inittableObj.tbody_orig ? chart.inittableObj.tbody_orig : sorttable
        downloadExcel(filename, chart.settings, tbody_orig, thead_orig, chart.tableObj, {}, dataExportMode, taskType)
      }
    },

    // 批量查询 点击修改时 先循环一下书签 确定是否满足条件 然后修改查询条件 清空当前数据 请求接口赋值数据
    changeAlltime(time) {
      this.alltime = time
      if (this.chartData.length == 0) {
        return
      }
      this.chartData.forEach((el, idx) => {
        if (el.timeRange || el.reqObj.timeRange || (el.reqObj.parameter && el.reqObj.parameter.timeRanges)) {
          el.timeRange[0] = JSON.parse(JSON.stringify(this.alltime))
          this.datatimekey++
          this.gettimeRange(time, el, idx)
        }
      })
    },
    allslotSearch(item) {
      this.chartData.forEach((el, idx) => {
        if (el.otherset.slot && this.slotshowarr.includes(el.otherset.slot)) {
          el.otherset.slot = item
          dashdb.searchchange(this, idx, el.reqObj, item, 'slot')
        }
      })
    },

    async getProjectMalls() {
      if (this.projectMalls.length > 0) {
        this.currentMallId = this.projectMalls[0].id
      }
    },

    onMallChange() {
      dashdb.mallchange(this)
    },
  },
  mounted() {
    let _this = this
    window.addEventListener('resize', function() {
      // 变化后需要做的事
      clearTimeout(_this.resizetimer)
      _this.resizetimer = setTimeout(() => {
        _this.chartData.forEach((x, idx) => {
          // _this.debouncefuc(idx)
        })
      }, 300)
    })
  },
}
</script>

<style lang="scss">
@import '@/assets/style/pages/dashboard.scss';
.dashboardList {
  padding-top: 0;
  .conditions {
    display: flex;
    margin-top: 5px;
    margin-left: 15px;
    .condition {
      .el-select {
        width: 230px;
      }
      display: flex;
      align-items: center;
      //margin-right: 20px;
      .label {
        font-size: 14px;
        font-weight: bold;
        text-align: right;
        margin-right: 10px;
      }
      .labelValue {
        margin-right: 30px;
      }
    }
  }
}
</style>
