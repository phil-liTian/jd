// 提取公用处理数据方法
function gettag(x, isbi) {
  let sult = {
    eventID: x.eventID ? x.eventID : null,
    mode: x.mode,
    code: x.code,
    dataType: x.dataType,
    category: x.category,
  }
  if (x.tags && x.tags.length > 0) {
    if (isbi === 'bi') {
      sult.tagGroups = x.tags
    } else {
      sult.tags = x.tags
    }
    return sult
  }
}
function getdate(x, isbi) {
  let ranges = initranges(x)
  if (!['datediff_range', 'hour_range'].includes(x.preset)) {
    const sult = {
      eventID: x.eventID ? x.eventID : null,
      code: x.code,
      mode: x.mode,
      preset: x.preset,
      dataType: x.dataType,
      category: x.category,
    }
    return sult
  } else {
    let unit = ''
    if (x.preset === 'hour_range') {
      unit = '小时'
    } else if (x.preset === 'datediff_range') {
      unit = '天'
    }
    ranges = ranges.map(r => {
      if (r.start == '-∞' && r.end) {
        r.start = null
        if (isbi == 'ob') {
          r.alias = r.end + unit + '以下'
        }
        // r.alias = r.end + unit + '以下'
      } else if (r.end == '+∞' && r.start) {
        r.end = null
        if (isbi == 'ob') {
          r.alias = r.start + unit + '以上'
        }
        // r.alias = r.start + unit + '以上'
      } else if (r.start != '-∞' && r.end != '+∞') {
        if (isbi == 'ob') {
          r.alias = r.start + ' ~ ' + r.end + unit
        }
        // r.alias = r.start + ' ~ ' + r.end + unit
      }
      return r
    })
    const sult = {
      eventID: x.eventID ? x.eventID : null,
      code: x.code,
      mode: x.mode,
      preset: x.preset,
      dataType: x.dataType,
      category: x.category,
      ranges: ranges,
    }
    if (ranges.length > 0 || x.preset === 'raw_value') {
      return sult
    }
  }
}
function getint(x, isbi) {
  let ranges = initranges(x)
  // -∞ 和 +∞ 都改为 null
  ranges = ranges.map(r => {
    if (r.start == '-∞' && (r.end || r.end === 0)) {
      r.start = null
      if (isbi == 'ob') {
        r.alias = r.end + '以下'
      }
      // r.alias = r.end + '以下'
    } else if (r.end == '+∞' && (r.start || r.start === 0)) {
      r.end = null
      if (isbi == 'ob') {
        r.alias = r.start + '以上'
      }
      // r.alias = r.start + '以上'
    } else if (r.start != '-∞' && r.end != '+∞') {
      if (isbi == 'ob') {
        r.alias = r.start + ' ~ ' + r.end
      }
      // r.alias = r.start + ' ~ ' + r.end
    }
    return r
  })
  const sult = {
    eventID: x.eventID ? x.eventID : null,
    code: x.code,
    mode: x.mode,
    preset: x.preset,
    dataType: x.dataType,
    category: x.category,
    ranges: ranges,
  }
  if (ranges.length > 0 || x.preset === 'raw_value') {
    return sult
  }
}
function getstring(x) {
  let ranges = initranges(x)
  let sult = {
    eventID: x.eventID ? x.eventID : null,
    code: x.code,
    mode: x.mode,
    preset: x.preset,
    dataType: x.dataType,
    category: x.category,
    ranges: ranges,
    otherAlias: x.otherAlias,
  }
  if (ranges.length > 0 || x.preset === 'raw_value') {
    return sult
  }
}
function initranges(x) {
  let ranges = []
  const coypranges = x.ranges ? JSON.parse(JSON.stringify(x.ranges)) : null
  const newranges = coypranges
    ? coypranges.filter(r => {
        return r.start != '' || r.end != ''
      })
    : []
  const ranlen = newranges.length
  for (let i = 0; i < ranlen; i++) {
    const cur = newranges[i]
    if (x.dataType == 'String') {
      if (cur.alias && cur.alias.trim().length > 0 && cur.values.length > 0) {
        if (x.enums && x.enums.length > 0) {
          let curenums = x.enumsvalues[i]
          cur.values = curenums.values.map(val => {
            const valcodes = String(val).split('[,,*]')
            return String(val).includes('[,,*]') ? valcodes[0] : val
          })
        }
        ranges.push(cur)
      }
    } else if ((cur.start !== '' || cur.start === 0) && (cur.end !== '' || cur.end === 0)) {
      ranges.push(cur)
    } else if (cur.start !== '' && cur.end === '' && cur.end !== 0) {
      const next = newranges[i + 1]
      let merge = cur
      merge.end = next.end
      ranges.push(merge)
    }
    if (i == ranlen) {
      if (cur.start != '') {
        ranges.push(cur)
      }
    }
  }
  if (ranges.length == 1 && ranges[0].start == '-∞' && ranges[0].end == '+∞') {
    ranges = []
  }
  return ranges
}
export default { gettag, getdate, getint, getstring }
