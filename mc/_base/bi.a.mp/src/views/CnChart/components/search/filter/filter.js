import storGlobal from '@/stores/global'
const globalStore = storGlobal()
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import { commlogicjs } from '@/components/bi_common'
import commonJs from '@/script/common'
const filterJS = {
  recompileFilter(filterGroupData, filter) {
    if (!filter) return null
    // 筛选条件数据回显
    const filters =
      (filter.filters &&
        filter.filters.map((x) => {
          const filterList = x.conditions
            .map((c) => {
              const rowlist = filterJS.getFilterItem(filterGroupData, c)
              return rowlist
            })
            .filter((x) => x)
          return {
            operator: x.operator,
            filterList,
          }
        })) ||
      []
    return {
      operator: filter.operator,
      filters,
    }
  },
  // 新增或者编辑根据定义 获取每一项
  getFilterItem(filterGroupData, item) {
    let d = (filterGroupData && JSON.parse(JSON.stringify(filterGroupData))) || []
    const operators = globalStore.operator
    const geolocations = globalStore.basicInfo.geolocations
    const metaEnums = globalStore.metaEnums
    let findItem = filterJS.findPropertie(d, item)
    if (!findItem) return
    const findope = operators.find((x) => {
      return x.dataTypes.includes(findItem.dataType)
    })
    if (!findope) {
      ElMessageBox.alert('没有当前字段类型', '提示', {
        confirmButtonText: '确定',
      })
      return
    }
    const ope = _.cloneDeep(findope.modes)

    let operator = []
    if (findItem.dataType == 'Date') {
      let mod = item
        ? ope.find((k) => {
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
        ? geolocations.find((g) => {
            return g.latitude == item.values[0] && g.longitude == item.values[1]
          })
        : geolocations[0]

      if (geo) {
        findItem['geoValue'] = geo.id
      } else {
        ElMessageBox.alert('该项目绑定的项目未配置地图坐标', '提示', {
          confirmButtonText: '确定',
        })
      }
    }

    findItem['mode'] = item ? item.mode : ope[0].modeCode
    findItem['modeCode'] = item ? item.mode : ope[0].modeCode
    findItem['operator'] = item ? item.operator : operator[0].code
    let curoperator = operator.find((op) => {
      return op.code == (item && item.operator)
    })
    findItem['canAutoComplete'] = item ? curoperator.canAutoComplete : operator[0].canAutoComplete
    findItem['canMultiple'] = item ? curoperator.canMultiple : operator[0].canMultiple
    findItem['quantity'] = item ? curoperator.quantity : operator[0].quantity
    findItem['tagCombinations'] = item ? item.tagCombinations : []
    findItem['values'] = []
    findItem['tags'] = []
    if (item) {
      let vals = []
      if (findItem.operator == 'day_inrange') {
        item.values.forEach((va) => {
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
          const findval = enumsDatas.find((fd) => {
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
        findItem['enumsvalues'] = enumsvals
        findItem['values'] = newvals
      } else {
        if (item.dataType == 'String') {
          const newvals = _.cloneDeep(vals)
          if (!['regex_match', 'regex_not_match'].includes(item.operator)) {
            findItem['enumsvalues'] = newvals
          }
        }
        findItem['values'] = vals
      }

      findItem.tags =
        item.tagGroups ||
        (item.tags &&
          item.tags.map((t) => {
            return {
              mode: 'current',
              ...t,
            }
          }))
      const findevent = d.find((g) => (item.eventID && g.id == item.eventID) || !item.eventID)
      findItem.eventID = findevent.id ? findevent.id : null
      findItem.showname = findevent.id ? findevent.groupName + '的' + findItem.name : findItem.name
      findItem.popVisible = false
      if (commonJs.isSameGroup(findItem, d)) {
        findItem.hassame = true
      }
    } else {
      let event = d[0]
      findItem.eventID = event.id ? event.id : null
      findItem.showname = event.id ? event.groupName + '的' + findItem.name : findItem.name
      if (commonJs.isSameGroup(findItem, d)) {
        findItem.hassame = true
      }
    }
    return findItem
  },

  findPropertie(d, item) {
    if (item) {
      let finditem = null
      d.find((g) => {
        return g.child.find((c) => {
          finditem = c.properties.find((p) => {
            return p.code == item.code && (d.length == 1 || !item.eventID || g.id == item.eventID) && (!item.category || item.category == p.category)
          })
          return finditem
        })
      })
      return finditem
    } else {
      return d[0] && d[0].child[0] && d[0].child[0].properties[0]
    }
  },
}

export default filterJS
