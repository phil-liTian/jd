<template>
  <grid-layout
    :layout.sync="gridData"
    :responsive="true"
    :breakpoints="{ lg: 1200, md: 400, sm: 400, xs: 400, xxs: 0 }"
    :cols="{ lg: 24, md: 24, sm: 24, xs: 24, xxs: 24 }"
    :col-num="24"
    :row-height="25"
    :max-rows="24"
    :vertical-compact="false"
    :margin="[0, 0]"
    :use-css-transforms="true"
    :prevent-collision="true"
    @layout-created="layoutCreatedEvent"
    @layout-updated="layoutUpdatedEvent"
    @layout-ready="layoutReadyEvent"
  >
    <grid-item
      v-for="(item, idx) in gridData"
      :key="idx"
      @click.native="checkitem(idx)"
      :class="{ active: activeidx == idx }"
      :x="item.x"
      :y="item.y"
      :w="item.w"
      :h="item.h"
      :i="item.i"
      :minW="2"
      :minH="1"
      @resize="resizeEvent"
      @resized="resizedEvent"
    >
      <div class="setChart">
        <i @click="delcard(idx)" class="iconfont iconshanchu"></i>
      </div>
      <template v-if="cardList[idx].cardinfos && cardList[idx].cardinfos.result && cardList[idx].cardinfos.result.rows.length == 0">
        <div class="nodata"><span>暂无数据</span></div>
      </template>
      <template v-else>
        <div class="cardtitle" v-if="cardList[idx].chartoption.chartSetting.styleSet.showCardTitle">
          <h2
            :style="{
              textAlign: cardList[idx].chartoption.chartSetting.styleSet.titleAlign,
            }"
          >
            {{ cardList[idx].chartoption.chartSetting.styleSet.cardTitle }}
          </h2>
        </div>
        <!-- 文字 -->
        <div
          v-if="(cardList[idx].cardtype == 'word' && !cardList[idx].chartoption.searchRes) || (cardList[idx].cardtype !== 'word' && !cardList[idx].cardinfos)"
          :key="cardList[idx].chartkey"
          class="nodata"
        >
          <span v-if="cardList[idx].cardtypeidx == 0">文字</span>
          <span v-else v-text="gettext(cardList[idx].cardtypeidx)"></span>
        </div>
        <div v-if="cardList[idx].cardtype == 'word' && cardList[idx].chartoption.searchRes" :key="cardList[idx].chartkey" class="chartitem">
          <div class="words">
            <el-input
              type="textarea"
              readonly="true"
              autosize="true"
              resize="none"
              :class="cardList[idx].chartoption.chartSetting.styleSet.textAlign"
              :style="{
                fontSize: cardList[idx].chartoption.chartSetting.styleSet.numberFontSize,
              }"
              v-model="cardList[idx].chartoption.searchRes"
            ></el-input>
          </div>
        </div>
        <div
          class="biechartsbox"
          :class="{
            hastitle: cardList[idx].chartoption.chartSetting.styleSet.showCardTitle,
          }"
          v-else-if="cardList[idx].cardinfos"
        >
          <vue-bi-echarts
            :ref="'chart' + idx"
            :key="'bicardkey' + idx"
            :cardinfos="cardList[idx].cardinfos"
            :cardposition="changeitem(item)"
            :rowheight="cardList[idx].chartoption.chartSetting.styleSet.showCardTitle ? item.h * 25 - 42 : item.h * 25 - 22"
          ></vue-bi-echarts>
        </div>
      </template>
    </grid-item>
  </grid-layout>
</template>
<script>
import { mapState } from 'vuex'
import { getSearch, getSegmentSearch, getAdvanceSearch, getAdvanceSearch2 } from '@/api/bi'
import { getAttributeSearch } from '@/api/attributeApi'
import { templateSearch } from '@/api/templateApi'

import VueGridLayout from '@/script/npmjs/vue-grid-layout.common.js'
import chartTypeData from '@/components/chartBox/datajson/chartTypeData.js'
import echartItem from '@/components/chartBox/chartItem'
import { commonjs } from 'bi_common'
import bi_echarts from 'mallcoo_bi_echarts'
const Table = bi_echarts.Table
import common from '@/components/chartBox/common.js'
// import { Behavior } from '@/script/drowChart/behavior'
import datajs from '@/jsondatas/staticdata.js'

