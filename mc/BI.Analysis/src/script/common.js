import pinyin from 'chinese-to-pinyin'
import store from '@/store'
import numeral from 'numeral'
import { getMenuV3Load } from '@/api/bi'

let num_pattern = /^(-?\d+)(\.\d+)?$/
let commonJs = {
  //图表数值处理 样式配置 计数单位优先级最高，其次全局计数单位配置
  processnumunit: (num, setting, displayType, propfmt) => {
    const styleSet = setting.styleSet
    const propSetprops = setting?.propSet?.props ?? []
    if (styleSet.numberunit && styleSet.numberunit !== 'none') {
      const numberunit = styleSet.numberunit
      const propItem = propSetprops && propSetprops[0]
      const fmt = propItem?.format ?? null
      return numUnit(numberunit, fmt, num)
    } else {
      return commonJs.propnumformat(store.state.pageunit, num, styleSet.enablePencentage, displayType, propfmt)
    }
  },
  //图表指标数字格式化
  formatnum: (pageunit, num, pencentage = false, displayType) => {
    if (pencentage) {
      return num + '%'
    } else if (pageunit == 'chinese') {
      // pageunit chinese 为 万亿单位  international 为K M单位 none为原数据
      if (typeof num == 'number') {
        if (Math.abs(num) < 10000) {
          num = Number.parseFloat(num)
          return commonJs.formatDisplay2(num, displayType)
        } else if (Math.abs(num) >= 100000000) {
          return parseFloat((num / 100000000).toFixed(1)) + '亿'
        } else if (Math.abs(num) >= 10000) {
          return parseFloat((num / 10000).toFixed(1)) + '万'
        }
      } else {
        return num
      }
    } else if (pageunit == 'international') {
      if (typeof num == 'number') {
        if (Math.abs(num) < 1000) {
          num = Number.parseFloat(num)
          return commonJs.formatDisplay2(num, displayType)
        } else if (Math.abs(num) >= 1000000) {
          return parseFloat((num / 1000000).toFixed(1)) + 'M'
        } else if (Math.abs(num) >= 1000) {
          return parseFloat((num / 1000).toFixed(1)) + 'K'
        }
      } else {
        return num
      }
    } else {
      if (typeof num == 'number') {
        return commonJs.formatDisplay2(num, displayType)
      } else {
        return num
      }
    }
  },
  //指标值 格式化
  propnumformat: (pageunit, num, pencentage = false, displayType, fmt) => {
    const isfmt = fmt && (fmt.digit || fmt.thousands || fmt.percent)
    if (pageunit == 'chinese') {
      // pageunit chinese 为 万亿单位  international 为K M单位 none为原数据
      if (typeof num == 'number') {
        if (Math.abs(num) < 10000) {
          num = Number.parseFloat(num)
          return commonJs.formatDisplay2(num, displayType, fmt)
        } else if (Math.abs(num) >= 100000000) {
          const fmtendnum = parseFloat(num / 100000000)
          const endnum = parseFloat((num / 100000000).toFixed(0))
          return isfmt ? commonJs.propformat(fmtendnum, fmt) + '亿' : endnum + '亿'
        } else if (Math.abs(num) >= 10000) {
          const fmtendnum = parseFloat(num / 10000)
          const endnum = parseFloat((num / 10000).toFixed(0))
          return isfmt ? commonJs.propformat(fmtendnum, fmt) + '万' : endnum + '万'
        }
      } else {
        return num
      }
    } else if (pageunit == 'international') {
      if (typeof num == 'number') {
        if (Math.abs(num) < 1000) {
          num = Number.parseFloat(num)
          return commonJs.formatDisplay2(num, displayType, fmt)
        } else if (Math.abs(num) >= 1000000) {
          const fmtendnum = parseFloat(num / 1000000)
          const endnum = parseFloat((num / 1000000).toFixed(0))
          return isfmt ? commonJs.propformat(fmtendnum, fmt) + 'M' : endnum + 'M'
        } else if (Math.abs(num) >= 1000) {
          const fmtendnum = parseFloat(num / 1000)
          const endnum = parseFloat((num / 1000).toFixed(0))
          return isfmt ? commonJs.propformat(fmtendnum, fmt) + 'K' : endnum + 'K'
        }
      } else {
        return num
      }
    } else {
      if (typeof num == 'number') {
        return commonJs.formatDisplay2(num, displayType, fmt)
      } else {
        return num
      }
    }
  },
  // v3 新版指标值格式化
  propnumformatv3: (numberunit, formatobj, num, type, setting) => {
    const styleSet = setting && setting.styleSet
    //  如果开启占比 且值包含'%)'
    if (num && num != 0 && typeof num != 'number' && num.includes('%)') && num.includes('.') && styleSet && styleSet.enableOccupation) {
      // 提取数字部分，包括负号
      let numberMatch = num.match(/-?\d+\.?\d*/)
      let number = numberMatch ? parseFloat(numberMatch[0]) : null
      // 提取百分比部分，包括负号
      let percentageMatch = num.match(/-?\d+\.\d+%|-?\d+%|-\.\d+%/)
      let percentagePart = percentageMatch ? percentageMatch[0] : null
      if (number !== null && percentagePart) {
        const occnum = numUnit(numberunit, formatobj, number, type)
        return occnum + `(${percentagePart})`
      }
    } else {
      if (typeof num != 'number') return num
      return numUnit(numberunit, formatobj, num, type)
    }
  },
  //图表坐标轴 样式配置 计数单位优先级最高，其次全局计数单位配置
  processAxisunit: (max, num, setting, pencentage = false) => {
    const styleSet = setting.styleSet
    const fmt = styleSet.yAxisformat
    if (typeof num !== 'number') return num
    if (styleSet.yAxisNumUnit && styleSet.yAxisNumUnit != 'none' && !pencentage) {
      return AxisUnit(styleSet, num, fmt)
    } else {
      return commonJs.formatAxis(store.state.pageunit, max, num, pencentage, fmt)
    }
  },
  //坐标轴数字格式化
  formatAxis: (pageunit, max, num, pencentage = false, fmt) => {
    const isfmt = fmt && (fmt.digit || fmt.thousands || fmt.percent)
    // pageunit chinese 为 万亿单位  international 为K M单位 none为原数据
    if (pencentage) {
      return num + '%'
    } else if (pageunit == 'chinese') {
      if (typeof num == 'number') {
        if (Math.abs(max) < 10000) {
          return isfmt ? commonJs.propformat(num, fmt) : num.toFixed(1)
        } else if (Math.abs(max) >= 100000000) {
          const fmtendnum = parseFloat(num / 100000000)
          const endnum = parseFloat((num / 100000000).toFixed(1))
          return isfmt ? commonJs.propformat(fmtendnum, fmt) + '亿' : endnum + '亿'
        } else if (Math.abs(max) >= 10000) {
          const fmtendnum = parseFloat(num / 10000)
          const endnum = parseFloat((num / 10000).toFixed(1))
          return isfmt ? commonJs.propformat(fmtendnum, fmt) + '万' : endnum + '万'
        }
      } else {
        return num
      }
    } else if (pageunit == 'international') {
      if (typeof num == 'number') {
        if (Math.abs(max) < 1000) {
          return isfmt ? commonJs.propformat(num, fmt) : num.toFixed(1)
        } else if (Math.abs(max) >= 1000000) {
          const fmtendnum = parseFloat(num / 1000000)
          const endnum = parseFloat((num / 1000000).toFixed(1))
          return isfmt ? commonJs.propformat(fmtendnum, fmt) + 'M' : endnum + 'M'
        } else if (Math.abs(max) >= 1000) {
          const fmtendnum = parseFloat(num / 1000)
          const endnum = parseFloat((num / 1000).toFixed(1))
          return isfmt ? commonJs.propformat(fmtendnum, fmt) + 'K' : endnum + 'K'
        }
      } else {
        return num
      }
    } else {
      if (typeof num == 'number') {
        return isfmt ? commonJs.propformat(num, fmt) : num.toFixed(1)
      } else {
        return num
      }
    }
  },
  //获取文字宽度
  getWordsWidth: v => {
    if (typeof v == 'number') {
      v = v.toFixed(1)
    }
    if (!String(v).includes('.')) {
      v += 'aa'
    } else {
      v += 'a'
    }
    const w = String(v).replace(/[-._]/g, 'a')
    return w.replace(/[\u0391-\uFFE5]/g, 'aa').length * 6.6 + 10
  },
  getWordsWidth2: v => {
    const w = String(v).replace(/[-._]/g, 'a')
    return w.replace(/[\u0391-\uFFE5]/g, 'aa').length * 6.6 + 15
  },
  //charts 图表悬浮框
  getTooltip: (param, data, pencentage = false, isenableStack = false, fmt, propSetprops = [], setting) => {
    let myparam = []
    param.forEach((x, i) => {
      let item = data[x.seriesIndex]
      let last_item = x.seriesIndex > 0 && isenableStack ? data[x.seriesIndex - 1] : null
      if (item) {
        x.code = item.code
        x.measure = item.measure
        x.displayName = item.name
        x.displayType = item.displayType
        x.yAxisIndex = item.yAxisIndex
        x.lastval = last_item ? last_item.data : null
        const prp = propSetprops.find(p => p.alias === item.alias || item.alias.includes(p.alias + '_'))
        x.fmt = prp?.format ?? null
        myparam.push(x)
      }
    })
    let cA = [
      ...new Set(
        myparam.map(x => {
          return x.code
        })
      ),
    ]
    let codeGroups = []
    cA.map((tag, i) => {
      let list = myparam.filter(x => {
        return x['code'] == tag
      })
      codeGroups[i] = list
      codeGroups[i]['key'] = tag
    })
    let htmls = []
    codeGroups.forEach((g, gidx) => {
      let html = ''
      if (gidx == 0) {
        let groupTitle = g[0].name
        html = groupTitle ? "<h3 style='font-weight:normal;padding:4px 5px;'>" + groupTitle + '</h3>' : ''
      }
      if (g[0].measure != g[0].displayName) {
        let titleHtml = g[0].measure
        html = titleHtml ? html + "<h3 style='font-weight:normal;padding:4px 5px;'>" + titleHtml + '</h3>' : html
      }
      g.forEach(n => {
        const displayType = n.displayType
        let value = n.value
        //线图堆积时
        if (value != '-' && n.lastval) {
          value = n.lastval[n.dataIndex] === '-' ? value : value - n.lastval[n.dataIndex]
        }
        let span = "<span style='width:6px;height:6px;border-radius:4px;margin:8px 5px 0;float:left;background:" + n.color + ";'></span>"
        let val = pencentage && n.yAxisIndex == 1 ? (value == '-' ? value : `${value}%`) : commonJs.processnumunit(value, setting, displayType, n.fmt)
        html += "<div style='padding:2px 0 3px;text-align:left;'>" + span + n.displayName + ' : ' + val + '&nbsp&nbsp' + '</div>'
      })
      htmls.push(html)
    })
    let tooltipHtml = "<div style='max-height:300px;overflow-y:auto;padding:5px;border-radius:4px;'>" + htmls.join('') + '</div>'
    return tooltipHtml
  },

  // 图表高度计算
  initChartHeight: (_this, searchref) => {
    let chartHeight = ''
    let windowHeight = document.documentElement.clientHeight
    // let searchHeight = _this.$refs[searchref].offsetHeight
    // let h = windowHeight - searchHeight - 170
    let h = windowHeight - 130

    if (h < 600) {
      h = 600
    }
    //else if (h > 1000) {
    //   h = 1000
    // }
    chartHeight = h + 'px'
    return chartHeight
  },

  // 图表高度计算
  initChartHeightv3: (_this, searchref) => {
    let chartHeight = ''
    let windowHeight = document.documentElement.clientHeight
    let h = windowHeight - 140
    if (h < 500) {
      h = 500
    }
    chartHeight = h + 'px'
    return chartHeight
  },

  //参数转Base64
  setUrl: p => {
    return btoa(unescape(encodeURIComponent(JSON.stringify(p))))
  },
  //Base64转参数
  getUrl: url => {
    url = url.substring(1, url.length)
    try {
      return JSON.parse(decodeURIComponent(escape(atob(url))))
    } catch (error) {
      return null
    }
  },
  //设置路由参数 //_this 作用域 merge 依赖方法 param 查询参数 setting 设置参数, content 书签备注
  setQue: (_this, urlquery) => {
    urlquery['randomcode'] = Math.random()
    let que = commonJs.setUrl(urlquery)
    let path = _this.$route.path

    _this.$router.replace({
      path: path + '#' + que,
      query: _this.$route.query,
    })
  },

  //加工图表类型
  initChartTypes: (_this, set, resdata, chartTypes, chartOption, list, analysisCategory, curTempUsage) => {
    const columns = resdata.columns.filter(x => !x.isHidden)
    let eventLen = columns.filter(x => {
      return x.usage == 'Measure' || x.usage == 'Step'
    })
    let groupLen = columns.filter(x => {
      return x.usage == 'Group'
    })
    let filterLen = []
    if (chartOption.chartSetting.analysisVersion == '3.0') {
      const filters = chartOption.searchParam.filter && chartOption.searchParam.filter.filters
      if (filters) {
        filters.forEach(x => {
          filterLen = filterLen.concat(x.conditions)
        })
      } else {
        const conditions = chartOption.searchParam.filter && chartOption.searchParam.filter.conditions
        filterLen = conditions || []
      }
    } else {
      filterLen = (chartOption.searchParam.filter && chartOption.searchParam.filter.conditions) || []
    }

    let lens = {
      eventLen: eventLen.length,
      groupLen: groupLen.length,
    }
    let groupCodes = groupLen.map(x => {
      return x.code
    })
    let filterCodes = filterLen.map(x => {
      return x.code
    })
    //事件this.searchparam.events  分组 this.searchparam.groups
    chartTypes.map(x => {
      x.disabled = isTypeDisabled(x, lens, groupCodes, filterCodes, chartOption, analysisCategory, curTempUsage)
      // 如果是 map3d 商场不能为空
      if (x.type === 'map3d') {
        x.disabled = _this.projectMalls.length > 0 ? x.disabled : false
      }
      //如果条件和图形不匹配 转换到表格显示
      if (x.type == set.type) {
        if (!x.disabled) {
          let setting = JSON.parse(JSON.stringify(list['table']))
          const oldsetting = chartOption.chartSetting
          setting.analysisVersion = oldsetting.analysisVersion
          if (oldsetting && oldsetting.analysisVersion == '3.0' && oldsetting.propGroupSet) {
            setting.propGroupSet = oldsetting.propGroupSet
            if (!setting.nameCN && oldsetting.nameCN) {
              setting.nameCN = oldsetting.nameCN
            }
          }
          _this.$set(chartOption, 'chartSetting', setting)
          commonJs.initFilter(_this, chartOption)
        }
      }
      return x
    })
  },
  //加工表格设置
  initSetTypes: (columns, paging, contrastType, showAppear, analysisType, chartType) => {
    columns = columns.filter(x => !x.isHidden)
    let eventLen = columns.filter(x => x.usage == 'Measure').length
    let groupLen = columns.filter(x => x.usage == 'Group').length
    let firstGroup = columns.find(x => x.usage == 'Group')
    let lens = {
      eventLen: eventLen,
      groupLen: groupLen,
    }
    showAppear.forEach(el => {
      el.enabled = true
      if (el.rule) {
        el.enabled = isSetTypeEnabled(paging, el.rule, lens, contrastType, firstGroup, analysisType, chartType)
      }
      if (el.enabled) {
        el.list.forEach(x => {
          x.enabled = !x.rule || isSetTypeEnabled(paging, x.rule, lens, contrastType, firstGroup, analysisType, chartType)
          if (x.radios) {
            x.radios.forEach(r => {
              r.disabled = r.rule ? !isSetTypeEnabled(paging, r.rule, lens, contrastType, firstGroup, analysisType, chartType) : false
            })
          }
          return x
        })
        if (el.list.every(x => !x.enabled)) el.enabled = false
      } else {
        el.list.forEach(x => (x.enabled = false))
      }
    })
  },

  //加工过滤
  initFilter: (_this, chartOption) => {
    // 如果没有 filterSet 得到初始 filterSet，
    const hash = _this.$route.hash
    const que = _this.$commonJs.getUrl(hash)
    let isqueChange = true
    const searchParam = JSON.stringify(chartOption.searchParam)
    if (que) {
      const queParam = que.search ? JSON.stringify(que.search) : JSON.stringify(que.parameter)
      isqueChange = queParam == searchParam
    }
    let set = chartOption.chartSetting
    let columns = JSON.parse(JSON.stringify(chartOption.searchRes.columns))
    let rows = chartOption.searchRes.rows

    let newFilterSet = {
      columns: [],
      codes: null,
      hideUnknown: set.filterSet ? set.filterSet.hideUnknown : false,
      filterValue: set.filterSet ? set.filterSet.filterValue : false,
    }

    //过滤的指标名和start，end 根据对比查询条件的事件指标是否修改 来显示当前值还是默认值
    //模板分析的 分布和留存不需要 columns
    // 高级分析只取 结果里面的名称
    const isAdvance = _this.$route.path.includes('advance')
    const templateusage = chartOption.searchParam.usage
    const contrastType = chartOption.searchParam.contrastType
    if (!['Scatter', 'Retention'].includes(templateusage)) {
      columns.forEach(x => {
        let fsetcol =
          set.filterSet &&
          set.filterSet.columns.find(s => {
            return s.fullAlias == x.fullAlias
          })
        let list = fsetcol ? fsetcol : {}
        if (x.usage == 'Measure') {
          //同环比
          list['filterCode'] = fsetcol && fsetcol.filterCode ? fsetcol.filterCode : commonJs.getFilterCode(contrastType, fsetcol, x.alias)
          //暂存同环比原始值
          const valarr = commonJs.getValarr(contrastType, rows, x.alias)
          list['valList'] = valarr

          //查看是否和当前的事件指标相同的
          list['fullAlias'] = x.fullAlias
          list['alias'] = x.alias
          list['usage'] = fsetcol && fsetcol.usage ? fsetcol.usage : x.usage
          list['selected'] = fsetcol ? fsetcol.selected : true
          list['name'] = fsetcol && !isAdvance ? fsetcol.name : x.title
          list['start'] = fsetcol && isqueChange && newFilterSet.filterValue ? fsetcol.start : valarr.current.start
          list['end'] = fsetcol && isqueChange && newFilterSet.filterValue ? fsetcol.end : valarr.current.end
        } else {
          if (JSON.stringify(list) !== '{}') {
            list['alias'] = x.alias
          }
        }
        if (JSON.stringify(list) !== '{}') {
          newFilterSet.columns.push(list)
        }
      })
    }
    set.filterSet = newFilterSet
  },
  //加工过滤_v3
  initFilter_v3: (_this, chartOption) => {
    // 如果没有设置，v3新版没有 filterSet 字段，将指标和分组的 过滤 设置放到每一个字段下面， propSet 里面
    const hash = _this.$route.hash
    const que = _this.$commonJs.getUrl(hash)
    let isqueChange = true
    const searchParam = JSON.stringify(chartOption.searchParam)
    if (que) {
      const queParam = que.search ? JSON.stringify(que.search) : JSON.stringify(que.parameter)
      isqueChange = queParam == searchParam
    }
    let set = chartOption.chartSetting
    let columns = JSON.parse(JSON.stringify(chartOption.searchRes.columns))
    let rows = chartOption.searchRes.rows

    const propMeas = columns.filter(x => x.usage === 'Measure')
    const groupMeas = columns.filter(x => x.usage === 'Group')

    const contrastType = chartOption.searchParam.contrastType
    let newPropSet = {
      props: [],
      groups: [],
    }
    propMeas.forEach(x => {
      let fsetcol =
        set.propSet &&
        set.propSet.props.find(s => {
          return s.fullAlias == x.fullAlias
        })
      let list = fsetcol ? fsetcol : {}

      //同环比
      list['filterCode'] = fsetcol && fsetcol.filterCode ? fsetcol.filterCode : commonJs.getFilterCode(contrastType, fsetcol, x.alias)
      //暂存同环比原始值
      const valarr = commonJs.getValarr(contrastType, rows, x.alias)
      list['valList'] = valarr

      // 数据格式
      list['format'] = fsetcol
        ? fsetcol.format
        : {
            digit: null,
            percent: false,
            thousands: true,
          }
      list['countUnit'] = 'none'
      list['unitSuffix'] = ''

      // 数值过滤
      list['showMeasure'] = true
      list['filterMeasure'] = false
      list['filterType'] = ''
      list['start'] = fsetcol && isqueChange && fsetcol.filterMeasure ? fsetcol.start : valarr.current.start
      list['end'] = fsetcol && isqueChange && fsetcol.filterMeasure ? fsetcol.end : valarr.current.end

      // 重命名
      list['renameValue'] = ''
      list['originalValue'] = ''

      //查看是否和当前的事件指标相同的
      list['fullAlias'] = x.fullAlias
      list['alias'] = x.alias
      list['usage'] = fsetcol && fsetcol.usage ? fsetcol.usage : x.usage

      if (JSON.stringify(list) !== '{}') {
        newPropSet.props.push(list)
      }
    })

    groupMeas.forEach(x => {
      let fsetcol =
        set.propSet &&
        set.propSet.props.find(s => {
          return s.fullAlias == x.fullAlias
        })
      let list = fsetcol ? fsetcol : {}

      list['alias'] = x.alias
      list['hideUnknown'] = false
      list['renameValue'] = ''
      list['originalValue'] = ''

      newPropSet.groups.push(list)
    })
    set.propSet
    set.propSet = newPropSet
  },

  getFilterCode(contrastType, fsetcol, alias) {
    let code = fsetcol && fsetcol.filterCode ? fsetcol.filterCode : fsetcol && fsetcol.alias ? fsetcol.alias : alias
    //若code 包含 Rate 且 不包含 当前对比类型的Rate 取alias
    if (
      code.includes('Rate') &&
      !(
        (code.includes('lastRate') && contrastType.includes('Last')) ||
        (code.includes('contrastRate') && contrastType.includes('Contrast')) ||
        (code.includes('circleRate') && contrastType.includes('Circle'))
      )
    ) {
      code = alias
    }
    if (!code.includes('Rate') && fsetcol && fsetcol.filterCode !== fsetcol.alias) {
      code = alias
    }
    return code
  },
  getValarr(contrastType, rows, alias) {
    let list = {}
    //指标值
    const nums = rows.map(r => {
      return r[alias]
    })
    const start = Math.min.apply(null, nums)
    const end = Math.max.apply(null, nums)
    list['current'] = { start: start, end: end }
    //对比
    if (contrastType && contrastType.includes('Contrast')) {
      let nums_c = rows.map(r => {
        let val = r[alias + '_contrastRate']
        if (String(val).includes('%')) {
          val = parseFloat(val.replace(/[,]/g, ''))
        }
        return val
      })
      nums_c = nums_c.filter(x => x != '-')
      const start_c = Math.min.apply(null, nums_c)
      const end_c = Math.max.apply(null, nums_c)
      list['contrastRate'] = { start: start_c, end: end_c }
    }
    //同比
    if (contrastType && ['Last', 'LastAndCircle'].includes(contrastType)) {
      let nums_l = rows.map(r => {
        let val = r[alias + '_lastRate']
        if (String(val).includes('%')) {
          val = parseFloat(val.replace(/[,]/g, ''))
        }
        return val
      })
      nums_l = nums_l.filter(x => x != '-')
      const start_l = Math.min.apply(null, nums_l)
      const end_l = Math.max.apply(null, nums_l)
      list['lastRate'] = { start: start_l, end: end_l }
    }
    //环比
    if (contrastType && ['Circle', 'LastAndCircle'].includes(contrastType)) {
      let nums_c = rows.map(r => {
        let val = r[alias + '_circleRate']
        if (String(val).includes('%')) {
          val = parseFloat(val.replace(/[,]/g, ''))
        }
        return val
      })
      nums_c = nums_c.filter(x => x != '-')
      const start_c = Math.min.apply(null, nums_c)
      const end_c = Math.max.apply(null, nums_c)
      list['circleRate'] = { start: start_c, end: end_c }
    }

    return list
  },

  containsSpecialCharacters: value => {
    let pattern = /\s{2,}|[/?#@"'&：:;\t]/
    return {
      isValid: value && value.trim().length > 0 && !value.includes('`') && !pattern.test(value),
      pattern: `/?#@"'&:;：` + '`Tab或连续多个空格',
    }
  },
  eliminateSpecialCharacters: value => {
    return value.replace(/[@\\/:*?？"'<>|]/g, '')
  },
  formatDisplay: (value, displayType) => {
    if (!displayType) return value
    let parsed = numeral(value)
    if (parsed.value() == null) return value
    switch (displayType) {
      case 'INTEGER':
        return Number(parsed.format('0'))
      case 'TWO_DECIMAL':
        return parseFloat(parsed.format('0.00'))
      case 'TWO_DECIMAL_STRICT':
        return parseFloat(parsed.format('0.00')).toFixed(2)
      case 'PERCENTAGE':
        return parsed.format('0.00%')
      case 'PERCENTAGE_DIRECT':
        return parsed.format('0.00') + '%'
      case 'PERCENTAGE_INTERGER':
        return parsed.format('0') + '%'
      case 'PERCENTAGE_TWO_DECIMAL_STRICT':
        return parsed.format('0.00') + '%'
      default:
        return value
    }
  },

  formatDisplay2: (value, displayType, formatobj) => {
    // 开启占比的值拆分一下
    let val = 0,
      per = ''
    if (String(value).includes('%)') || String(value).includes('(-)')) {
      const splitval = value.split('(')
      val = Number(splitval[0])
      val = isNaN(val) ? splitval[0] : val
      per = '(' + splitval[1]
    } else {
      val = value
    }

    if (typeof val != 'number') return val
    if (formatobj && (formatobj.digit != null || formatobj.thousands || formatobj.percent)) return commonJs.propformat(val, formatobj, per)

    let parsed = numeral(val)
    if (parsed.value() == null) {
      return per ? val + per : val
    }
    switch (displayType) {
      case 'INTEGER':
        return per ? Number(parsed.format('0')) + per : Number(parsed.format('0'))
      case 'TWO_DECIMAL':
        return per ? parseFloat(parsed.format('0.00')) + per : parseFloat(parsed.format('0.00'))
      case 'TWO_DECIMAL_STRICT':
        return per ? parseFloat(parsed.format('0.00')).toFixed(2) + per : parseFloat(parsed.format('0.00')).toFixed(2)
      case 'PERCENTAGE':
        parsed = numeral(val * 100)
        return per ? parsed.format('0.00%') + per : parsed.format('0.00%')
      case 'PERCENTAGE_DIRECT':
        parsed = numeral(val * 100)
        return per ? parsed.format('0.00') + '%' + per : parsed.format('0.00') + '%'
      case 'PERCENTAGE_INTERGER':
        parsed = numeral(val * 100)
        return per ? parsed.format('0') + '%' + per : parsed.format('0') + '%'
      case 'PERCENTAGE_TWO_DECIMAL_STRICT':
        parsed = numeral(val * 100)
        return per ? parseFloat(parsed.format('0.00')) + '%' + per : parseFloat(parsed.format('0.00')) + '%'
      default:
        return per ? parseFloat(parsed.format('0.00')) + per : parseFloat(parsed.format('0.00'))
    }
  },
  propformat(value, formatobj, per) {
    // 百分比 千分位 小数
    let v = 0
    let parsed = numeral(value)
    let fmt = ''

    if (formatobj.digit !== null && formatobj.digit !== undefined) {
      if (formatobj.thousands) {
        fmt = '0,0'
      } else {
        fmt = '0'
      }
      let zarr = ''
      if (formatobj.digit == 0) {
        zarr = ''
      } else {
        let s = Array.apply(null, Array(formatobj.digit)).map(x => {
          return 0
        })
        zarr = String(s).replace(/[,]/g, '')
      }
      fmt = `${fmt + '.' + zarr}`
    } else {
      if (formatobj.thousands) {
        fmt = '0,0'
      } else {
        fmt = ''
      }
      if (String(value).includes('.')) {
        fmt = fmt ? `${fmt + '.00'}` : '0.00'
      }
    }
    if (formatobj.percent) {
      fmt += '%'
    }
    if (fmt) {
      numeral.defaultFormat(fmt)
      if ((fmt.includes('.') && Math.abs(value) < 1 && String(value).includes(fmt)) || parsed.format() == 'NaN') {
        v = fmt
      } else {
        v = parsed.format()
      }
    } else {
      v = value
    }
    if (value.toString().includes('e-')) {
      v = '0.0'
    }
    if (value.toString().includes('e+')) {
      v = value
    }
    return per ? v + per : v
  },
  matchSoftly: (source, candidate) => {
    if (source.toLowerCase().includes(candidate.toLowerCase())) return true

    let parsed = pinyin(source, {
      keepRest: true,
      removeTone: true,
      removeSpace: true,
    })
    return parsed.toLowerCase().includes(candidate.toLowerCase())
  },

  // 销控判断
  async _salejudge(route) {
    let system = getUrlParam('system')
    let defaultMenus = store.state.defaultMenus
    const code = route.meta.code
    if (defaultMenus.length == 0) {
      let meta = await getMenuV3Load()
      const copymeta = JSON.parse(JSON.stringify(meta.data))
      if (!system || system == 'bi') {
        // 分析模型 获取满足权限的菜单
        defaultMenus = meta.data.defaultMenus.filter(x => x.permissionValidate)
        const curmenu = defaultMenus.find(x => x.code === code)
        // 当前页面销控有问题 优先跳销控
        if (curmenu && curmenu.maintValidate.m >= 20000) {
          MpGoHandle.init(curmenu.maintValidate)
          return
        }
        const setMenus = copymeta.defaultMenus.filter(x => x.permissionValidate && x.maintValidate.m == 1)
        store.commit('setDefaultMenus', setMenus)
      } else {
        const setMenus = copymeta.defaultMenus
        store.commit('setDefaultMenus', setMenus)
      }
    }
  },
  // 权限点控制
  _point(point) {
    let userInfo = store.state.basicInfo.authInfo
    if (userInfo && userInfo.isSuperAdmin) {
      return true
    } else {
      if (userInfo && userInfo.points && userInfo.points.includes(point)) {
        return true
      } else {
        return false
      }
    }
    // return true
  },

  // 临时方案 将卡片定义样式的首字母大写改为小写
  caseToggle(def) {
    let newdef = def.replace(/"XAxis(\w+)/, '"xAxis$1')
    newdef = newdef.replace(/"YAxis(\w+)/, '"yAxis$1')
    return newdef
  },
  // 兼容历史定义
  compatibleHistory(settings) {
    // table 分组占比兼容
    let { styleSet } = settings
    if (settings && styleSet) {
      if (settings.type === 'table' && styleSet.enableOccupation) {
        styleSet.compareMethod = styleSet.compareMethod === undefined ? true : styleSet.compareMethod
        styleSet.isOccupationMerge = !!styleSet.isOccupationMerge
      }
      settings.styleSet = styleSet
    }
    return settings
  },
}

function isTypeDisabled(item, lens, groupCodes, filterCodes, chartOption, analysisCategory, curTempUsage) {
  let isdisabled = false
  const rule = item.rule
  if (rule.prop) {
    if (item.type == 'pie' && analysisCategory == 'template' && curTempUsage == 'Scatter') {
      if (lens.groupLen == 0) {
        return true
      } else {
        return false
      }
    }
    isdisabled = rule.prop.limit ? rule.prop.len === lens.eventLen : rule.prop.len <= lens.eventLen
    if (!isdisabled) {
      return false
    }
  }
  if (rule.group) {
    isdisabled = rule.group.limit ? rule.group.len === lens.groupLen : true
    if (rule.group.type) {
      if (rule.group.type === 'atmost') {
        isdisabled = rule.group.len >= lens.groupLen
      } else if (rule.group.type === 'atleast') {
        isdisabled = rule.group.len <= lens.groupLen
      }
    }
    if (!isdisabled) {
      return false
    }
  }
  if (rule.group && rule.group.id && rule.group.id.length == 2 && rule.filter && rule.filter.id && rule.filter.id.length == 2) {
    isdisabled = rule.group.id.includes(groupCodes[0]) && rule.group.id.includes(groupCodes[1])
    if (!chartOption.searchParam.filter) {
      return false
    }
    const operator = chartOption.searchParam.filter.operator
    const filter = chartOption.searchParam.filter
    const filters = filter.filters || []
    let conditions = filter.conditions
    if (chartOption.chartSetting.analysisVersion == '3.0') {
      conditions = []
      filters.forEach(x => {
        conditions = conditions.concat(x.conditions)
      })
    }
    isdisabled = filter
      ? rule.filter.id.includes(filterCodes[0]) &&
        rule.filter.id.includes(filterCodes[1]) &&
        filterCodes.length == 2 &&
        operator == 'and' &&
        conditions[0].values.length == 1 &&
        conditions[1].values.length == 1
      : false
    if (!isdisabled) {
      return false
    }
  }

  if (rule.group && rule.group.id) {
    if (rule.group.len === 1) {
      isdisabled = rule.group.id.includes(groupCodes[0])
    } else if (rule.group.len === 2) {
      isdisabled = rule.group.id.includes(groupCodes[0]) && rule.group.id.includes(groupCodes[1])
    }
    if (!isdisabled) {
      return false
    }
  }
  if (rule.filter && rule.filter.id) {
    if (!chartOption.searchParam.filter) {
      return false
    }
    if (rule.filter.len === 1) {
      isdisabled = rule.filter.id.includes(filterCodes[0])
    } else if (rule.filter.len === 2) {
      const operator = chartOption.searchParam.filter.operator
      isdisabled = rule.filter.id.includes(filterCodes[0]) && rule.filter.id.includes(filterCodes[1]) && filterCodes.length == 2 && operator == 'and'
    }

    if (!isdisabled) {
      return false
    }
  }
  return isdisabled
}
function isSetTypeEnabled(paging, rule, lens, contrastType, firstGroup, analysisType, chartType) {
  let enabled = false
  if (rule.behaviorType) {
    enabled = rule.behaviorType(analysisType)
    if (!enabled) return false
  }
  if (rule.propCheck) {
    enabled = rule.propCheck(lens.eventLen)
    if (!enabled) return false
  }
  if (rule.groupCheck) {
    enabled = rule.groupCheck(lens.groupLen)
    if (rule.specialIncludes) {
      enabled = enabled ? enabled : rule.specialIncludes.includes(analysisType.usage) && lens.groupLen >= 1
    }
    if (!enabled) return false
  }
  if (rule.contrastCheck) {
    enabled = rule.contrastCheck(contrastType)
    if (!enabled) return false
  }
  if (rule.fristGroupCheck) {
    enabled = rule.fristGroupCheck(firstGroup)
    if (!enabled) return false
  }
  if (rule.pagingIsNull) {
    enabled = rule.pagingIsNull(paging)
    if (!enabled) return false
  }
  if (rule.chartCheck) {
    enabled = rule.chartCheck(chartType)
    if (!enabled) return false
  }
  return enabled
}

function numUnit(numberunit, fmt, num, type) {
  let unit = ''
  let denominator = 1
  if (numberunit == 'tenthousand') {
    unit = '万'
    denominator = 10000
  } else if (numberunit == 'million') {
    unit = '百万'
    denominator = 1000000
  } else if (numberunit == 'billion') {
    unit = '亿'
    denominator = 100000000
  } else if (numberunit == 'thousand') {
    unit = 'K'
    denominator = 1000
  } else if (numberunit == 'trillion') {
    unit = 'M'
    denominator = 1000000
  } else {
    unit = ''
  }
  const fmtendnum = parseFloat(num / denominator)
  const endnum = parseFloat((num / denominator).toFixed(2))
  const result = fmt ? commonJs.propformat(fmtendnum, fmt) : endnum
  return type == 'table' ? result : result + unit
}
function AxisUnit(styleSet, num, fmt) {
  let unit = ''
  let denominator = 1
  const digit = fmt?.digit ?? 1
  if (styleSet.yAxisNumUnit == 'tenthousand') {
    unit = '万'
    denominator = 10000
  } else if (styleSet.yAxisNumUnit == 'million') {
    unit = '百万'
    denominator = 1000000
  } else if (styleSet.yAxisNumUnit == 'billion') {
    unit = '亿'
    denominator = 100000000
  } else if (styleSet.yAxisNumUnit == 'thousand') {
    unit = 'K'
    denominator = 1000
  } else if (styleSet.yAxisNumUnit == 'trillion') {
    unit = 'M'
    denominator = 1000000
  } else {
    unit = ''
  }
  // const fmtendnum = parseFloat(num / denominator)
  const endnum = parseFloat((num / denominator).toFixed(digit))
  return endnum + unit
}

function getUrlParam(paramName) {
  var search = window.location.search.substring(1)
  var params = search.split('&')
  for (var i = 0; i < params.length; i++) {
    var pair = params[i].split('=')
    if (decodeURIComponent(pair[0]) === paramName) {
      return decodeURIComponent(pair[1])
    }
  }
  return null // 如果没有找到指定的参数，返回 null
}
export default commonJs
