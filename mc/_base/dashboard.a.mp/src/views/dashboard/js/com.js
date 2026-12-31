import store from '@/store'
import metadataJs from '@/script/metadataModules/index.js'

let comJs = {
  async getgroupData(param, nextcard, usage, is) {
    const state = store.state
    let groupData = []
    // 不同事件源 数据结构不一样
    // 事件 属性 分群
    if (param.source == 'behavior') {
      const metadata = JSON.parse(JSON.stringify(state.behaviorMeta))
      param.eventIds = getBehaviorEventIds(nextcard)
      groupData = await behaviorData(param, metadata, usage)
    } else if (param.source == 'entity') {
      const codes = state.attributeMeta.map(x => x.code)
      if (codes && codes.length) {
        const promises = codes.map(async x => {
          let findItem = state.attributeMeta.find(c => c.code == x)
          if (findItem) {
            await metadataJs.ensureHasDetail(findItem, { source: 'attribute' })
          }
        })
        await Promise.all(promises)
      }
      const metadata = JSON.parse(JSON.stringify(state.attributeMeta))
      param.eventIds = getEntityEventIds(nextcard)
      groupData = attributeData(param, metadata, usage)
    } else if (param.source == 'template') {
      const behametadata = JSON.parse(JSON.stringify(state.behaviorMeta))
      const attrmetadata = JSON.parse(JSON.stringify(state.attributeMeta))
      groupData = await templateData(param, nextcard, behametadata, attrmetadata, usage)
    } else if (param.source == 'segmentbehavior') {
      const metadata = JSON.parse(JSON.stringify(state.segmentMeta.eventGroups))
      groupData = await behaviorData(param, metadata, usage)
    } else if (param.source == 'segmententity') {
      const metadata = JSON.parse(JSON.stringify(state.segmentMeta.categories))
      groupData = attributeData(param, metadata, usage)
    }

    return groupData
  },
}
//事件
async function behaviorData(param, metadata, usage) {
  metadata.forEach(x => {
    x.events.forEach(metaEvent => {
      if (metaEvent.propertyGroups) {
        metaEvent.propertyGroups.forEach(propertyGroup => {
          propertyGroup.properties = propertyGroup.properties.filter(p => p.usages.includes(usage))
        })
      }
    })
  })
  //所有事件 根据已选事件id 得到事件
  let dats = []
  let allEvent = []
  metadata.forEach(x => {
    allEvent = allEvent.concat(x.events)
  })

  const eventIds = param.eventIds || []
  let events = allEvent.filter(x => {
    return eventIds.includes(x.id)
  })

  if (events.length == 0) return dats

  // 并行处理所有事件，确保每个事件都有详细信息
  events = await Promise.all(events.map(event => metadataJs.ensureHasDetail(event, { source: 'behavior' })))

  if (events.length === 1) {
    let g = {
      groupName: events[0].name,
      child: events[0].propertyGroups,
    }
    dats.push(g)
  } else {
    let pub1 = events[0].propertyGroups[0].properties
    let pub2 = events[0].propertyGroups[1].properties
    for (let i = 1; i < events.length; i++) {
      pub1 = pub1.filter(item => events[i].propertyGroups[0].properties.some(e => e.code === item.code && e.name === item.name))
      pub2 = pub2.filter(item => events[i].propertyGroups[1].properties.some(e => e.code === item.code && e.name === item.name))
    }
    let g = {
      groupName: '公有属性',
      child: [
        {
          groupCode: 'event',
          groupName: '事件属性',
          properties: pub1,
        },
        {
          groupCode: 'entity',
          groupName: '实体属性',
          properties: pub2,
        },
      ],
    }
    dats.push(g)
    events.forEach(item => {
      let pres = item.propertyGroups
      pres[0].properties = pres[0].properties.filter(item => !pub1.some(e => e.code === item.code))
      pres[1].properties = pres[1].properties.filter(item => !pub2.some(e => e.code === item.code))

      let p = {
        id: item.id,
        groupName: item.name,
        child: pres,
      }
      dats.push(p)
    })
  }

  return dats
}
//属性
function attributeData(param, metadata, usage) {
  metadata.forEach(x => {
    if (x.entities) {
      x.entities = x.entities.filter(p => p.usages.includes(usage))
    }
  })

  let dats = []
  const eventIds = param.eventIds || []
  const events = metadata.filter(x => {
    return eventIds.includes(x.code)
  })
  if (events.length === 1) {
    let g1 = {
      groupName: events[0].name,
      child: [
        {
          groupCode: 'entity',
          properties: events[0].entities,
        },
      ],
    }
    dats.push(g1)
  } else {
    let pub1 = events[0] && events[0].entities
    for (let i = 1; i < events.length; i++) {
      pub1 = pub1.filter(item => events[i].entities.some(e => e.code === item.code && e.name === item.name))
    }
    let g2 = {
      groupName: events[0].name,
      child: [
        {
          groupCode: 'entity',
          properties: pub1,
        },
      ],
    }
    dats.push(g2)
    events.forEach(item => {
      let pres = item.entities
      pres = pres.filter(item => !pub1.some(e => e.code === item.code))

      let p = {
        id: item.code,
        groupName: item.name,
        child: [
          {
            groupCode: 'entity',
            properties: pres,
          },
        ],
      }
      dats.push(p)
    })
  }

  return dats
}
// 模板
async function templateData(param, nextcard, behametadata, attrmetadata, usage) {
  const definition = JSON.parse(nextcard.definition)
  const components = definition.parameter.components

  let groupData = []
  const event = components.filter(x => ['Event', 'Funnel', 'Path', 'Scatter'].includes(x.type))

  if (event && event.length > 0) {
    let eventids = []
    event.forEach(x => {
      if (x.events) {
        const ids = x.events.map(e => e.id)
        eventids = eventids.concat(ids)
      }
    })
    param.eventIds = eventids
    groupData = await behaviorData(param, behametadata, usage)
  }
  return groupData
}

// 获取behavior 事件id
function getBehaviorEventIds(nextcard) {
  const definition = JSON.parse(nextcard.definition)
  const ids = definition.parameter.events.map(x => x.id)
  return ids
}
function getEntityEventIds(nextcard) {
  const definition = JSON.parse(nextcard.definition)
  const ids = [definition.parameter.category]
  return ids
}

export default comJs
