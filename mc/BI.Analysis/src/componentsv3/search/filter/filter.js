import store from '@/store'
import _ from 'lodash'
import { commlogicjs } from 'bi_common'
const filterJS = {
  recompileFilter(_this, filter) {
    if (!filter) return null
    // 筛选条件数据回显
    const filters = filter.filters
      .map(x => {
        const filterList = x.conditions
          .filter(c => !c.eventID || (c.eventID && _this.eventsList.includes(c.eventID)))
          .map(c => {
            const rowlist = filterJS.getFilterItem(_this, c)
            return rowlist
          })
          .filter(x => x)
        return filterList.length
          ? {
              operator: x.operator,
              filterList,
            }
          : null
      })
      .filter(x => x)
    return {
      operator: filter.operator,
      filters,
    }
  },
  // 新增或者编辑根据定义 获取每一项
  getFilterItem(_this, item) {
    let d = JSON.parse(JSON.stringify(_this.filterGroupData))
    const geolocations = store.state.basicInfo.geolocations
    const metaEnums = store.state.metaEnums
    let findItem = filterJS.findPropertie(_this, d, item)
    if (!findItem) return
    const findope = _this.operator.find(x => {
      return x.dataTypes.includes(findItem.dataType)
    })
    if (!findope) {
      _this.$alert('没有当前字段类型', '提示', {
        confirmButtonText: '确定',
      })
      return
    }
    const ope = _.cloneDeep(findope.modes)

    let operator = []
    if (findItem.dataType == 'Date') {
      let mod = item
        ? ope.find(k => {
            return k.modeCode == item.mode || k.modeCode == item.modeCode
          })
        : ope[0]
      operator = mod ? mod.operators : []
      findItem.dataOperators = ope
      findItem.operators = operator
    } else {
      operator = ope[0].operators
      findItem.operators = operator
    }

    if (findItem.dataType == 'Geo') {
      let geo = item
        ? geolocations.find(g => {
            return g.latitude == item.values[0] && g.longitude == item.values[1]
          })
        : geolocations[0]

      if (geo) {
        _this.$set(findItem, 'geoValue', geo.id)
      } else {
        _this.$alert('该项目绑定的商场未配置地图坐标', '提示', {
          confirmButtonText: '确定',
        })
      }
    }

    _this.$set(findItem, 'mode', item ? item.mode : ope[0].modeCode)
    _this.$set(findItem, 'modeCode', item ? item.mode : ope[0].modeCode)
    _this.$set(findItem, 'operator', item ? item.operator : operator[0].code)
    let curoperator = operator.find(op => {
      return op.code == (item && item.operator)
    })
    _this.$set(findItem, 'canAutoComplete', item ? curoperator.canAutoComplete : operator[0].canAutoComplete)
    _this.$set(findItem, 'canMultiple', item ? curoperator.canMultiple : operator[0].canMultiple)
    _this.$set(findItem, 'quantity', item ? curoperator.quantity : operator[0].quantity)
    _this.$set(findItem, 'tagCombinations', item ? item.tagCombinations : [])
    _this.$set(findItem, 'values', [])
    _this.$set(findItem, 'tags', [])
    if (item) {
      let vals = []
      if (findItem.operator == 'day_inrange') {
        item.values.forEach(va => {
          let list1 = typeof va == 'string' ? [va.substring(0, 2), va.substring(2, 4)] : []
          vals.push(list1)
        })
      } else {
        vals = item.values
      }
      // 如果是枚举属性 从枚举列表查找是否有对应code 组成 enumsvalues
      if (findItem.enums && findItem.enums.length > 0) {
        const enumsDatas = commlogicjs.initEnumsData(findItem.enums, metaEnums)
        let enumsvals = JSON.parse(JSON.stringify(vals))
        const newvals = vals.map((val, validx) => {
          const findval = enumsDatas.find(fd => {
            const fdcodes = fd.code.split('[,,*]')
            return fdcodes.includes(val)
          })
          if (findval) {
            enumsvals[validx] = findval.code
            return findval.nameCN
          } else {
            return val
          }
        })
        _this.$set(findItem, 'enumsvalues', enumsvals)
        _this.$set(findItem, 'values', newvals)
      } else {
        if (item.dataType == 'String') {
          const newvals = _.cloneDeep(vals)
          if (!['regex_match', 'regex_not_match'].includes(item.operator)) {
            _this.$set(findItem, 'enumsvalues', newvals)
          }
        }
        _this.$set(findItem, 'values', vals)
      }

      findItem.tags =
        item.tagGroups ||
        (item.tags &&
          item.tags.map(t => {
            return {
              mode: 'current',
              ...t,
            }
          }))
      const findevent = d.length > 1 ? d.find(g => (item.eventID && g.id == item.eventID) || !item.eventID) : d[0]
      findItem.eventID = findevent.id ? findevent.id : null
      findItem.showname = findevent.id ? findevent.groupName + '的' + findItem.name : findItem.name
      findItem.popVisible = false
      if (_this.$commJs2.isSameGroup(findItem, d)) {
        findItem.hassame = true
      }
    } else {
      let event = d[0]
      findItem.eventID = event.id ? event.id : null
      findItem.showname = event.id ? event.groupName + '的' + findItem.name : findItem.name
      if (_this.$commJs2.isSameGroup(findItem, d)) {
        findItem.hassame = true
      }
    }
    return findItem
  },

  findPropertie(_this, d, item) {
    if (item) {
      let finditem = null
      d.find(g => {
        return g.child.find(c => {
          finditem = c.properties.find(p => {
            return p.code == item.code && (!item.eventID || g.id == item.eventID || d.length == 1) && (!item.category || item.category == p.category)
          })
          return finditem
        })
      })
      return finditem
    } else {
      return d[0] && d[0].child[0] && d[0].child[0].properties[0]
    }
  },
  exportfilter(showFilter) {
    const geolocations = store.state.basicInfo.geolocations
    let filters = []
    let copyshowFilter = _.cloneDeep(showFilter)
    if (showFilter) {
      filters = copyshowFilter.filters.map(g => {
        let conditions = g.filterList.map(x => {
          if (x.operator == 'day_inrange') {
            let day_val = x.values.map(v => {
              let value = v[0] + '' + v[1]
              return value
            })
            x.values = day_val
          }
          let vals = x.values && x.values.filter(x => x !== 'undefined' && x !== null && x !== '')
          let values =
            vals &&
            vals.map(v => {
              return typeof v == 'number' ? v : v.trim()
            })
          if (x.enumsvalues && x.enumsvalues.length > 0) {
            values = x.enumsvalues
              .filter(val => val !== 'undefined' && val !== null && val !== '' && typeof val == 'string')
              .map(val => {
                const valcodes = String(val).split('[,,*]')
                return String(val).includes('[,,*]') ? valcodes[0] : val
              })
          }
          if (x.dataType == 'Geo') {
            let geo = geolocations.find(g => {
              return g.id == x.geoValue
            })
            let tudo = [geo.latitude, geo.longitude]
            values = tudo.concat(values)
          }
          let copyTags = []
          if (x.tags) {
            copyTags = JSON.parse(JSON.stringify(x.tags))
            copyTags = copyTags.map(tg => {
              delete tg.visible
              if (tg.mode === 'current') {
                delete tg.preset
              }
              return tg
            })
          }
          //标签 自定义分组
          let copyTagcombinations = []
          if (x.tagCombinations) {
            copyTagcombinations = JSON.parse(JSON.stringify(x.tagCombinations))
            copyTagcombinations = copyTagcombinations
              .map(tg => {
                tg.tags = tg.tags.map(t => {
                  return {
                    mode: t.mode,
                    group: t.group,
                    value: t.value,
                  }
                })
                delete tg.huopopover
                delete tg.qiepopover
                return tg
              })
              .filter(t => t.tags.length > 0)
          }
          return {
            eventID: x.eventID ? x.eventID : null,
            code: x.code,
            mode: x.modeCode,
            operator: x.operator,
            dataType: x.dataType,
            category: x.category,
            tags: copyTags,
            tagCombinations: copyTagcombinations,
            values: values,
            quantity: x.operators.filter(o => o.code == x.operator)[0].quantity,
          }
        })
        conditions = conditions.filter(x => {
          if (x.quantity == 0) {
            return true
          }
          if (['Tag', 'Medal', 'TagEx'].includes(x.dataType)) return x.tags.length >= x.quantity || x.tagCombinations.length >= x.quantity
          if (x.dataType == 'Geo') return x.values.length >= 2 + x.quantity
          return x.values.length >= x.quantity
        })

        return {
          operator: g.operator,
          conditions,
        }
      })
    }
    filters = filters.filter(x => x.conditions.length)
    let filter = null
    if (filters.length) {
      filter = {
        operator: showFilter.operator,
        filters,
      }
    }
    return filter
  },
}

export default filterJS
