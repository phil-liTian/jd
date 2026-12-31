import commonJs from '@/script/common.js'
export function downloadExcel(filename, opts, tableData, col, tableObj, setting = {}, dataExportMode = 1, taskType) {
  // 如果是路径分析 拆分path 新增开始结束事件
  if (opts.analysisType && opts.analysisType.category == 'template' && opts.analysisType.usage == 'Path' && opts.styleSet.enablePivot != 'full') {
    const pathItem = col.find(x => x.prop == 'path')
    const unPathItem = col.filter(x => x.prop != 'path')
    col = [{ ...pathItem, prop: 'path1', label: '开始事件' }, { ...pathItem, prop: 'path2', label: '结束事件' }, ...unPathItem]

    tableData = tableData
      .filter(x => x.path.includes('-->'))
      .map(x => {
        const paths = x.path.split('-->')
        return {
          ...x,
          path1: paths[0],
          path2: paths[1],
        }
      })
  } else if (opts.analysisType && opts.analysisType.category == 'template' && opts.analysisType.usage == 'Path' && opts.styleSet.enablePivot == 'full') {
    let newThead = [{ isGroup: true, label: '开始事件', prop: 'prop_first' }]
    let newTbody = { prop_first: '结束事件' }
    col
      .filter(x => x.label.includes('-->'))
      .map(x => {
        const labels = x.label.split('-->')
        newThead.push({
          ...x,
          label: JSON.parse(JSON.stringify(labels[0])),
        })
        newTbody[x.prop] = JSON.parse(JSON.stringify(labels[1]))
      })

    col = newThead
    tableData.unshift(newTbody)
    tableData.pop()
  }

  let pivot = opts.styleSet.enablePivot
  let { propSet, propGroupSet } = setting
  const propSetprops = (propGroupSet && propGroupSet.props) || (propSet && propSet.props) || []
  //全部转换 合并表头
  if (pivot == 'full') {
    let resprop = fullhd(opts, col, tableObj)
    // 如果是路径分析
    if (opts.analysisType && opts.analysisType.category == 'template' && opts.analysisType.usage == 'Path' && opts.styleSet.enablePivot == 'full') {
      resprop.hds = col.map(x => x.label)
    }

    let multihd = resprop.multihds
    let merges = fullhdmerges(multihd, opts, tableObj)
    import('@/vendors/Export2Excel').then(excel => {
      const multiHeader = multihd
      const filterVal = fullprop(col)
      const header = resprop.hds
      const data = formatFullJson(filterVal, tableData, tableObj, propSetprops)
      excel.export_json_to_excel({
        filename,
        multiHeader,
        header,
        data,
        merges,
        dataExportMode,
        taskType,
      })
    })
    //部分转换
  } else if (pivot == 'part') {
    let respartprop = parthd(opts, col, tableObj)
    const multiparthd = respartprop.multihds
    const header = respartprop.hds

    let merges = parthdmerges(multiparthd, header, opts)
    import('@/vendors/Export2Excel').then(excel => {
      const multiHeader = multiparthd
      const filterVal = fullprop(col)
      const data = formatPartJson(filterVal, tableData, tableObj, propSetprops)
      excel.export_json_to_excel({
        filename,
        multiHeader,
        header,
        data,
        merges,
        dataExportMode,
        taskType,
      })
    })
    //关闭情况 只有一个表头 合并左侧分组
  } else {
    let hd = col.map(x => {
      return x.label
    })
    let hdgroup = col.filter(x => {
      return x.isGroup
    })

    import('@/vendors/Export2Excel').then(excel => {
      const multiHeader = []
      const header = hd
      const data = formatClosedJson(col, tableData, propSetprops)
      const merges = opts.styleSet.enableConflation ? getClosedNewData(data, hdgroup) : []
      excel.export_json_to_excel({
        filename,
        multiHeader,
        header,
        data,
        merges,
        dataExportMode,
        taskType,
      })
    })
  }
}
//full
function fullhd(opts, col, tableObj) {
  let multihds = []
  let hds = []

  let allDimValues = tableObj.params.allDimValues
  let groups = tableObj.params.groups
  let allDim = allDimValues.map(x => {
    return x.split('[|]')
  })
  //如果有汇总指标
  if (opts.styleSet.aggregation && opts.styleSet.aggregation != 'none') {
    let aggreg = ''
    switch (opts.styleSet.aggregation) {
      case 'sum':
        aggreg = '总计'
        break
      case 'average':
        aggreg = '平均值'
        break
      case 'averageExt':
        aggreg = '去零平均值'
        break
    }
    let aggreglist = []
    allDim[0].forEach(x => {
      aggreglist.push(aggreg)
    })
    allDim.unshift(aggreglist)
  }
  groups.forEach((x, gi) => {
    if (gi == groups.length - 1) {
      let dimlist1 = allDim.map(ad => {
        return ad[gi]
      })
      dimlist1.unshift(x.title)
      hds = dimlist1
    } else {
      let dimlist = allDim.map(ad => {
        return ad[gi]
      })
      dimlist.unshift(x.title)
      multihds.push(dimlist)
    }
  })
  return { multihds, hds }
}
function fullhdmerges(multihd, opts, tableObj) {
  let merg = []
  if (opts.styleSet.aggregation != 'none') {
    let m1 = {
      s: { c: 1, r: 0 },
      e: { c: 1, r: tableObj.params.groups.length - 1 },
    }
    merg.push(m1)
  }
  if (opts.styleSet.enableConflation) {
    // 注意：这里需要传入完整的数据，但我们目前没有完整的数据
    // 由于fullhdmerges函数是在导出前调用的，我们无法获取完整的数据
    // 所以我们暂时保持原样，但需要在其他地方处理这个问题
    multihd.forEach((x, xi) => {
      let m = getMerges(xi, x, 0)
      merg = merg.concat(m)
    })
  }
  return merg
}
function fullprop(col) {
  let prop = []
  col.forEach((c, ci) => {
    self_fun(c, ci)
  })
  function self_fun(c, ci) {
    if (c.children) {
      c.children.forEach((c, cii) => {
        self_fun(c, cii)
      })
    } else {
      prop.push(c.prop)
    }
  }
  return prop
}
function formatFullJson(filterVal, jsonData, tableObj, propSetprops) {
  return jsonData.map(v =>
    filterVal.map(j => {
      let curprop = tableObj.params.prop.find(x => {
        return x.alias == v.prop
      })
      const prp = (curprop && propSetprops.find(p => p.alias === curprop.alias)) || null
      const fmt = prp?.format ?? null
      return commonJs.formatDisplay2(v[j], curprop && curprop.displayType, fmt)
    })
  )
}

