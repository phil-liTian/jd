import storeGlobal from '@/stores/global'
const globalStore = storeGlobal()
import bus from '@/plugin/bus'
const filterJs = {
  setDatas({ data, element, ele, formData }) {
    console.log(ele.category)
    if (ele.category === 'event') {
      data.children = getEventData({ data, ele, formData })
    } else if (ele.category === 'entity') {
      data.children = getEntityData({ data, ele, formData })
    } else if (ele.category == 'behavior') {
      data.children = getBehaviorData({ data, ele, formData, isBookmark: true })
    } else if (ele.category == 'attribute') {
      data.children = getEntityData({ data, ele, formData, isBookmark: true })
    } else if (ele.category == 'template') {
      data.children = getTemplateData({ data, ele, formData, isBookmark: true })
    } else if (ele.category == 'segment') {
      data.children = getSegmentData({ data, ele, formData, isBookmark: true })
    }
    return data
  },
  // 获取事件
  getEvent(id) {
    const behaviorMeta = globalStore.behaviorMeta
    let findevent = ''
    behaviorMeta.find((x) => {
      findevent = x.events.find((evt) => evt.id == id)
      return findevent
    })
    return findevent
  },
  // 获取实体事件
  getEntityEvent(code) {
    const attributeMeta = globalStore.attributeMeta
    let findevent = attributeMeta.find((x) => x.code == code)
    return findevent
  },
  // 获取分群事件
  getSegmentEvent(code) {
    const segmentMeta = globalStore.segmentMeta
    let findevent = segmentMeta.categories.find((x) => x.code == code)
    return findevent
  },

  // 模板数据处理
  initTemplateData(allGroupData, nodedata, filterDataType) {
    const entityCategorys = globalStore.entityCategorys
    let filterGroupData = []
    filterGroupData = allGroupData
      .map((x) => {
        const newchild = x.child
          .map((c) => {
            const newxproperties = c.properties.filter((p) => p.dataType == filterDataType)
            return {
              ...c,
              properties: newxproperties,
            }
          })
          .filter((c) => c.properties.length && c.groupCode != 'event')
        return {
          ...x,
          child: newchild,
        }
      })
      .filter((x) => x.child.length)
    let allProperties = []
    let allPropertiesCodes = []
    filterGroupData.forEach((x) => {
      x.child.forEach((c) => {
        c.properties.forEach((p) => {
          if (!allPropertiesCodes.includes(p.code)) {
            allPropertiesCodes.push(p.code)
            allProperties.push(p)
          }
        })
      })
    })
    let newData = []
    entityCategorys.forEach((x) => {
      const filterItem = allProperties.filter((c) => c.category == x.code)
      if (filterItem && filterItem.length) {
        const item = {
          groupName: x.name,
          child: [
            {
              groupCode: 'entity',
              groupName: '实体属性',
              properties: filterItem,
            },
          ],
        }
        newData.push(item)
      }
    })
    return newData
  },
}

function getEventData({ data, ele, formData, isBookmark }) {
  const childDefinition = JSON.parse(ele.definition)
  let childData = data.children || []
  childDefinition.parameter.events?.forEach((x) => {
    const findevent = filterJs.getEvent(x.id)
    let item = {
      id: x.id,
      key: ele.id,
      parentId: data.id,
      wholeId: ele.id,
      label: isBookmark ? ele.name : findevent.name,
      // value: findevent.code,
      eventIds: [x.id],
      source: ele.category,
      measure: {},
    }
    const findreport = formData.reportRelate.find((r) => r.id == data.id)
    if (findreport) {
      const findDataSets = findreport.dataSets.find((y) => y.id === ele.id)
      if (findDataSets) {
        const findCondition = findDataSets.prefilter.conditions[0]
        item.measure = {
          showname: '',
          operator: findCondition.dataType === 'Date' ? 'day_between' : 'in',
          mode: findCondition.mode,
          dataType: findCondition.dataType,
          category: findCondition.category,
          code: findCondition.code,
        }
      }
    }
    childData.push(item)
  })
  return childData
}

