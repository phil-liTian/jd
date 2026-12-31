import _ from 'lodash'
import store from '@/store'
let searchJs = {
  getFirstEvent(metadata) {
    let showTempData = []
    let notselected = []
    metadata.forEach(x => {
      notselected = notselected.concat(x.events)
    })
    let firstevent = notselected[0]
    let fms = searchJs.getAllAttr(firstevent)
    let curmea = firstevent.fixedMeasures && firstevent.fixedMeasures.length > 0 ? firstevent.fixedMeasures[0] : firstevent.propertyGroups[0].properties
    let list = {
      id: firstevent.id,
      name: firstevent.name,
      measures: [
        {
          code: curmea.code,
          dataType: curmea.dataType,
          category: curmea.category,
          aggregation: curmea.aggregations && curmea.aggregations.length > 0 ? curmea.aggregations[0].code : null,
        },
      ],
      options: fms,
      propertyGroups: fms[0].propertyGroups,
      popVisible: false,
    }
    showTempData.push(list)
    return showTempData
  },
  getAllAttr(event) {
    let fms = event.fixedMeasures
    let pgs = event.propertyGroups
    let eventAttr = pgs.find(p => {
      return p.groupCode == 'event'
    })
    let entityAttr = pgs.find(p => {
      return p.groupCode == 'entity'
    })
    fms = fms.length > 0 ? (eventAttr ? fms.concat(eventAttr.properties) : fms) : eventAttr.properties
    fms = fms.length > 0 ? (entityAttr ? fms.concat(entityAttr.properties) : fms) : entityAttr.properties
    return fms
  },
  exportevent(showTempData) {
    let event = null
    event = showTempData.map(x => {
      let measures = x.measures.map(m => {
        let mea = {
          code: m.code,
          text: x.name,
          dataType: m.dataType,
          category: m.category,
          aggregation: m.aggregation,
        }
        if (m.target) {
          mea.target = m.target
          let aggs = mea.aggregation.split('_target_')
          mea.aggregation = aggs[0]
        }
        return mea
      })
      return {
        id: x.id,
        measures: measures,
      }
    })

    return event
  },

  initBookmarkName(measurelist, groupsList) {
    // 1、事件分析：
    // 单事件+单指标：事件名称 + 单指标，如：crm会员消费实付金额
    // 单事件+多指标：事件名称 + 数据统计，如：crm会员消费数据统计
    // 单事件+多指标 + 分组：事件名称 + 数据分析，如：crm会员消费数据分析
    //多事件+多指标：事件名称1、事件名称2 + 数据统计，如：会员开卡、crm会员消费数据统计
    //多事件+多指标+分组：事件名称1、事件名称2 + 数据分析，如：会员开卡、crm会员消费数据分析
    // 2、属性分析：
    // 单指标：实体名称 + 单指标，如：用户总人数、用户手机号、店铺地址

    let itemname = ''
    // list.forEach(x => {
    //   if (x.type === 'Expression') return
    //   let eventname = x.name + '的'
    //   x.measures.map(m => {
    //     const meaname = m.text ? m.text + ',' : ''
    //     itemname = m.text.includes(x.name) || itemname.includes(x.name) ? itemname + meaname : itemname + eventname + meaname
    //   })
    // })
    if (measurelist.length == 1) {
      measurelist.forEach(x => {
        if (x.type === 'Expression') {
          itemname = '自定义指标数据分析,'
        } else {
          let eventname = x.name
          if (x.measures.length == 1) {
            itemname = x.measures[0].text.includes(x.name) ? itemname + x.measures[0].text + ',' : itemname + eventname + x.measures[0].text + ','
          }
          if (x.measures.length > 1) {
            itemname = itemname + eventname + '数据分析,'
          }
        }
      })
      itemname = itemname.substr(0, itemname.length - 1)
      return itemname
    } else if (measurelist.length > 1) {
      measurelist.forEach(x => {
        if (x.type === 'Expression') return
        itemname += x.name + '、'
      })
      itemname = itemname.substr(0, itemname.length - 1)
      itemname = itemname + '数据分析'
      return itemname
    }
  },

  // 兼容settings设置 旧卡片设置转为新设置
  oldSetToNewSet(que) {
    const parameter = que.parameter || que.search
    const oldset = que.setting || que.settings
    const props = (oldset.propSet && oldset.propSet.props) || oldset.filterSet.columns.filter(x => x.usage == 'Measure') || []
    const groups = (oldset.propSet && oldset.propSet.groups) || oldset.filterSet.columns.filter(x => x.usage == 'Group') || []

    const newprops = props.map(x => {
      // 获取当前指标的元数据
      const finditem = searchJs.getMetaProperty(x, parameter)

      const filterSet = oldset.filterSet
      const findcol = filterSet.columns.find(c => c.fullAlias == x.fullAlias || c.name == x.name)
      let filterType = ''
      if (findcol && findcol.start && findcol.end) {
        filterType = '[]'
      } else if ((findcol && findcol.start && findcol.end == null) || findcol.start > findcol.end) {
        filterType = '>='
      } else if ((findcol && findcol.start == null && findcol.end) || findcol.start < findcol.end) {
        filterType = '<='
      }
      return {
        id: finditem && finditem.id,
        alias: x.alias,
        fullAlias: x.fullAlias,
        code: finditem && finditem.code,
        category: finditem && finditem.category,
        aggregation: finditem && finditem.aggregation,
        target: finditem && finditem.target,
        dataType: finditem && finditem.dataType,
        usage: 'Measure',
        dataFilter: {
          end: findcol.end || null,
          filterMeasure: oldset.filterSet.filterValue,
          showMeasure: findcol.selected || false,
          start: findcol.start || null,
          filterType,
        },
        dataFormat: {
          countUnit: (oldset.styleSet && oldset.styleSet.numberunit) || 'none',
          unitSuffix: (finditem && finditem.unit) || '',
          format: x.format || {
            digit: null,
            percent: false,
            thousands: true,
          },
        },
        rename: {
          originalValue: '',
          renameValue: x.title || x.name,
        },
      }
    })

    //  隐藏未知
    const oldhideUnknown = (oldset && oldset.filterSet && oldset.filterSet.hideUnknown) || false

    let newgroups = parameter.groups
      .map((x, i) => {
        const xfullAlias = x.eventID ? `${x.eventID}_${x.category}_${x.code}` : `${x.category}_${x.code}`
        const findgroupset = groups.find(s => s.fullAlias.includes(xfullAlias))
        if (findgroupset) {
          return {
            alias: 'g' + i,
            fullAlias: x.fullAlias,
            usage: 'Group',
            hideUnknown: oldhideUnknown,
            rename: {
              originalValue: '',
              renameValue: (findgroupset && findgroupset.title) || findgroupset.name,
            },
            groupformat: findgroupset.groupformat || [],
            dataType: findgroupset.dataType,
          }
        }
      })
      .filter(x => x)

    // 如果没有占比方式切开启了占比率 说明是旧卡片 转为占比方式 整体占比 占比显示 合并显示
    let newStyleSet = JSON.parse(JSON.stringify(oldset.styleSet))
    if (newStyleSet && newStyleSet.enableOccupation && !newStyleSet.hasOwnProperty('compareMethod')) {
      newStyleSet.compareMethod = true
      newStyleSet.isOccupationMerge = true
    }

    const newsetting = {
      analysisVersion: '3.0',
      nameCN: oldset.nameCN,
      nameEN: oldset.nameEN,
      type: oldset.type,
      styleSet: newStyleSet,
      themeSet: oldset.themeSet,
      propGroupSet: {
        props: newprops,
        groups: newgroups,
      },
    }

    return newsetting
  },
  oldParamToNewParam(que) {
    const parameter = que.parameter || que.search
    let newparam = parameter
    // 事件指标
    if (parameter && parameter.events) {
      let sequence = 0
      parameter.events = parameter.events.map(x => {
        if (x.type == 'Expression') {
          const newexpression = {
            ...x.expression,
            sequence: sequence++,
          }
          return { type: x.type, expression: newexpression }
        } else {
          x.measures = x.measures.map(m => {
            return { ...m, sequence: sequence++ }
          })
          return x
        }
      })
    }
    // 筛选条件
    if (parameter && parameter.filter) {
      const filters = newparam.filter.conditions.map(x => {
        return {
          operator: 'and',
          conditions: [x],
        }
      })
      newparam.filter = {
        operator: newparam.filter.operator,
        filters,
      }
    }
    // 排序
    if (parameter && parameter.paging) {
      const orders = [
        {
          index: 0,
          usage: 'Measure',
          direction: parameter.paging.direction,
        },
      ]
      parameter.paging = {
        mode: parameter.paging.mode,
        orders,
        top: parameter.paging.top,
        value: parameter.paging.value,
      }
    }

    return newparam
  },
  // 新版卡片 切换旧版数据转化
  newSetToOldSet(que) {
    const parameter = que.parameter || que.search
    const oldset = que.setting || que.settings
    const props = (oldset.propGroupSet && oldset.propGroupSet.props) || []
    const groups = (oldset.propGroupSet && oldset.propGroupSet.groups) || []
    const newprops = props.map(x => {
      let findexpre = ''
      if (x.alias.includes('f')) {
        const fidx = x.alias.split('f')[1]
        parameter.events.forEach((evt, evtidx) => {
          if (evt.type == 'Expression' && ((evt.sequence && evt.sequence == fidx) || evtidx == fidx)) {
            findexpre = evt
          }
        })
      }
      return {
        alias: x.alias,
        fullAlias: x.fullAlias,
        usage: 'Measure',
        format: x.dataFormat.format,
        title: findexpre ? findexpre.expression.title : x.rename.renameValue,
      }
    })
    const newgroups = groups.map(x => {
      return {
        alias: x.alias,
        fullAlias: x.fullAlias,
        usage: 'Group',
        title: x.rename.renameValue,
        groupformat: x.groupformat,
        dataType: x.dataType,
      }
    })

    // 隐藏未知 如果有部分开启 则 hideUnknown 为true
    const hashideUnknown = groups.find(x => x.hideUnknown)
    // 开启筛选 如果有部分开启 则 filterValue 为true
    const filterValue = props.find(x => x.dataFilter.filterMeasure)
    const filterSet = {
      codes: null,
      columns: props.map(x => {
        return {
          alias: x.alias,
          fullAlias: x.fullAlias,
          usage: 'Measure',
          filterCode: x.alias,
          name: x.rename.renameValue,
          selected: x.dataFilter.showMeasure,
          start: x.dataFilter.start,
          end: x.dataFilter.end,
        }
      }),
      filterValue: filterValue ? true : false,
      hideUnknown: groups.length && hashideUnknown ? true : false,
    }
    const newsetting = {
      analysisVersion: '2.0',
      nameCN: oldset.nameCN,
      nameEN: oldset.nameEN,
      type: oldset.type,
      styleSet: oldset.styleSet,
      themeSet: oldset.themeSet,
      propSet: {
        props: newprops,
        groups: newgroups,
      },
      filterSet,
    }
    return newsetting
  },
  // 新版卡片 切换旧版数据转化
  newParamToOldParam(que) {
    const parameter = que.parameter || que.search
    let newparam = parameter
    // 如果新版的 过滤条件有多层 置空
    if (parameter.filter && parameter.filter.filters) {
      const filters = parameter.filter.filters
      const findmore = filters.find(x => x.conditions && x.conditions.length > 1)
      if (findmore && filters.length > 1) {
        newparam.filter = null
      } else {
        let conditions = []
        filters.forEach(x => {
          conditions = conditions.concat(x.conditions)
        })
        newparam.filter = { operator: parameter.filter.operator, conditions } || null
      }
    }
    // 排序 排序 或者事件大于1 或者有对比 为空
    if (parameter.paging && parameter.paging.orders) {
      const orders = parameter.paging.orders
      if (orders.length > 1 || parameter.events.length > 1 || parameter.contrastType != 'Current') {
        newparam.paging = null
      } else {
        newparam.paging.direction = orders[0].direction
        if (newparam.paging.orders) {
          delete newparam.paging.orders
        }
      }
    }

    return newparam
  },
  // settings设置 旧卡片兼容
  initOldSettings() {},
  // 得到新 setting 每次查询当前settings里是不是有
  initNewSetting(_this, isSearch) {
    const oldPropss = _this.chartoption?.chartSetting?.propGroupSet?.props || []
    const oldGroups = _this.chartoption?.chartSetting?.propGroupSet?.groups || []
    const props = _this.measuresList.map((x, i) => {
      x.sequence = i
      let alias = ''
      alias = x.code === 'Expression' ? 'f' + i : 'm' + i
      if (!isSearch && x.fullAlias && _this.chartoption && _this.chartoption.searchRes) {
        const findrescol = _this.chartoption.searchRes.columns.find(c => c.fullAlias == x.fullAlias)
        if (findrescol) {
          alias = findrescol.alias
        }
      }
      const findcol = oldPropss.find(c => {
        if (x.fullAlias) {
          return c.fullAlias == x.fullAlias
        } else {
          const isid = !x.id || c.eventID == x.id || c.eventID == 120001
          const isaggregation = !c.aggregation || (c.aggregation && c.aggregation == x.aggregation)
          const istarget = !c.target || (c.target && c.target == x.target)
          const istitle = (c.title || (c.rename && c.rename.originalValue)) == (x.operateObj && x.operateObj.originalValue)
          if (x.code == 'Expression') {
            return isid && alias == c.newalias && ((c.usage == x.usage && isaggregation && istarget) || (istitle && isaggregation && istarget))
          } else {
            return isid && ((c.code == x.code && c.usage == x.usage && isaggregation && istarget) || (istitle && isaggregation && istarget))
          }
        }
      })
      return {
        alias,
        id: x.id,
        code: x.code,
        aggregation: x.operateObj.aggregation,
        target: x.operateObj.target,
        newalias: x.code === 'Expression' ? 'f' + i : 'm' + i,
        fullAlias: x.fullAlias || (findcol && findcol.fullAlias) || '',
        usage: 'Measure',
        dataFormat: {
          format: x.operateObj.format,
          countUnit: x.operateObj.countUnit,
          unitSuffix: x.operateObj.unitSuffix,
        },
        dataFilter: {
          showMeasure: x.operateObj.showMeasure,
          filterMeasure: x.operateObj.filterMeasure,
          filterType: x.operateObj.filterType,
          start: x.operateObj.start,
          end: x.operateObj.end,
        },
        rename: {
          renameValue: x.operateObj.renameValue,
          originalValue: x.operateObj.originalValue,
        },
      }
    })
    const groups = _this.groupsList.map((x, i) => {
      let alias = ''
      alias = 'g' + i
      if (!isSearch && x.fullAlias && _this.chartoption && _this.chartoption.searchRes) {
        const findrescol = _this.chartoption.searchRes.columns.find(c => c.fullAlias == x.fullAlias)
        if (findrescol) {
          alias = findrescol.alias
        }
      }
      const findcol = oldGroups.find(c => {
        if (x.fullAlias) {
          return c.fullAlias == x.fullAlias
        } else {
          const isid = !x.id || c.eventID == x.id || c.eventID == 120001
          return (
            isid &&
            ((c.code == x.code && c.usage == x.usage) || (c.title || (c.rename && c.rename.originalValue)) == (x.operateObj && x.operateObj.originalValue))
          )
        }
      })
      return {
        alias,
        code: x.code,
        privateID: x.privateID,
        newalias: 'g' + i,
        fullAlias: x.fullAlias || (findcol && findcol.fullAlias) || '',
        usage: 'Group',
        hideUnknown: x.operateObj.hideUnknown,
        rename: {
          renameValue: x.operateObj.renameValue,
          originalValue: x.operateObj.originalValue,
        },
        groupformat: x.operateObj.groupformat || [],
        dataType: x.dataType,
      }
    })
    const propGroupSet = {
      props,
      groups,
    }
    return propGroupSet
  },
  getMetaProperty(item, param) {
    const eventid = (item && item.fullAlias && item.fullAlias.split('_')[0]) || ''
    if (!eventid) return
    const findevtparam = param.events.find(x => x.id == eventid)
    if (!findevtparam) return
    const findmea = findevtparam.measures.find(x => {
      let codes = findevtparam.id
      if (x.category) {
        codes += '_' + x.category
      }
      codes += '_' + x.code
      if (x.aggregation) {
        codes += '_' + x.aggregation
      }
      return item.fullAlias.toLowerCase() == codes.toLowerCase()
    })
    if (!findmea) return

    let findevent = ''
    store.state.behaviorMeta.find(x => {
      findevent = x.events.find(evt => evt.id == eventid)
      return findevent
    })
    let allFields = [...(findevent.fixedMeasures || []), ...(findevent.targetMeasures || [])]
    findevent.propertyGroups.forEach(x => (allFields = allFields.concat(x.properties)))
    const findfield = allFields.find(x => x.code == findmea.code)
    return { ...findfield, ...findmea, id: findevent.id }
  },
  // 查询到结果后 更新 setting
  searchEndSetting(_this, chartOption) {
    const { chartSetting, searchRes } = chartOption
    const columns = searchRes.columns
    const propGroupSet = chartSetting.propGroupSet
    const { props, groups } = propGroupSet

    props.forEach(x => {
      const findcol = columns.find(c => {
        const isid = !x.id || c.eventID == x.id || c.eventID == 120001
        const isaggregation =
          (!x.aggregation && !c.aggregation) ||
          (c.aggregation && c.aggregation == x.aggregation) ||
          (c.fullAlias && c.fullAlias.includes('_' + x.aggregation.toLowerCase()))
        const istarget = (!x.target && !c.target) || (c.target && c.target == x.target) || (c.fullAlias && c.fullAlias.includes('_' + x.target))
        const istitle = c.title == (x.rename && x.rename.originalValue)
        if (x.fullAlias) {
          const isfullAlias = c.fullAlias == x.fullAlias
          if (x.code == 'Expression') {
            return isfullAlias || (isid && x.alias == c.alias && ((c.usage == x.usage && isaggregation && istarget) || (istitle && isaggregation && istarget)))
          } else {
            return isfullAlias || (isid && ((c.code == x.code && c.usage == x.usage && isaggregation && istarget) || (istitle && isaggregation && istarget)))
          }
        } else {
          if (x.code == 'Expression') {
            return isid && x.alias == c.alias && ((c.usage == x.usage && isaggregation && istarget) || (istitle && isaggregation && istarget))
          } else {
            return isid && ((c.code == x.code && c.usage == x.usage && isaggregation && istarget) || (istitle && isaggregation && istarget))
          }
        }
      })
      if (findcol) {
        x.fullAlias = findcol.fullAlias
        x.eventID = findcol.eventID
        if (x.code != 'Expression') {
          x.code = findcol.code
        }
      }
    })
    groups.forEach(x => {
      const findgroup = columns.find(c => c.alias == x.alias)
      if (findgroup) {
        x.fullAlias = findgroup.fullAlias
      }
    })
    // 更新分组显示列表
    _this.Event.$emit('seachend-change-props', props)
    _this.Event.$emit('seachend-change-groups', groups)
  },
}

export default searchJs
