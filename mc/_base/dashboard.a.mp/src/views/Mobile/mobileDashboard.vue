<template>
  <div ref="mblist" class="mbList">
    <div
      class="mbitem"
      v-for="(item, index) in chartData"
      :key="index"
      v-loading="item.loading"
      :element-loading-spinner="'cardloading loading' + basicInfo.project.mainColor"
      element-loading-background="rgba(0, 0, 0, 0)"
      :style="{
        height:
          (item.option && item.reqObj.mode == 'card' ? (clientWidth * 3) / 8 : item.option && item.option.noData ? (clientWidth * 3) / 5 : clientWidth) + 'px',
      }"
      :class="{ cardmbitem: item.option && item.reqObj.mode == 'card' }"
    >
      <!-- :style="{ height: (item.option && (item.reqObj.mode == 'card' || item.option.noData) ? (clientWidth * 3) / 5 : clientWidth) + 'px' }" -->
      <div class="mb-head wordellipsis">{{ item.reqObj.title }}</div>
      <div class="mb-time"></div>
      <div class="timebox dis_flex" v-if="item.timeRange">
        <datatime
          class="lefttime"
          :proptimeidx="0"
          :propitemidx="item.index"
          :propDate="item.timeRange"
          :isMobile="true"
          @timechange="time => gettimeRange1(item.index, item, time)"
          :key="JSON.stringify(item.timeRange[0])"
        ></datatime>
        <el-select
          class="set-contrast"
          popper-class="thmemBottomMenu"
          v-if="item.reqObj.contrastType && !item.reqObj.top"
          v-model="item.reqObj.contrastType"
          size="mini"
          @change="searchchange(item.index, item.reqObj, item.reqObj.contrastType, 'contrast')"
        >
          <el-option v-for="con in contrastoptions" :key="con.value" :label="con.label" :value="con.value"></el-option>
        </el-select>
        <span class="contrastspan" v-if="item.searchCode == 'contrast'">对比</span>
        <datatime
          class="righttime"
          :proptimeidx="1"
          :propitemidx="item.index"
          :propDate="item.timeRange"
          :isMobile="true"
          @timechange="time => gettimeRange2(item.index, item, time)"
          :key="JSON.stringify(item.timeRange[1])"
          v-if="item.timeRange[1] && (item.reqObj.contrastType == 'contrast' || item.searchCode == 'contrast')"
        ></datatime>
        <div class="set-slot" v-if="item.otherset.slot && slotshowarr.includes(item.otherset.slot) && !item.reqObj.top">
          <el-select
            v-model="item.otherset.slot"
            popper-class="thmemBottomMenu"
            size="mini"
            @change="searchchange(item.index, item.reqObj, item.otherset.slot, 'slot')"
          >
            <el-option v-for="slot in slotoptions" :key="slot.value" :label="slot.label" :value="slot.value"></el-option>
          </el-select>
        </div>
      </div>
      <div
        v-if="item.searchCode === 'combination'"
        class="charts-box"
        :style="{ height: fullchartidx == item.i ? 'calc(100% - 70px)' : item.timeRange ? 'calc(100% - 65px)' : 'calc(100% - 40px)' }"
        :key="tablefullkey"
      >
        <template>
          <div class="carddashboard" style="height: 100%">
            <carddashboard
              :ref="'carddashboard' + item.i"
              :chartDataItem="item"
              :griddata="item.reqObj.cardGrid"
              :cardlist="item.reqObj.cardlist"
              :dontclickable="true"
              :griditem="item"
            ></carddashboard>
          </div>
        </template>
      </div>
      <div
        class="charts-box"
        v-if="item.option && item.searchCode !== 'combination'"
        :style="{
          height: item.timeRange
            ? item.reqObj.contrastType == 'contrast' || item.searchCode == 'contrast'
              ? 'calc(100% - 75px)'
              : 'calc(100% - 50px)'
            : 'calc(100% - 25px)',
        }"
      >
        <template v-if="item.option && item.option.noData">
          <div class="nodata dis_flex_center">
            <div>
              <img src="~@/assets/images/nodata-bg.png" alt />
              <span>暂无数据</span>
            </div>
          </div>
        </template>
        <template v-else-if="item.cardinfos">
          <template v-if="item.version == '2.0'">
            <vue-bi-echarts
              v-if="item.cardinfos"
              :ref="'chart' + item.index"
              :key="'bicardkey' + item.index"
              :cardinfos="item.cardinfos"
              :rowheight="item.timeRange ? clientWidth - 85 : clientWidth - 60"
              :dontclickable="true"
              :style="{ height: (item.timeRange ? clientWidth - 85 : clientWidth - 60) + 'px' }"
            ></vue-bi-echarts>
          </template>
          <template v-else>
            <div
              class="chart-table funnel-table"
              v-if="
                item.option &&
                  ((item.reqObj.mode == 'funnel' && item.reqObj.showType && item.reqObj.showType.code == 'table') || item.reqObj.mode == 'table_more')
              "
              :ref="'charttable' + item.index"
              :key="'funnel' + item.index"
            >
              <funneltable :chartdata="item" :rowheight="item.timeRange ? clientWidth - 85 : clientWidth - 60" />
            </div>
            <div
              class="chart-table common-table"
              v-else-if="item.option && item.reqObj.mode == 'table' && item.searchCode == 'segment22'"
              :ref="'charttable' + item.index"
            >
              <div
                style="width: 100%;"
                :style="{
                  height:
                    (item.option.data.setting && item.option.data.setting.enablePivot == 'full'
                      ? 'none'
                      : item.reqObj.timeRange
                      ? item.h * 40 + (item.h - 1) * 15 - 105
                      : item.h * 40 + (item.h - 1) * 15 - 65) + 'px',
                }"
              >
                <pl-table
                  :datas="item.option.data.opt"
                  big-data-checkbox
                  ref="plTable"
                  use-virtual
                  size="small"
                  :auto-resize="true"
                  :row-height="32"
                  :pagination-show="false"
                >
                  <!-- <pl-table-column type="index" fixed/> -->
                  <!--show-overflow-tooltip属性代表超出则内容部分给出提示框-->
                  <pl-table-column
                    v-for="(t, index) in item.option.data.tableHead"
                    :key="index"
                    :show-overflow-tooltip="true"
                    :prop="t.key"
                    :label="t.label"
                    :render-header="labelHead"
                    sortable
                  >
                    <template slot-scope="scope">
                      <div
                        v-if="t.key.includes('loop') || (scope.row[t.realkey] && scope.row[t.realkey].includes('loop'))"
                        :style="{ color: scope.row[t.key] > 0 ? '#45BB44' : scope.row[t.key] < 0 ? '#FF6054' : '' }"
                        v-text="(scope.row[t.key] * 100).toFixed(2) + '%' != '0.00%' ? (scope.row[t.key] * 100).toFixed(2) + '%' : '-'"
                      ></div>
                      <div
                        v-else-if="scope.row[t.realkey] && scope.row[t.realkey].includes('_rate')"
                        :style="{ color: scope.row[t.key].indexOf('-') == -1 ? '#45BB44' : scope.row[t.key] != '0.00%' ? '#FF6054' : '' }"
                        v-text="scope.row[t.key] != '0.00%' ? scope.row[t.key] : '-'"
                      ></div>
                      <div
                        v-else-if="(t.key.includes('zhanbi') || (scope.row[t.realkey] && scope.row[t.realkey].includes('zhanbi'))) && scope.row[t.key] != '-'"
                      >
                        {{ (scope.row[t.key] * 100).toFixed(2) }}%
                      </div>
                      <div
                        class="canclick"
                        v-else-if="
                          (t.key.includes('distinct_totalcount') || (scope.row[t.realkey] && scope.row[t.realkey].includes('distinct_totalcount'))) &&
                            !scope.row.average &&
                            typeof scope.row[t.key] == 'number'
                        "
                      >
                        <a :href="getcounturl()" :style="cardMainColor(item)">{{ scope.row[t.key] }}</a>
                      </div>
                      <div v-else>{{ scope.row[t.key] }}</div>
                    </template>
                  </pl-table-column>
                </pl-table>
              </div>
            </div>
            <div
              class="chart-table common-table"
              v-else-if="item.option && ['table', 'table_hotmap', 'table_path'].includes(item.reqObj.mode)"
              :ref="'charttable' + item.index"
            >
              <my-table
                :id="'eltable' + item.index"
                :col="item.option.thead"
                :data="item.option.tbody"
                :opts="item.option.opts"
                :chartoption="item"
                :resizedidx="item.resizedidx"
                :rowheight="item.timeRange ? clientWidth - 85 : clientWidth - 60"
                :style="{ height: (item.timeRange ? clientWidth - 85 : clientWidth - 60) + 'px' }"
              ></my-table>
            </div>
            <div
              class="cardbox dis_flex_center"
              v-else-if="item.option && item.reqObj.mode == 'card'"
              :ref="'chartcard' + item.index"
              :class="{ nolimit: item.option.numberFontSize == 'auto' }"
            >
              <div class="cardinner" :class="'carditem' + item.index">
                <div class="cardmeasure" v-if="item.option.showMeasure">{{ item.option.measureName }}</div>
                <div class="cardnum" :style="cardMainColor(item)">
                  <span>{{ item.option.value }}</span>
                  <b
                    :style="{
                      'font-size': parseInt(item.option.numberFontSize) > 36 && !isMobile ? parseInt(item.option.numberFontSize) / 3 + 'px' : '12px',
                    }"
                    >{{ item.option.numberunit }}{{ item.option.unitName }}</b
                  >
                </div>
                <div class="card-contrast dis_flex_center">
                  <div
                    class="card-contrast-item"
                    v-show="item.option.cardConrastdata.length > 0"
                    v-for="(carditem, cardidx) in item.option.cardConrastdata"
                    :key="cardidx"
                  >
                    <label v-text="carditem.title"></label>
                    <span :class="carditem.value.includes('-') ? 'arrow-down' : 'arrow-up'">
                      <b v-text="carditem.value"></b>
                      <i :class="carditem.value.includes('-') ? 'el-icon-bottom' : 'el-icon-top'"></i>
                    </span>
                  </div>
                </div>
              </div>
            </div>
            <div class="mapbox" v-else-if="item.option && item.reqObj.mode == 'map'" :ref="'chartmap' + item.index" style="height:100%;">
              <BIMap :map-config="item.option.mapConfig" :idx="item.index" :key="item.mapkey" style="height:100%;"></BIMap>
            </div>
            <echartItem v-else-if="item.option" :ref="'chart' + item.index" :resdata="item" :parent="parentset"></echartItem>
          </template>
        </template>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import { getBookmarks, getDashboard } from '@/api/apiV2_dashboard'
