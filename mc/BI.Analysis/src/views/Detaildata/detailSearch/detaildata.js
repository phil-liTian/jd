export const inquireList = [
  {
    label: '实体明细',
    value: 'EntityProperty',
  },
  {
    label: '事件明细',
    value: 'EventProperty',
  },
  {
    label: '实体明细 + 事件明细',
    value: 'EventMeasuresGroupByEntity',
  },
]

export const detailjs = {
  initParam(attributeMeta, event) {
    const firstlist = attributeMeta.find(x => x.code == event.code)
    // const firstentities = firstlist.entities[0]
    const finditem = categories.find(x => x.code == event.code)
    const uniqueID = finditem && finditem.uniqueID
    let firstentities = null
    if (uniqueID) {
      firstentities = firstlist.entities.find(x => x.code == uniqueID)
    }
    if (!firstentities) {
      firstentities = firstlist.entities[0]
    }
    let groups = [
      {
        code: firstentities.code,
        dataType: firstentities.dataType,
        category: firstentities.category,
      },
    ]
    let search = {
      target: 'EntityProperty',
      category: event.code,
      groups: groups,
    }
    return search
  },
  // 事件信息
  initSegmentParam(behaviorMeta, item) {
    let firstEvent = {}
    let firstProperties = {}
    if (item) {
      firstEvent = item[0]
      const properties = firstEvent.propertyGroups.find(x => x.groupCode == 'event').properties
      // firstProperties = properties[0]
      firstProperties = properties.find(x => x.code == 'event_id') || properties[0]
    } else {
      let allEvents = []
      behaviorMeta.forEach(x => {
        allEvents = allEvents.concat(x.events)
      })
      firstEvent = allEvents.find(x => {
        const evt = x.propertyGroups.find(p => p.groupCode == 'event')
        return evt.properties && evt.properties.length > 0
      })
      const properties = firstEvent.propertyGroups.find(p => p.groupCode == 'event').properties
      // firstProperties = properties[0]
      firstProperties = properties.find(x => x.code == 'event_id') || properties[0]
    }
    let groups = [
      {
        code: firstProperties.code,
        dataType: firstProperties.dataType,
        category: firstProperties.category,
      },
    ]
    const eventopts = {
      events: [
        {
          id: firstEvent.id,
        },
      ],
      groups,
      event: firstEvent,
    }
    return eventopts
  },
  // 事件指标
  initTargetParam(behaviorMeta, params, eventsList) {
    const firstlist = detailjs.getMeasuresList(behaviorMeta, '', params, eventsList)
    let measures = firstlist.measures.map(m => {
      return {
        code: m.code,
        dataType: m.dataType,
        category: m.category,
        aggregation: m.aggregation,
      }
    })
    let events = [
      {
        id: firstlist.id,
        measures: measures,
      },
    ]
    return events
  },
  getMeasuresList(behaviorMeta, event, params, eventsList) {
    let allEvents = []
    if (eventsList) {
      allEvents = eventsList
    } else {
      behaviorMeta.forEach(x => {
        const filterevts = x.events.filter(evt => evt.actors.includes(params.category))
        allEvents = allEvents.concat(filterevts)
      })
    }
    const firstEvent = allEvents.find(x => {
      const evt = x.propertyGroups.find(p => p.groupCode == 'event')
      return event ? x.id == event.id : evt && evt.properties && evt.properties.length > 0
    })
    const firstProperties = firstEvent.propertyGroups.find(p => p.groupCode == 'event').properties.filter(x => x.usages.includes('Measure'))
    const measur = firstProperties[0]
    let aggregations = measur.aggregations
    let showname = measur.name
    if (aggregations && aggregations[0]) {
      const findAgg = aggregations[0]
      showname = measur.name + '的' + findAgg && findAgg.name
    }

    let list = {
      id: firstEvent.id,
      name: firstEvent.name,
      measures: [
        {
          code: measur.code,
          showname,
          dataType: measur.dataType,
          category: measur.category,
          aggregation: aggregations && aggregations[0] && aggregations[0].code,
        },
      ],
      options: firstProperties,
      popVisible: false,
    }
    return list
  },
  contrastFilter(behaviorMeta, searchParam, curfilter) {
    // 切换事件 筛选满足条件的 筛选条件
    let allEvents = []
    behaviorMeta.forEach(x => {
      allEvents = allEvents.concat(x.events)
    })
    if (curfilter) {
      let ids = []
      if (searchParam.target == 'EventProperty') {
        ids = [searchParam.events[0].id]
      }
      if (searchParam.target == 'EventMeasuresGroupByEntity') {
        ids = searchParam.eventstarget.map(x => x.id)
      }

      const curevent = allEvents.filter(x => ids.includes(x.id))
      let properties = []
      curevent.forEach(c => {
        const eventProperties = c.propertyGroups.find(p => p.groupCode == 'event')
        if (eventProperties) {
          properties = properties.concat(eventProperties.properties)
        }
      })
      const pCodes = properties.map(p => p.code)
      let filter = curfilter
      const conditions = curfilter.conditions.filter(x => {
        if (x.eventID) {
          return ids.includes(x.eventID) && pCodes.includes(x.code)
        } else {
          return pCodes.includes(x.code)
        }
      })
      if (conditions && conditions.length > 0) {
        filter.conditions = conditions
        return filter
      } else {
        return null
      }
    } else {
      return null
    }
  },
  // 获取事件中包含的 actors
  getEventActors(behaviorMeta) {
    let actors = []
    behaviorMeta.forEach(x => {
      x.events.forEach(e => {
        if (e.actors) {
          actors = actors.concat(e.actors)
        }
      })
    })
    const newactors = [...new Set(actors)]
    return newactors
  },

  getParams(_this) {
    // 用户信息
    const userinfo = _this
    // 事件信息

    // 事件指标
    let param = {
      target: _this.searchParam.target,
      category: _this.searchParam.category,
    }

    return param
  },
}
export const categories = [
  {
    code: 'user',
    uniqueID: '_uid',
  },
  {
    code: 'shop',
    uniqueID: '_shop_id',
  },
  {
    code: 'activity',
    uniqueID: '_activity_mid',
  },
  {
    code: 'cvr',
    uniqueID: 'coupon_mid',
  },
  {
    code: 'product',
    uniqueID: 'pt_mid',
  },
  {
    code: 'groupon',
    uniqueID: 'groupon_mid',
  },
]
