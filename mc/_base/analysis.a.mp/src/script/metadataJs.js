import store from '@/store'
import { getBehaviorMetadataDetail, getSegmentEventDetail, getSegmentEntityDetail } from '@/api/bi'
import { getAttrMetadataDetail } from '@/api/attributeApi'

/**
 * 元数据相关工具函数
 * 用于处理事件元数据的获取和缓存
 */

/**
 *
 *  元数据 ---------------------------------- 事件分析
 *
 */
let behaviorJs = {
  // 获取事件详情并更新到 behaviorMeta
  async fetchEventDetail(eventId) {
    try {
      const res = await getBehaviorMetadataDetail(eventId)
      if (res.data) {
        // 更新 store 中的事件详情
        store.commit('setEventDetail', {
          eventId,
          eventDetail: res.data,
        })
        return res.data
      }
      return null
    } catch (error) {
      console.error(`获取事件 ${eventId} 详情失败:`, error)
      throw error
    }
  },
  // 保单个事件有完整详情，如果没有则获取
  async ensureEventHasDetail(event, behaviorMeta) {
    if (behaviorJs.hasEventDetail(event)) {
      return event
    }
    // 尝试从 behaviorMeta 中获取最新数据
    const storeEvent = behaviorJs.findEventInBehaviorMeta(event.id, behaviorMeta)
    if (storeEvent && behaviorJs.hasEventDetail(storeEvent)) {
      return storeEvent
    }
    // 获取详情
    await behaviorJs.fetchEventDetail(event.id)
    // 重新从 behaviorMeta 中获取更新后的事件
    const updatedEvent = behaviorJs.findEventInBehaviorMeta(event.id, behaviorMeta)
    return updatedEvent || event
  },
  // 确保多个事件都有完整详情，批量获取缺失的详情
  async ensureEventsHaveDetails(eventIds, behaviorMeta) {
    if (!eventIds || eventIds.length === 0 || !behaviorMeta) return
    const eventIdsNeedingDetails = []
    // 检查哪些事件需要获取详情
    for (const eventId of eventIds) {
      const event = behaviorJs.findEventInBehaviorMeta(eventId, behaviorMeta)
      if (!event) {
        console.warn(`事件 ID ${eventId} 在 behaviorMeta 中未找到`)
        continue
      }
      if (!behaviorJs.hasEventDetail(event)) {
        eventIdsNeedingDetails.push(eventId)
      }
    }
    // 批量获取缺失的事件详情
    if (eventIdsNeedingDetails.length > 0) {
      const promises = eventIdsNeedingDetails.map(eventId => behaviorJs.fetchEventDetail(eventId))
      await Promise.all(promises)
    }
  },

  // 检查事件是否包含完整的详情信息
  hasEventDetail(event) {
    if (!event) return false
    return !!((event.propertyGroups && event.propertyGroups.length > 0) || event.fixedMeasures)
  },
  // 从 behaviorMeta 中查找事件
  findEventInBehaviorMeta(eventId, behaviorMeta) {
    if (!behaviorMeta || !eventId) return null
    for (const group of behaviorMeta) {
      const event = group.events.find(ev => ev.id === eventId)
      if (event) return event
    }
    return null
  },
}

/**
 *
 *  元数据 ---------------------------------- 属性分析
 *
 */
let attributeJs = {
  // 获取事件详情并更新到 attributeMeta
  async fetchAttributeDetail(code) {
    try {
      const res = await getAttrMetadataDetail(code)
      if (res.data) {
        store.commit('setAttributeDetail', {
          code,
          eventDetail: res.data,
        })
        return res.data
      }
      return null
    } catch (error) {
      throw error
    }
  },
  // 保单个事件有完整详情，如果没有则获取
  async ensureAttributeHasDetail(event, attributeMeta) {
    if (event && !!(event.entities || event.fixedMeasures)) {
      return event
    }
    // 尝试从 attributeMeta 中获取最新数据
    const storeEvent = attributeJs.findAttributeInAttributeMeta(event.code, attributeMeta)
    if (event && !!(event.entities || event.fixedMeasures)) {
      return storeEvent
    }
    // 获取详情
    await attributeJs.fetchAttributeDetail(event.code)
    // 重新从 attributeMeta 中获取更新后的事件
    const updatedEvent = attributeJs.findAttributeInAttributeMeta(event.code, attributeMeta)
    return updatedEvent || event
  },
  // 确保多个事件都有完整详情，批量获取缺失的详情
  async ensureAttributesHaveDetails(eventIds, attributeMeta) {
    if (!eventIds || eventIds.length === 0 || !attributeMeta) return
    const eventIdsNeedingDetails = []
    // 检查哪些事件需要获取详情
    for (const eventId of eventIds) {
      const event = attributeJs.findAttributeInAttributeMeta(eventId, attributeMeta)
      if (!event) {
        console.warn(`事件 ID ${eventId} 在 attributeMeta 中未找到`)
        continue
      }
      if (!(event && !!(event.entities || event.fixedMeasures))) {
        eventIdsNeedingDetails.push(eventId)
      }
    }
    // 批量获取缺失的事件详情
    if (eventIdsNeedingDetails.length > 0) {
      const promises = eventIdsNeedingDetails.map(eventId => attributeJs.fetchAttributeDetail(eventId))
      await Promise.all(promises)
    }
  },
  // 从 attributeMeta 中查找事件
  findAttributeInAttributeMeta(code, attributeMeta) {
    if (!attributeMeta || !code) return null
    return attributeMeta.find(ev => ev.code === code)
  },
}

let metadataJs = {
  ensureHasDetail(event, param) {
    const state = store.state
    // 不同事件源 数据结构不一样
    if (param.source == 'behavior') {
      return behaviorJs.ensureEventHasDetail(event, state.behaviorMeta)
    } else if (param.source == 'attribute') {
      const code = (event && event.code) || param.eventIds[0]
      return attributeJs.ensureAttributeHasDetail({ code }, state.attributeMeta)
    } else if (param.source == 'segmentbehavior') {
      const metadata = JSON.parse(JSON.stringify(state.segmentMeta.eventGroups))
    } else if (param.source == 'segmententity') {
      const metadata = JSON.parse(JSON.stringify(state.segmentMeta.categories))
    } else if (param.source == 'labelbehavior') {
      const metadata = JSON.parse(JSON.stringify(state.labelMeta.eventGroups))
    } else if (param.source == 'labelentity') {
      const metadata = JSON.parse(JSON.stringify(state.labelMeta.categories))
    } else if (param.source == 'feature') {
      const metadata = JSON.parse(JSON.stringify(state.featureMeta.eventGroups))
    }
  },
}
export default metadataJs
