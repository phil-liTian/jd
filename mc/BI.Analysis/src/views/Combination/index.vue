<template>
  <div class="cardCombined" v-if="combinationList">
    <save-card
      v-if="bookmarkres"
      :cardinfo="cardinfo"
      :bookmarkres="bookmarkres"
      :cardlist="cardList"
      :griddata="gridData"
      :nameinfo="nameInfo"
      :charttime="chartTime"
      :contrastType="contrastType"
    ></save-card>
    <div class="cardmain">
      <div class="leftbox">
        <draggable :options="options1" @start="moveStart" @end="moveEnd" class="dragArea">
          <span title="文字" class="iconfont iconwenben"></span>
          <span
            class="dis_flex_center"
            v-for="(t, tidx) in cardtypelist"
            v-show="t.type != 'map3d' && !t.hidden"
            :key="tidx"
            :title="t.text"
            :style="{
              display: t.hidden ? 'none' : 'inline-block',
              backgroundImage: `url(${require('@/assets/images/spirits/spirit' + mainColor + '.png')})`,
              backgroundSize: `112px 1498px`,
              backgroundPositionX: '0',
              backgroundPositionY: -63 * (t.iconindex - 1) + 'px',
            }"
          ></span>
        </draggable>
      </div>
      <div class="rightbox clearfix">
        <div class="chart">
          <div class="chart-top">
            <h3>{{ nameInfo.nameCN }}</h3>
            <div class="timeflex dis_flex" v-if="chartTime && chartTime[0]">
              <extDatetime
                v-if="chartTime"
                :key="JSON.stringify(chartTime)"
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
                v-if="contrastType == 'Contrast'"
                :proptimeidx="1"
                :propDate="chartTime"
                @timechange="
                  item => {
                    timechange(1, item)
                  }
                "
              />
            </div>
          </div>
          <div v-if="isMove" class="cardbox">
            <draggable class="dragAreato" :class="{ dashedArea: isMove }" v-model="cardboxdata" :options="options2">
              <carddashboard :key="dashkey" :griddata="gridData" :cardlist="cardList" :dragtype="true"></carddashboard>
            </draggable>
          </div>
          <div v-if="!isMove && gridData.length > 0" class="cardbox">
            <carddashboard
              ref="dashref"
              :key="dashkey"
              :griddata="gridData"
              :cardlist="cardList"
              :cardidx="currentidx"
              :charttime="chartTime"
              :contrastType="contrastType"
              @update="updategrid"
              @checkcard="checkcard"
              :dragtype="false"
            ></carddashboard>
          </div>
          <div v-if="!isMove && gridData.length == 0" class="cardbox nocards">
            <div class="centerbox">
              <i class="iconfont iconxingzhuangjiehe"></i>
              <span>将左侧图标拖拽到此处</span>
            </div>
          </div>
        </div>
        <div class="chart-r">
          <chartset :key="chartsetkey" :nameinfo="nameInfo" :analysisType="analysisType" @namechange="onNameChang" @set-change="setchange"></chartset>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import saveCard from './saveCard'
import draggable from 'vuedraggable'
import carddashboard from './carddashboard/carddashboard'
import chartset from './chartset/chartset'
import { commonjs } from 'bi_common'

import { getBookmark } from '@/api/bi'
import { getcombination } from '@/api/templateApi'
import chartTypeData from './chartset/datajson/chartTypeData.js'
import chartStyleSetList from './chartset/datajson/chartStyleData.js'
import chartStyleSetInitList from './chartset/datajson/chartStyleInit.js'
import common from '@/components/chartBox/common.js'
import combinationTemp from '@/jsondatas/combinationTemp.js'
import datajs from '@/jsondatas/staticdata.js'

