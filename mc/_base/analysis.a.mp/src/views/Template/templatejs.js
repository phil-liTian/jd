import dayjs from 'dayjs'
import { Message } from 'element-ui'
import metadataJs from '@/script/metadataModules/index.js'

async function setToParam(set, metadata, operator) {
  let param = {}
  param.code = set.code
  param.type = set.type
  if (set.type == 'Event') {
    param.events = await eventParam(set.settings.event, metadata)
    param.groups = []
    param.filter = null
  }

  if (set.type == 'Group') {
    let eventIDs = set.settings.eventCode.map(x => {
      return x.id
    })

    param.source = set.settings.datasource
    if (param.source == 'entity') {
    } else {
      param.eventIDs = eventIDs
    }
    param.groups = set.settings.defaultGroup ? groupParam(set.settings) : []
  }
  if (set.type == 'Filter') {
    let eventIDs = set.settings.eventCode.map(x => {
      return x.id
    })
    param.source = set.settings.datasource
    if (param.source == 'entity') {
    } else {
      param.eventIDs = eventIDs
    }
    param.filter = set.settings.defaultGroup ? filterParam(set.settings, operator) : null
  }
  if (set.type == 'TimePicker') {
    param.timeRange = {
      mode: 'Absolute',
      start: dayjs()
        .subtract(set.settings.defaultDate, 'days')
        .format('YYYY-MM-DD'),
      end: dayjs().format('YYYY-MM-DD'),
    }
  }
  return param
}

async function eventParam(event, metadata) {
  let events = []
  let list = {
    id: '',
    measures: [],
  }

  let allevents = []
  metadata.forEach(k => {
    allevents = allevents.concat(k.events)
  })
  let first = allevents.find(k => {
    return k.id == event.eventsCode[0]
  })
  if (!first && event.isChange) {
    Message.error('没有权限', '提示', {
      confirmButtonText: '确定',
    })
  }
  if (first) {
    first = await metadataJs.ensureHasDetail(first, { source: 'template' })

    list.id = first ? event.eventsCode[0] : ''
    let firstOptions = (first && first.fixedMeasures) || []
    let firstproperties = (first && first.propertyGroups[0].properties).filter(x => x.usages && x.usages.includes('Measure')) || []
    firstOptions = first && first.fixedMeasures.length > 0 ? firstOptions.concat(firstproperties) : firstproperties

    let measur = event.defaultTargetCode
      ? firstOptions.find(m => {
          return m.code == event.defaultTargetCode[0]
        })
      : null
    if (measur) {
      let mea = {
        code: measur.code,
        dataType: measur.dataType,
        category: measur.category,
        aggregation: measur && measur.aggregations && measur.aggregations[0] && measur.aggregations[0].code,
      }
      list.measures.push(mea)
    } else {
      list.measures = []
    }
    events.push(list)
    return events
  } else {
    events.push({ id: event.eventsCode[0] })
    return events
  }
}
function groupParam(groupset) {
  let groups = []
  groupset.defaultGroup.forEach(x => {
    let list = {
      category: x.category,
      code: x.code,
      dataType: x.dataType,
      eventID: x.eventID ? x.eventID : null,
      mode: '',
    }
    groups.push(list)
  })
  return groups
}
// eventID: x.eventID,
// code: x.code,
// mode: x.modeCode,
// operator: x.operator,
// dataType: x.dataType,
// category: x.category,
// quantity: x.operators.filter(o => o.code == x.operator)[0].quantity,
// tags: x.tags,
// values: x.values,
function filterParam(filterset, operatordata) {
  let filter = []
  filterset.defaultGroup.forEach(x => {
    let ope = operatordata.filter(k => {
      return k.dataTypes.includes(x.dataType)
    })[0].modes
    let operator = JSON.parse(JSON.stringify(ope[0].operators))

    let list = {
      eventID: x.eventID,
      code: x.code,
      mode: ope[0].modeCode,
      operator: operator[0].code,
      dataType: x.dataType,
      category: x.category,
      quantity: operator[0].quantity,
      tags: [],
      values: [],
    }
    filter.push(list)
  })
  return {
    operator: 'and',
    conditions: filter,
  }
}

export default {
  setToParam,
}