export default {
  props: ['griddata', 'cardlist', 'cardidx', 'dragtype', 'charttime', 'contrastType'],
  components: {
    GridLayout: VueGridLayout.GridLayout,
    GridItem: VueGridLayout.GridItem,
    echartItem,
  },
  data() {
    return {
      gridData: [],
      cardList: [],
      activeidx: 0,
      resizetimer: null,
    }
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      pageunit: state => state.pageunit,
      selectcard: state => state.selectcard,
      combinationList: state => state.combinationList,
      weathers: state => state.weathers,
      festivals: state => state.festivals,
      projectMalls: state => state.projectMalls,
    }),
  },

  destroyed() {
    if (!this.dragtype) {
      this.Event.$off('cardchange')
    }
  },
  created() {
    const self = this
    self.gridData = self.griddata
    self.cardList = this.cardlist
    self.activeidx = self.cardidx
    //绑定全局卡片修改触发事件

    this.init()
  },
  methods: {
    init() {
      const _this = this
      // 初始化的时候 如果已有卡片则重新绘制 如果没有请求结果则请求后绘制
      if (_this.cardList.length > 0) {
        setTimeout(() => {
          _this.cardList.forEach((x, i) => {
            let searchRes = x.chartoption.searchRes
            if (x.cardtype === 'word') {
              x.chartoption.searchRes = x.chartoption.chartSetting.styleSet.wordvalues
            } else if (searchRes) {
              let copyRes = {
                rows: [...searchRes.rows],
                columns: [...searchRes.columns],
              }
              copyRes = Object.assign({}, searchRes, copyRes)
              const definition = JSON.parse(x.bookmark.definition)
              const filterSet = this.getcardfilterset(x.bookmark.id, x)
              let d1 = x.chartoption.searchParam.code == 'funnel' ? copyRes : filterSet && copyRes ? this.getFilterRes(copyRes, filterSet) : copyRes
              d1.rows = commonjs.compressRows(x.chartoption.chartSetting.styleSet, d1)
              // const setopt = d1.rows.length == 0 ? { nodata: true } : Behavior(_this, d1, x.chartoption.chartSetting, definition.parameter)
              const setopt = {}
              _this.$set(x, 'option', setopt)
              if (x.chartoption.chartSetting.type === 'card' && setopt && setopt.arr.length > 0) {
                _this.$set(x, 'curcard', setopt.arr[0])
                _this.$set(x, 'curcardlabel', setopt.arr[0].label)
              }
              if (
                !x.option.nodata &&
                !['card', 'table', 'table_more', 'table_hotmap', 'table_path'].includes(x.cardtype) &&
                _this.$refs &&
                _this.$refs[`chart${i}`] &&
                _this.$refs[`chart${i}`][0] &&
                _this.$refs[`chart${i}`][0].$refs[`echartitem0`]
              ) {
                let mychart = _this.$echarts.init(_this.$refs[`chart${i}`][0].$refs[`echartitem0`])
                mychart.setOption(x.option, true)
                mychart.resize()
              }
            } else if (x.bookmark) {
              const definition = JSON.parse(x.bookmark.definition)
              _this.cardsearch(_this, x, definition.parameter)
            }
            x.chartkey++
          })
        }, 10)
      }
    },
    async cardsearch(_this, x, parameter, refreshchart) {
      let timerang = []
      if (this.charttime) {
        timerang = this.charttime
      } else {
        timerang = [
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
      if (x.bookmark.category == 'template') {
        let timecomp = parameter.components.find(x => {
          return x.type === 'TimePicker'
        })
        if (timecomp) {
          timecomp.timeRange = timerang[0]
        }
      }
      if (parameter.timeRanges) {
        parameter.timeRanges = timerang
      }
      if (parameter.contrastType) {
        parameter.contrastType = this.contrastType
      }
      let res = ''
      switch (x.bookmark.category) {
        case 'behavior':
          res = await getSearch({}, parameter)
          await common.waitWeatherAndFestivalsRequest(x.chartoption.chartSetting.styleSet)
          this.searchEnd(_this, x, res, parameter)
          break
        case 'segment':
          res = await getSegmentSearch({}, parameter)
          this.searchEnd(_this, x, res, parameter)
          break
        case 'attribute':
          res = await getAttributeSearch({}, parameter)
          this.searchEnd(_this, x, res, parameter)
          break
        case 'advance':
          res = await getAdvanceSearch({}, parameter)
          await common.waitWeatherAndFestivalsRequest(x.chartoption.chartSetting.styleSet)
          let coderes = ''
          if (res && res.code == '201') {
            coderes = await getAdvanceSearch2(res.data.requestID)
            if (coderes && coderes.code == '202') {
              let searchRes = ''
              searchRes = await getAdvanceSearch2(res.data.requestID)
              if (searchRes && searchRes.code == '202') {
                let searchtimes = 1
                this.recurrence(_this, x, searchRes, res, parameter, searchtimes)
              } else if (searchRes.code == '200') {
                res = searchRes
                this.searchEnd(_this, x, res, parameter)
              }
            } else if (coderes && coderes.code == '200') {
              res = coderes
              this.searchEnd(_this, x, res, parameter)
            }
          } else if (res.code == '200') {
            this.searchEnd(_this, x, res, parameter)
          }

          break
        case 'template':
          res = await templateSearch({}, parameter)
          await common.waitWeatherAndFestivalsRequest(x.chartoption.chartSetting.styleSet)
          this.searchEnd(_this, x, res, parameter)
          break
        default:
          return
      }
      if (refreshchart) {
        // this.debouncefuc(this.activeidx)
      }
    },
    async recurrence(_this, x, searchRes, res, parameter, searchtimes) {
      if (searchtimes >= 90) {
        _this.$alert(`查询超时`, '提示', {
          confirmButtonText: '确定',
        })
        return
      }
      try {
        searchRes = await getAdvanceSearch2(res.data.requestID)
      } catch (e) {}
      if (searchRes && searchRes.code == '200') {
        res = searchRes
        _this.searchEnd(_this, x, res, parameter)
      } else if (searchRes && searchRes.code == '202') {
        setTimeout(() => {
          searchtimes++
          return _this.recurrence(_this, x, searchRes, res, parameter, searchtimes)
        }, 2000)
      }
    },
    //卡片更换时 重新请求数据
    async cardinit(card) {
      let curlist = this.cardList[this.activeidx]
      if (card) {
        let definition = JSON.parse(card.definition)
        const parameter = definition.parameter
        const styleset = definition.settings.styleSet
        const filterSet = definition.settings.filterSet
        const propSet = definition.settings.propSet
        const propGroupSet = definition.settings.propGroupSet
        const analysisVersion = definition.settings.analysisVersion
        //根据 当前卡片组合的 对比类型
        if (parameter.contrastType) parameter.contrastType = this.contrastType
        curlist.chartoption.searchParam = parameter
        let chartSetting = curlist.chartoption.chartSetting
        chartSetting.styleSet = styleset
        chartSetting.filterSet = filterSet
        chartSetting.propSet = propSet
        chartSetting.propGroupSet = propGroupSet
        chartSetting.analysisVersion = analysisVersion || '2.0'

        curlist.bookmark = card
        this.cardsearch(this, curlist, parameter)

        // this.debouncefuc(this.activeidx)
      } else {
        curlist.bookmark = card
        curlist.chartoption.searchParam = null
        curlist.chartoption.searchRes = null
        curlist.option = null

        curlist.cardinfos = null
      }
      const item = {
        grid: this.gridData,
        list: this.cardList,
      }
      this.$emit('update', item)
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
          if (filterSet && filterSet.hideUnknown) {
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
    searchEnd(_this, x, res, parameter) {
      res.data.actualLength = res.data.rows.length
      if (res.data.actualLength > 10000) {
        res.data.rows = res.data.rows.slice(0, 10000)
      }
      x.chartoption.searchRes = res.data
      x.chartoption.searchParam = parameter

      const filterSet = this.getcardfilterset(x.bookmark.id)
      let searchRes = {
        rows: [...res.data.rows],
        columns: [...res.data.columns],
      }
      searchRes = Object.assign({}, res.data, searchRes)
      let d1 =
        x.chartoption.searchParam.code == 'funnel'
          ? searchRes
          : filterSet && searchRes
          ? this.getFilterRes(searchRes, this.getcardfilterset(x.bookmark.id, x))
          : searchRes
      const setopt = {}
      _this.$set(x, 'option', setopt)
      if (['table', 'table_more', 'table_hotmap', 'table_path'].includes(x.cardtype)) {
        const tableObj = _this.getTableOption(x, d1)
        let tableData = tableObj.init()
        x.col = tableData.thead
        x.tableData = tableData.tbody
        x.opts = x.chartoption.chartSetting
        x.opts.analysisType = x.bookmark.category
        if (x.bookmark.category == 'template') {
          x.opts.analysisType = {
            category: x.bookmark.category,
            usage: parameter.usage,
          }
        }
      } else {
        d1.rows = commonjs.compressRows(x.chartoption.chartSetting.styleSet, d1)
        if (x.cardtype === 'card') {
        } else {
          x.chartoption.searchParam = parameter
        }
      }

      const iscardinfos = x.cardinfos || ''
      let cardinfos = {
        index: x.index,
        cardkey: iscardinfos ? iscardinfos.cardkey + 1 : String(x.index),
        parameter: parameter,
        settings: x.chartoption.chartSetting,
        result: d1,
        hotmapdata: '',
        projectopts: {
          basicInfo: this.basicInfo,
          theme: 0,
          mainColor: this.basicInfo.project.mainColor,
          pageunit: this.basicInfo.project.axisUnit,
          contrastTrendColor: this.basicInfo.project.contrastTrendColor,
          projectMalls: this.projectMalls,
          weathers: this.weathers,
          festivals: this.festivals,
        },
        cardopts: {
          searchCode: 'combination',
          category: x.bookmark.category.toLowerCase(),
        },
      }
      if (x.bookmark.category.toLowerCase() == 'segment') {
        cardinfos.cardopts.uniqueID = res.data.uniqueID
        cardinfos.cardopts.segmentName = x.chartoption.chartSetting.nameCN || x.chartoption.chartSetting.nameEN
      }
      this.$set(x, 'cardinfos', cardinfos)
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
    layoutCreatedEvent() {},
    layoutUpdatedEvent() {
      const item = {
        grid: this.gridData,
        list: this.cardList,
        gridChange: true,
      }
      this.$emit('update', item)
    },
    layoutReadyEvent() {},
    resizeEvent(i) {
      let _this = this
      clearTimeout(_this.resizetimer)
      _this.resizetimer = setTimeout(() => {
        // _this.debouncefuc(i)
      }, 300)
    },
    debouncefuc(i) {
      if (this.cardList.length > 0 && this.cardList[i]) {
        let curcard = this.cardList[i]
        if (curcard.cardtype === 'word') {
        } else if (
          this.cardList[i].option &&
          this.$refs[`chart${i}`] &&
          this.$refs[`chart${i}`][0] &&
          this.$refs[`chart${i}`][0].$refs[`echartitem0`] &&
          !['table', 'table_more', 'table_hotmap', 'table_path'].includes(curcard.cardtype)
        ) {
          let definition = JSON.parse(curcard.bookmark.definition)
          // curcard.option = Behavior(this, curcard.chartoption.searchRes, curcard.chartoption.chartSetting, definition.parameter)
          curcard.option = {}
          let mychart = this.$echarts.init(this.$refs[`chart${i}`][0].$refs[`echartitem0`])
          mychart.setOption(curcard.option, true)
          mychart.resize()
        } else {
          curcard.chartkey++
        }
      }
    },
    resizedEvent(i) {
      if (this.cardList[i].cardinfos) {
        this.$set(this.cardList[i].cardinfos, 'cardkey', +1)
      }
    },
    gettext(idx) {
      let curcard = chartTypeData.allCharts.find(x => {
        return x.iconindex == idx
      })
      return curcard.text
    },
    //切换选中卡片 同时更新卡片设置
    checkitem(idx) {
      if (this.activeidx !== idx) {
        this.activeidx = idx
        this.$store.commit('setSelectcard', this.cardList[idx])
        this.$emit('checkcard', this.activeidx)
      }
    },
    delcard(idx) {
      const _this = this
      let copycardList = JSON.parse(JSON.stringify(_this.cardList))
      let copygridData = JSON.parse(JSON.stringify(_this.gridData))
      copycardList.splice(idx, 1)
      copygridData.splice(idx, 1)
      setTimeout(() => {
        copygridData.forEach((g, i) => {
          g.i = i
          _this.$set(copygridData, i, g)
        })
        const item = {
          grid: copygridData,
          list: copycardList,
          changekey: true,
        }
        _this.$emit('update', item)
      }, 200)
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
      // this.setPivot(groups, prop)
    },

    repaint(idx, item) {
      const curcard = this.cardList[idx]
      if (item.type === 'word') {
        curcard.chartoption.searchRes = curcard.chartoption.chartSetting.styleSet.wordvalues
        curcard.chartkey++
        return
      }

      if (item.type === 'card') {
        curcard.option =
          curcard.chartoption.searchRes.rows.length === 0
            ? { nodata: true }
            : // : Behavior(this, curcard.chartoption.searchRes, curcard.chartoption.chartSetting, curcard.chartoption.searchParam)
              {}
        if (curcard.chartoption.chartSetting.type === 'card' && curcard.option && curcard.option.arr.length > 0) {
          this.$set(curcard, 'curcard', curcard.option.arr[0])
          this.$set(curcard, 'curcardlabel', curcard.option.arr[0].label)
        }
        curcard.chartkey++
        return
      }
      let searchRes = {
        rows: [...curcard.chartoption.searchRes.rows],
        columns: [...curcard.chartoption.searchRes.columns],
      }
      searchRes = Object.assign({}, curcard.chartoption.searchRes, searchRes)
      const filterSet = this.getcardfilterset(curcard.bookmark.id, curcard)
      let d1 = curcard.chartoption.searchParam.code == 'funnel' ? searchRes : filterSet && searchRes ? this.getFilterRes(searchRes, filterSet) : searchRes
      if (
        this.$refs &&
        this.$refs[`chart${idx}`] &&
        this.$refs[`chart${idx}`][0] &&
        !['table', 'table_more', 'table_hotmap', 'table_path'].includes(item.type)
      ) {
        d1.rows = commonjs.compressRows(curcard.chartoption.chartSetting.styleSet, d1)
        let definition = JSON.parse(curcard.bookmark.definition)
        // curcard.option = Behavior(this, d1, item, definition.parameter)
        curcard.option = {}
        let mychart = this.$echarts.init(this.$refs && this.$refs[`chart${idx}`][0].$refs[`echartitem0`])
        mychart.setOption(curcard.option, true)
        mychart.resize()
      } else {
        const tableObj = this.getTableOption(curcard, d1)
        let tableData = tableObj.init()
        curcard.col = tableData.thead
        curcard.tableData = tableData.tbody
        curcard.opts = curcard.chartoption.chartSetting
        curcard.opts.analysisType = curcard.bookmark.category
        let definition = JSON.parse(curcard.bookmark.definition)
        // curcard.opts = curcard.chartoption.chartSetting
        // curcard.opts.analysisType = curcard.bookmark.category
        if (curcard.bookmark.category == 'template') {
          curcard.opts.analysisType = {
            category: curcard.bookmark.category,
            usage: definition.parameter.usage,
          }
        }
      }
      curcard.chartkey++
    },

    cardStyle(idx) {
      let colors = this.cardList[idx].option.color
      return { color: colors[0], fontSize: this.cardList[idx].option.numberFontSize }
    },
    cardchange(i, item) {
      this.$set(this.cardList[i], 'curcardlabel', item)
      const curcard = this.cardList[i].option.arr.find(x => x.label === item)
      this.$set(this.cardList[i], 'curcard', curcard)
    },

    changeitem(item) {
      let copyitem = JSON.parse(JSON.stringify(item))
      copyitem.w = Math.floor((item.w / 2) * 0.8)
      return copyitem
    },
  },
  mounted() {
    const self = this
    if (!this.dragtype) {
      self.Event.$on('cardchange', function(card) {
        self.cardinit(card)
      })
    }

    self.Event &&
      self.Event.$on('behaviorSearch', function() {
        let param = self.selectcard?.chartoption?.searchParam ?? null
        const styleSet = self.selectcard?.chartoption?.chartSetting?.styleSet ?? null
        if (param && styleSet) {
          param.enableHistory = styleSet.allDimValues
          self.cardsearch(self, self.cardList[self.activeidx], param, 'refresh')
        }
      })
  },
}
</script>

<style lang="scss" scoped>
@import './carddashboard.scss';
.cardtitle {
  color: #333;
  line-height: 20px;
}
.biechartsbox {
  width: 100%;
  height: 100%;
  &.hastitle {
    height: calc(100% - 20px);
  }
}
</style>
