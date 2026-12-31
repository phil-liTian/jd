import commfunjs from './commfun'
// 提取公用处理数据方法
function initGroupPreset(groupTemp, isbi) {
  let groups = []
  groupTemp.forEach(x => {
    //标签
    if (x.dataType == 'Tag') {
      const sult = commfunjs.gettag(x, isbi)
      if (sult) groups.push(sult)
    } else if (x.dataType == 'Medal') {
      let sult = {
        eventID: x.eventID ? x.eventID : null,
        mode: x.mode,
        code: x.code,
        dataType: x.dataType,
        category: x.category,
        tagGroups: [{ mode: 'current', group: 'MEDAL' }],
      }
      groups.push(sult)
    } else {
      // Date
      if (x.dataType == 'Date') {
        const sult = commfunjs.getdate(x, isbi)
        if (sult) groups.push(sult)
      }
      // Int,Double
      else if (['Int', 'Double'].includes(x.dataType)) {
        const sult = commfunjs.getint(x, isbi)
        if (sult) groups.push(sult)
      } else if (['String'].includes(x.dataType)) {
        const sult = commfunjs.getstring(x)
        if (sult) groups.push(sult)
      } else {
        const sult = {
          eventID: x.eventID ? x.eventID : null,
          mode: '',
          code: x.code,
          dataType: x.dataType,
          category: x.category,
        }
        groups.push(sult)
      }
    }
  })

  return groups
}

function isSameGroup(item, d) {
  let samename = true
  let curevt = []
  d.forEach(g => {
    if (g.child[0].properties && g.child.length > 1) {
      g.child.forEach(c => {
        const cur = c.properties.find(p => {
          return p.code == item.code && p.name == item.name
        })
        if (cur) {
          curevt = g.child
        }
      })
    }
  })
  curevt.forEach(c => {
    const cur = c.properties.find(p => {
      return p.name == item.name
    })
    if (!cur) {
      samename = false
    }
  })
  return curevt.length > 0 ? samename : false
}
function initEnumsData(enums = [], metaEnums = []) {
  const filterEnums = metaEnums.filter(x => enums.includes(x.type))
  if (enums.length > 1) {
    let arr = []
    filterEnums.forEach(x => {
      arr = arr.concat(x.values)
    })
    let mapObj = {}
    let arrDiction = {}
    let newarr = []
    arr.forEach((el, i) => {
      let code = el.code,
        nameCN = el.nameCN
      if (mapObj[nameCN]) {
        mapObj[nameCN] += '[,,*]' + code
      } else {
        mapObj[nameCN] = code
        arrDiction[nameCN] = el
      }
    })
    Object.keys(arrDiction).map(key => {
      let obj = { ...arrDiction[key], code: mapObj[key] }
      newarr.push(obj)
    })

    return newarr
  } else if (enums.length === 1) {
    return (filterEnums[0] && filterEnums[0].values) || []
  } else {
    return null
  }
}
export default { initGroupPreset, isSameGroup, initEnumsData }
