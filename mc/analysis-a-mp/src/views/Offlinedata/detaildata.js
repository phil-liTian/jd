export const inquireList = [
  {
    label: '用户明细',
    value: 'EntityProperty',
  },
  {
    label: '事件明细',
    value: 'EventProperty',
  },
  {
    label: '用户明细 + 事件指标',
    value: 'EventMeasuresGroupByEntity',
  },
]

export const detailjs = {
  initParam(attributeMeta, event) {
    const firstlist = attributeMeta.find(x => x.code == event.code)
    // const firstentities = firstlist.entities[0]
    const firstentities = firstlist.entities.find(x => x.code == '_uid')
    let groups = [
      {
        code: firstentities.code,
        dataType: firstentities.dataType,
        category: firstentities.category,
      },
    ]

    let search = {
      target: 'EntityProperty',
      category: 'user',
      groups: groups,
    }
    return search
  },
  // 事件信息
  initSegmentParam(segmentMeta, item) {
    let firstEvent = {}
    let firstProperties = {}
    if (item) {
      firstEvent = item[0]
      const properties = firstEvent.propertyGroups.find(x => x.groupCode == 'event').properties
      // firstProperties = properties[0]
      firstProperties = properties.find(x => x.code == 'event_id')
    } else {
      let allEvents = []
      segmentMeta.eventGroups.forEach(x => {
        allEvents = allEvents.concat(x.events)
      })
      firstEvent = allEvents.find(x => {
        const evt = x.propertyGroups.find(p => p.groupCode == 'event')
        return evt.properties && evt.properties.length > 0
      })
      const properties = firstEvent.propertyGroups.find(p => p.groupCode == 'event').properties
      // firstProperties = properties[0]
      firstProperties = properties.find(x => x.code == 'event_id')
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
    }
    return eventopts
  },
  // 事件指标
  initTargetParam(segmentMeta, event) {
    const firstlist = detailjs.getMeasuresList(segmentMeta, event)
    let measures = firstlist.measures.map(m => {
      let codes = m.code
      return {
        code: codes[0],
        dataType: m.dataType,
        category: m.category,
        aggregation: codes.length > 1 ? codes[1] : null,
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
  getMeasuresList(segmentMeta, event) {
    let allEvents = []
    segmentMeta.eventGroups.forEach(x => {
      allEvents = allEvents.concat(x.events)
    })
    const firstEvent = allEvents.find(x => {
      const evt = x.propertyGroups.find(p => p.groupCode == 'event')
      return event ? x.id == event.id : evt && evt.properties && evt.properties.length > 0
    })
    const firstProperties = firstEvent.propertyGroups.find(p => p.groupCode == 'event').properties
    const measur = firstProperties[0]
    let list = {
      id: firstEvent.id,
      name: firstEvent.name,
      measures: [
        {
          code: measur.aggregations && measur.aggregations.length > 0 ? [measur.code, measur.aggregations[0].code] : [measur.code],
          dataType: measur.dataType,
          category: measur.category,
          aggregation: measur.aggregations,
        },
      ],
      options: firstProperties,
      popVisible: false,
    }
    return list
  },
  contrastFilter(segmentMeta, searchParam, curfilter) {
    // 切换事件 筛选满足条件的 筛选条件
    let allEvents = []
    segmentMeta.eventGroups.forEach(x => {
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
