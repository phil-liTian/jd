<template>
  <div class="chartpart clearfix">
    <div ref="downpngref" class="chart-l">
      <div class="chart-top">
        <h3>{{ setData.chartSetting.nameCN }}</h3>
        <div class="timeflex dis_flex" v-if="chartTime && analysisType != 'advance' && !downpngidx">
          <extDatetime
            v-if="chartTime"
            :proptimeidx="0"
            :propDate="chartTime"
            @timechange="
              item => {
                timechange(0, item)
              }
            "
          />
          <el-select class="set-contrast" v-model="contrastType" size="mini" @change="contrastchange">
            <el-option v-for="item in contrastoptions" :key="item.value" :label="item.label" :value="item.value"></el-option>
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
                <p>
                  若分组方式中设置了“事件发生时间”的分组粒度大于用户所选时间范围，则系统自动按分组的时间粒度计算数据。
                </p>
                <p>
                  举例，时间控件选择的时间为“2020-10-01 至 2020-10-07” ，分析维度中“事件发生时间”按“月”分组。则：
                </p>
                <p>1）基准数据为“2020-10-01 至 2020-10-31”的数据；</p>
                <p>2）环比数据为“2020-09-01 至 2020-09-30”的数据；</p>
                <p>3）同比数据为“2019-10-01 至 2019-10-31”的数据。</p>
              </li>
            </ul>
            <i class="wenhao iconfont iconwenhao4" slot="reference"></i>
          </el-popover>
          <extDatetime
            v-if="contrastType == 'Contrast' && chartoption.chartSetting.type != 'gauge'"
            :proptimeidx="1"
            :propDate="chartTime"
            @timechange="
              item => {
                timechange(1, item)
              }
            "
          />
        </div>
        <!-- 导出的时间 -->
        <div class="timeflex downpng dis_flex" v-if="chartTime && analysisType != 'advance' && downpngidx">
          <showDatetime :key="JSON.stringify(chartTime[0])" :proptimeidx="0" :propDate="chartTime" />
          <el-select class="set-contrast" v-model="contrastType" size="mini" @change="contrastchange">
            <el-option v-for="item in contrastoptions" :key="item.value" :label="item.label" :value="item.value"></el-option>
          </el-select>
          <showDatetime
            v-if="contrastType == 'Contrast' && chartoption.chartSetting.type != 'gauge'"
            :key="JSON.stringify(chartTime[1])"
            :proptimeidx="1"
            :propDate="chartTime"
          />
        </div>
        <div class="chart_setting">
          <div
            v-if="chartoption && chartoption.cardinfos && chartoption.cardinfos.parameter && chartoption.cardinfos.parameter.code == 'preference_top_analysis'"
          >
            <el-checkbox v-model="isShowMeasureNumber" @change="onShowMeasureNumber"></el-checkbox>显示指标数值
          </div>
          <div v-if="showrealtime && $commonJs._point('BI_F0056')">
            <el-checkbox v-model="realtimechecked"></el-checkbox>实时更新
            <el-popover popper-class="realtime-popover" placement="bottom-start" width="60" trigger="click" v-model="realtimePopover">
              <div>勾选 “ 实时更新 ” 报表数据支持每10分钟更新一次</div>
              <i slot="reference" class="wenhao iconfont iconwenhao4"></i>
            </el-popover>
          </div>
          <div v-if="$commonJs._point('BI_F0002') && !downpngidx" class="chart_setting_export">
            <i class="el-icon-refresh-right" @click="refresh" title="刷新"></i>
            <el-popover popper-class="down-popover" placement="bottom-end" width="60" trigger="click" v-model="poperdown">
              <ul>
                <li @click="downPNG"><i class="iconfont icondaochupng"></i>导出 png</li>
                <li @click="downExcel"><i class="iconfont icondaochu"></i>导出 Excel</li>
              </ul>
              <i slot="reference" class="el-icon-download" title="导出"></i>
            </el-popover>
          </div>
        </div>
      </div>
      <div class="chart-box" v-if="searchRes.rows.length > 0 && tableData" :style="{ height: isShowTotal ? 'calc(100% - 82px)' : 'calc(100% - 52px)' }">
        <vue-bi-echarts
          v-if="chartData.cardinfos"
          :ref="'chart'"
          :key="chartKey"
          :cardinfos="chartData.cardinfos"
          :rowheight="isShowTotal ? parseInt(chartheight) - 132 : parseInt(chartheight) - 112"
          @changesort="changesort"
        ></vue-bi-echarts>
      </div>
      <div class="nodata dis_flex_center" v-if="searchRes.rows.length == 0">
        <div>
          <img src="@/assets/images/nodata-bg.png" alt />
          <span>暂无数据</span>
        </div>
      </div>
    </div>
    <!-- 图表设置 -->
    <chartSet
      v-if="setData && searchRes"
      class="chart-r"
      :setdata.sync="setData"
      :searchres="searchRes"
      :charttypedata="charttypedata"
      :analysisType="analysisType"
      :chartoption="chartoption"
      @set-change="debounceset"
    />
  </div>