//part
function parthd(opts, col, tableObj) {
  let multihds = []
  let hds = []

  let otherDimValues = tableObj.params.otherDimValues
  let partprops = opts.styleSet.partprops || ['g0']
  let groups = tableObj.params.groups.filter(x => !partprops.includes(x.alias))
  let partgroups = tableObj.params.groups.filter(x => partprops.includes(x.alias))
  groups.push('')
  let prop = tableObj.params.prop
  let otherDim = otherDimValues.map(x => {
    return x.split('[|]')
  })
  //如果是占比 事件后添加占比
  let newprop = []
  if (opts.styleSet.enableOccupation) {
    prop.forEach((x, i) => {
      newprop = [...newprop, x]
      if (x.usage === 'Measure') {
        const occ = {
          title: '占比',
        }
        newprop = [...newprop, occ]
      }
    })
  } else {
    newprop = prop
  }
  let newDim = []
  newprop.forEach(x => {
    otherDim.forEach(od => {
      let copyod = JSON.parse(JSON.stringify(od))
      copyod.unshift(x.title)
      newDim.push(copyod)
    })
  })

  groups.forEach((x, gi) => {
    if (gi == groups.length - 1) {
      let dimlist1 = newDim.map(ad => {
        return ad[gi]
      })
      partgroups.reverse().forEach(pg => {
        dimlist1.unshift(pg.title)
      })
      hds = dimlist1
    } else {
      let dimlist = newDim.map(ad => {
        return ad[gi]
      })
      partgroups.reverse().forEach(pg => {
        dimlist.unshift(pg.title)
      })
      multihds.push(dimlist)
    }
  })
  return { multihds, hds }
}
function parthdmerges(multiparthd, header, opts) {
  let merg = []
  if (opts.styleSet.partprops) {
    opts.styleSet.partprops.forEach((x, xidx) => {
      let m1 = {
        s: { c: xidx, r: 0 },
        e: { c: xidx, r: multiparthd.length },
      }
      merg.push(m1)
    })
  }
  if (opts.styleSet.enableConflation) {
    // 注意：这里需要传入完整的数据，但我们目前没有完整的数据
    // 由于parthdmerges函数是在导出前调用的，我们无法获取完整的数据
    // 所以我们暂时保持原样，但需要在其他地方处理这个问题
    multiparthd.forEach((x, xi) => {
      let m = getMerges(xi, x, 0)
      merg = merg.concat(m)
    })
  }
  return merg
}
function formatPartJson(filterVal, jsonData, tableObj, propSetprops) {
  return jsonData.map(v =>
    filterVal.map(j => {
      let curprop = tableObj.params.prop.find(x => {
        return j.split('[&]').includes(x.alias) || j.split('[&]').includes(x.alias + '_orig')
      })
      const prp = (curprop && propSetprops.find(p => p.alias === curprop.alias)) || null
      const fmt = prp?.format ?? null
      return commonJs.formatDisplay2(v[j], curprop && curprop.displayType, fmt)
    })
  )
}

