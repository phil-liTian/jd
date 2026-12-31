import _ from 'lodash'
import store from '@/store'
import drowChart from './drowChart'
import jsondata from '@/jsondatas/staticdata.js'
import comm from './comm'

export function Behavior(_this, data, setting, searchParam, opts, tbdata) {
  let allColor = jsondata.allColor
  let { styleSet, propSet, type, nameCN, themeSet } = setting
  const propSetprops = propSet?.props ?? []
  let option = {}
  getcolor()
  let columns = _.cloneDeep(data.columns)
  if (!styleSet.allDimValues) {
    columns = columns.filter(x => x.usage != 'History')
  }
  let copyRows = data.rows
  var num_pattern = /^(-?\d+)(\.\d+)?$/

  let allprops = columns.filter(x => {
    return x.usage != 'Group'
  })
  let groups = columns.filter(x => {
    return x.usage == 'Group'
  })
  let rateColumns = columns.filter(x => {
    return x.usage == 'Rate'
  })

  //给 copyRows 每个数据增加一个 group_key 代替 sys_gen_key
  copyRows.forEach(x => {
    let other_key = ''
    groups.forEach((g, idx) => {
      if (idx > 0) {
        other_key += x[g.alias] + ','
      }
    })
    other_key = other_key.substr(0, other_key.length - 1)
    x.otherGroupname = other_key
  })

  let measureColumns = columns.filter(x => {
    return x.usage == 'Measure'
  })

  // 是否有分组
  let hasGroup = groups.length > 0
  //分组第一项集合  X轴坐标轴
  let firstGroupList = []
  //给每一条添加 除去第一项的分组名集合
  let otherGroupList = []
  let setArr = new Set()
  let setArr2 = new Set()
  //给 copyRows 每个数据增加一个 group_key 代替 sys_gen_key
  let dictionRows = {}
  copyRows.forEach(x => {
    let alias = groups.map(g => x[g.alias])
    x.group_key = alias.join(',')
    if (hasGroup) {
      setArr.add(alias[0])
      var otherGroupKey = alias.slice(1).join(',')
      if (otherGroupKey) {
        setArr2.add(otherGroupKey)
      }
      dictionRows[alias] = x
    } else {
      setArr.add('总体')
      setArr2.add('')
      dictionRows['总体'] = x
    }
  })
  firstGroupList = [...setArr]
  otherGroupList = [...setArr2]
  otherGroupList = otherGroupList.length > 0 ? otherGroupList : ['']

  let contrastLabels = {
    _contrast: '对比',
    _last: '同比',
    _circle: '环比',
  }
  let aliasSuffix = Object.keys(contrastLabels)
  //去掉比率
  let chartprops = allprops.filter(x => {
    return !x.alias.includes('Rate')
  })
  //线图柱图 开启对比率时 对比值是否显示
  if (styleSet.contrastratio) {
    chartprops = allprops
    if (!styleSet.comparisonValue) {
      chartprops = chartprops.filter(x => x.usage !== 'Contrast')
    }
  }

  if (styleSet.allDimValues) {
    chartprops = chartprops.filter(x => x.usage == 'History')
  }
  switch (type) {
    case 'card':
      getCard()
      break
    case 'pie':
      getPie()
      break
    case 'line':
      if (searchParam.usage === 'Retention') {
        getRetentionLineBar('line')
      } else {
        getLineBar('line')
      }
      break
    case 'bar':
      if (searchParam.usage === 'Retention') {
        getRetentionLineBar('bar')
      } else {
        getLineBar('bar')
      }
      break
    case 'bar_line':
      getLineBar('bar_line')
      break
    case 'biaxial_graph':
      getBiaxialGraph()
      break
    case 'multiaxialLine':
      getMultiaxialLineBar('line')
      break
    case 'multiaxialBar':
      getMultiaxialLineBar('bar')
      break
    case 'radar':
      getRadar()
      break
    case 'funnel':
      getFunnel()
      break
    case 'scatter':
      getScatter()
      break
    case 'gauge':
      getGauge()
      break
    case 'bubble':
      getBubble()
      break
    case 'relation':
      getRelation()
      break
    case 'sankey':
      getSankey()
      break
    case 'map':
      getMap()
      break
    case 'table_more':
      gettable_more()
      break
    case 'table_hotmap':
      gettable_hotmap()
      break
    case 'table':
      getTable()
      break
    case 'wordcloud':
      getWordCloud()
      break
    case 'treemap':
      getTreemap()
      break
    case 'map3d':
      getMap3d()
      break
  }

  function sortNumber(a, b) {
    return a - b
  }

  function median(arr) {
    arr.sort(sortNumber)
    //求中位数
    if (arr.length % 2 == 0) {
      return (arr[arr.length / 2 - 1] + arr[arr.length / 2]) / 2
    } else {
      return arr[Math.floor(arr.length / 2)]
    }
  }

  function getCard() {
    const meaalias = measureColumns[0].alias
    const groupalias = groups.length > 0 ? groups[0].alias : ''
    let row = copyRows[0]
    option.measureName = styleSet.measureName = styleSet.measureName || measureColumns[0].title
    option.value = numUnit(row[meaalias])
    option.numberFontSize = styleSet.numberFontSize
    option.unitName = styleSet.unitName
    option.showMeasure = styleSet.showMeasure
    option.measureNameFontSize = styleSet.measureNameFontSize

    option.cardConrastdata = rateColumns.map(c => {
      let tit = ''
      if (c.alias.includes('_contrastRate')) {
        tit = '对比'
      } else if (c.alias.includes('_lastRate')) {
        tit = '同比'
      } else if (c.alias.includes('_circleRate')) {
        tit = '环比'
      }
      return {
        title: tit,
        value: row[c.alias],
      }
    })
    option.arr = copyRows.map(x => {
      let list = {
        label: groupalias ? x[groupalias] : 'g0',
        value: numUnit(x[meaalias]),
      }
      list.cardConrastdata = rateColumns.map(c => {
        let tit = ''
        if (c.alias.includes('_contrastRate')) {
          tit = '对比'
        } else if (c.alias.includes('_lastRate')) {
          tit = '同比'
        } else if (c.alias.includes('_circleRate')) {
          tit = '环比'
        }
        return {
          title: tit,
          value: x[c.alias],
        }
      })
      return list
    })
  }

  function getPie() {
    let config = {
      legend: [],
      seriesdata: [],
      setting: setting,
      styleSet: styleSet,
      propfmt: null,
      displayType: allprops[0].displayType,
    }
    const prp = propSetprops && propSetprops[0]
    config.propfmt = prp?.format ?? null

    if (searchParam.usage == 'Scatter') {
      var pieAlias = allprops
        .filter(x => x.alias != 'total')
        .map(x => {
          return { alias: x.alias, title: x.title }
        })

      config.legend = allprops
        .filter(x => x.alias != 'total')
        .map(x => {
          return x.title
        })

      pieAlias.forEach(x => {
        var series = {
          name: x.title,
          value: copyRows ? copyRows[0][x.alias] : '',
        }
        config.seriesdata.push(series)
      })
    } else {
      var prop = allprops[0]
      config.legend = (hasGroup ? firstGroupList : ['总体']) || prop.title

      copyRows.forEach(x => {
        var series = {
          name: x.group_key || prop.title,
          value: x[prop.alias],
        }
        config.seriesdata.push(series)
      })
    }

    let chartoption = drowChart.drowPie(_this, config)
    option = {
      ...option,
      ...chartoption,
    }
  }

  function getLineBar(type) {
    let config = {
      legend: [],
      seriesdata: [],
      xAxisdata: [],
      yAxis: [{ type: 'value' }],
      setting: setting,
      styleSet: styleSet,
      max: '',
      max_w: '',
      markLineNum: '',
      relacolors: [],
      linetype: type,
    }
    if (styleSet.showYAxisTitle) {
      config.yAxisname = styleSet.yAxisTitle ? styleSet.yAxisTitle : measureColumns[0].title
    }
    if (styleSet.showXAxisTitle) {
      config.xAxisname = styleSet.xAxisTitle ? styleSet.xAxisTitle : groups && groups.length > 0 ? groups[0].title : ''
    }
    if (styleSet.direction == 'horizontal') {
      var x = config.yAxisname
      config.yAxisname = config.xAxisname
      config.xAxisname = x
      if (searchParam.paging && searchParam.paging.direction) {
        firstGroupList.reverse()
      }
    }
    let areaVal = 0
    switch (styleSet.lineType) {
      case 'line':
        areaVal = 0
        break
      case 'areaLine':
        areaVal = 1
        break
      case 'curve':
        areaVal = 0
        break
      case 'areaCurve':
        areaVal = 1
        break
    }
    //竖向获取 绝对值最大值
    // if (styleSet.direction != 'horizontal') {
    let maxNum = 0
    chartprops.forEach(c => {
      copyRows.forEach(row => {
        var num = Math.abs(parseInt(row[c.alias]))
        if (maxNum < num) {
          maxNum = num
        }
      })
    })
    config.max = contrastMax(styleSet, maxNum)

    // let maxval = _this.$commonJs.formatnum(store.state.pageunit, config.max)
    let maxval = _this.$commonJs.processnumunit(config.max, setting, false, styleSet.yAxisformat)

    config.max_w = _this.$commonJs.getWordsWidth(maxval)
    // }
    //是否柱图+线图
    otherGroupList.forEach((g, gidx) => {
      chartprops.forEach((e, ci) => {
        // 'bar_line' 是 柱图+线图 图表
        let lineType = type == 'bar_line' ? (styleSet.lineprops.includes(e.alias) ? 'line' : 'bar') : type
        lineType = e.alias.includes('Rate') ? 'line' : lineType
        let leg = g ? (e.title && e.title != ' ' ? `${g}-${e.title}` : g) : e.title
        config.legend.push(leg)

        //指标的 propset
        const prp = propSetprops.find(p => p.fullAlias === e.fullAlias || e.alias.includes(p.alias + '_'))
        const fmt = prp?.format ?? null
        let series = {
          contrastType: e.contrastType,
          name: leg,
          type: lineType,
          lineStyle: {
            type: getLineStyle(e),
          },
          barMaxWidth: 30,
          data: [],
          yAxisIndex: e.alias.includes('Rate') ? 1 : 0,
          stack: styleSet.enableStack && lineType === 'bar' ? `堆积-${e.title}` : '',
          label: {
            show: styleSet.enableLable,
            position: styleSet.enableStack ? '' : styleSet.direction == 'horizontal' ? 'right' : 'top',
            color: '#444',
            formatter: function(v) {
              if (styleSet.contrastratio && e.alias.includes('Rate')) {
                return _this.$commonJs.formatDisplay2(v.data, 'PERCENTAGE_DIRECT', fmt)
              } else {
                // return _this.$commonJs.propnumformat(store.state.pageunit, v.data, styleSet.enablePencentage, e.displayType, fmt)
                return _this.$commonJs.processnumunit(v.data, setting, e.displayType, fmt)
              }
            },
          },
          smooth: ['areaCurve', 'curve'].includes(styleSet.lineType),
          areaStyle: {
            opacity: areaVal,
          },
          code: getMeasureCode(e),
          displayName: g ? g : e.title,
          // displayName: (g ? g : e.title) + getMeasureTail(e),
          measure: g ? getMeasureName(e) : '',
          displayType: e.displayType,
          alias: e.alias,
        }
        if (firstGroupList.length > 0) {
          firstGroupList.forEach((firstGroup, firstgidx) => {
            let group_key = [firstGroup, g].filter(x => x).join(',')
            let r = dictionRows[group_key]
            let val = r && r[e.alias] ? r[e.alias] : 0
            val = val ? val : 0
            let Intval = typeof val === 'number' ? val : val == '-' ? val : parseFloat(val.replace(/[,]/g, ''))
            if (gidx > 0 && lineType === 'line' && styleSet.enableStack && !styleSet.enablePencentage) {
              Intval = Intval == '-' ? config.seriesdata[gidx - 1][firstgidx] : config.seriesdata[gidx - 1].data[firstgidx] + Intval
            }
            series.data.push(Intval)
          })
        } else {
          let val = copyRows.length > 0 ? copyRows[0][e.alias] : 0
          val = val ? val : 0
          const Intval = typeof val === 'number' ? val : val == '-' ? val : parseFloat(val.replace(/[,]/g, ''))
          series.data.push(Intval)
        }
        if (lineType == 'line') {
          series.symbolSize = styleSet.showDataPoint || e.alias.includes('Rate') ? 8 : 2
        } else {
          series.showSymbol = false
        }
        //线的颜色
        if (areaVal) {
          // config.relacolors = comm.getArryColors(option.color, allNames.length)
          let serLen = config.seriesdata.length
          if (config.relacolors.length <= serLen) {
            config.relacolors = config.relacolors.concat(option.color)
          }
          let serColor = config.relacolors[serLen]
          series.areaStyle.color = comm.getAreaStyle(_this, serColor)
        }
        config.seriesdata.push(series)
      })
    })
    if (config.seriesdata[0]) {
      config.seriesdata[0].markLine = {
        silent: false,
        data: [],
      }
    }
    var markLineDataItem = {
      label: {
        show: true,
        position: 'end',
        color: '#444',
        formatter: function(v) {
          return _this.$commonJs.formatnum(store.state.pageunit, v.value, styleSet.enablePencentage)
        },
      },
      lineStyle: {
        normal: {
          color: option.color[0],
          width: 1,
          type: 'dashed',
        },
      },
    }

    if (config.seriesdata[0] && styleSet.subline == 'fixed' && num_pattern.test(styleSet.sublineVal)) {
      let item = _.cloneDeep(markLineDataItem)
      item.name = '固定值'
      if (styleSet.direction == 'horizontal') {
        item.xAxis = styleSet.sublineVal
      } else {
        item.yAxis = styleSet.sublineVal
      }
      config.seriesdata[0].markLine.data.push(item)
      config.seriesdata[0].markLine.silent = true
    }
    if (config.seriesdata[0] && styleSet.subline == 'measureField') {
      var values = copyRows.map(x => x[styleSet.sublineField])
      var num = 0
      var name = ''
      if (styleSet.sublineAggregation == 'max') {
        num = _.max(values)
        name = '最大值'
      } else if (styleSet.sublineAggregation == 'min') {
        num = _.min(values)
        name = '最小值'
      } else if (styleSet.sublineAggregation == 'avg') {
        if (values.length > 0) {
          num = _.sum(values) / values.length
        }
        name = '平均值'
      } else {
        num = median(values)
        name = '中位数'
      }

      let item = _.cloneDeep(markLineDataItem)
      item.name = name
      if (styleSet.direction == 'horizontal') {
        item.xAxis = num
      } else {
        item.yAxis = num
      }
      config.seriesdata[0].markLine.data.push(item)
      config.seriesdata[0].markLine.silent = true
    }
    if (styleSet.summaryLine && styleSet.summaryLine != 'none') {
      let seriesdatas = _.groupBy(config.seriesdata, 'contrastType')
      Object.values(seriesdatas).forEach(series => {
        let xx = _.groupBy(series, 'measure')
        Object.values(xx).forEach(yy => {
          var data = []
          var datas = yy.map(x => x.data)
          var zipped = _.zip(...datas)
          zipped.forEach(z => {
            z = z.filter(d => d != undefined)
            var num = _.sum(z)
            if (styleSet.summaryLine == 'avg') {
              num = Math.round((num / (z.length || 1)) * 100) / 100
            }
            data.push(num)
          })
          var newSeries = _.cloneDeep(yy[0])
          newSeries.data = data
          newSeries.isAggregation = true //聚合数据
          newSeries.displayName = styleSet.summaryLine == 'sum' ? `总计` : '平均值'
          newSeries.displayName = (contrastLabels[newSeries.contrastType] || '') + newSeries.displayName
          newSeries.measure = yy[0].measure
          newSeries.name = `${newSeries.displayName}-${newSeries.measure}`
          config.seriesdata.push(newSeries)
          config.legend.push(newSeries.name)
        })
      })
    }
    // config.seriesdata = _.orderBy(config.seriesdata, ['contrastType'], ['asc'])
    // config.seriesdata = _.orderBy(config.seriesdata, ['contrastType'], ['asc'])
    if (styleSet.enablePencentage) {
      var seriesdatas = _.groupBy(config.seriesdata, 'stack')
      Object.values(seriesdatas).forEach(series => {
        var datas = series.filter(x => !x.isAggregation).map(x => x.data)
        var zipped = _.zip(...datas)
        series.forEach(s => {
          s.data = s.data.filter(t => t != undefined)
          for (var i = 0; i < s.data.length; i++) {
            const filternum = zipped[i].filter(nm => typeof nm == 'number')
            var sum = _.sum(filternum)
            if (sum == 0) {
              s.data[i] = 0
            } else {
              s.data[i] = (s.data[i] * 100) / sum
            }
            s.data[i] = s.data[i].toFixed(2)
          }
        })
      })
    }
    config.xAxisdata = hasGroup ? firstGroupList : ['总体']

    let chartoption = drowChart.drowLine(_this, config, propSetprops)
    option = {
      ...option,
      ...chartoption,
    }
  }

  function getBiaxialGraph(type = 'bar_line') {
    let config = {
      legend: [],
      seriesdata: [],
      xAxisdata: [],
      yAxis: [],
      setting: setting,
      styleSet: styleSet,
      max: '',
      max_w: '',
      markLineNum: '',
      relacolors: [],
      maxarrlen: [], //多轴图每个轴的 单位最长的集合
    }
    if (styleSet.showYAxisTitle) {
      config.yAxisname = styleSet.yAxisTitle ? styleSet.yAxisTitle : measureColumns[0].title
    }
    if (styleSet.showXAxisTitle) {
      config.xAxisname = styleSet.xAxisTitle ? styleSet.xAxisTitle : groups && groups.length > 0 ? groups[0].title : ''
    }
    let areaVal = 0
    switch (styleSet.lineType) {
      case 'line':
        areaVal = 0
        break
      case 'areaLine':
        areaVal = 1
        break
      case 'curve':
        areaVal = 0
        break
      case 'areaCurve':
        areaVal = 1
        break
    }
    let nextareaVal = 0
    switch (styleSet.nextLineType) {
      case 'line':
        nextareaVal = 0
        break
      case 'areaLine':
        nextareaVal = 1
        break
      case 'curve':
        nextareaVal = 0
        break
      case 'areaCurve':
        nextareaVal = 1
        break
    }

    //竖向获取 绝对值最大值
    let maxNum = 0
    chartprops.forEach(c => {
      copyRows.forEach(row => {
        var num = Math.abs(row[c.alias])
        if (maxNum < num) {
          maxNum = num
        }
      })
    })
    config.max = contrastMax(styleSet, maxNum)

    let maxval = _this.$commonJs.formatnum(store.state.pageunit, config.max)
    config.max_w = _this.$commonJs.getWordsWidth(maxval)
    //是否柱图+线图
    otherGroupList.forEach((g, gidx) => {
      chartprops.forEach((e, ci) => {
        // 'bar_line' 是 柱图+线图 图表
        const isnext = styleSet.lineprops.includes(e.alias)
        let lineType = isnext ? (styleSet.lineType === 'bar' ? 'bar' : 'line') : styleSet.nextLineType === 'bar' ? 'bar' : 'line'
        let leg = g ? (e.title && e.title != ' ' ? `${g}-${e.title}` : g) : e.title
        config.legend.push(leg)

        const prp = propSetprops.find(p => p.fullAlias === e.fullAlias || e.alias.includes(p.alias + '_'))
        const fmt = prp?.format ?? null
        let series = {
          contrastType: e.contrastType,
          name: leg,
          type: lineType,
          lineStyle: {
            type: getLineStyle(e),
          },
          barMaxWidth: 30,
          data: [],
          yAxisIndex: isnext ? 0 : 1,
          stack: styleSet.enableStack && lineType === 'bar' ? `堆积-${e.title}` : '',
          label: {
            show: styleSet.enableLable,
            position: styleSet.enableStack ? '' : styleSet.direction == 'horizontal' ? 'right' : 'top',
            color: '#444',
            formatter: function(v) {
              // return _this.$commonJs.propnumformat(store.state.pageunit, v.data, styleSet.enablePencentage, e.displayType, fmt)
              return _this.$commonJs.processnumunit(v.data, setting, e.displayType, fmt)
            },
          },
          smooth: isnext ? ['areaCurve', 'curve'].includes(styleSet.lineType) : ['areaCurve', 'curve'].includes(styleSet.nextLineType),
          areaStyle: {
            opacity: isnext ? areaVal : nextareaVal,
          },
          code: getMeasureCode(e),
          displayName: g ? g : e.title,
          measure: g ? getMeasureName(e) : '',
          displayType: e.displayType,
          alias: e.alias,
        }
        if (firstGroupList.length > 0) {
          firstGroupList.forEach(firstGroup => {
            let group_key = [firstGroup, g].filter(x => x).join(',')
            let r = dictionRows[group_key]
            let val = r && r[e.alias] ? r[e.alias] : 0
            series.data.push(val)
          })
        } else {
          let val = copyRows.length > 0 ? copyRows[0][e.alias] : 0
          series.data.push(val)
        }
        if (lineType == 'line') {
          const point = isnext ? styleSet.showDataPoint : styleSet.shownextDataPoint
          series.symbolSize = point ? 8 : 2
        } else {
          series.showSymbol = false
        }
        //线的颜色
        if (isnext ? areaVal : nextareaVal) {
          let serLen = config.seriesdata.length
          if (config.relacolors.length <= serLen) {
            config.relacolors = config.relacolors.concat(option.color)
          }
          let serColor = config.relacolors[serLen]
          series.lineStyle.color = serColor
          series.areaStyle.color = comm.getAreaStyle(_this, serColor)
        }

        //辅助线
        if ((styleSet.subline == 'measureField' && styleSet.sublineField == e.alias) || (styleSet.subline == 'fixed' && ci == 0 && gidx == 0)) {
          series.markLine = {
            silent: false,
            data: [],
          }
          const markLineItem = getmarkLineItem(series)
          if (markLineItem) {
            series.markLine.data.push(markLineItem)
            series.markLine.silent = true
          }
        }

        config.seriesdata.push(series)
      })
    })

    function getmarkLineItem(series) {
      var markLineDataItem = {
        label: {
          show: true,
          position: 'end',
          color: '#444',
          formatter: function(v) {
            return _this.$commonJs.formatnum(store.state.pageunit, v.value, styleSet.enablePencentage)
          },
        },
        lineStyle: {
          normal: {
            color: option.color[0],
            width: 1,
            type: 'dashed',
          },
        },
      }

      if (series && styleSet.subline == 'fixed' && num_pattern.test(styleSet.sublineVal)) {
        markLineDataItem.name = '固定值'
        markLineDataItem.yAxis = styleSet.sublineVal
      }
      if (series && styleSet.subline == 'measureField') {
        var values = copyRows.map(x => x[styleSet.sublineField])
        var num = 0
        var name = ''
        if (styleSet.sublineAggregation == 'max') {
          num = _.max(values)
          name = '最大值'
        } else if (styleSet.sublineAggregation == 'min') {
          num = _.min(values)
          name = '最小值'
        } else {
          if (values.length > 0) {
            num = _.sum(values) / values.length
          }
          name = '平均值'
        }
        markLineDataItem.name = name
        markLineDataItem.yAxis = num
      }
      return markLineDataItem.yAxis ? markLineDataItem : null
    }

    if (styleSet.summaryLine && styleSet.summaryLine != 'none') {
      let seriesdatas = _.groupBy(config.seriesdata, 'contrastType')
      Object.values(seriesdatas).forEach(series => {
        let xx = _.groupBy(series, 'measure')
        Object.values(xx).forEach(yy => {
          var data = []
          var datas = yy.map(x => x.data)
          var zipped = _.zip(...datas)
          zipped.forEach(z => {
            z = z.filter(d => d != undefined)
            var num = _.sum(z)
            if (styleSet.summaryLine == 'avg') {
              num = Math.round((num / (z.length || 1)) * 100) / 100
            }
            data.push(num)
          })
          var newSeries = _.cloneDeep(yy[0])
          newSeries.data = data
          newSeries.isAggregation = true //聚合数据
          newSeries.displayName = styleSet.summaryLine == 'sum' ? `总计` : '平均值'
          newSeries.displayName = (contrastLabels[newSeries.contrastType] || '') + newSeries.displayName
          newSeries.measure = yy[0].measure
          newSeries.name = `${newSeries.displayName}-${newSeries.measure}`
          config.seriesdata.push(newSeries)
          config.legend.push(newSeries.name)
        })
      })
    }
    if (styleSet.enablePencentage) {
      var seriesdatas = _.groupBy(config.seriesdata, 'stack')
      Object.values(seriesdatas).forEach(series => {
        var datas = series.filter(x => !x.isAggregation).map(x => x.data)
        var zipped = _.zip(...datas)
        series.forEach(s => {
          s.data = s.data.filter(t => t != undefined)
          for (var i = 0; i < s.data.length; i++) {
            var sum = _.sum(zipped[i])
            if (sum == 0) {
              s.data[i] = 0
            } else {
              s.data[i] = (s.data[i] * 100) / sum
            }
            s.data[i] = s.data[i].toFixed(2)
          }
        })
      })
    }
    config.xAxisdata = hasGroup ? firstGroupList : ['总体']

    //双轴图坐标轴
    let BiaxialList = [[], []]
    measureColumns.forEach(x => {
      if (styleSet.lineprops.includes(x.alias)) {
        BiaxialList[0].push(x)
      } else {
        BiaxialList[1].push(x)
      }
    })

    BiaxialList.forEach((x, i) => {
      const titles = x.map(t => t.title)
      let max = 0
      let numArr = []
      copyRows.forEach(c => {
        chartprops.forEach(p => {
          if (titles.includes(p.title)) {
            numArr.push(Math.abs(c[p.alias]))
          }
        })
      })
      numArr = pushNumArr(styleSet, numArr)
      max = Math.max.apply(null, numArr)
      const fmtmax = _this.$commonJs.processnumunit(max, setting, false, styleSet.yAxisformat)
      let max_w = _this.$commonJs.getWordsWidth(fmtmax)
      max_w = Number(max_w.toFixed(1))
      config.maxarrlen.push(max_w)
      let yAx = {
        show: i % 2 == 0 ? styleSet.showYAxis && styleSet.lineprops.length > 0 : styleSet.shownextYAxis && styleSet.nextLineprops.length > 0,
        type: 'value',
        name: i % 2 == 0 ? styleSet.yAxisTitle : styleSet.nextYAxisTitle,
        nameTextStyle: {
          color: '#444',
          align: 'left',
          padding: [0, 0, 0, -28],
        },
        nameLocation: 'middle',
        nameRotate: 90,
        nameGap: max_w - 5,
        position: i % 2 == 0 ? 'left' : 'right',
        offset: getoffset(i, config.maxarrlen),
        axisLabel: {
          color: '#444',
          formatter: function(v) {
            // return _this.$commonJs.formatAxis(store.state.pageunit, max, v)
            return _this.$commonJs.processAxisunit(max, v, setting)
          },
        },
        axisLine: {
          show: i % 2 == 0 ? styleSet.yAxisLine : styleSet.nextYAxisLine,
          lineStyle: {
            color: '#ddd',
          },
        },
        axisTick: {
          show: false,
        },
        splitLine: {
          show: ['allLine', 'horizontalLine'].includes(styleSet.gridLine),
          lineStyle: {
            type: 'dotted',
            color: '#E9ECEF',
          },
        },
      }
      var num_pattern = /^(-?\d+)(\.\d+)?$/
      if (styleSet.showYAxis && i % 2 == 0) {
        const areaYAxis = styleSet.areaYAxis
        if (num_pattern.test(areaYAxis[0])) yAx.min = areaYAxis[0]
        if (num_pattern.test(areaYAxis[1])) yAx.max = areaYAxis[1] > areaYAxis[0] ? areaYAxis[1] : null
      }
      if (styleSet.shownextYAxis && i % 2 == 1) {
        const areaYAxis = styleSet.nextareaYAxis
        if (num_pattern.test(areaYAxis[0])) yAx.min = areaYAxis[0]
        if (num_pattern.test(areaYAxis[1])) yAx.max = areaYAxis[1] > areaYAxis[0] ? areaYAxis[1] : null
      }
      config.yAxis.push(yAx)
    })
    //单位
    BiaxialList.forEach((x, i) => {
      const unityAx = {
        name: i % 2 == 0 ? styleSet.yAxisUnit : styleSet.nextYAxisUnit,
        nameLocation: 'end',
        position: i % 2 == 0 ? 'left' : 'right',
        nameGap: 15,
        nameTextStyle: {
          color: '#444',
          align: i % 2 == 0 ? 'right' : 'left',
        },
        type: 'value',
        axisLine: {
          show: false,
        },
        axisTick: {
          show: false,
        },
        splitLine: {
          show: false,
        },
      }
      config.yAxis.push(unityAx)
    })

    let chartoption = drowChart.drowMultiaxial(_this, config, propSetprops)
    option = {
      ...option,
      ...chartoption,
    }
  }

  function getMultiaxialLineBar(isline) {
    let config = {
      legend: [],
      xAxisdata: [],
      yAxis: [],
      seriesdata: [],
      setting: setting,
      styleSet: styleSet,
      maxarrlen: [], //多轴图每个轴的 单位最长的集合
    }
    config.xAxisdata = hasGroup ? firstGroupList : ['总体']
    otherGroupList.forEach(g => {
      chartprops.forEach(e => {
        let leg = g ? (e.title && e.title != ' ' ? `${g}-${e.title}` : g) : e.title
        config.legend.push(leg)
        let yAxisIndex = 0

        measureColumns.forEach((y, yidx) => {
          yAxisIndex = e.alias.includes(y.alias) ? yidx : yAxisIndex
        })
        const prp = propSetprops.find(p => p.fullAlias === e.fullAlias || e.alias.includes(p.alias + '_'))
        const fmt = prp?.format ?? null
        let ser = {
          name: leg,
          type: isline,
          lineStyle: {
            type: getLineStyle(e),
          },
          barMaxWidth: 30,
          data: [],
          yAxisIndex: yAxisIndex,
          label: {
            show: styleSet.enableLable,
            color: '#333',
            position: 'top',
            formatter: function(v) {
              // return _this.$commonJs.propnumformat(store.state.pageunit, v.value, false, e.displayType, fmt)
              return _this.$commonJs.processnumunit(v.data, setting, e.displayType, fmt)
            },
          },

          code: getMeasureCode(e),
          // displayName: g ? g : e.title,
          displayName: (g ? g : e.title) + getMeasureTail(e),
          measure: getMeasureName(e),
          displayType: e.displayType,
          alias: e.alias,
        }
        if (hasGroup) {
          config.xAxisdata.forEach(xix => {
            let group_key = [xix, g].filter(x => x).join(',')
            let sult = dictionRows[group_key]
            let val = sult ? sult[e.alias] : 0
            ser.data.push(val)
          })
        } else {
          let val = copyRows[0] ? copyRows[0][e.alias] : 0
          ser.data.push(val)
        }

        config.seriesdata.push(ser)
      })
    })

    measureColumns.forEach((x, i) => {
      let max = 0
      let numArr = []
      copyRows.forEach(c => {
        chartprops.forEach(p => {
          if (p.title.includes(x.title)) {
            numArr.push(Math.abs(c[p.alias]))
          }
        })
      })
      numArr = pushNumArr(styleSet, numArr)
      max = Math.max.apply(null, numArr)
      let max_w = _this.$commonJs.getWordsWidth(_this.$commonJs.formatnum(store.state.pageunit, max))
      max_w = Number(max_w.toFixed(1))
      config.maxarrlen.push(max_w)
      let yAx = {
        type: 'value',
        name: x.title,
        nameLocation: 'middle',
        nameRotate: 90,
        nameGap: max_w - 5,
        position: i % 2 == 0 ? 'left' : 'right',
        offset: getoffset(i, config.maxarrlen),
        axisLabel: {
          color: '#444',
          formatter: function(v) {
            return _this.$commonJs.formatAxis(store.state.pageunit, max, v)
            // return _this.$commonJs.processAxisunit(max, v, setting)
          },
        },
        axisLine: {
          show: false,
        },
        axisTick: {
          show: false,
        },
        splitLine: {
          show: ['allLine', 'horizontalLine'].includes(styleSet.gridLine),
          lineStyle: {
            type: 'dotted',
            color: '#E9ECEF',
          },
        },
      }
      config.yAxis.push(yAx)
    })
    let chartoption = drowChart.drowMultiaxial(_this, config, propSetprops)
    option = {
      ...option,
      ...chartoption,
    }
  }
  function getRetentionLineBar(isLine) {
    let config = {
      legend: [],
      seriesdata: [],
      xAxisdata: [],
      yAxis: [{ type: 'value' }],
      setting: setting,
      styleSet: styleSet,
      max: '',
      max_w: '',
      markLineNum: '',
      relacolors: [],
    }
    if (styleSet.showYAxisTitle) {
      config.yAxisname = styleSet.yAxisTitle ? styleSet.yAxisTitle : measureColumns[0].title
      // config.yAxisname = styleSet.yAxisUnit ? config.yAxisname + '(' + styleSet.yAxisUnit + ')' : config.yAxisname
    }
    if (styleSet.showXAxisTitle) {
      config.xAxisname = styleSet.xAxisTitle ? styleSet.xAxisTitle : groups && groups.length > 0 ? groups[0].title : ''
    }
    if (styleSet.direction == 'horizontal') {
      var x = config.yAxisname
      config.yAxisname = config.xAxisname
      config.xAxisname = x
      if (searchParam.paging && searchParam.paging.direction) {
        firstGroupList.reverse()
      }
    }
    let areaVal = 0
    switch (styleSet.lineType) {
      case 'line':
        areaVal = 0
        break
      case 'areaLine':
        areaVal = 1
        break
      case 'curve':
        areaVal = 0
        break
      case 'areaCurve':
        areaVal = 1
        break
    }
    //竖向获取最大值
    let maxNum = 0
    chartprops.forEach(c => {
      copyRows.forEach(row => {
        var num = Math.abs(row[c.alias])
        if (maxNum < num) {
          maxNum = num
        }
      })
    })
    config.max = contrastMax(styleSet, maxNum)

    let maxval = _this.$commonJs.formatnum(store.state.pageunit, config.max)
    config.max_w = _this.$commonJs.getWordsWidth(maxval)

    const retentionProps =
      chartprops.length > 1
        ? chartprops.filter(x => {
            return x.alias !== 'total'
          })
        : chartprops
    let relagroups = []
    if (groups.length > 1) {
      firstGroupList.forEach(x => {
        otherGroupList.forEach((k, ki) => {
          const le = x + ',' + k
          relagroups.push(le)
        })
      })
    } else {
      relagroups = hasGroup ? firstGroupList : ['总体']
    }
    relagroups.forEach(f => {
      config.legend.push(f)
      let series = {
        name: f,
        type: isLine,
        lineStyle: {
          type: 'solid',
        },
        barMaxWidth: 30,
        data: [],
        stack: styleSet.enableStack ? `堆积` : '',
        label: {
          show: styleSet.enableLable,
          position: styleSet.enableStack ? '' : styleSet.direction == 'horizontal' ? 'right' : 'top',
          color: '#444',
          formatter: function(v) {
            return _this.$commonJs.formatnum(store.state.pageunit, v.data, styleSet.enablePencentage, retentionProps[0].displayType)
          },
        },
        smooth: ['areaCurve', 'curve'].includes(styleSet.lineType),
        areaStyle: {
          opacity: areaVal,
        },
        code: getMeasureCode(retentionProps[0]),
        displayName: f,
        measure: '',
        displayType: retentionProps[0].displayType,
        alias: retentionProps[0].alias,
      }
      if (retentionProps.length > 0) {
        retentionProps.forEach(r => {
          const row = dictionRows[f]
          const val = row && row[r.alias] ? row[r.alias] : 0
          series.data.push(val)
        })
      } else {
        const val = copyRows.length > 0 ? copyRows[0][retentionProps[0].alias] : 0
        series.data.push(val)
      }

      if (isLine == 'line') {
        series.symbolSize = styleSet.showDataPoint ? 8 : 2
      } else {
        series.showSymbol = false
      }
      //线的颜色
      if (areaVal) {
        let serLen = config.seriesdata.length
        if (config.relacolors.length <= serLen) {
          config.relacolors = config.relacolors.concat(option.color)
        }
        let serColor = config.relacolors[serLen]
        series.areaStyle.color = comm.getAreaStyle(_this, serColor)
      }
      config.seriesdata.push(series)
    })
    if (config.seriesdata[0]) {
      config.seriesdata[0].markLine = {
        silent: false,
        data: [],
      }
    }
    var markLineDataItem = {
      label: {
        show: true,
        position: 'end',
        color: '#444',
        formatter: function(v) {
          return _this.$commonJs.formatnum(store.state.pageunit, v.value, styleSet.enablePencentage)
        },
      },
      lineStyle: {
        normal: {
          color: option.color[0],
          width: 1,
          type: 'dashed',
        },
      },
    }

    if (config.seriesdata[0] && styleSet.subline == 'fixed' && num_pattern.test(styleSet.sublineVal)) {
      let item = _.cloneDeep(markLineDataItem)
      item.name = '固定值'
      if (styleSet.direction == 'horizontal') {
        item.xAxis = styleSet.sublineVal
      } else {
        item.yAxis = styleSet.sublineVal
      }
      config.seriesdata[0].markLine.data.push(item)
      config.seriesdata[0].markLine.silent = true
    }
    if (config.seriesdata[0] && styleSet.subline == 'measureField') {
      var values = copyRows.map(x => x[styleSet.sublineField])
      var num = 0
      var name = ''
      if (styleSet.sublineAggregation == 'max') {
        num = _.max(values)
        name = '最大值'
      } else if (styleSet.sublineAggregation == 'min') {
        num = _.min(values)
        name = '最小值'
      } else if (styleSet.sublineAggregation == 'avg') {
        if (values.length > 0) {
          num = _.sum(values) / values.length
        }
        name = '平均值'
      } else {
        num = median(values)
        name = '中位数'
      }

      let item = _.cloneDeep(markLineDataItem)
      item.name = name
      if (styleSet.direction == 'horizontal') {
        item.xAxis = num
      } else {
        item.yAxis = num
      }
      config.seriesdata[0].markLine.data.push(item)
      config.seriesdata[0].markLine.silent = true
    }
    if (styleSet.summaryLine && styleSet.summaryLine != 'none') {
      let seriesdatas = _.groupBy(config.seriesdata, 'contrastType')
      Object.values(seriesdatas).forEach(series => {
        let xx = _.groupBy(series, 'measure')
        Object.values(xx).forEach(yy => {
          var data = []
          var datas = yy.map(x => x.data)
          var zipped = _.zip(...datas)
          zipped.forEach(z => {
            z = z.filter(d => d != undefined)
            var num = _.sum(z)
            if (styleSet.summaryLine == 'avg') {
              num = Math.round((num / (z.length || 1)) * 100) / 100
            }
            data.push(num)
          })
          var newSeries = _.cloneDeep(yy[0])
          newSeries.data = data
          newSeries.isAggregation = true //聚合数据
          newSeries.displayName = styleSet.summaryLine == 'sum' ? `总计` : '平均值'
          newSeries.displayName = (contrastLabels[newSeries.contrastType] || '') + newSeries.displayName
          newSeries.measure = yy[0].measure
          newSeries.name = `${newSeries.displayName}-${newSeries.measure}`
          config.seriesdata.push(newSeries)
        })
      })
    }
    if (styleSet.enablePencentage) {
      var seriesdatas = _.groupBy(config.seriesdata, 'stack')
      Object.values(seriesdatas).forEach(series => {
        var datas = series.filter(x => !x.isAggregation).map(x => x.data)
        var zipped = _.zip(...datas)
        series.forEach(s => {
          s.data = s.data.filter(t => t != undefined)
          for (var i = 0; i < s.data.length; i++) {
            const filternum = zipped[i].filter(nm => typeof nm == 'number')
            var sum = _.sum(filternum)
            if (sum == 0) {
              s.data[i] = 0
            } else {
              s.data[i] = (s.data[i] * 100) / sum
            }
            s.data[i] = s.data[i].toFixed(2)
          }
        })
      })
    }
    config.xAxisdata = retentionProps.map(x => {
      return x.title
    })
    let chartoption = drowChart.drowLine(_this, config, propSetprops)
    option = {
      ...option,
      ...chartoption,
    }
  }

  function getRadar() {
    let config = {
      legend: [],
      seriesdata: [],
      indicator: [],
      setting: setting,
      styleSet: styleSet,
      propfmt: null,
      displayType: allprops[0].displayType,
    }
    const prp = propSetprops && propSetprops[0]
    config.propfmt = prp?.format ?? null
    config.legend = hasGroup ? firstGroupList : ['总体']
    measureColumns.forEach(x => {
      let max = 0
      let numArr = []
      copyRows.forEach(c => {
        chartprops.forEach(p => {
          if (p.title.includes(x.title)) {
            numArr.push(Math.abs(c[p.alias]))
          }
        })
      })
      numArr = pushNumArr(styleSet, numArr)
      max = Math.max.apply(null, numArr)
      let cator = {
        name: x.title,
        max: max * 1.2,
        displayType: x.displayType,
      }
      config.indicator.push(cator)
    })

    copyRows.forEach((x, idx) => {
      getSer(x, idx)
      aliasSuffix.forEach(t => {
        let contrastProp = chartprops.filter(c => {
          return c['alias'].includes(t)
        })
        if (contrastProp.length > 0) {
          getSer(x, idx, t)
        }
      })
    })
    function getSer(x, idx, t) {
      let oname = x.otherGroupname ? x.otherGroupname : firstGroupList[idx]
      let ser = {
        name: hasGroup ? (t ? oname + ' - ' + contrastLabels[t] : oname) : '总体',
        lineStyle: {
          // type: lineStyle,
        },
        value: [],
      }
      measureColumns.forEach(c => {
        let alias = t ? c.alias + t : c.alias
        ser.value.push(x[alias])
      })
      config.seriesdata.push(ser)
    }

    let chartoption = drowChart.drowRadar(_this, config)
    option = {
      ...option,
      ...chartoption,
    }
  }
  function getFunnel() {
    let config = {
      legend: [],
      seriesdata: [],
      setting: setting,
      styleSet: styleSet,
    }
    let steps = data.columns.filter(x => {
      return x.usage == 'Measure'
    })
    config.legend = steps.map(function(x) {
      return x.title
    })

    let ser = {
      type: 'funnel',
      data: [],
      top: 26,
      bottom: 26,
    }
    data.columns.forEach(x => {
      if (x.usage == 'Measure' && data.rows.length > 0) {
        let list = {
          name: x.title,
          value: data.rows[0][x.alias],
        }
        ser.data.push(list)
      }
    })

    config.seriesdata.push(ser)

    //配置属性
    let chartoption = drowChart.drowFunnel(_this, config)

    option = {
      ...option,
      ...chartoption,
    }
    let group = data.columns.find(x => {
      return x.usage == 'Group'
    })
    option.funnelTips = {
      name: group ? group.title : '总体',
    }
    option.columns = data.columns
    option.total = data.rows.map(x => {
      let rate = {
        ...x,
        title: group ? x.g0 : '全部',
        value: x.overallConversionRate,
      }
      return rate
    })
  }
  function getScatter() {
    let config = {
      seriesdata: [],
      setting: setting,
      styleSet: styleSet,
      xAxisname: '',
      yAxisname: '',
      max_w: '',
      x_max: '',
      y_max: '',
    }
    config.xAxisname = styleSet.xAxisTitle ? styleSet.xAxisTitle : measureColumns[0].title
    config.yAxisname = styleSet.yAxisTitle ? styleSet.yAxisTitle : measureColumns[1].title
    // config.yAxisname = styleSet.yAxisUnit ? config.yAxisname + '(' + styleSet.yAxisUnit + ')' : config.yAxisname
    let x_numArr = []
    let y_numArr = []
    copyRows.forEach(c => {
      // chartprops.forEach(p => {
      //   numArr.push(c[p.alias])
      // })
      x_numArr.push(c[measureColumns[0].alias])
      y_numArr.push(Math.abs(c[measureColumns[1].alias]))
    })
    y_numArr = pushNumArr(styleSet, y_numArr)
    config.x_max = Math.max.apply(null, x_numArr)
    config.y_max = Math.max.apply(null, y_numArr)
    const fmtmax = _this.$commonJs.processnumunit(config.y_max, setting, false, styleSet.yAxisformat)
    config.max_w = _this.$commonJs.getWordsWidth(fmtmax)
    copyRows.forEach(x => {
      if (measureColumns) {
        let ser = {
          type: 'scatter',
          data: [],
          label: {
            show: styleSet.enableLable,
            offset: [0, -10],
            color: '#444',
            formatter: function() {
              return x.group_key
            },
          },
        }
        ser.name = x.group_key
        ser.columns = measureColumns
        let scatArr = []
        measureColumns.forEach(c => {
          scatArr.push(x[c.alias])
        })
        ser.data.push(scatArr)
        config.seriesdata.push(ser)
      }
      aliasSuffix.forEach(t => {
        let contrastProp = chartprops.filter(c => {
          return c['alias'].includes(t)
        })
        if (contrastProp.length > 0) {
          let ser = {
            type: 'scatter',
            data: [],
            label: {
              show: styleSet.enableLable,
              offset: [0, -10],
              color: '#444',
              formatter: function() {
                return x.group_key
              },
            },
          }
          ser.name = x.group_key + '-' + contrastLabels[t]
          ser.columns = contrastProp
          ser.label.formatter = function() {
            return x.group_key + '-' + contrastLabels[t]
          }
          let scatArr = []
          contrastProp.forEach(c => {
            scatArr.push(x[c.alias])
          })
          ser.data.push(scatArr)
          config.seriesdata.push(ser)
        }
      })
    })
    if (config.seriesdata[0]) {
      config.seriesdata[0].markLine = {
        silent: false,
        data: [],
      }
    }
    var markLineDataItem = {
      label: {
        show: true,
        position: 'end',
        color: '#444',
        formatter: function(v) {
          return _this.$commonJs.formatnum(store.state.pageunit, v.value)
        },
      },
      lineStyle: {
        normal: {
          color: option.color[0],
          width: 1,
          type: 'dashed',
        },
      },
    }
    if (config.seriesdata[0] && styleSet.subline == 'fixed') {
      if (num_pattern.test(styleSet.xAxisValue)) {
        let item = _.cloneDeep(markLineDataItem)
        item.xAxis = styleSet.xAxisValue
        item.name = '固定值'
        config.seriesdata[0].markLine.data.push(item)
      }
      if (num_pattern.test(styleSet.yAxisValue)) {
        let item = _.cloneDeep(markLineDataItem)
        item.yAxis = styleSet.yAxisValue
        item.name = '固定值'
        config.seriesdata[0].markLine.data.push(item)
      }
    }
    if (config.seriesdata[0] && styleSet.subline == 'average') {
      var num = 0
      var name = ''
      var setMarkLine = (alias, aggregation) => {
        var values = copyRows.map(x => x[alias])
        if (aggregation == 'max') {
          num = _.max(values)
          name = '最大值'
        } else if (aggregation == 'min') {
          num = _.min(values)
          name = '最小值'
        } else if (aggregation == 'avg') {
          if (values.length > 0) {
            num = _.sum(values) / values.length
          }
          name = '平均值'
        } else {
          num = median(values)
          name = '中位数'
        }
      }
      setMarkLine(allprops[0].alias, styleSet.xAxisSublineAggregation)
      let item = _.cloneDeep(markLineDataItem)
      item.xAxis = num
      item.name = name
      config.seriesdata[0].markLine.data.push(item)

      setMarkLine(allprops[1].alias, styleSet.yAxisSublineAggregation)
      item = _.cloneDeep(markLineDataItem)
      item.yAxis = num
      item.name = name
      config.seriesdata[0].markLine.data.push(item)
      config.seriesdata[0].markLine.silent = true
    }
    let chartoption = drowChart.drowScatter(_this, config)
    option = {
      ...option,
      ...chartoption,
    }
  }

  function getGauge() {
    let config = {
      legend: [],
      seriesdata: [],
      setting: setting,
      styleSet: styleSet,
    }
    const prp = propSetprops && propSetprops[0]
    const fmt = prp?.format ?? null

    let count = copyRows[0][measureColumns[0].alias]
    //目标值
    let targetname = styleSet.targetname
    let gaugeTarget = styleSet.target
    let tagetvalue = ''
    tagetvalue = gaugeTarget ? ((count * 100) / gaugeTarget).toFixed(2) : count > 0 ? 100 : 0
    let ser = {
      title: {
        show: styleSet.tag,
        offsetCenter: [0, '20%'],
      },
      type: 'gauge',
      detail: {
        formatter: function(value) {
          const number = fmt ? _this.$commonJs.propformat(count, fmt) : count
          return targetname == 'percent' ? value + '%' : number
        },
      },
      data: [
        {
          value: tagetvalue,
          name: measureColumns[0].title,
        },
      ],
      axisLine: {
        lineStyle: {
          width: 24,
          color: [
            [tagetvalue / 100, option.color[0]],
            [1, '#f1f4fa'],
          ],
        },
      },
      axisLabel: {
        color: '#444',
      },
      axisTick: {
        show: false,
      },
      splitLine: {
        show: false,
      },
      pointer: {
        show: true,
        length: '50%',
        width: '4',
      },
    }
    config.seriesdata.push(ser)
    let pieser = {
      name: '小圆形',
      type: 'pie',
      emphasis: {
        scale: false,
      },
      legendHoverLink: false,
      tooltip: {
        show: false,
      },
      center: ['50%', '50%'],
      radius: ['8'],
      z: 20,
      label: {
        normal: {
          show: false,
          position: 'center',
        },
        emphasis: {
          show: false,
        },
      },
      labelLine: {
        normal: {
          show: false,
        },
      },
      animation: false,
      data: [
        {
          value: 0,
          name: '1',
          itemStyle: {
            normal: {
              color: 'red',
            },
          },
        },
        {
          value: 100,
          name: '2',
          itemStyle: {
            normal: {
              color: option.color[0],
            },
          },
        },
      ],
    }
    config.seriesdata.push(pieser)

    let chartoption = drowChart.drowGauge(_this, config)
    option = {
      ...option,
      ...chartoption,
    }
  }
  function getBubble() {
    let config = {
      seriesdata: [],
      setting: setting,
      styleSet: styleSet,
      xAxisname: '',
      yAxisname: '',
      max_w: '',
      // max: '',
      x_max: '',
      y_max: '',
    }

    config.xAxisname = styleSet.xAxisTitle ? styleSet.xAxisTitle : measureColumns[0].title
    config.yAxisname = styleSet.yAxisTitle ? styleSet.yAxisTitle : measureColumns[1].title
    // config.yAxisname = styleSet.yAxisUnit ? config.yAxisname + '(' + styleSet.yAxisUnit + ')' : config.yAxisname
    // let max = 0
    let x_numArr = []
    let y_numArr = []
    let maxSymbol = 0
    // 气泡大小 暂时去掉
    // if (styleSet.bubbleSize) {
    //   maxSymbol = styleSet.bubbleSize
    // }
    copyRows.forEach(c => {
      if (c[measureColumns[2].alias] > maxSymbol) maxSymbol = c[measureColumns[2].alias]
      x_numArr.push(c[measureColumns[0].alias])
      y_numArr.push(Math.abs(c[measureColumns[1].alias]))
    })

    y_numArr = pushNumArr(styleSet, y_numArr)
    config.x_max = Math.max.apply(null, x_numArr)
    config.y_max = Math.max.apply(null, y_numArr)
    const fmtmax = _this.$commonJs.processnumunit(config.y_max, setting, false, styleSet.yAxisformat)
    config.max_w = _this.$commonJs.getWordsWidth(fmtmax)

    copyRows.forEach(x => {
      getSer(x)
      aliasSuffix.forEach(t => {
        if (chartprops.some(c => c['alias'].includes(t))) {
          getSer(x, t)
        }
      })
    })
    function getSer(x, g) {
      let ser = {
        name: x.group_key,
        type: 'scatter',
        symbolSize: function(v) {
          let ret = (v[2] * 50) / maxSymbol > 8 ? (v[2] * 50) / maxSymbol : 8
          return ret > 50 ? 50 : ret
        },
        data: [],
        label: {
          show: styleSet.enableLable,
          offset: [0, -10],
          color: '#444',
          formatter: function(v) {
            return x.group_key
          },
        },
        columns: measureColumns,
      }
      let ser_data = []
      measureColumns.forEach(c => {
        let alias = g ? c.alias + g : c.alias
        ser_data.push(x[alias])
      })
      ser_data.push(x.group_key)
      ser.data.push(ser_data)
      config.seriesdata.push(ser)
      aliasSuffix.forEach(t => {
        let contrastProp = chartprops.filter(c => {
          return c['alias'].includes(t)
        })
        if (contrastProp.length > 0) {
          let ser = {
            name: x.group_key + '-' + contrastLabels[t],
            type: 'scatter',
            symbolSize: function(v) {
              let ret = (v[2] * 50) / maxSymbol > 8 ? (v[2] * 50) / maxSymbol : 8
              return ret > 50 ? 50 : ret
            },
            data: [],
            label: {
              show: styleSet.enableLable,
              offset: [0, -10],
              color: '#444',
              formatter: function() {
                return x.group_key + '-' + contrastLabels[t]
              },
            },
            columns: contrastProp,
          }
          let ser_data = []
          contrastProp.forEach(c => {
            ser_data.push(x[c.alias])
          })
          ser_data.push(x.group_key)
          ser.data.push(ser_data)
          config.seriesdata.push(ser)
        }
      })
    }
    if (config.seriesdata[0]) {
      config.seriesdata[0].markLine = {
        silent: false,
        data: [],
      }
    }
    var markLineDataItem = {
      label: {
        show: true,
        position: 'end',
        color: '#444',
        formatter: function(v) {
          return _this.$commonJs.formatnum(store.state.pageunit, v.value)
        },
      },
      lineStyle: {
        normal: {
          color: option.color[0],
          width: 1,
          type: 'dashed',
        },
      },
    }
    if (config.seriesdata[0] && styleSet.subline == 'fixed') {
      if (num_pattern.test(styleSet.xAxisValue)) {
        let item = _.cloneDeep(markLineDataItem)
        item.xAxis = styleSet.xAxisValue
        item.name = '固定值'
        config.seriesdata[0].markLine.data.push(item)
      }
      if (num_pattern.test(styleSet.yAxisValue)) {
        let item = _.cloneDeep(markLineDataItem)
        item.yAxis = styleSet.yAxisValue
        item.name = '固定值'
        config.seriesdata[0].markLine.data.push(item)
      }
    }
    if (config.seriesdata[0] && styleSet.subline == 'average') {
      var num = 0
      var name = ''
      var setMarkLine = (alias, aggregation) => {
        var values = copyRows.map(x => x[alias])
        if (aggregation == 'max') {
          num = _.max(values)
          name = '最大值'
        } else if (aggregation == 'min') {
          num = _.min(values)
          name = '最小值'
        } else if (aggregation == 'avg') {
          if (values.length > 0) {
            num = _.sum(values) / values.length
          }
          name = '平均值'
        } else {
          num = median(values)
          name = '中位数'
        }
      }
      setMarkLine(allprops[0].alias, styleSet.xAxisSublineAggregation)
      let item = _.cloneDeep(markLineDataItem)
      item.xAxis = num
      item.name = name
      config.seriesdata[0].markLine.data.push(item)

      setMarkLine(allprops[1].alias, styleSet.yAxisSublineAggregation)
      item = _.cloneDeep(markLineDataItem)
      item.yAxis = num
      item.name = name
      config.seriesdata[0].markLine.data.push(item)
      config.seriesdata[0].markLine.silent = true
    }
    let chartoption = drowChart.drowScatter(_this, config)
    option = {
      ...option,
      ...chartoption,
    }
  }
  function getRelation() {
    let config = {
      datas: [],
      links: [],
      relacolors: [],
      setting: setting,
      styleSet: styleSet,
    }
    //拿到所有的分组名
    const g0s = copyRows.map(x => {
      return x['g0']
    })
    const g1s = copyRows.map(x => {
      return x['g1']
    })

    const allNames = [...new Set([...g0s, ...g1s])]
    config.relacolors = comm.getArryColors(option.color, allNames.length)
    //新的数组
    let incidNewRows = []
    //根据分组名得到一个字典
    let dictionDic = {}
    const incidNumberArr = styleSet.incidNumber.split('_')
    allNames.forEach(name => {
      const list = copyRows.filter(x => {
        return x['g0'] == name
      })
      incidNewRows = incidNewRows.concat(list.splice(0, incidNumberArr[1]))
    })
    allNames.forEach(name => {
      const list = incidNewRows.filter(x => {
        return x['g0'] == name
      })
      dictionDic[name] = list
    })
    //最大值
    let maxValue = 0
    let newlist = []
    let addList = []
    incidNewRows.forEach(x => {
      maxValue = x['c0'] + x['c1'] > maxValue ? x['c0'] + x['c1'] : maxValue
      let groups = newlist.map(n => {
        return n.source + '-' + n.target
      })
      let gs = x['g0'] + '-' + x['g1']
      if (!groups.includes(gs)) {
        let list = {
          source: x['g0'],
          target: x['g1'],
          value: x['c0'],
        }
        //排除有重复的
        if (addList.includes(list.source + '-' + list.target) || addList.includes(list.target + '-' + list.source)) {
        } else {
          addList.push(list.source + '-' + list.target)
          newlist.push(list)
        }
      }
    })
    config.links = newlist

    config.datas = allNames.map((x, idx) => {
      const currow = incidNewRows.find(r => {
        return r['g0'] == x
      })
      let size = currow ? ((currow['c0'] + currow['c1']) / maxValue) * 80 : 10
      size = size > 10 ? size : 10
      return {
        name: x,
        id: x,
        itemStyle: {
          color: config.relacolors[idx].color,
          opacity: config.relacolors[idx].opacity,
        },
        label: {
          color: config.relacolors[idx].color,
        },
        symbolSize: size,
        lists: dictionDic[x],
      }
    })

    let chartoption = drowChart.drowRelation(_this, config)
    option = {
      ...option,
      ...chartoption,
    }
  }
  function getSankey() {
    let config = {
      datas: [],
      links: [],
      direction: '',
      dictionary: {},
      setting: setting,
      styleSet: styleSet,
    }
    let pathcomp = searchParam.components.find(x => {
      return x.type == 'Path'
    })
    let direction = pathcomp.initial.direction
    config.direction = direction
    let filterdata = copyRows.filter(el => {
      return el.path.indexOf('-->') > 0
    })
    let newSet = new Set()
    let newList = []
    filterdata.forEach(el => {
      newList.push({ name: getTail(el, 0, 'l'), label: { position: 'right' } })
      newList.push({ name: getTail(el, 1, 'r'), label: { position: 'left' } })
    })
    newList.forEach(el => {
      let jsonel = el.name
      let setLen = [...newSet].length
      newSet.add(jsonel)
      if ([...newSet].length > setLen) {
        config.datas.push(el)
      }
    })

    config.links = copyRows
      .filter(el => {
        let isPath = el.path.includes('-->')
        if (config.direction == 'both') {
          let hide = el.path_raw.split('-->')[0] == el.path_raw.split('-->')[1]
          return isPath && !hide
        } else {
          return isPath
        }
      })
      .map(el => {
        return {
          source: getTail(el, 0, 'l'),
          target: getTail(el, 1, 'r'),
          value: el.count,
        }
      })

    //去掉多余 datas
    let linksSet = new Set()
    config.links.forEach(x => {
      linksSet.add(x.source)
      linksSet.add(x.target)
    })
    const lisksNames = [...linksSet]
    config.datas = config.datas.filter(x => {
      return lisksNames.includes(x.name)
    })

    function getTail(el, i, position) {
      let name = el.path.split('-->')[i]
      const name_raw = el.path_raw.split('<:>')[i]
      const leftTail = ' '
      const rightTail = '  '
      const middleTail = ''
      if (config.direction == 'both' && name_raw.indexOf('[*]') > 0) {
        //双向时标记的为中间节点
        name = name + middleTail
      } else {
        name = name + (position == 'l' ? leftTail : rightTail)
      }
      return name
    }

    config.links.forEach(x => {
      if (!config.dictionary[x.source]) config.dictionary[x.source] = { allnums: 0, list: [] }
      config.dictionary[x.source].allnums += x.value
      config.dictionary[x.source].list.push(x)
    })

    let chartoption = drowChart.drowSankey(_this, config)
    option = {
      ...option,
      ...chartoption,
    }
  }
  function getMap() {
    option = {
      type: type,
    }
  }
  function gettable_more() {
    option.activeTabName = 'tab0'
    option.data = gettabledata()
  }
  function gettable_hotmap() {
    option.data = data
  }

  function getTable() {
    if (opts) {
      option = tbdata
      option.opts = opts
      option.field = {}
      option.thead.forEach(x => {
        option.field[x.label] = x.prop
      })
    }
  }

  function getWordCloud() {
    let config = {
      datas: [],
      propfmt: null,
      setting: setting,
      styleSet: styleSet,
    }
    const prp = propSetprops && propSetprops[0]
    config.propfmt = prp?.format ?? null
    let cloudColors = comm.getArryColors(option.color, copyRows.length)
    copyRows = copyRows.sort((a, b) => {
      return b[allprops[0].alias] - a[allprops[0].alias]
    })
    config.datas = copyRows.map((x, i) => {
      return {
        name: x[groups[0].alias],
        value: x[allprops[0].alias],
        textStyle: {
          color: cloudColors[i].color,
          opacity: cloudColors[i].opacity,
        },
      }
    })

    let chartoption = drowChart.drowWordCloud(_this, config)
    option = {
      ...option,
      ...chartoption,
    }
  }
  function getTreemap() {
    let config = {
      datas: [],
      setting: setting,
      styleSet: styleSet,
      colors: option.color,
      propfmt: null,
      displayType: allprops[0].displayType,
    }
    const prp = propSetprops && propSetprops[0]
    config.propfmt = prp?.format ?? null
    let cloudColors = comm.getArryColors(option.color, copyRows.length)
    let allNums = 0
    copyRows.forEach(x => {
      allNums += x[allprops[0].alias]
    })
    const children = copyRows.map((x, i) => {
      return {
        name: x[groups[0].alias],
        value: x[allprops[0].alias],
        itemStyle: {
          color: cloudColors[i].color,
          colorAlpha: cloudColors[i].opacity,
        },
        percent: ((x[allprops[0].alias] * 100) / allNums).toFixed(2),
      }
    })

    config.datas = [
      {
        name: groups[0].title,
        children: children,
      },
    ]

    let chartoption = drowChart.drowTreemap(_this, config)
    option = {
      ...option,
      ...chartoption,
    }
  }

  function getMap3d() {
    let config = {
      datas: '',
      max: 0,
      charttype: 'map3d',
    }
    // config.datas = d.data
    // config.datas = data
    option = {
      ...option,
      ...config,
    }
  }

  //获取表格数据
  function gettabledata() {
    let tabledata = []
    let first = {
      tabname: '总览',
      tableHead: data.columns,
      opt: data.rows,
    }
    tabledata.push(first)

    data.funnels.forEach(x => {
      let list = {
        tabname: x.step,
        tableHead: x.columns,
        opt: x.rows,
      }
      tabledata.push(list)
    })
    return tabledata
  }

  //获取不同事件
  function getMeasureCode(e) {
    var column = measureColumns.find(p => e.alias.includes(p.alias))
    return column ? column.alias : ''
  }

  function getMeasureName(e) {
    var match = measureColumns.find(p => e.alias.includes(p.alias))
    return match ? match.title : ''
  }

  function getMeasureTail(e) {
    let tail = ''
    if (e.alias.includes('_contrast')) {
      tail = ' - 对比值'
    }
    if (e.alias.includes('_last')) {
      tail = ' - 同比值'
    }
    if (e.alias.includes('_circle')) {
      tail = ' - 环比值'
    }
    if (e.alias.endsWith('History')) {
      tail += ' - 累计值'
    }
    return tail
  }

  function getoffset(i, arr) {
    if (i > 1) {
      const new_max = addset(i - 2, arr, arr[i - 2])
      return new_max
    } else {
      return 0
    }
    function addset(idx, arr, max) {
      if (idx % 2 == 0) {
        if (idx == 0) {
          return max + 15
        } else {
          max += arr[idx - 2] + 15
          return addset(idx - 2, arr, max)
        }
      } else {
        if (idx == 1) {
          return max + 15
        } else {
          max += arr[idx - 2] + 15
          return addset(idx - 2, arr, max)
        }
      }
    }
  }

  //颜色
  function getcolor() {
    let mainColor = _this.basicInfo.project.mainColor
    let chartMainColor = parseInt(themeSet.chartMainColor)
    let curColor = ''
    if (chartMainColor == 0) {
      curColor = allColor['color' + mainColor]
    } else {
      curColor = allColor['color' + (chartMainColor - 1)]
    }
    option.color = curColor[themeSet.categoryColor]
  }

  function getLineStyle(e) {
    if (e.alias.includes('Rate')) {
      return 'solid'
    }
    if (e.alias.includes('_contrast')) {
      return 'dotted'
    }
    if (e.alias.includes('_last')) {
      return 'dotted'
    }
    if (e.alias.includes('_circle')) {
      return 'dashad'
    }
  }

  //Y轴范围
  function pushNumArr(styleSet, numArr) {
    const areaYAxis = styleSet.areaYAxis
    if (styleSet.showYAxis && areaYAxis) {
      if (areaYAxis[0]) numArr.push(Math.abs(areaYAxis[0]))
      if (areaYAxis[1]) numArr.push(Math.abs(areaYAxis[1]))
    }
    return numArr
  }
  function contrastMax(styleSet, maxNum) {
    const areaYAxis = styleSet.areaYAxis
    if (styleSet.showYAxis && (areaYAxis[0] || areaYAxis[1])) {
      const maxarea = Math.abs(areaYAxis[1]) > Math.abs(areaYAxis[0]) ? Math.abs(areaYAxis[1]) : Math.abs(areaYAxis[0])
      maxNum = maxNum > maxarea ? maxNum : maxarea
    }
    return maxNum
  }

  function getDateWeek(datestr) {
    const weeks = ['周一', '周二', '周三', '周四', '周五', '周六', '周日']
    let index = _this.moment(datestr).weekday()
    return weeks[index]
  }

  function getCityWeatherData() {
    let arr = []
    let weatherData = store.state.weathers.data
    if (weatherData.length == 0) {
      return arr
    }
    let firstGroup = data.columns.find(x => x.usage == 'Group')
    let dates = data.rows.map(x => x[firstGroup.alias])
    dates.forEach(date => {
      let matched = weatherData.find(x => x[0] == date)
      if (matched) {
        arr.push([matched[0], 0, matched[1], matched[2], matched[3], matched[4]])
      }
    })
    return arr
  }

  let prePointx = 0
  function renderWeather(param, api) {
    let point = api.coord([api.value(0), 0])
    let color = '#444'
    let badWeathers = ['多云', '晴', '阴', '雾']
    if (!badWeathers.includes(api.value(2))) {
      color = 'red'
    }
    prePointx = prePointx > point[0] ? 0 : prePointx
    if (prePointx > 0) {
      if (point[0] - prePointx < 70) {
        return null
      }
    }
    prePointx = point[0]
    return {
      type: 'group',
      children: [
        {
          type: 'image',
          style: {
            image: require(`@/assets/images/weather/${api.value(2)}.svg`),
            x: -18 / 2,
            y: -18 / 2,
            width: 18,
            height: 18,
          },
          position: [point[0], 47],
        },
        {
          type: 'text',
          style: {
            text: api.value(3) + '-' + api.value(4),
            textFont: api.font({
              fontSize: 12,
            }),
            fill: color,
            align: 'center',
            textVerticalAlign: 'bottom',
          },
          position: [point[0], 35],
        },
      ],
    }
  }

  if (styleSet.enableWeather) {
    let weatherData = getCityWeatherData()
    if (weatherData.length > 0) {
      let weatherSeries = {
        type: 'custom',
        renderItem: renderWeather,
        data: weatherData,
        tooltip: {
          trigger: 'item',
          formatter: function(param) {
            return (
              '&nbsp' +
              param.value[0] +
              '&nbsp' +
              param.value[2] +
              '&nbsp<br>&nbsp' +
              param.value[3] +
              ' - ' +
              param.value[4] +
              '&nbsp<br>&nbsp' +
              param.value[5] +
              ' &nbsp'
            )
          },
        },
      }
      option.series.push(weatherSeries)
      option.grid.top = option.grid.top + 40
    }
  }
  if (styleSet.enableDateExtend && styleSet.enableDateExtend != 'none') {
    let xAxis = option.xAxis instanceof Array ? option.xAxis[0] : option.xAxis
    let formatter = xAxis.axisLabel.formatter || (v => v)
    let color = xAxis.axisLabel.color
    xAxis.axisLabel.lineHeight = 18
    if (['statutory', 'custom'].includes(styleSet.enableDateExtend)) {
      let dateFestivalDescs = styleSet.enableDateExtend == 'statutory' ? store.state.festivals.statutory : store.state.festivals.custom
      if (dateFestivalDescs && Object.keys(dateFestivalDescs).length > 0) {
        xAxis.axisLabel.formatter = v => formatter(v) + '\n' + (dateFestivalDescs[v] || '')
        xAxis.axisLabel.color = v => (dateFestivalDescs[v] ? 'red' : color)
      }
    } else if (styleSet.enableDateExtend == 'week') {
      xAxis.axisLabel.formatter = v => formatter(v) + '\n' + (getDateWeek(v) || '')
      xAxis.axisLabel.color = v => ([5, 6].includes(_this.moment(v).weekday()) ? 'red' : color)
    }
  }
  function numUnit(num) {
    const propItem = propSetprops && propSetprops[0]
    const fmt = propItem?.format ?? null
    let denominator = 1
    if (styleSet.numberunit == 'tenthousand') {
      option.numberunit = '万'
      denominator = 10000
    } else if (styleSet.numberunit == 'million') {
      option.numberunit = '百万'
      denominator = 1000000
    } else if (styleSet.numberunit == 'billion') {
      option.numberunit = '亿'
      denominator = 100000000
    } else if (styleSet.numberunit == 'thousand') {
      option.numberunit = 'K'
      denominator = 1000
    } else if (styleSet.numberunit == 'trillion') {
      option.numberunit = 'M'
      denominator = 1000000
    } else {
      option.numberunit = ''
    }
    const fmtendnum = parseFloat(num / denominator)
    const endnum = parseFloat((num / denominator).toFixed(2))
    return fmt ? _this.$commonJs.propformat(fmtendnum, fmt) : endnum
  }

  return option
}