</template>
<script>
import { mapState } from 'vuex'
import html2canvas from 'html2canvas'
import _ from 'lodash'
// import chartItem from './chartItem'
import chartSet from './chartSet'
import { exportBehavior, exportAttribute, exportSegment, exportAdvance, exportTemplate, postbzlog, getdataexportmode } from '@/api/bi'
import bi_echarts from 'mallcoo_bi_echarts'
const Table = bi_echarts.Table
// import { Behavior } from '@/script/drowChart/behavior'

import BI_config from '@/utils/config'
import { downloadExcel } from './downExcel.js'

export default {
  name: 'chart',
  props: ['chartoption', 'charttypedata', 'analysisType', 'chartheight'],
  data() {
    return {
      chartTime: '',

      downpngidx: false,
      poperdown: false,
      showrealtime: false,
      realtimechecked: false,
      isShowMeasureNumber: false,
      realtimePopover: false,
      contrastType: '',
      contrastoptions: [
        { value: 'Current', label: '无对比' },
        { value: 'Contrast', label: '对比' },
        { value: 'Last', label: '同比' },
        { value: 'Circle', label: '环比' },
        { value: 'LastAndCircle', label: '同环比' },
      ],
      slot: 'day',

      searchRes: '',
      searchParam: '',
      setting: '',

      isShowTotal: false,
      Totals: null,
      totalNum: '',
      totalOptions: [],
      curcardlabel: '',
      curcard: '',

      chartData: {},
      chartKey: 0,
      // tableKey: 0,
      col: [],
      tableData: [],
      opts: {},
      setData: null,
      orginResult: {},
      sorttable: [],

      tableInitData: '',
      tableObj: {},

      allBehaviorEvent: [],
      allTemplateEvent: [],
      segmentobj: {},

      looprealtime: '',
      // mapkey: 0,
      debounce: _.debounce(
        isname => {
          this.setchange(isname)
        },
        300,
        {
          trailing: true,
        }
      ),
    }
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      pageunit: state => state.pageunit,
      weathers: state => state.weathers,
      festivals: state => state.festivals,
      projectMalls: state => state.projectMalls,
      behaviorMeta: state => state.behaviorMeta,
      segmentMeta: state => state.segmentMeta,
      tempBehaviorMeta: state => state.tempBehaviorMeta,
      enableRealtimeRefresh: state => state.enableRealtimeRefresh,
    }),
  },
  watch: {
    pageunit: function() {
      this.$emit('changeset', this.chartoption)
    },
    realtimechecked: function() {
      this.$store.commit('setEnableRealtimeRefresh', this.realtimechecked)
      if (this.realtimechecked) {
        this.initlooprealtime()
      } else {
        clearInterval(this.looprealtime)
      }
    },
  },
  components: {
    // chartItem,
    chartSet,
    // MyTable,
    // BIMap,
    // Map3d,
    // FunnelTable,
  },
  methods: {
    debounceset(item) {
      this.setting = item.setting
      const isname = item.isname
      this.debounce(isname)
    },
    timechange(idx, item) {
      this.chartTime[idx] = item
      this.$emit('timechangeset', this.chartoption)
    },
    contrastchange(item) {
      if (item == 'Contrast' && this.chartTime.length == 1) {
        const firstTime = this.chartTime[0].mode == 'Relative' ? this.$commJs1.getshowdata(this, this.chartTime[0], 'contrast') : this.chartTime[0]
        const diff_days = this.moment(firstTime.end).diff(this.moment(firstTime.start), 'days')
        const contrastData1 = this.moment(firstTime.start)
          .subtract(diff_days + 1, 'days')
          .format('YYYY-MM-DD')
        const contrastData2 = this.moment(firstTime.start)
          .subtract(1, 'days')
          .format('YYYY-MM-DD')
        let list = {
          start: contrastData1,
          end: contrastData2,
          mode: firstTime.mode,
        }
        this.chartTime.push(list)
      } else {
        this.chartTime = [this.chartTime[0]]
      }
      this.chartoption.searchParam.contrastType = item
      this.chartoption.searchParam.timeRanges = this.chartTime
      this.$emit('timechangeset', this.chartoption)
    },
    setchange(isname) {
      if (!this.setting.propSet && this.analysisType && this.analysisType.usage != 'Funnel') return
      const lastChartType = _.cloneDeep(this.chartoption.chartSetting.type)
      this.chartoption.chartSetting = this.setting
      this.$emit('changestatic', this.setting)
      this.$emit('changetype', this.chartoption)
      // 累计值
      if (this.setting.preventReload) {
        delete this.setting.preventReload
        return
      }
      // 分群明细
      if (
        (this.setting.type == 'table_segment' && lastChartType != 'table_segment') ||
        (this.setting.type != 'table_segment' && lastChartType == 'table_segment')
      ) {
        setTimeout(() => {
          this.Event.$emit('segmentSearch')
        }, 200)
        return
      }
      let searchRes = {
        rows: [...this.searchRes.rows],
        columns: [...this.searchRes.columns],
      }
      searchRes = Object.assign({}, this.searchRes, searchRes)
      let d1 = this.getFilterRes(searchRes)
      this.getTableOption(this.chartoption, d1)
      this.chartData.orginResult = d1
      this.chartData.reqObj = { parameter: this.chartoption.searchParam }
      // this.chartData.option = this.searchRes.rows.length == 0 ? '' : Behavior(this, d1, this.setting, this.chartoption.searchParam, this.opts, this.tableInitData)
      this.chartData.chartSetting = this.setting

      this.Event.$emit('change-columns', d1.columns)

      // if (this.setData.chartSetting.type == 'card' && this.chartData.option.arr) {
      //   this.initcurcard()
      // }
      const category = this.analysisType && this.analysisType.category == 'template' ? 'template' : this.analysisType
      if (category === 'template' && this.analysisType.usage === 'Path' && this.setting.type === 'table') {
        this.setting.type = 'table_path'
      }
      const hotmapdata = this.chartoption.cardinfos && this.chartoption.cardinfos.hotmapdata ? this.chartoption.cardinfos.hotmapdata : ''
      let cardinfos = {
        index: 1,
        cardkey: '1',
        parameter: this.chartoption.searchParam,
        settings: this.setting,
        result: d1,
        hotmapdata,
        projectopts: {
          basicInfo: this.basicInfo,
          theme: 0,
          mainColor: this.basicInfo.project.mainColor,
          pageunit: this.basicInfo.project.axisUnit,
          contrastTrendColor: this.basicInfo.project.contrastTrendColor,
          projectMalls: this.projectMalls,
          weathers: this.weathers,
          festivals: this.festivals,
          analysisUrl: BI_config.analysisUrl,
        },
        cardopts: {
          searchCode: this.chartData.searchCode,
          category: category,
        },
      }
      if (category == 'segment') {
        cardinfos.cardopts.uniqueID = d1.uniqueID
        cardinfos.cardopts.segmentName = this.setting.nameCN || this.setting.nameEN
      }
      this.chartData.cardinfos = cardinfos

      // this.mapkey++
      // this.chartKey++
      if (!isname) {
        this.chartKey = Math.random()
      }
    },

    buildChartSet() {
      // this.$emit('chartSetCahnge',searchParam)
    },
    getTableOption(chartoption, d1) {
      if (chartoption.chartSetting.type == 'table') {
        d1 = _.cloneDeep(d1)
      }
      this.orginResult = d1
      const styleSet = this.chartoption.chartSetting.styleSet
      //如果 切换时没有累计值 allDimValues
      if (!styleSet.allDimValues) {
        d1.columns = d1.columns.filter(item => {
          return item.usage !== 'History'
        })
      }
      let groups = d1.columns.filter(item => {
        return item.usage === 'Group'
      })
      let prop = d1.columns.filter(item => {
        return item.usage !== 'Group'
      })

      let opts = {
        ...this.chartoption.chartSetting,
        analysisType: this.analysisType,
      }
      this.tableObj = new Table({
        opts,
        columns: d1.columns,
        result: d1.rows,
      })
      // Table 内部修改了rows 需要同步更新d1
      d1.rows = this.tableObj.params.result
      this.tableInitData = this.tableObj.init()
      this.setPivot(groups, prop)
    },
    //根据过滤条件 重组res
    getFilterRes(searchRes) {
      let copyres = _.cloneDeep(searchRes)
      const copyColumns = JSON.parse(JSON.stringify(copyres.columns))
      const propsetGroup = this.setData.chartSetting?.propSet?.groups ?? []
      let res = copyres
      let filterSet = this.setData.chartSetting && this.setData.chartSetting.filterSet
      let groups = copyColumns.filter(x => {
        return x.usage == 'Group'
      })
      let measures = copyColumns.filter(x => {
        return x.usage == 'Measure'
      })
      let row = copyres.rows.filter(x => {
        let s = ''
        let isUnknown = false
        groups.forEach((g, gidx) => {
          //隐藏未知
          if (filterSet.hideUnknown) {
            if (x[g.alias] == '-') {
              isUnknown = true
            }
          }
          if (gidx < groups.length - 1 && groups.length > 1) {
            s += x[g.alias] + '[|]'
          } else {
            s += x[g.alias]
          }
        })
        x.sys_gen_key = s
        // 指标类型 PERCENTAGE_DIRECT 的值 *0.01
        if (!x.per_direct) {
          copyColumns.forEach(m => {
            if (m.displayType == 'PERCENTAGE_DIRECT') {
              x[m.alias] = x[m.alias] * 0.01
            }
          })
          x.per_direct = true
        }
        return x && !isUnknown
      })
      if (copyColumns.length > 0) {
        //过滤改变指标名称时 同步修改返回结果的指标名称和同环比的指标名称
        let oldname = ''
        let columns = copyColumns.filter(x => {
          if (x.usage === 'Group') {
            const grp = propsetGroup.find(g => g.fullAlias === x.fullAlias)
            if (grp) x.title = grp.title
          }
          let targ =
            filterSet &&
            filterSet.columns &&
            filterSet.columns.find(t => {
              if (t.fullAlias == x.fullAlias) {
                oldname = x.title
              }
              return t.fullAlias == x.fullAlias
            })

          let isshow = targ && (!targ.usage || targ.usage === 'Measure') ? targ.selected : true
          x.title = targ && (!targ.usage || targ.usage === 'Measure') ? targ.name : this.reviseName(x)
          if (!targ) {
            let meatarg =
              filterSet &&
              filterSet.columns &&
              filterSet.columns.find(t => {
                return x.alias.includes(t.alias + '_')
              })
            if (meatarg) {
              x.title = x.title.replace(oldname, meatarg.name)
            }
          }
          return isshow
        })
        //指标数值过滤开启时，根据指标start，end过滤数值  //都不为空 1个为空 都为空
        if (filterSet.filterValue) {
          row = row.filter(x => {
            let istrue = true
            filterSet.columns.forEach(c => {
              let val =
                c.filterCode && x[c.filterCode]
                  ? typeof x[c.filterCode] === 'number'
                    ? x[c.filterCode]
                    : x[c.filterCode] == '-'
                    ? '-'
                    : parseFloat(x[c.filterCode].replace(/[,]/g, ''))
                  : x[c.alias]
              if ((c.start || c.start === 0) && (c.end || c.end === 0) && c.start <= c.end && val >= c.start && val <= c.end) {
              } else if ((c.start || c.start === 0) && (c.end || c.end === 0) && c.start > c.end && val >= c.start) {
              } else if (!c.start && c.start !== 0 && (c.end || c.end === 0) && val <= c.end) {
              } else if ((c.start || c.start === 0) && !c.end && c.end !== 0 && val >= c.start) {
              } else if (!c.start && c.start !== 0 && !c.end && c.end !== 0) {
              } else {
                istrue = false
              }
            })
            return istrue
          })
        }

        res.rows = row
        res.columns = columns
        // 漏斗
        if (res.funnels) {
          let funnels = res.funnels.map(x => {
            let itemres = this.getFunnelSteps(x, this.setData.chartSetting)
            return itemres
          })
          res.funnels = funnels
        }
      } else {
        res = copyres
      }
      // 如果分组名设置了不可见
      const groupformatlist = propsetGroup.filter(x => x.groupformat && x.groupformat.length > 0)
      if (groupformatlist && groupformatlist.length) {
        res.rows.forEach(x => {
          groupformatlist.forEach(g => {
            g.groupformat.forEach(f => {
              x[g.alias + '_fmorig'] = x[g.alias]
              x[g.alias] = x[g.alias].replace(f, '')
            })
            if (x[g.alias] === '') {
              x[g.alias] = ' '
            }
          })
        })
      }
      propsetGroup.forEach(g => {
        const finditem = res.rows.filter(x => x[g.alias] === '')
        if (finditem && finditem.length) {
          finditem.forEach(x => {
            x[g.alias] = ' '
          })
        }
      })

      return res
    },
    getFunnelSteps(searchRes, settings) {
      const copyColumns = JSON.parse(JSON.stringify(searchRes.columns))
      let res = searchRes
      const propsetGroup = settings?.propSet?.groups ?? []

      let columns = copyColumns.map(x => {
        if (x.usage === 'Group') {
          const grp = propsetGroup.find(g => g.fullAlias === x.fullAlias)
          if (grp) x.title = grp.title
        }
        return x
      })
      res.columns = columns
      return res
    },
    reviseName(column) {
      let name = column.title
      //是否同环比值
      this.searchRes.columns.forEach(x => {
        if (x.alias + '_contrast' == column.alias) {
          // name = '对比' + x.title
          name = column.title
        }
        if (x.alias + '_last' == column.alias) {
          // name = '去年同期' + x.title
          name = column.title
        }
        if (x.alias + '_circle' == column.alias) {
          // name = '上一周期' + x.title
          name = column.title
        }
      })
      return name
    },
    setPivot(groups, prop) {
      this.opts.styleSet = this.chartoption.chartSetting.styleSet
      this.col = this.tableInitData.thead
      this.tableData = this.tableInitData.tbody
      this.sorttable = this.tableInitData.tbody
      this.opts.analysisType = this.analysisType === 'template' ? this.chartoption.searchParam.usage : this.analysisType

      if (
        prop.length == 1 &&
        groups.length == 1 &&
        this.setting.styleSet.aggregation != 'none' &&
        !['table', 'table_hotmap', 'table_more', 'table_path', 'card', 'sankey', 'biaxial_graph', 'map3d'].includes(this.setting.type)
      ) {
        this.isShowTotal = true
      } else {
        this.isShowTotal = false
      }
      if (this.isShowTotal) {
        this.Totals = this.tableInitData.Total[prop[0].alias]
        this.totalOptions = [
          {
            value: 'sum',
            label: '总计',
          },
          {
            value: 'average',
            label: '平均值',
          },
          {
            value: 'median',
            label: '中位数',
          },
        ]
        this.totalChange(this.setting.styleSet.aggregation)
      }
    },
    totalChange(item) {
      if (item == 'sum') {
        this.totalNum = this.$commJs2.thousandBitNum(String(this.Totals.num).includes('.') ? this.Totals.num.toFixed(2) : this.Totals.num)
      } else if (item == 'average') {
        this.totalNum = this.$commJs2.thousandBitNum((this.Totals.num / this.Totals.allLen).toFixed(2))
      } else {
        this.totalNum = this.$commJs2.thousandBitNum(this.Totals.median ? this.Totals.median.toFixed(2) : 0)
      }
    },
    cardStyle() {
      let colors = this.chartData.option?.color ?? []
      return { color: colors[0], fontSize: this.chartData.option.numberFontSize }
    },
    initcurcard() {
      this.curcard = this.chartData.option.arr[0]
      this.curcardlabel = this.curcard.label
    },
    cardchange(item) {
      this.curcardlabel = item
      this.curcard = this.chartData.option.arr.find(x => x.label === item)
    },
    downPNG() {
      this.downpngidx = true
      this.poperdown = false

      const _this = this
      const pageYOffset = window.pageYOffset
      const pageXOffset = window.pageXOffset
      const opts = {
        background: '#FFFFFF',
        logging: false,
        scrollY: -pageYOffset,
        scrollX: -pageXOffset,
        useCORS: true,
        scale: 1,
      }
      setTimeout(() => {
        const dm = _this.$refs['downpngref']
        html2canvas(dm, opts)
        html2canvas(dm, opts).then(canvas => {
          const watermarkCanvas = document.createElement('canvas')
          watermarkCanvas.width = canvas.width
          watermarkCanvas.height = canvas.height
          const watermarkCtx = watermarkCanvas.getContext('2d')
          // 在新 Canvas 上绘制原始图片
          watermarkCtx.drawImage(canvas, 0, 0)

          // 添加水印
          const disableWatermark = this.basicInfo.project.disableWatermark
          const watermarkOpacity = this.basicInfo.project.watermarkOpacity || 12
          const watermarkText = this.basicInfo.user.name
          if (!disableWatermark) {
            watermarkCtx.font =
              '14px -apple-system,BlinkMacSystemFont,"Segoe UI",Roboto, Helvetica, PingFang SC, Hiragino Sans GB, Microsoft YaHei, Arial, sans-serif'
            watermarkCtx.fillStyle = `rgba(0, 0, 0, 0.${watermarkOpacity})`
            watermarkCtx.textAlign = 'center'
            watermarkCtx.textBaseline = 'Middle'
            // 每个水印宽高280*280，计算canvas 行列各多少个水印
            const rows = Math.trunc(canvas.width / 280)
            const cols = Math.trunc(canvas.height / 240)
            for (let r = 0; r < rows; r++) {
              for (let c = 0; c < cols; c++) {
                const centerX = r * 280 + 280 / 2
                const centerY = c * 240 + 240 / 2
                watermarkCtx.translate(centerX, centerY)
                watermarkCtx.rotate((-15 * Math.PI) / 180) // 设置水印的倾斜角度
                watermarkCtx.fillText(watermarkText, 0, 0) // 在中心位置绘制水印文字
                watermarkCtx.rotate((15 * Math.PI) / 180) // 恢复旋转角度
                watermarkCtx.translate(-centerX, -centerY)
              }
            }
          }

          let link = document.createElement('a')
          link.href = watermarkCanvas.toDataURL('image/png')
          link.setAttribute('download', this.chartData.chartSetting.nameCN + '.png')
          link.click()
          _this.downpngidx = false
        })
      }, 100)
      postbzlog({
        operation: 'export',
        collection: 'Bookmark_Export',
        content: { url: window.location.href, tag: '导出png图片' },
      })
    },

    changerealtime() {},
    initrealtime(item, init) {
      let realtime = true
      let enents = []
      if (init) {
        this.isShowMeasureNumber = item.isShowMeasureNumber
      }
      if (this.analysisType === 'behavior') {
        // 事件分析
        if (init && item.events) {
          enents = item.events.map(x => x.id)
        } else {
          enents = item.map(x => x.id)
        }
        const event = this.allBehaviorEvent && this.allBehaviorEvent.filter(x => enents.includes(x.id))
        const noneRealTime = event && event.find(x => !x.isRealtime)
        if (noneRealTime) {
          realtime = false
        }
      } else if (this.analysisType === 'segment') {
        // 分群分析
        // 分群不能有实体事件 且 用户行为和排序的 事件都要满足
        if (init) {
          this.segmentobj = (item && item.filter) || {}
          this.segmentobj['paging'] = item.paging
        } else {
          if (item.entity) {
            this.segmentobj['entity'] = item.entity
          }
          if (item.behavior) {
            this.segmentobj['behavior'] = item.behavior
          }
          if (item.paging) {
            this.segmentobj['paging'] = item.paging
          }
        }
        if (this.segmentobj.entity) {
          realtime = false
        } else {
          if (this.segmentobj.behavior) {
            enents = this.segmentobj.behavior.events.map(x => x.id)
          }
          if (this.segmentobj.paging) {
            enents.push(this.segmentobj.paging.id)
          }
          const event = this.allBehaviorEvent && this.allBehaviorEvent.filter(x => enents.includes(x.id))
          const noneRealTime = event.find(x => !x.isRealtime)
          if (noneRealTime) {
            realtime = false
          }
        }
      } else if (this.analysisType === 'template' || this.analysisType.category === 'template') {
        // 模板分析
        const eventtemp = item.components.filter(x => x.type == 'Event')
        eventtemp &&
          eventtemp.forEach(x => {
            x.events.forEach(e => {
              enents.push(e.id)
            })
          })
        const event = this.allTemplateEvent && this.allTemplateEvent.filter(x => enents.includes(x.id))
        const noneRealTime = event && event.find(x => !x.isRealtime)
        if (noneRealTime) {
          realtime = false
        }
      } else {
        realtime = false
      }
      this.showrealtime = realtime
    },
    isEventRealtime(events) {
      let isRealtime = true

      return isRealtime
    },
    initlooprealtime() {
      const realtimeCacheWindow = this.basicInfo?.project?.realtimeCacheWindow ?? 600
      this.looprealtime = setInterval(() => {
        this.$emit('refresh', 'realtime')
      }, realtimeCacheWindow * 1000)
    },
    async downExcel() {
      let self = this
      this.poperdown = false
      if (this.canOfflineExport()) {
        let params = {
          definition: self.setData.searchParam,
          fileName: self.setData.chartSetting.nameCN,
        }
        let timestr = this.moment().format('YYYYMMDDHHmmss')
        if (self.analysisType == 'behavior') {
          params.fileName = params.fileName || '事件分析-' + timestr
          await exportBehavior(params)
        } else if (self.analysisType == 'attribute') {
          params.fileName = params.fileName || '属性分析-' + timestr
          await exportAttribute(params)
        } else if (self.analysisType == 'segment') {
          params.fileName = params.fileName || '分群分析-' + timestr
          params.definition = { uniqueID: self.setData.searchRes.uniqueID }
          await exportSegment(params)
        } else if (self.analysisType === 'template' || self.analysisType.category == 'template') {
          params.fileName = params.fileName || '模板分析-' + timestr
          await exportTemplate(params)
        } else if (self.analysisType == 'advance') {
          params.fileName = params.fileName || '聚合分析-' + timestr
          await exportAdvance(params)
        }
        msgbox()
      } else {
        let res = await getdataexportmode()
        let dataExportMode = res.data
        this.downLoadExcel(dataExportMode)
        if (dataExportMode == 2) {
          msgbox()
        }
      }
      postbzlog({
        operation: 'export',
        collection: 'Bookmark_Export',
        content: { url: window.location.href, tag: '导出Excel' },
      })

      function msgbox() {
        setTimeout(() => {
          const h = self.$createElement
          self.$msgbox({
            title: '提示',
            message: h('div', null, [h('div', null, '下载任务创建成功，稍后请在下载中心查看！ '), h('div', null, '(超过Excel行数上限自动导出CSV格式)')]),
            confirmButtonText: '确定',
            type: 'warning',
            callback: () => {
              window.open(BI_config.bigmanage + `${BI_config.manageProxy}/manage/downCenter/${self.basicInfo.project.id}`)
            },
          })
        }, 500)
      }
    },

    canOfflineExport() {
      if (this.setData.searchRes.actualLength <= 10000) return false
      if (!this.analysisType) return false
      if (this.analysisType.usage == 'Scatter') return false
      //离线导出仅支持事件和属性分析 其它分析开发中
      //this.analysisType.category == 'template' advance
      if (this.analysisType.category == 'template') {
        if (this.chartoption.canOfflineExport) {
          return true
        }
      }
      if (!['behavior', 'attribute', 'segment', 'advance'].includes(this.analysisType)) return false
      return true
    },

    downLoadExcel(dataExportMode) {
      let taskType = '分析模型导出'
      if (dataExportMode == 2) {
        if (this.analysisType == 'behavior') {
          taskType = '事件分析导出'
        } else if (this.analysisType == 'attribute') {
          taskType = '属性分析导出'
        } else if (this.analysisType == 'template' || this.analysisType.category == 'template') {
          taskType = '模板分析导出'
        } else if (this.analysisType == 'advance') {
          taskType = '聚合分析导出'
        } else if (this.analysisType == 'combination') {
          taskType = '卡片组合导出'
        }
      }
      if (this.setData.chartSetting.type === 'table_more') {
        const initoption = this.$refs['chart'].exportOption(this.chartoption.cardinfos.cardresizekey)
        const tabidx = initoption.activeTabName.replace(/[^0-9]/gi, '')
        const curd = initoption.data[tabidx]
        const col = curd.tableHead.map(x => {
          if (x.usage === 'Group') {
            return {
              label: x.title,
              prop: x.alias,
              isGroup: true,
            }
          } else {
            return {
              clickableType: x.clickableType,
              displayType: x.displayType,
              fullAlias: x.fullAlias,
              label: x.title,
              prop: x.alias,
            }
          }
        })
        downloadExcel(this.setData.chartSetting.nameCN, this.opts, curd.sortData, col, this.tableObj, this.setting, dataExportMode, taskType)
      } else {
        const thead_orig = this.tableInitData.thead_orig ? this.tableInitData.thead_orig : this.tableInitData.thead
        const tbody_orig = this.tableInitData.tbody_orig ? this.tableInitData.tbody_orig : this.sorttable
        downloadExcel(this.setData.chartSetting.nameCN, this.opts, tbody_orig, thead_orig, this.tableObj, this.setting, dataExportMode, taskType)
      }
    },
    changesort(item) {
      this.sorttable = item
    },
    reloadQuery() {},
    getColor(value, nums, colors) {
      let color = ''
      nums.forEach((x, i) => {
        if (i < 9 && value > x[0] && value <= x[1]) {
          color = colors[i]
        }
        if (i == 9 && value > x[0]) {
          color = colors[i]
        }
      })
      return color
    },
    isnohead(opts, res) {
      let group = res.columns.filter(x => {
        return x.usage == 'Group'
      })
      if (group.length == 0 && opts.styleSet.enablePivot == 'full') {
        return true
      } else {
        return false
      }
    },
    refresh() {
      this.$emit('refresh')
    },
    onShowMeasureNumber() {
      this.$emit('showMeasureNumber', this.isShowMeasureNumber)
    },
    init() {
      let allEvents = []
      this.behaviorMeta.forEach(x => {
        allEvents = allEvents.concat(x.events)
      })
      this.allBehaviorEvent = allEvents

      if (this.analysisType === 'template') {
        let templateEvents = []
        this.tempBehaviorMeta.forEach(x => {
          templateEvents = templateEvents.concat(x.events)
        })
        this.allTemplateEvent = templateEvents
      }
    },
  },
  created() {
    this.setData = this.chartoption
    this.searchRes = this.chartoption.searchRes
    this.searchParam = this.chartoption.searchParam
    this.setting = this.$commonJs.compatibleHistory(this.chartoption.chartSetting)

    let param = this.chartoption.searchParam
    this.contrastType = param && param.contrastType ? param.contrastType : ''
    this.chartTime = param && param.timeRanges ? param.timeRanges : null
    this.chartData = {
      index: 0,
      option: null,
      version: '2.0',
      searchCode: this.analysisType,
      ...this.chartoption,
    }

    this.setData.searchRes.actualLength = this.setData.searchRes.rows.length
    this.setData.searchRes.rows = this.setData.searchRes.rows.slice(0, 10000)
    const isContrastWithTenThousandLines = (this.searchRes && this.searchRes.isContrastWithTenThousandLines) || null
    if (this.canOfflineExport() || isContrastWithTenThousandLines) {
      const confirmtext = isContrastWithTenThousandLines
        ? '您查询的数据量过大（已超过10000条），暂不支持数据同比、环比以及对比分析。'
        : '您查询的数据量过大，页面仅显示10000条，更多数据请点击【导出EXCEL】下载查看。'
      this.$confirm(confirmtext, '提示', {
        confirmButtonText: '确定',
        showCancelButton: false,
        showClose: false,
        type: 'warning',
      })
        .then(() => {
          if (isContrastWithTenThousandLines) {
            // 同环比改为无对比
            this.contrastType = 'Current'
            this.$emit('upTenThousandLines')
          }
        })
        .catch(() => {})
    }
    this.init()
    this.initrealtime(param, 'init')
  },
  mounted() {
    const _this = this
    _this.$emit('onLoaded')
    _this.Event.$on('realtimeEvent', item => {
      _this.initrealtime(item)
    })
    this.realtimechecked = this.enableRealtimeRefresh
  },
  destroyed() {
    this.Event.$off('realtimeEvent')
  },
}
</script>
<style lang="scss">
.realtime-popover {
  min-width: 220px;
}
.down-popover {
  min-width: 120px;
  ul {
    li {
      cursor: pointer;
      line-height: 24px;
      i {
        margin-right: 5px;
        font-size: 12px;
      }
      &:hover {
        @include high_color1($highcolor-cheng);
      }
    }
  }
}
</style>
<style lang="scss" scoped>
@import '@/assets/style/pages/chartbox.scss';
.downpng {
  ::v-deep i {
    opacity: 0 !important;
  }
}
</style>