export default {
  components: { saveCard, draggable, carddashboard, chartset },
  data() {
    return {
      cardinfo: {
        cardname: '卡片组合标题',
        category: 'combination',
      },
      nameInfo: {
        nameCN: '卡片组合标题',
        nameEN: '',
        content: '',
      },
      chartTime: '',
      cardtypelist: [],

      bookmarkres: null,

      contrastType: 'Current',
      contrastoptions: [
        { value: 'Current', label: '无对比' },
        { value: 'Contrast', label: '对比' },
        { value: 'Last', label: '同比' },
        { value: 'Circle', label: '环比' },
        { value: 'LastAndCircle', label: '同环比' },
      ],

      options1: { group: { name: 'article1', pull: 'clone' }, filter: '.undraggable', sort: false },
      options2: { group: { name: 'article2', pull: 'false', put: 'false' }, sort: false, disabled: false },
      isMove: false,
      cardboxdata: [], //已选卡片
      cardList: [], //组合卡片数据
      currentidx: 0,

      dashkey: 0,
      gridData: [], //位置
      chartsetkey: 0,
      mainColor: '',
    }
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
      basicInfo: state => state.basicInfo,
      combinationList: state => state.combinationList,
      selectcard: state => state.selectcard,
    }),
    analysisType() {
      let bookmark = this.selectcard?.bookmark ?? {}
      if (bookmark.category === 'template') {
        const definition = JSON.parse(bookmark.definition)
        return definition?.parameter?.usage
      } else {
        return bookmark?.category ?? null
      }
    },
  },
  watch: {
    'basicInfo.project.mainColor': function() {
      this.mainColor = this.basicInfo.project.mainColor
      this.dashkey++
    },
    'basicInfo.project.axisUnit': function() {
      this.dashkey++
    },
    'selectcard.chartoption.searchRes': function() {
      if (this.selectcard && this.selectcard.cardtype != 'word') {
        this.chartsetkey++
      }
    },
  },
  created() {
    this.$trackView({ system: 'BI', module: '分析模型', pageName: this.$route.meta.name, path: this.$route.path })
    this.mainColor = this.basicInfo.project.mainColor
    this.init()
    common.getWeatherAndFestivalData()
  },
  methods: {
    async init() {
      const temptype = this.$route.query.temp
      const hastemp = temptype ? combinationTemp[temptype] : null
      let res = await getcombination()
      this.$store.commit('setCombinationList', res.data)

      let bookmarkId = this.$route.params.bookmarkId
      let hash = this.$route.hash
      let que = ''
      let response = ''
      if (bookmarkId) {
        response = await getBookmark(bookmarkId)
        this.nameInfo.nameCN = response.data.nameCN
        this.nameInfo.nameEN = response.data.nameEN
        this.nameInfo.content = response.data.content
        this.bookmarkres = response.data
        this.bookmarkres.definition = this.$commonJs.caseToggle(this.bookmarkres.definition)
      } else {
        this.bookmarkres = {}
      }
      if (hash) {
      } else if (bookmarkId) {
        let bookresData = response.data
        que = JSON.parse(bookresData.definition)
        const tm = que.parameter.timeRanges || que.parameter.timeRange
        if (tm && tm != []) {
          this.chartTime = tm
        }
        if (que.parameter.contrastType) {
          this.contrastType = que.parameter.contrastType
        }
        const analyses = que.parameter.analysis || que.parameter.analyses
        this.cardList = analyses.map((x, i) => {
          let cardtype = this.cardtypelist.find(c => {
            return c.type == x.settings.type
          })
          if (!cardtype) {
            cardtype = {
              iconindex: 0,
              type: 'word',
            }
          }
          return {
            index: 0,
            chartkey: 0,
            cardtype: cardtype.type,
            cardtypeidx: cardtype.iconindex,
            bookmark: x,
            chartoption: {
              chartSetting: x.settings,
              searchParam: '',
              searchRes: '',
            },
          }
        })
        this.gridData = analyses.map((x, i) => {
          return {
            x: x.position.x,
            y: x.position.y,
            w: x.position.row || x.position.w,
            h: x.position.col || x.position.h,
            i,
          }
        })
        this.$store.commit('setSelectcard', this.cardList[0])
        this.chartsetkey++
      } else {
      }

      if (hastemp) {
        this.inittemplist(hastemp)
      }
    },
    initTemp() {
      this.cardtypelist = chartTypeData['allCharts']
    },
    moveStart() {
      this.isMove = true
      this.options2.group = this.options1.group.name
    },
    moveEnd(ev) {
      this.isMove = false
      let cardidx = this.gridData.length
      let oldDraggableIndex = ev.oldDraggableIndex
      //新增卡片的时候 初始根据所选卡片类型 得到初始数据 和初始设置
      if (ev.to.className.includes('dragAreato')) {
        //拿到所有的距离左侧小于6的 得到最大 y 然后看是否能放得下
        let allleft6 = []
        let maxy = null
        if (cardidx > 0) {
          allleft6 = this.gridData.filter(x => {
            return x.x < 6
          })
          if (allleft6.length == 1) {
            maxy = allleft6[0]
          }
          if (allleft6.length > 1) {
            maxy = allleft6.reduce((a, b) => {
              return b.y > a.y ? b : a
            })
          }
        }
        if (maxy && maxy.y + maxy.h > 18) {
          this.$confirm('放置区域不足', '提示', {
            confirmButtonText: '确定',
            type: 'warning',
            closeOnClickModal: false,
            showCancelButton: false,
          })
          return
        }

        const pos = {
          x: 0,
          y: maxy ? maxy.y + maxy.h : 0,
          w: 6,
          h: 6,
          i: cardidx,
        }
        this.gridData.push(pos)
        if (oldDraggableIndex == 21) {
          oldDraggableIndex = 22
        } else if (oldDraggableIndex == 22) {
          oldDraggableIndex = 23
        } else if (oldDraggableIndex == 23) {
          oldDraggableIndex = 24
        }
        let cardtype =
          oldDraggableIndex == 0
            ? 'word'
            : this.cardtypelist.find(x => {
                return x.iconindex == oldDraggableIndex
              }).type

        let settings = cardtype == 'map3d' ? {} : JSON.parse(JSON.stringify(chartStyleSetInitList[cardtype]))

        let list = {
          index: 0,
          position: {
            x: pos.x,
            y: pos.y,
            w: pos.w,
            h: pos.h,
          },
          chartkey: 0,
          cardtype: cardtype,
          cardtypeidx: oldDraggableIndex,
          bookmark: null,
          chartoption: {
            chartSetting: settings,
            searchParam: '',
            searchRes: null,
          },
        }

        this.cardList.push(list)
        this.$store.commit('setSelectcard', list)
        this.currentidx = cardidx
        this.chartsetkey++
      }
    },
    updategrid(item) {
      this.$set(this, 'gridData', item.grid)
      this.$set(this, 'cardList', item.list)
      if (item.changekey) {
        if (this.cardList.length === 0) {
          this.$store.commit('setSelectcard', '')
        } else {
          this.currentidx = 0
          this.$store.commit('setSelectcard', this.cardList[0])
        }
        this.dashkey++
      }
      if (!item.gridChange) {
        this.chartsetkey++
        this.inittime()
      }
    },
    inittime() {
      let hastime = this.cardList.find(x => {
        if (x.bookmark && x.bookmark.category == 'template') {
          return x.chartoption.searchParam.components.find(x => {
            return x.type === 'TimePicker'
          })
        } else {
          return x.chartoption.searchParam && x.chartoption.searchParam.timeRanges
        }
      })
      if (hastime) {
        if (!this.chartTime) {
          this.chartTime = [
            {
              mode: 'Relative',
              relative: {
                unit: 'Day',
                defines: [
                  {
                    unitValue: '-14',
                  },
                ],
              },
            },
          ]
        }
      } else {
        this.chartTime = null
      }
    },
    checkcard(idx) {
      this.currentidx = idx
      this.chartsetkey++
    },

    onNameChang(item) {
      this.nameInfo.nameCN = item.nameCN
      this.nameInfo.nameEN = item.nameEN
    },
    setchange(item) {
      let card = this.cardList[this.currentidx]
      card.chartoption.chartSetting = item
      if (card.cardtype == 'word') {
        this.$set(card, 'chartkey', card.chartkey + 1)
        this.$set(card.chartoption, 'searchRes', item.styleSet.wordvalues)
      } else {
        const searchRes = _.cloneDeep(card.chartoption.searchRes)
        const filterSet = this.getcardfilterset(card.bookmark.id)
        let d1 = filterSet && searchRes ? this.getFilterRes(searchRes, this.getcardfilterset(card.bookmark.id, card)) : searchRes
        if (['table', 'table_more', 'table_hotmap', 'table_path'].includes(card.cardtype)) {
        } else {
          d1.rows = commonjs.compressRows(item.styleSet, d1)
        }
        if (card.cardinfos) {
          this.$set(card.cardinfos, 'settings', item)
          this.$set(card.cardinfos, 'cardkey', card.cardinfos.cardkey + 1)
          this.$set(card.cardinfos, 'result', d1)
        }
      }
    },
    getTableOption(card, d1) {
      d1 = _.cloneDeep(d1)
      let groups = d1.columns.filter(item => {
        return item.usage === 'Group'
      })
      let prop = d1.columns.filter(item => {
        return item.usage !== 'Group'
      })

      let opts = {
        styleSet: card.styleSet ? card.styleSet : card.chartoption.chartSetting.styleSet,
        analysisType: card.bookmark.behavior,
      }
      const tableObj = new Table({
        opts,
        columns: d1.columns,
        result: d1.rows,
      })
      //Table 内部修改了rows 需要同步更新d1
      d1.rows = tableObj.params.result
      return tableObj
    },
    getcardfilterset(id, curcard) {
      if (curcard) {
        const filterset = curcard?.chartoption?.chartSetting
        return filterset
      } else {
        let allcards = []
        this.combinationList.forEach(x => {
          allcards = allcards.concat(x.bookmarks)
        })
        const card = allcards.find(x => {
          return x.id === id
        })
        const filterset = card && JSON.parse(card.definition).settings
        return filterset
      }
    },
    //根据过滤条件 重组res
    getFilterRes(d, settings) {
      if (settings && settings.analysisVersion == '3.0') {
        return this.getFilterRes_v3(d, settings)
      }
      const copyColumns = JSON.parse(JSON.stringify(d.columns))
      const filterSet = settings?.filterSet
      let res = d
      let groups = copyColumns.filter(x => {
        return x.usage == 'Group'
      })
      let measures = copyColumns.filter(x => {
        return x.usage == 'Measure'
      })
      let row = d.rows.filter(x => {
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
        const propsetGroup = settings?.propSet?.groups ?? []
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
          x.title = targ && (!targ.usage || targ.usage === 'Measure') ? targ.name : this.reviseName(d, x)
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

        res.rows = row
        res.columns = columns
        // 漏斗
        if (res.funnels) {
          let funnels = res.funnels.map(x => {
            let itemres = this.getFunnelSteps(x, settings)
            return itemres
          })
          res.funnels = funnels
        }
      } else {
        res = d
      }
      return res
    },
    getFilterRes_v3(searchRes, settings) {
      let copyres = _.cloneDeep(searchRes)
      // v3新版 如果设置了指标单位，在这里将result columns里的单位修改
      copyres.columns = this.initv3setting(copyres.columns, settings)
      const copyColumns = JSON.parse(JSON.stringify(copyres.columns))
      const propsetGroup = settings?.propGroupSet?.groups ?? []
      const propsetMeasure = settings?.propGroupSet?.props ?? []
      let res = copyres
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
          const findPropset = propsetGroup.find(p => p.alias == g.alias && p.fullAlias)
          if (findPropset && findPropset.hideUnknown) {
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
            let targ = propsetGroup.find(g => {
              if (g.fullAlias == x.fullAlias && g.fullAlias) {
                x.title = g.rename.renameValue
                oldname = x.title
              }
              return g.fullAlias == x.fullAlias && g.fullAlias
            })

            x.title = targ && (!targ.usage || targ.usage === 'Measure') ? targ.name : this.reviseName(res, x)
            if (!targ) {
              let meatarg = propsetGroup.find(t => {
                return x.alias.includes(t.alias + '_') && t.fullAlias
              })
              if (meatarg) {
                x.title = x.title.replace(oldname, meatarg.rename.renameValue)
              }
            }
            return x
          } else {
            let targ = propsetMeasure.find(t => {
              if (t.fullAlias == x.fullAlias && t.fullAlias) {
                oldname = x.title
              }
              return t.fullAlias == x.fullAlias && t.fullAlias
            })

            let isshow = targ ? targ.dataFilter.showMeasure : true
            x.title = targ ? (targ.rename.renameValue ? targ.rename.renameValue : this.reviseName(res, x)) : this.reviseName(res, x)
            if (!targ) {
              let meatarg = propsetMeasure.find(t => {
                return t.fullAlias && x.alias.includes(t.alias)
              })
              if (meatarg) {
                x.title = meatarg.rename.renameValue ? x.title.replace(oldname, meatarg.rename.renameValue) : x.title
              }
            }
            return isshow
          }
        })
        //指标数值过滤开启时，根据指标start，end过滤数值  //都不为空 1个为空 都为空
        const filterMeas = propsetMeasure.filter(x => x.dataFilter.showMeasure && x.dataFilter.filterMeasure)
        if (filterMeas && filterMeas.length) {
          row = row.filter(x => {
            let istrue = true
            filterMeas.forEach(c => {
              let val = x[c.alias]
                ? typeof x[c.alias] === 'number'
                  ? x[c.alias]
                  : x[c.alias] == '-'
                  ? '-'
                  : parseFloat(x[c.alias].replace(/[,]/g, ''))
                : x[c.alias]
              const start = c.dataFilter.start
              const end = c.dataFilter.end
              const filterType = c.dataFilter.filterType
              if (filterType == '<' && (((end || end === 0) && val < end) || (!end && end !== 0))) {
              } else if (filterType == '<=' && (((end || end === 0) && val <= end) || (!end && end !== 0))) {
              } else if (filterType == '>' && (((start || start === 0) && val > start) || (!start && start !== 0))) {
              } else if (filterType == '>=' && (((start || start === 0) && val >= start) || (!start && start !== 0))) {
              } else if (
                filterType == '[]' &&
                (((start || start === 0) && val >= start) || (!start && start !== 0)) &&
                (((end || end === 0) && val <= end) || (!end && end !== 0))
              ) {
              } else if (!filterType) {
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
            let itemres = this.getFunnelSteps(x, settings)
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
    initv3setting(columns, setting) {
      const props = setting.propGroupSet && setting.propGroupSet.props
      if (props && props.length) {
        columns &&
          columns.forEach(x => {
            const findprop = props.find(
              p => p.fullAlias && [p.fullAlias, p.fullAlias + '_last', p.fullAlias + '_contrast', p.fullAlias + '_circle'].includes(x.fullAlias)
            )
            if (findprop) {
              x.unit = findprop.dataFormat.unitSuffix || x.unit
              x.countUnit = findprop.dataFormat.countUnit || ''
              x.countUnitLabel = datajs.unitDictsLabel[findprop.dataFormat.countUnit] || ''
            }
          })
        const newcolumns = columns.filter(x => {
          if (x.usage == 'Measure') {
            return props.find(p => {
              const code_aggregation = p.aggregation ? p.code + '_' + p.aggregation : p.code
              return (p.fullAlias && x.fullAlias.includes(p.fullAlias)) || (p.alias == x.alias && x.fullAlias.includes(code_aggregation))
            })
          } else {
            return x
          }
        })

        return newcolumns
      } else {
        return columns
      }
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
    reviseName(d, column) {
      let name = column.title
      //是否同环比值
      d.columns.forEach(x => {
        if (x.alias + '_contrast' == column.alias) {
          name = '对比' + x.title
        }
        if (x.alias + '_last' == column.alias) {
          name = '去年同期' + x.title
        }
        if (x.alias + '_circle' == column.alias) {
          name = '上一周期' + x.title
        }
      })
      return name
    },
    timechange(idx, item) {
      this.chartTime[idx] = item
      this.cardList.forEach((x, i) => {
        x.chartoption.searchRes = ''
        if (this.cardList[i].cardinfos) {
          this.$set(this.cardList[i].cardinfos, 'cardkey', this.cardList[i].cardinfos.cardkey + 1)
        }
      })
      this.dashkey++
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
      this.cardList.forEach(x => {
        x.chartoption.searchRes = ''
      })
      this.dashkey++
    },

    inittemplist(list) {
      this.cardList = list.map((x, i) => {
        let cardtype = this.cardtypelist.find(c => {
          return c.type == x.cardtype
        })
        if (!cardtype) {
          cardtype = {
            iconindex: 0,
            type: 'word',
          }
        }
        let settings = JSON.parse(JSON.stringify(chartStyleSetInitList[cardtype.type]))

        return {
          index: 0,
          position: x.position,
          chartkey: 0,
          cardtype: cardtype.type,
          cardtypeidx: cardtype.iconindex,
          bookmark: null,
          chartoption: {
            chartSetting: settings,
            searchParam: '',
            searchRes: '',
          },
        }
      })
      this.gridData = list.map((x, i) => {
        return {
          x: x.position.x,
          y: x.position.y,
          w: x.position.w,
          h: x.position.h,
          i,
        }
      })
      this.$store.commit('setSelectcard', this.cardList[0])
    },
  },
  mounted() {
    this.initTemp()
  },
}
</script>
<style lang="scss">
.cardCombined {
  .cardmain {
    .rightbox {
      .set-contrast {
        width: 60px;
        margin-left: 5px;
        margin-right: 5px;
        border: none;
        .el-input {
          input {
            height: 20px;
            line-height: 20px;
            border: none;
            text-align: right;
            padding-left: 0;
          }
          .el-input__inner {
            color: #adb5bd !important;
            padding-right: 20px;
          }
          .el-input__suffix {
            top: 4px;
            right: 2px;
            .el-input__icon {
              width: 15px;
            }
          }
          &.is-focus {
            .el-input__suffix {
              top: -4px;
            }
          }
        }
      }
    }
  }
}
</style>
<style lang="scss" scoped>
.cardCombined {
  height: calc(100% - 20px);
  margin-bottom: 20px;
  .cardmain {
    height: 100%;
    min-height: 760px;
    padding: 80px 15px 20px;
    background: #fff;
    display: flex;
    .leftbox {
      width: 140px;
      border-right: 1px solid #e9ecef;
      margin-right: 15px;
      overflow-y: auto;
      &:hover {
        &::-webkit-scrollbar-thumb {
          background-color: rgba(0, 0, 0, 0.2);
        }
      }
      .dragArea {
        display: flex;
        flex-wrap: wrap;
        margin-top: 50px;
      }
      span {
        margin: 0 5px;
        border-radius: 6px;
        width: 51px;
        height: 51px;
        cursor: pointer;
        display: flex;
        align-items: center;
        justify-content: center;
        &.iconfont {
          @include high_color1($highcolor-cheng);
          font-size: 30px;
        }
      }
    }
    .rightbox {
      flex: 1;
      .chart {
        float: left;
        width: calc(100% - 335px);
        height: 100%;
        .chart-top {
          margin-bottom: 10px;
          h3 {
            font-size: 18px;
            min-height: 24px;
          }
          .timeflex {
            margin-top: 5px;
          }

          span {
            line-height: 28px;
            color: #adb5bd;
          }
        }
        .cardbox {
          border: 1px solid #e9ecef;
          // height: calc(100% - 60px);
          height: 602px;
          // overflow: auto;
          // &:hover {
          //   &::-webkit-scrollbar-thumb {
          //     background-color: rgba(0, 0, 0, 0.2);
          //   }
          // }
          &.nocards {
            display: flex;
            align-items: center;
            justify-content: center;
            text-align: center;
            .centerbox {
              i {
                display: block;
                font-size: 50px;
                // @include high_color1($highcolor-cheng);
                color: #aaa;
                margin-bottom: 5px;
              }
              span {
                color: #999;
              }
            }
          }
          .dragAreato {
            height: 100%;
            background: rgba(0, 0, 0, 0.1);
          }
        }
      }
      .chart-r {
        float: right;
        border: 1px solid #e9ecef;
        padding: 15px;
        width: 325px;
        height: 100%;
        overflow: auto;
      }
    }
  }
}
</style>