//closed
function getClosedNewData(data, hdgroup) {
  let list = []

  hdgroup.forEach((c, ci) => {
    let curd = data.map(d => {
      return d[ci]
    })
    let islast = ci < hdgroup.length - 1
    list = list.concat(getCloseMerge(ci, curd, 1, islast, data))
  })
  return list
}
function getCloseMerge(ci, data, groupLen, islast, fullData = null) {
  let result = []
  let current = []
  let flag = true
  const len = data.length

  // 辅助函数：检查左侧列是否相同
  function isLeftColumnsSame(row1, row2, currentCol) {
    if (!fullData || !fullData[row1] || !fullData[row2]) return true

    // 检查当前列左侧的所有列
    for (let c = 0; c < currentCol; c++) {
      if (fullData[row1][c] !== fullData[row2][c]) {
        return false
      }
    }
    return true
  }

  for (let i = 0; i < len - 1; i++) {
    // 只有当当前值与下一个值相同，且左侧所有列都相同，且是最后一列时才考虑合并
    if (data[i] == data[i + 1] && flag && islast && isLeftColumnsSame(i, i + 1, ci)) {
      current[0] = i
      flag = false
    } else if ((data[i] != data[i + 1] || !isLeftColumnsSame(i, i + 1, ci)) && !flag) {
      current[1] = i
      const merge = {
        s: { c: ci, r: current[0] + groupLen },
        e: { c: ci, r: current[1] + groupLen },
      }
      result.push(merge)
      current = []
      flag = true
    }
    if (i == len - 2 && data[i] == data[i + 1] && !flag && isLeftColumnsSame(i, i + 1, ci)) {
      current[1] = i + 1
      const merge = {
        s: { c: ci, r: current[0] + groupLen },
        e: { c: ci, r: current[1] + groupLen },
      }
      result.push(merge)
    }
  }
  return result
}
function getMerges(ci, data, groupLen, fullData = null) {
  let result = []
  let current = []
  let flag = true
  const len = data.length

  // 辅助函数：检查左侧列是否相同
  function isLeftColumnsSame(row1, row2, currentCol) {
    if (!fullData || !fullData[row1] || !fullData[row2]) return true

    // 检查当前列左侧的所有列
    for (let c = 0; c < currentCol; c++) {
      if (fullData[row1][c] !== fullData[row2][c]) {
        return false
      }
    }
    return true
  }

  for (let i = 0; i < len - 1; i++) {
    if (data[i] == data[i + 1] && flag && isLeftColumnsSame(i, i + 1, ci)) {
      current[0] = i
      flag = false
    } else if ((data[i] != data[i + 1] || !isLeftColumnsSame(i, i + 1, ci)) && !flag) {
      current[1] = i
      const merge = {
        s: { c: current[0] + groupLen, r: ci },
        e: { c: current[1] + groupLen, r: ci },
      }
      result.push(merge)
      current = []
      flag = true
    }
    if (i == len - 2 && data[i] == data[i + 1] && !flag && isLeftColumnsSame(i, i + 1, ci)) {
      current[1] = i + 1
      const merge = {
        s: { c: current[0] + groupLen, r: ci },
        e: { c: current[1] + groupLen, r: ci },
      }
      result.push(merge)
    }
  }
  return result
}
function formatClosedJson(col, jsonData, propSetprops) {
  return jsonData.map(v =>
    col.map(j => {
      const prp = propSetprops.find(p => p.alias === j.prop || p.alias + '_orig' === j.prop)

      let num = v[j.prop]
      const countUnit = prp && prp.dataFormat && prp.dataFormat.countUnit
      if (countUnit) {
        num = numUnit(countUnit, '', num, 'table')
      }
      if (num !== '-' && typeof num === 'number' && !isNaN(Number(num))) {
        return Number(num)
      } else {
        return num
      }
    })
  )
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
