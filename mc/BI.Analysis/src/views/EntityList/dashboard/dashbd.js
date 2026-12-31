import { dashboardSearch, getAdvanceSearch2 } from '@/api/bi'
import bi_echarts from 'mallcoo_bi_echarts'
const Table = bi_echarts.Table
// import { Behavior } from '@/script/drowChart/behavior'
import store from '@/store'
import jsondata from '@/jsondatas/staticdata.js'
import common from '@/components/chartBox/common.js'

const dashdb = {
  initdata(_this, prefeData) {
    let positions = []
    prefeData.forEach((el, i) => {
      // 卡片位置大小
      const pos = {
        id: el.id,
        x: el.positionV2.col,
        y: el.positionV2.row,
        w: el.positionV2.x,
        h: el.positionV2.y,
        i: i,
      }
      positions.push(pos)

      // 卡片数据
      const defin = JSON.parse(el.definition)
      let req = JSON.parse(JSON.stringify(defin))
      req['content'] = el.content
      req['title'] = el.name
      req['mode'] = defin.settings.type
      req['setting'] = defin.settings
      req['contrastType'] = req.parameter.contrastType ? req.parameter.contrastType.toLowerCase() : ''
      let timeRange = req.parameter.timeRanges
      if (el.category == 'template') {
        let timeComp = defin.parameter.components.find(x => {
          return x.type == 'TimePicker'
        })
        timeRange = timeComp ? [timeComp.timeRange] : null
      }
      req.injectedArguments = {
        conditionGroup: {
          conditions: [],
          operator: 'and',
        },
      }

      const themeSet = defin.settings.themeSet
      const chartMainColor = (themeSet && parseInt(themeSet.chartMainColor)) || 0
      const categoryColor = (themeSet && parseInt(themeSet.categoryColor)) || 0
      const mainColoridx = chartMainColor > 0 ? chartMainColor : store.state.basicInfo.project.mainColor
      const mainColor = chartMainColor > 0 ? jsondata.allColor['color' + (mainColoridx - 1)] : jsondata.allColor['color' + mainColoridx]

      let list = {
        index: i,
        id: el.id,
        lock: el.lock,
        searchCode: el.category,
        reqObj: req,
        timeRange: timeRange ? JSON.parse(JSON.stringify(timeRange)) : null,
        loading: false,
        url: '',
        option: '',
        otherset: {},
        rdMainColor: chartMainColor,
        chartColorV2: mainColor[categoryColor],
        rdChartColor: categoryColor,
      }
      let getslot = []
      let slots = []
      if (req.parameter.groups) {
        getslot = req.parameter.groups.filter((g, slotidx) => {
          return g.code == 'time' && g.mode == 'Normal' && slotidx == 0
        })
        slots = getslot.length > 0 ? getslot[0].preset.split('_') : ''
      }
      list.otherset.slot = getslot.length > 0 ? (slots.length > 1 ? slots[1] : slots[0]) : null
      list['chartoption'] = {
        searchParam: defin.parameter,
        chartSetting: defin.settings,
      }
      _this.chartData.push(list)

      if (positions.length == prefeData.length) {
        _this.gridData = positions
      }

      dashdb.searchRequest(_this, el, defin, i)
    })
  },
  searchRequest(_this, el, defin, index) {
    _this.chartData[index].loading = true
    dashdb.initSearch(_this, defin, el, index)
  },
  initSearch(_this, p, el, idx, change, req, refresh) {
    let hash = _this.$route.hash
    const query = _this.$commonJs.getUrl(hash)
    let param = {
      id: el.id,
      prefilter: {
        operator: 'and',
        conditions: [
          {
            code: 'user_temp_tag',
            operator: 'tag_eq',
            values: [_this.uniqueID],
            category: 'user',
            dataType: 'Tag',
          },
        ],
      },
    }

    // if (_this.source == 'tag') {
    //   param = {
    //     id: el.id,
    //     prefilter: {
    //       operator: 'and',
    //       conditions: [
    //         {
    //           code: 'user_tag',
    //           operator: 'tag_in',
    //           tags: [{ group: query.group, value: query.value }],
    //           category: 'user',
    //           dataType: 'Tag',
    //         },
    //       ],
    //     },
    //   }
    // }
    if (_this.prefetype == 'attrTag') {
      let defin = JSON.parse(el.definition)
      let parameter = defin.parameter
      if (parameter.category == 'user') {
        let extendCodes = _this.extendCodes || []
        let filterCodes = parameter.filter?.conditions?.map(x => x.code) || []
        let groupCodes = parameter.groups?.map(x => x.code) || []
        let codes = filterCodes.concat(groupCodes)
        //用戶 属性分布 分组或过滤有扩展属性 则展示所选商场的扩展属性数据
        if (_this.currentMallId && extendCodes.some(x => codes.includes(x))) {
          param.prefilter.conditions.push({
            code: '_member_mall_id',
            dataType: 'String',
            operator: '=',
            values: [_this.currentMallId],
            category: 'user',
          })
        }
      }
    }
    if (change && refresh == 'refresh') {
      param.forceRefresh = true
    }
    if (change && refresh != 'refresh') {
      param.contrastType = req.injectedArguments.contrastType
      if (req.injectedArguments.timeRange && req.injectedArguments.timeRange[0].mode == 'Relative') {
        param.timeRanges = req.injectedArguments.timeRange
      } else {
        param.timeRanges = req.injectedArguments.timeRange
      }
      if (param.contrastType != 'Contrast') {
        param.timeRanges = [param.timeRanges[0]]
      }
      if (req.injectedArguments.selectedGroups) {
        param.groups = p.parameter.groups
        param.groups.forEach(g => {
          if (g.code == 'time' && g.mode == 'Normal') {
            g.preset = req.injectedArguments.selectedGroups[0].value
            g.ranges = null
          }
        })
      }
    }

    //页面改变条件查询
    // if (change) {
    //   param['contrastType'] = _this.chartData[idx].reqObj.contrastType
    //   param['timeRanges'] = _this.chartData[idx].timeRange
    // }

    dashboardSearch(param)
      .then(async d => {
        _this.chartData[idx]['injectsearchparam'] = param

        //2.0 获取数据 直接通过筛选 拿到筛选数据
        // 如果是自定义分析 search 请求状态码是 201 继续请求 直到 200或者 返回错误
        await common.waitWeatherAndFestivalsRequest(_this.chartData[idx].chartoption.chartSetting.styleSet)
        if (el.category == 'Advance') {
          let coderes = ''
          if (d && d.code == '201') {
            coderes = await getAdvanceSearch2(d.data.requestID)
            if (coderes.code == '200') {
              dashdb.searchEnd(_this, el, p, coderes, idx)
            }
          } else if (d.code == '200') {
            dashdb.searchEnd(_this, el, p, d, idx)
          }
          if (coderes && coderes.code == '202') {
            let searchRes = ''
            searchRes = await getAdvanceSearch2(d.data.requestID)
            if (searchRes && searchRes.code == '202') {
              let interval = setInterval(async () => {
                try {
                  searchRes = await getAdvanceSearch2(d.data.requestID)
                } catch (e) {
                  clearInterval(interval)
                }
                if (searchRes.code == '200') {
                  clearInterval(interval)
                  d = searchRes
                  dashdb.searchEnd(_this, el, p, d, idx)
                }
              }, 2000)
            } else if (searchRes.code == '200') {
              d = searchRes
              dashdb.searchEnd(_this, el, p, d, idx)
            }
          } else if (coderes && coderes.code == '200') {
            d = coderes
            dashdb.searchEnd(_this, el, p, d, idx)
          }
        } else {
          dashdb.searchEnd(_this, el, p, d, idx)
        }
      })
      .catch(err => {
        console.error(err)
        if (_this.chartData[idx]) _this.chartData[idx].loading = false
      })
  },

  searchEnd(_this, el, p, d, idx) {
    let searchRes = {
      rows: [...d.data.rows],
      columns: [...d.data.columns],
    }
    searchRes = Object.assign({}, d.data, searchRes)
    let result = dashdb.getFilterData2(searchRes, _this.chartData[idx])
    if (_this.chartData[idx]) {
      let option = null
      if (result.columns.length == 0 || result.rows.length == 0) {
        option = { noData: true }
      } else {
        let opts = {
          ...p.settings,
          analysisType: el.category,
        }
        result.actualLength = result.rows.length
        result.rows = result.rows.slice(0, 10000)
        let tableObj = new Table({
          opts,
          columns: result.columns,
          result: result.rows,
        })
        const inittableObj = tableObj.init()
        // option = Behavior(_this, result, p.settings, p.parameter, opts, inittableObj)
        option = {}
        option.noData = false
        _this.chartData[idx]['data'] = result
        _this.chartData[idx]['orginResult'] = result
        _this.chartData[idx]['tableObj'] = tableObj
        _this.chartData[idx]['inittableObj'] = inittableObj

        let excelsObj = dashdb.getExcelData(inittableObj)
        _this.chartData[idx]['excelsObj'] = excelsObj

        _this.chartData[idx]['settings'] = p.settings
        _this.chartData[idx]['chartoption'].searchRes = d

        let cardinfos = {
          index: idx,
          cardkey: String(idx),
          parameter: p.parameter,
          settings: p.settings,
          result,
          hotmapdata: '',
          projectopts: {
            basicInfo: _this.basicInfo,
            theme: 0,
            mainColor: _this.basicInfo.project.mainColor,
            pageunit: _this.basicInfo.project.axisUnit,
            contrastTrendColor: _this.basicInfo.project.contrastTrendColor,
            projectMalls: _this.projectMalls,
            weathers: store.state.weathers,
            festivals: store.state.festivals,
          },
          cardopts: {
            searchCode: _this.chartData[idx].searchCode,
            category: el.category.toLowerCase(),
          },
        }
        if (el.category.toLowerCase() == 'segment') {
          cardinfos.cardopts.uniqueID = result.uniqueID
          cardinfos.cardopts.segmentName = p.settings.nameCN || p.settings.nameEN
        }
        _this.$set(_this.chartData[idx], 'cardinfos', cardinfos)

        // if (opts.type === 'card' && option && option.arr && option.arr.length > 0) {
        //   _this.$set(_this.chartData[idx], 'curcard', option.arr[0])
        //   _this.$set(_this.chartData[idx], 'curcardlabel', option.arr[0].label)
        // }
      }
      option.color = dashdb.initChartColor(_this.chartData[idx])
      _this.$set(_this.chartData[idx], 'option', option)
      _this.chartData[idx].loading = false
    }
  },
  getFilterData2(d, chart) {
    let filterSet = chart.reqObj.settings.filterSet
    let funnelarr = ['funnel', 'table_more']
    if (funnelarr.includes(chart.reqObj.mode)) {
      return d
    }

    let groups = d.columns.filter(x => {
      return x.usage == 'Group'
    })
    let measures = d.columns.filter(x => {
      return x.usage == 'Measure'
    })
    let rows = d.rows.filter(x => {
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
        d.columns.forEach(m => {
          if (m.displayType == 'PERCENTAGE_DIRECT') {
            x[m.alias] = x[m.alias] * 0.01
          }
        })
        x.per_direct = true
      }
      return x && !isUnknown
    })
    let filterdata = {}

    if (d.columns.length > 0) {
      const propsetGroup = chart.reqObj.settings?.propSet?.groups ?? []
      let oldname = ''
      filterdata.columns = d.columns.filter(x => {
        if (x.usage === 'Group') {
          const grp = propsetGroup.find(g => g.fullAlias === x.fullAlias)
          if (grp) x.title = grp.title
        }
        let targ =
          filterSet &&
          filterSet.columns.find(t => {
            if (t.fullAlias == x.fullAlias) {
              oldname = x.title
            }
            return t.fullAlias == x.fullAlias
          })
        let isshow = targ && (!targ.usage || targ.usage === 'Measure') ? targ.selected : true
        x.title = targ && (!targ.usage || targ.usage === 'Measure') ? targ.name : dashdb.reviseName(d, x)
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

      //指标数值过滤开启时，根据指标start，end过滤数值
      if (filterSet && filterSet.filterValue) {
        rows = rows.filter(x => {
          let istrue = true
          filterSet.columns.forEach(c => {
            if (c.start && c.end && c.start <= c.end && x[c.alias] >= c.start && x[c.alias] <= c.end) {
            } else if (c.start && c.end && c.start > c.end && x[c.alias] >= c.start) {
            } else if (!c.start && c.end && x[c.alias] <= c.end) {
            } else if (c.start && !c.end && x[c.alias] >= c.start) {
            } else if (!c.start && !c.end) {
            } else {
              istrue = false
            }
          })
          return istrue
        })
        filterdata.rows = rows
      } else {
        filterdata.rows = rows
      }
    } else {
      filterdata = d
      filterdata.rows = rows
    }
    if (d.timeRanges) {
      filterdata.timeRanges = d.timeRanges
    }
    if (d.uniqueID) {
      filterdata.uniqueID = d.uniqueID
    }
    return filterdata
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
  getExcelData: table => {
    let excels = {
      tbdata: [],
      fields: {},
    }
    excels.tbdata = table.tbody
    table.thead.forEach(x => {
      // excels.fields[x.label] = x.prop || x.children[0].prop
      if (['对比值', '对比率', '同比值', '同比率', '环比值', '环比率'].includes(x.label)) {
        let curevent = table.thead.find(k => {
          return x.prop.includes(k.prop)
        })
        excels.fields[curevent.label + '-' + x.label] = x.prop || x.children[0].prop
      } else {
        excels.fields[x.label] = x.prop || x.children[0].prop
      }
      if (x.prop == 'event_time_dim' || x.prop == 'day_dim') {
        excels.fields[x.label] = {
          //判断是否为日期年月的情况 年月格式excel没有 2020-01 的格式会自动转为英文格式 改为 2020年01月
          callback: value => {
            let times = value[x.prop].split('-')
            let time = ''
            time = times.length == 2 ? times[0] + '年' + times[1] + '月' : value[x.prop]
            return time
          },
        }
      }
    })
    return excels
  },
  initChartColor(cur) {
    let mainColoridx = 0
    let mainColor = null
    let chartColoridx = 0
    mainColoridx = cur.rdMainColor != null && cur.rdMainColor != '0' ? cur.rdMainColor : store.state.basicInfo.project.mainColor

    mainColor = cur.rdMainColor > 0 ? jsondata.allColor['color' + (mainColoridx - 1)] : jsondata.allColor['color' + mainColoridx]
    chartColoridx = cur.rdChartColor != null ? cur.rdChartColor : 0

    return mainColor[chartColoridx]
  },
  searchchange(_this, idx, req, contrastitem, type) {
    let bookmark = _this.bookmarks[idx]
    let definition = JSON.parse(bookmark.definition)
    let temp = ''
    let p = ''
    let p2 = {}
    temp = bookmark.category.slice(0, 1).toUpperCase() + bookmark.category.slice(1)
    p2 = definition
    _this.chartData[idx].loading = true
    _this.chartData[idx].option = null
    let inject = req.injectedArguments
    if (type == 'contrast' || type == 'Contrast') {
      let contrast = req.contrastType
      let v2item = {}
      v2item.v2time = inject && inject.timeRange ? inject.timeRange : req.parameter.timeRanges

      switch (contrast) {
        case 'current':
          contrast = 'Current'
          break
        case 'contrast':
          contrast = 'Contrast'
          var timeRa = inject && inject.timeRange ? inject.timeRange : req.parameter.timeRanges
          v2item.v2time = dashdb.getV2timeRan(_this, req, timeRa)
          break
        case 'last':
          contrast = 'Last'
          break
        case 'circle':
          contrast = 'Circle'
          break
        case 'lastandcircle':
          contrast = 'LastAndCircle'
          break
      }
      let timeRan = dashdb.getContrastTimeV2(_this, req, v2item)
      inject.timeRange = timeRan
      inject.contrastType = contrast
      _this.chartData[idx].timeRange = timeRan
      p2.ContrastType = contrast
    } else if (type == 'slot') {
      inject.timeRange = JSON.parse(JSON.stringify(inject.timeRange || req.parameter.timeRanges))
      let contrast = inject.contrastType ? inject.contrastType : req.contrastType
      switch (contrast) {
        case 'current':
          contrast = 'Current'
          break
        case 'contrast':
          contrast = 'Contrast'
          break
        case 'last':
          contrast = 'Last'
          break
        case 'circle':
          contrast = 'Circle'
          break
        case 'lastandcircle':
          contrast = 'LastAndCircle'
          break
      }

      inject.contrastType = contrast
      inject.selectedGroups = [{ code: 'eventTime', type: 'date', category: 3, value: contrastitem, text: '事件发生时间' }]
      p2.ContrastType = contrast
    } else if (type == 'mallid') {
      p.conditionGroup = JSON.parse(JSON.stringify(req.conditionGroup))
      inject.conditionGroup = JSON.parse(JSON.stringify(req.conditionGroup))
      inject.timeRange = JSON.parse(JSON.stringify(inject.timeRange || req.parameter.timeRanges))
    } else if (type == 'refresh' && req.parameter.timeRanges) {
      inject.timeRange = JSON.parse(JSON.stringify(req.parameter.timeRanges))
    }
    if (inject && inject.timeRange) {
      req.timeRange = inject.timeRange
    }
    _this.$set(_this.chartData[idx], 'reqObj', req)
    _this.$set(_this.chartData[idx], 'timeRange', inject.timeRange)
    dashdb.initSearch(_this, p2, bookmark, idx, 'search', req, type)
  },
  mallchange(_this) {
    if (_this.prefetype != 'attrTag') return
    if (!_this.currentMallId) return
    _this.chartData.forEach((el, idx) => {
      let bookmark = _this.bookmarks[idx]
      let defin = JSON.parse(bookmark.definition)
      let parameter = defin.parameter
      if (parameter.category == 'user') {
        let extendCodes = _this.extendCodes || []
        let filterCodes = parameter.filter?.conditions?.map(x => x.code) || []
        let groupCodes = parameter.groups?.map(x => x.code) || []
        let codes = filterCodes.concat(groupCodes)
        //用戶 属性分布 分组或过滤有扩展属性 则展示所选商场的扩展属性数据
        if (extendCodes.some(x => codes.includes(x))) {
          _this.chartData[idx].option = null
          dashdb.searchchange(_this, idx, _this.chartData[idx].reqObj, '', 'refresh')
        }
      }
    })
  },
  getV2timeRan(_this, req, timeRange) {
    let time = timeRange
    let t1 = JSON.parse(JSON.stringify(time[0]))
    let t2 = {}
    if (t1.mode == 'Relative') {
      let showtime = _this.$commJs1.getshowdata(_this, t1)
      t2.start = showtime[0]
      t2.end = showtime[1]
      t2.mode = 'Absolute'
    } else {
      t2 = t1
    }
    const diff_days = _this.moment(t2.end).diff(_this.moment(t2.start), 'days')
    t2.end = _this
      .moment(t2.start)
      .subtract(1, 'days')
      .format('YYYY-MM-DD')
    const date2 = _this
      .moment(t2.start)
      .subtract(diff_days + 1, 'days')
      .format('YYYY-MM-DD')
    t2.start = date2
    if (!time[1]) {
      time[1] = t2
    }
    return time
  },
  getContrastTimeV2: (_this, req, emit, isRelative, iscontrast) => {
    if (iscontrast) {
      // let newTime = req.parameter && req.parameter.timeRanges ? req.parameter.timeRanges : req.timeRange
      let newTime = req.injectedArguments && req.injectedArguments.timeRange ? req.injectedArguments.timeRange : req.timeRange
      newTime[1] = emit.v2time[0]
      return newTime
    } else {
      let timeRange = emit && emit.v2time ? emit.v2time : req.timeRange
      let times = JSON.parse(JSON.stringify(timeRange))
      let newTime = []
      newTime.push(times[0])
      if (req.contrastType == 'contrast') {
        newTime.push(times[1])
      }
      return newTime
    }
  },

  gettimeRange(_this, em, slot, iscontrast) {
    let emit = JSON.parse(JSON.stringify(em))
    if (emit) {
      let req = emit.item.reqObj
      em.item.timeRange = emit.v2time
      _this.$set(em.item, 'timeRange', emit.v2time)
      let isRelative = emit.v2time[0].mode
      let timeRan = dashdb.getContrastTimeV2(_this, req, emit, isRelative, iscontrast)
      req.injectedArguments.timeRange = timeRan

      let contrast = req.injectedArguments.contrastType ? req.injectedArguments.contrastType : req.contrastType
      switch (contrast) {
        case 'current':
          contrast = 'Current'
          break
        case 'contrast':
          contrast = 'Contrast'
          break
        case 'last':
          contrast = 'Last'
          break
        case 'circle':
          contrast = 'Circle'
          break
        case 'lastandcircle':
          contrast = 'LastAndCircle'
          break
      }
      req.injectedArguments.contrastType = contrast

      _this.$set(_this.chartData[emit.index], 'reqObj', req)
      _this.$set(_this.chartData[emit.index], 'timeRange', timeRan)
      dashdb.searchchange(_this, emit.index, req, slot, contrast)
    }
  },
}

export default dashdb
