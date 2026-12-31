import BI_config from '@/utils/config'
import _ from 'lodash'
import { getSearch, getSegmentSearch, getAdvanceSearch, getAdvanceSearch2 } from '@/api/bi'
import { getAttributeSearch } from '@/api/attributeApi'
import { templateSearch } from '@/api/templateApi'
import bi_echarts from '@cdp/bi-echarts'
const Table = bi_echarts.Table
import staticdata from '@/jsondatas/staticdata.js'
import store from '@/store'

let initMarkV2 = {
  allColor: staticdata.allColor,
  init({ _this, el, idx }) {
    const { parameter, settings } = el.definition
    let themeSet = {}
    let reqObj = JSON.parse(JSON.stringify(el.definition))
    reqObj.title = reqObj.settings.nameCN
    reqObj.mode = reqObj.settings.type
    reqObj.contrastType = reqObj.parameter.contrastType == 'Current' ? 'nocontrast' : reqObj.parameter.contrastType
    let timeRange = reqObj.parameter.timeRanges
    if (el.category == 'template') {
      let timeComp = el.definition.parameter.components.find(x => {
        return x.type == 'TimePicker'
      })
      timeRange = timeComp ? [timeComp.timeRange] : null
    }
    if (reqObj.contrastType == 'lastCircle') {
      reqObj.contrastType = 'circle'
    }
    reqObj.contrastType = reqObj.contrastType ? reqObj.contrastType.toLowerCase() : ''

    // 卡片主题设置 chartMainColor 为 0 跟随系统(_this.basicInfo.project.mainColor) 否则（themeSet.chartMainColor）
    // 项目主题mainColor 0
    themeSet = reqObj.settings.themeSet
    const chartMainColor = (themeSet && parseInt(themeSet.chartMainColor)) || 0
    const categoryColor = (themeSet && parseInt(themeSet.categoryColor)) || 0
    let mainColoridx = chartMainColor > 0 ? chartMainColor : _this.basicInfo.project.mainColor
    let mainColor = chartMainColor > 0 ? staticdata.allColor['color' + (mainColoridx - 1)] : staticdata.allColor['color' + mainColoridx]

    let url = ''
    let path = el.category + '/' + _this.$route.query.projectID + '/' + el.id
    url = BI_config.analysisUrl + BI_config.analysisProxy + '/' + path

    return {
      index: idx,
      mapkey: idx + '-',
      bookmark: el,
      code: el.code,
      searchCode: el.category,
      reqObj: reqObj,
      timeRange: timeRange ? JSON.parse(JSON.stringify(timeRange)) : null,
      loading: false,
      url: url,
      option: '',
      otherset: {},
      version: el.version,
      rdMainColor: chartMainColor,
      chartColorV2: mainColor[categoryColor],
      rdChartColor: categoryColor,
    }
  },
  searchRequest2({ _this, chart, idx, enableTGI }) {
    let bookmark = chart.bookmark
    let temp = bookmark.category.slice(0, 1).toUpperCase() + bookmark.category.slice(1)
    initMarkV2.getSearch2({
      _this,
      chart,
      idx,
      temp,
      enableTGI,
    })
  },
  async getSearch2({ _this, chart, idx, temp, refresh = false, enableTGI }) {
    let param = _.cloneDeep(chart.bookmark.definition.parameter)
    if (enableTGI) {
      param.insightMode = true
    }

    if (chart.searchCode == 'behavior') {
      return getSearch({}, param)
        .then(d => {
          if (!d) {
            if (_this.chartData[idx]) _this.chartData[idx].loading = false
            return
          }
          _this.chartData[idx]['injectsearchparam'] = param
          initMarkV2.searchEnd({
            _this,
            chart,
            d,
            idx,
            temp,
            refresh,
          })
        })
        .catch(err => {
          console.error(err)
          if (_this.chartData[idx]) _this.chartData[idx].loading = false
        })
    } else if (chart.searchCode == 'segment') {
      return getSegmentSearch({}, param)
        .then(d => {
          if (!d) {
            if (_this.chartData[idx]) _this.chartData[idx].loading = false
            return
          }
          _this.chartData[idx]['injectsearchparam'] = param
          initMarkV2.searchEnd({
            _this,
            chart,
            d,
            idx,
            temp,
            refresh,
          })
        })
        .catch(err => {
          console.error(err)
          if (_this.chartData[idx]) _this.chartData[idx].loading = false
        })
    } else if (chart.searchCode == 'attribute') {
      return getAttributeSearch({}, param)
        .then(d => {
          if (!d) {
            if (_this.chartData[idx]) _this.chartData[idx].loading = false
            return
          }
          _this.chartData[idx]['injectsearchparam'] = param
          initMarkV2.searchEnd({
            _this,
            chart,
            d,
            idx,
            temp,
            refresh,
          })
        })
        .catch(err => {
          console.error(err)
          if (_this.chartData[idx]) _this.chartData[idx].loading = false
        })
    } else if (chart.searchCode == 'template') {
      return templateSearch({}, param)
        .then(d => {
          if (!d) {
            if (_this.chartData[idx]) _this.chartData[idx].loading = false
            return
          }
          _this.chartData[idx]['injectsearchparam'] = param
          initMarkV2.searchEnd({
            _this,
            chart,
            d,
            idx,
            temp,
            refresh,
          })
        })
        .catch(err => {
          console.error(err)
          if (_this.chartData[idx]) _this.chartData[idx].loading = false
        })
    }
  },
  searchEnd({ _this, chart, d, idx, temp, refresh }) {
    if (!d.data) return
    const p = chart.reqObj
    let actualLength = d.data.rows.length
    d.data.rows = d.data.rows.slice(0, 10000)
    // v3新版 如果设置了指标单位，在这里将result columns里的单位修改
    d.data.columns = initMarkV2.initv3setting(d.data.columns, chart.reqObj.settings)
    let bookmarksettings = chart.reqObj.settings
    // 如果没有名称设置 增加默认名称设置
    // 兼容早期卡片 没有 propSet ，从原始 columns 和 filterset 获取 分组和指标
    const propsets = bookmarksettings.propSet
    if (
      !bookmarksettings.propGroupSet &&
      !propsets &&
      d.data.columns.length > 0 &&
      bookmarksettings.type !== 'table_more' &&
      bookmarksettings.type !== 'funnel'
    ) {
      const groupColumns = d.data.columns.filter(x => x.usage === 'Group')
      const respropColumns = d.data.columns.filter(x => x.usage === 'Measure')
      if (!bookmarksettings.filterSet.columns) {
        bookmarksettings.filterSet.columns = []
      }
      const filterprops = bookmarksettings.filterSet.columns.filter(x => !x.usage || x.usage === 'Measure')
      const groups = groupColumns.map(x => {
        return {
          alias: x.alias,
          fullAlias: x.fullAlias,
          title: x.title,
        }
      })
      const props = filterprops.map(x => {
        const targ = respropColumns.find(t => t.fullAlias == x.fullAlias)
        const format = {
          thousands: true, // 千分位
          percent: targ && targ.displayType === 'PERCENTAGE', // 百分比
          digit: null, // 小数点位数,null 不做处理，0，1，2，3 是保留几位小数
        }
        return {
          alias: x.alias,
          fullAlias: x.fullAlias,
          title: x.name,
          format,
        }
      })

      const propsets = {
        groups,
        props,
      }
      bookmarksettings.propSet = propsets
    }

    // propGroupSet 内的alias 根据fullAlias 找到d.columns的alias 替换
    if (bookmarksettings.propGroupSet) {
      bookmarksettings.propGroupSet.props = bookmarksettings.propGroupSet.props.map(x => {
        const findColumn = d.data.columns.find(c => {
          if (x.fullAlias) {
            return c.usage == x.usage && c.fullAlias == x.fullAlias
          } else {
            const isid = !x.id || c.eventID == x.id || c.eventID == 120001
            const isaggregation = !c.aggregation || (c.aggregation && c.aggregation == x.aggregation)
            const istarget = !c.target || (c.target && c.target == x.target)
            if (x.code == 'Expression') {
              return isid && x.alias == c.alias && c.usage == x.usage && ((isaggregation && istarget) || c.title == (x.renam && x.rename.originalValue))
            } else {
              return isid && c.usage == x.usage && ((c.code == x.code && isaggregation && istarget) || c.title == (x.renam && x.rename.originalValue))
            }
          }
        })
        if (findColumn) {
          x.alias = findColumn.alias
        }
        return x
      })

      const groupColumns = d.data.columns.filter(x => x.usage === 'Group')
      bookmarksettings.propGroupSet.groups = bookmarksettings.propGroupSet.groups.map(x => {
        const findColumnGroup = groupColumns.find(g => g.code == x.code && g.alias == x.alias)
        if (findColumnGroup) {
          return x
        } else {
          const findGroup = groupColumns.find(g => g.alias == x.alias)
          return {
            alias: findGroup.alias,
            fullAlias: findGroup.fullAlias,
            code: findGroup.code,
            hideUnknown: false,
            rename: {
              renameValue: findGroup.title,
              originalValue: findGroup.title,
            },
            usage: 'Group',
          }
        }
      })
    }

    // 如果图表没有Y轴样式设置 增加默认设置
    if (['line', 'bar', 'bar_line', 'scatter', 'bubble', 'biaxial_graph'].includes(bookmarksettings.type) && !bookmarksettings.styleSet.yAxisformat) {
      bookmarksettings.styleSet.yAxisNumUnit = 'none'
      bookmarksettings.styleSet.yAxisformat = {
        thousands: true,
        percent: false,
        digit: null,
      }
    }
    _this.chartData[idx]['settings'] = bookmarksettings

    let result = bookmarksettings.propGroupSet
      ? initMarkV2.getFilterData2v3(d.data, _this.chartData[idx])
      : initMarkV2.getFilterData2(d.data, _this.chartData[idx])
    result.actualLength = actualLength
    if (_this.chartData[idx]) {
      let option = null
      if (result.columns.length == 0 || result.rows.length == 0) {
        option = { noData: true }
      } else {
        let opts = {
          ...bookmarksettings,
          analysisType: temp,
        }
        let tableObj = new Table({
          opts,
          columns: result.columns,
          result: result.rows,
        })
        //Table 内部修改了rows 需要同步更新d1
        result.rows = tableObj.params.result
        const tableObjdata = tableObj.init()
        option = {}
        option.noData = false
        _this.copyChartData[idx]['data'] = result
        _this.chartData[idx]['data'] = result
        _this.chartData[idx]['orginResult'] = result
        _this.copyChartData[idx]['mode'] = opts.type
        // _this.copyChartData[idx]['styleset'] = p
        _this.copyChartData[idx]['tableObj'] = tableObj
        _this.copyChartData[idx]['inittableObj'] = tableObjdata
        _this.copyChartData[idx]['orginResult'] = result
        _this.chartData[idx]['tableObj'] = tableObj
        _this.chartData[idx]['inittableObj'] = tableObjdata
        let excelsObj = initMarkV2.getExcelData(tableObjdata)
        _this.copyChartData[idx]['excelsObj'] = excelsObj
        _this.chartData[idx]['excelsObj'] = excelsObj
        _this.chartData[idx]['resizedidx'] = 0

        // _this.chartData[idx]['hotmapdata'] = hotmapdata

        // 如果没有名称设置 增加默认名称设置
        // 兼容早期卡片 没有 propSet ，从原始 columns 和 filterset 获取 分组和指标
        const propsets = p.settings.propSet
        if (!bookmarksettings.propGroupSet && !propsets && result.columns.length > 0 && p.settings.type !== 'table_more' && p.settings.type !== 'funnel') {
          const groupColumns = result.columns.filter(x => x.usage === 'Group')
          const respropColumns = result.columns.filter(x => x.usage === 'Measure')
          if (!p.settings.filterSet.columns) {
            p.settings.filterSet.columns = []
          }
          const filterprops = p.settings.filterSet.columns.filter(x => !x.usage || x.usage === 'Measure')
          const groups = groupColumns.map(x => {
            return {
              alias: x.alias,
              fullAlias: x.fullAlias,
              title: x.title,
            }
          })
          const props = filterprops.map(x => {
            const targ = respropColumns.find(t => t.fullAlias == x.fullAlias)
            const displayType = (targ && (targ.displayType || targ.dataType)) || ''
            const format = {
              thousands: true, // 千分位
              percent: targ && ['PERCENTAGE', 'PERCENTAGE_DIRECT', 'PERCENTAGE_INTERGER'].includes(displayType), // 百分比
              // 小数点位数,null 不做处理，0，1，2，3 是保留几位小数
              digit: ['PERCENTAGE', 'PERCENTAGE_DIRECT'].includes(displayType) ? 2 : displayType == 'PERCENTAGE_INTERGER' ? 0 : null,
            }
            return {
              alias: x.alias,
              fullAlias: x.fullAlias,
              title: x.name,
              format,
            }
          })

          const propsets = {
            groups,
            props,
          }
          p.settings.propSet = propsets
        }
        // 如果图表没有Y轴样式设置 增加默认设置
        if (['line', 'bar', 'bar_line', 'scatter', 'bubble', 'biaxial_graph'].includes(p.settings.type) && !p.settings.styleSet.yAxisformat) {
          p.settings.styleSet.yAxisNumUnit = 'none'
          p.settings.styleSet.yAxisformat = {
            thousands: true,
            percent: false,
            digit: null,
          }
        }
        // p.settings = commonJs.compatibleHistory(p.settings)
        // 如果超过10000条
        if (result.isContrastWithTenThousandLines) {
          _this.$eventBus.$emit('search-end-is10000')
        }
        _this.chartData[idx]['settings'] = p.settings
        let cardinfos = {
          index: idx,
          cardkey: Date.now() + String(idx),
          cardresizekey: String(idx),
          parameter: p.parameter,
          injectedArguments: p.injectedArguments,
          settings: bookmarksettings,
          result,
          // hotmapdata,
          projectopts: {
            basicInfo: _this.basicInfo,
            theme: _this.basicInfo.project.theme,
            mainColor: _this.basicInfo.project.mainColor,
            pageunit: _this.basicInfo.project.axisUnit,
            contrastTrendColor: _this.basicInfo.project.contrastTrendColor,
            projectMalls: _this.projectMalls,
            weathers: store.state.weathers,
            festivals: store.state.festivals,
          },
          cardopts: {
            searchCode: _this.chartData[idx].searchCode,
            category: temp,
            enableRealtimeRefresh: chart.bookmark.enableRealtimeRefresh,
            refresh,
          },
          targetData: _this.chartData[idx].targetData,
        }
        _this.$set(_this.chartData[idx], 'cardinfos', cardinfos)
        _this.$forceUpdate()
      }
      _this.resetChartOption(idx, option)
      _this.chartData[idx].loading = false
    }
  },
  initv3setting(columns, setting) {
    const props = setting.propGroupSet && setting.propGroupSet.props
    if (props && props.length) {
      columns.forEach(x => {
        const findprop = props.find(p => p.alias == x.alias)
        if (findprop) {
          x.unit = findprop.dataFormat.unitSuffix || x.unit
          x.countUnit = findprop.dataFormat.countUnit || ''
          x.countUnitLabel = staticdata.unitDictsLabel[findprop.dataFormat.countUnit] || ''
        }
      })
      return columns
    } else {
      return columns
    }
  },
  getFilterData2: (d, chart) => {
    let copyres = _.cloneDeep(d)
    let filterSet = (chart.settings && chart.settings.settings) || chart.reqObj.settings.filterSet
    if (filterSet) {
      filterSet.columns =
        (filterSet.columns &&
          filterSet.columns
            .filter(x => {
              const findColumn = d.columns.find(c => {
                if (x.fullAlias) {
                  return c.usage == x.usage && c.fullAlias == x.fullAlias
                } else {
                  const isid = !x.id || c.eventID == x.id || c.eventID == 120001
                  const isaggregation = !c.aggregation || (c.aggregation && c.aggregation == x.aggregation)
                  const istarget = !c.target || (c.target && c.target == x.target)
                  if (x.code == 'Expression') {
                    return isid && x.alias == c.alias && c.usage == x.usage && ((isaggregation && istarget) || c.title == (x.rename && x.rename.originalValue))
                  } else {
                    return isid && c.usage == x.usage && ((c.code == x.code && isaggregation && istarget) || c.title == (x.rename && x.rename.originalValue))
                  }
                }
              })
              return findColumn
            })
            .map(x => {
              const findColumn = d.columns.find(c => {
                if (x.fullAlias) {
                  return c.usage == x.usage && c.fullAlias == x.fullAlias
                } else {
                  const isid = !x.id || c.eventID == x.id || c.eventID == 120001
                  const isaggregation = !c.aggregation || (c.aggregation && c.aggregation == x.aggregation)
                  const istarget = !c.target || (c.target && c.target == x.target)
                  if (x.code == 'Expression') {
                    return isid && x.alias == c.alias && c.usage == x.usage && ((isaggregation && istarget) || c.title == (x.rename && x.rename.originalValue))
                  } else {
                    return isid && c.usage == x.usage && ((c.code == x.code && isaggregation && istarget) || c.title == (x.rename && x.rename.originalValue))
                  }
                }
              })
              if (findColumn) {
                x.alias = findColumn.alias
              }
              return x
            })) ||
        []
    }

    const propsetGroup = chart.settings?.propSet?.groups ?? []
    // let funnelarr = ['funnel', 'table_more']
    // if (funnelarr.includes(chart.reqObj.mode)) {
    //   return d
    // }

    let groups = copyres.columns.filter(x => {
      return x.usage == 'Group'
    })
    let measures = copyres.columns.filter(x => {
      return x.usage == 'Measure'
    })
    let rows = copyres.rows.filter(x => {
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
        copyres.columns.forEach(m => {
          if (m.displayType == 'PERCENTAGE_DIRECT') {
            x[m.alias] = x[m.alias] * 0.01
          }
        })
        x.per_direct = true
      }
      return x && !isUnknown
    })
    let filterdata = copyres

    if (copyres.columns.length > 0) {
      let oldname = ''
      filterdata.columns = copyres.columns.filter(x => {
        if (x.usage === 'Group') {
          const grp = propsetGroup.find(g => g.fullAlias === x.fullAlias)
          if (grp) x.title = grp.title
        }
        let targ =
          filterSet.columns &&
          filterSet.columns.find(t => {
            if (t.fullAlias == x.fullAlias) {
              oldname = x.title
            }
            return t.fullAlias == x.fullAlias
          })
        let isshow = targ && (!targ.usage || targ.usage === 'Measure') ? targ.selected : true
        x.title = targ && (!targ.usage || targ.usage === 'Measure') ? targ.name : initMarkV2.reviseName(copyres, x)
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
      if (filterSet.filterValue) {
        rows = rows.filter(x => {
          let istrue = true
          filterSet.columns &&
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
        filterdata.rows = rows
      } else {
        filterdata.rows = rows
      }

      // 漏斗
      if (filterdata.funnels) {
        let funnels = filterdata.funnels.map(x => {
          let itemres = initMarkV2.getFunnelSteps(x, chart.settings)
          return itemres
        })
        filterdata.funnels = funnels
      }
    } else {
      filterdata = copyres
      filterdata.rows = rows
    }
    if (copyres.timeRanges) {
      filterdata.timeRanges = copyres.timeRanges
    }
    if (copyres.uniqueID) {
      filterdata.uniqueID = copyres.uniqueID
    }
    // 如果分组名设置了不可见
    const groupformatlist = propsetGroup.filter(x => x.groupformat && x.groupformat.length > 0)
    if (groupformatlist && groupformatlist.length) {
      filterdata.rows.forEach(x => {
        groupformatlist.forEach(g => {
          g.groupformat.forEach(f => {
            x[g.alias + '_fmorig'] = x[g.alias]
            x[g.alias] = x[g.alias].replace(f, '')
          })
        })
      })
    }
    propsetGroup.forEach(g => {
      const finditem = filterdata.rows.find(x => x[g.alias] === '')
      if (finditem) {
        finditem[g.alias] = ' '
      }
    })

    return filterdata
  },
  getFilterData2v3: (d, chart) => {
    let copyres = _.cloneDeep(d)
    const propGroupSet = chart.settings?.propGroupSet
    let filterSet = (chart.settings && chart.settings.settings) || chart.reqObj.settings.filterSet
    const propsetMeasure = propGroupSet.props || []
    const propsetGroup = propGroupSet.groups || []

    let groups = copyres.columns.filter(x => {
      return x.usage == 'Group'
    })
    let measures = copyres.columns.filter(x => {
      return x.usage == 'Measure'
    })
    let rows = copyres.rows.filter(x => {
      let s = ''
      let isUnknown = false
      groups.forEach((g, gidx) => {
        //隐藏未知
        const findgroupset = propsetGroup.find(pg => pg.alias === g.alias)
        if (findgroupset && findgroupset.hideUnknown) {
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
        copyres.columns.forEach(m => {
          if (m.displayType == 'PERCENTAGE_DIRECT') {
            x[m.alias] = x[m.alias] * 0.01
          }
        })
        x.per_direct = true
      }
      return x && !isUnknown
    })
    let filterdata = copyres

    if (copyres.columns.length > 0) {
      let oldname = ''
      filterdata.columns = copyres.columns.filter(x => {
        if (x.usage === 'Group') {
          const targ = propsetGroup.find(g => {
            if (g.alias === x.alias) {
              x.title = g.rename.renameValue
              oldname = x.title
            }
            return g.alias == x.alias
          })

          x.title = targ && (!targ.usage || targ.usage === 'Measure') ? targ.name : initMarkV2.reviseName(copyres, x)
          if (!targ) {
            let meatarg = propsetGroup.find(t => {
              return x.alias.includes(t.alias + '_')
            })
            if (meatarg) {
              x.title = x.title.replace(oldname, meatarg.rename.renameValue)
            }
          }
          return x
        } else {
          let targ = propsetMeasure.find(t => {
            if (t.alias == x.alias) {
              oldname = x.title
            }
            return t.alias == x.alias
          })

          let isshow = targ ? targ.dataFilter.showMeasure : true
          x.title = targ && targ.rename && targ.rename.renameValue ? targ.rename.renameValue : initMarkV2.reviseName(copyres, x)
          if (!targ) {
            let meatarg = propsetMeasure.find(t => {
              return x.alias.includes(t.alias + '_')
            })
            if (meatarg) {
              x.title = x.title.replace(oldname, meatarg.rename.renameValue)
            }
          }
          return isshow
        }
      })

      //指标数值过滤开启时，根据指标start，end过滤数值
      const filterMeas = propsetMeasure.filter(x => x.dataFilter.showMeasure && x.dataFilter.filterMeasure)
      if (filterMeas && filterMeas.length) {
        rows = rows.filter(x => {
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

      // 漏斗
      if (filterdata.funnels) {
        let funnels = filterdata.funnels.map(x => {
          let itemres = initMarkV2.getFunnelSteps(x, chart.settings)
          return itemres
        })
        filterdata.funnels = funnels
      }
    } else {
      filterdata = copyres
      filterdata.rows = rows
    }
    if (copyres.timeRanges) {
      filterdata.timeRanges = copyres.timeRanges
    }
    if (copyres.uniqueID) {
      filterdata.uniqueID = copyres.uniqueID
    }
    // 如果分组名设置了不可见
    const groupformatlist = propsetGroup.filter(x => x.groupformat && x.groupformat.length > 0)
    if (groupformatlist && groupformatlist.length) {
      filterdata.rows.forEach(x => {
        groupformatlist.forEach(g => {
          g.groupformat.forEach(f => {
            x[g.alias + '_fmorig'] = x[g.alias]
            x[g.alias] = x[g.alias].replace(f, '')
          })
        })
      })
    }
    propsetGroup.forEach(g => {
      const finditem = filterdata.rows.find(x => x[g.alias] === '')
      if (finditem) {
        finditem[g.alias] = ' '
      }
    })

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
        excels.fields[curevent.label + '-' + x.label] = x.prop || (x.children[0] && x.children[0].prop) || ''
      } else {
        excels.fields[x.label] = x.prop || (x.children[0] && x.children[0].prop) || ''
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
}

export default initMarkV2