import BI_config from '@/utils/config'
import Scheduler from '@/script/global/Scheduler.js'
import dashbdjs from '@/views/dashboard/dashboardjs'
import { allColor } from '@/datajs/static.js'

import cardinitMark from '@/views/dashboard/carddashboard/cardinitMark.js'

// import datatime from './datatime/datatime'
import datatime from './datatimeV2/index.vue'
import echartItem from '@/components/echartItem'
import MyTable from '@/components/tables/MyTable'
import funneltable from '../dashboard/funneltable'
import BIMap from '@/components/Map/Map'
import carddashboard from '@/views/dashboard/carddashboard/carddashboard'

export default {
  data() {
    return {
      position: [],
      chartdatacache: [],
      chartData: [],
      copyChartData: [],

      allColor: null,
      datatimekey: 1,
      contrastoptions: [
        { value: 'nocontrast', label: '无对比' },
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

      parentset: {}, //父组件操作

      clientWidth: 0,

      tablefullkey: 0,
      chartsetidx: -1,
      fullchartidx: -1,

      setvisible: false,
      isMobile: false,
    }
  },
  components: {
    datatime,
    echartItem,
    MyTable,
    funneltable,
    BIMap,
    carddashboard,
  },
  computed: {
    ...mapState({
      dashboardHash: state => state.dashboardHash,
      basicInfo: state => state.basicInfo,
      pageunit: state => state.pageunit,
      projectID: state => state.projectID,
      system: state => state.system,
    }),
  },
  watch: {
    pageunit: function() {
      this.$pageunit = this.pageunit
    },
  },
  created() {
    const ua = navigator.userAgent
    const ipad = ua.match(/(iPad).*OS\s([\d_]+)/),
      isIphone = !ipad && ua.match(/(iPhone\sOS)\s([\d_]+)/),
      isAndroid = ua.match(/(Android)\s+([\d.]+)/)
    this.isMobile = isIphone || isAndroid

    this.clientWidth = document.body.clientWidth - 20
    this.$pageunit = this.pageunit
    this.allColor = allColor
    this.init()
  },
  methods: {
    async init() {
      this.$store.commit('setFullPath', this.$route.fullPath)
      let dashboardID = this.$route.hash.replace('#/', '').split('?')[0]
      if (!dashboardID && dashboardID !== 0) return
      let res = await getDashboard(dashboardID)
      this.dashboard = res.data || {}
      getBookmarks(this.system, dashboardID).then(v => {
        if (!v.error) {
          v.data = this.$commonJs.caseToggle(v.data)
          let detail = { dashboard: this.dashboard }
          detail.dashboard.bookmarks = v.data
          this.bookmarks = v.data
          const scheduler = new Scheduler(5, this.$route.fullPath)
          this.bookmarks.forEach((el, i) => {
            this.copyChartData.push({ idx: i })
            dashbdjs.getChartData(this, BI_config, detail, el, i, scheduler)
          })
          scheduler.start()
        }
      })
    },
    resetChartOption(idx, optdata) {
      optdata.color = this.initChartColor(this.chartData[idx])
      this.$set(this.chartData[idx], 'option', optdata)
    },
    initChartColor(cur) {
      let mainColoridx = 0
      let mainColor = null
      let chartColoridx = 0
      if (cur.version == '2.0') {
        mainColoridx = cur.rdMainColor != null && cur.rdMainColor != '0' ? cur.rdMainColor : this.basicInfo.project.mainColor

        mainColor = cur.rdMainColor > 0 ? this.allColor['color' + (mainColoridx - 1)] : this.allColor['color' + mainColoridx]
        chartColoridx = cur.rdChartColor != null ? cur.rdChartColor : 0
      } else {
        mainColoridx = this.basicInfo.project.mainColor
        mainColor = this.allColor['color' + mainColoridx]
        chartColoridx = cur.rdChartColor != null ? cur.rdChartColor : 0
      }
      return mainColor[chartColoridx]
    },
    gettimeRange1(idx, el, time, scheduler) {
      let newitem = {}
      newitem.v2time = [time]
      newitem.index = idx
      newitem.item = el
      if (el.searchCode === 'combination') {
        cardinitMark.gettimeRange(this, newitem, BI_config, '', '', scheduler)
      } else {
        dashbdjs.gettimeRange(this, newitem, '', '', scheduler)
      }
      // this.datatimekey++
    },

    gettimeRange2(idx, el, time) {
      let newitem = {}
      newitem.v2time = [time]
      newitem.index = idx
      newitem.item = el
      if (el.searchCode === 'combination') {
        cardinitMark.gettimeRange(this, newitem, BI_config, '', 'contrast')
      } else {
        dashbdjs.gettimeRange(this, newitem, '', 'contrast')
      }
      // this.datatimekey++
    },
    searchchange(idx, req, item, type) {
      this.chartData[idx].option = null
      dashbdjs.searchchange(this, idx, req, item, type)
    },
    cardMainColor(item) {
      let col = []
      let colors = ''
      if (item.version == '2.0') {
        if (item.rdMainColor == 0) {
          col = this.allColor['color' + this.basicInfo.project.mainColor]
        } else {
          col = this.allColor['color' + (item.rdMainColor - 1)]
        }
      } else {
        col = this.allColor['color' + this.basicInfo.project.mainColor]
      }

      colors = col[item.rdChartColor]
      let numberFontSize = item.option.numberFontSize
      // let size = numberFontSize == 'auto' ? '' : numberFontSize
      let size = numberFontSize == 'auto' ? '' : '36px'
      let fontsize = size ? 'font-size:' + size : ''
      let sty = fontsize ? 'color:' + colors[0] + ';' + fontsize : 'color:' + colors[0]
      return sty
    },
    changeAlltime(item) {
      const time = item.time
      const slot = item.slot
      this.alltime = time
      if (this.chartData.length == 0) {
        return
      }
      const scheduler = new Scheduler(5, this.$route.fullPath)
      this.chartData.forEach((el, idx) => {
        if (el.reqObj.timeRange || (el.reqObj.parameter && el.reqObj.parameter.timeRanges)) {
          if (el.version == '2.0') {
            el.reqObj.parameter.timeRanges[0] = JSON.parse(JSON.stringify(this.alltime.v2time[0]))
          } else {
            el.reqObj.timeRange[0] = JSON.parse(JSON.stringify(this.alltime.v2time[0]))
          }
          this.datatimekey++
          time.index = idx
          time.item = el

          this.gettimeRange1(idx, el, this.alltime.v2time[0], scheduler)
        }
      })
      scheduler.start()
    },
  },
  mounted() {},
}
</script>

<style lang="scss">
@import './datatime/datatime.scss';
@import './dashboard.scss';
</style>