function getEntityData({ data, ele, formData, isBookmark }) {
  const childDefinition = JSON.parse(ele.definition)
  let childData = data.children || []
  const findevent = filterJs.getEntityEvent(childDefinition.parameter.category)
  let item = {
    id: findevent.code,
    key: ele.id,
    parentId: data.id,
    wholeId: ele.id,
    label: isBookmark ? ele.name : findevent.name,
    // value: findevent.code,
    eventIds: [findevent.code],
    source: ele.category,
    measure: {},
  }
  const findreport = formData.reportRelate.find((r) => r.id == data.id)
  if (findreport) {
    const findDataSets = findreport.dataSets.find((y) => y.id === ele.id)
    if (findDataSets) {
      const findCondition = findDataSets.prefilter.conditions[0]
      item.measure = {
        showname: '',
        operator: findCondition.dataType === 'Date' ? 'day_between' : 'in',
        mode: findCondition.mode,
        dataType: findCondition.dataType,
        category: findCondition.category,
        code: findCondition.code,
      }
    }
  }
  childData.push(item)
  return childData
}
function getBehaviorData({ data, ele, formData, isBookmark }) {
  const childDefinition = JSON.parse(ele.definition)
  let childData = data.children || []

  const ids = childDefinition.parameter.events.map((x) => x.id)
  let item = {
    id: ele.id,
    key: ele.id,
    parentId: data.id,
    wholeId: ele.id,
    label: ele.name,
    // value: 'bookmark',
    eventIds: ids,
    source: ele.category,
    measure: {},
  }
  const findreport = formData.reportRelate.find((r) => r.id == data.id)
  if (findreport) {
    const findDataSets = findreport.dataSets.find((y) => y.id === ele.id)
    if (findDataSets) {
      const findCondition = findDataSets.prefilter.conditions[0]
      item.measure = {
        showname: '',
        operator: findCondition.dataType === 'Date' ? 'day_between' : 'in',
        mode: findCondition.mode,
        dataType: findCondition.dataType,
        category: findCondition.category,
        code: findCondition.code,
      }
    }
  }
  childData.push(item)
  return childData
}
// 模板分析 筛选器
// 从事件 分布 漏斗 路径 筛选 组件内找事件实体属性，并注意筛选组件内设置
function getTemplateData({ data, ele, formData, isBookmark }) {
  const childDefinition = JSON.parse(ele.definition)
  let childData = data.children || []
  const components = childDefinition.parameter.components
  const { code, usage } = childDefinition.parameter
  // 事件
  let ids: any = []
  const findScatter = components.filter((x) => ['Event', 'Scatter', 'Funnel', 'Path'].includes(x.type))
  findScatter.forEach((x) => {
    x.events &&
      x.events.forEach((c) => {
        ids.push(c.id)
      })
  })
  const filters = components.filter((x) => x.type == 'Filter')
  // 如果筛选数据源是 事件
  const findFilterEvent = filters.filter((x) => x.source == 'Event')
  findFilterEvent.forEach((x) => {
    ids = ids.concat(x.eventCode)
  })

  // 如果筛选数据源是 实体
  const findFilterEntity = filters.filter((x) => x.source == 'Entity')
  let entitys: any = []
  findFilterEntity.forEach((x) => {
    const findDef = globalStore.templateList.find((t) => t.code == code)
    if (findDef) {
      const findComp = findDef.definition.components.find((c) => c.code == x.code)
      if (findComp.settings.eventCode) {
        entitys = entitys.concat(findComp.settings.eventCode)
      }
    }
  })

  let item = {
    id: ele.id,
    key: ele.id,
    parentId: data.id,
    wholeId: ele.id,
    label: ele.name,
    eventIds: ids,
    source: ele.category,
    templateUsage: usage,
    templateCode: code,
    templateFilterEntity: entitys,
    measure: {},
  }
  const findreport = formData.reportRelate.find((r) => r.id == data.id)
  if (findreport) {
    const findDataSets = findreport.dataSets.find((y) => y.id === ele.id)
    if (findDataSets) {
      const findCondition = findDataSets.prefilter.conditions[0]
      item.measure = {
        showname: '',
        operator: findCondition.dataType === 'Date' ? 'day_between' : 'in',
        mode: findCondition.mode,
        dataType: findCondition.dataType,
        category: findCondition.category,
        code: findCondition.code,
      }
    }
  }
  childData.push(item)
  return childData
}
function getSegmentData({ data, ele, formData, isBookmark }) {
  const childDefinition = JSON.parse(ele.definition)
  let childData = data.children || []
  const findevent = filterJs.getSegmentEvent(childDefinition.parameter.category)
  let item = {
    id: findevent.code,
    key: ele.id,
    parentId: data.id,
    wholeId: ele.id,
    label: isBookmark ? ele.name : findevent.name,
    eventIds: [findevent.code],
    source: ele.category,
    measure: {},
  }
  const findreport = formData.reportRelate.find((r) => r.id == data.id)
  if (findreport) {
    const findDataSets = findreport.dataSets.find((y) => y.id === ele.id)
    if (findDataSets) {
      const findCondition = findDataSets.prefilter.conditions[0]
      item.measure = {
        showname: '',
        operator: findCondition.dataType === 'Date' ? 'day_between' : 'in',
        mode: findCondition.mode,
        dataType: findCondition.dataType,
        category: findCondition.category,
        code: findCondition.code,
      }
    }
  }
  childData.push(item)
  return childData
}

export default filterJs
