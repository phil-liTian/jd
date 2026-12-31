import store from '@/store'
import { getLabelEventMetadataDetail } from '@/api/bi'
import { getGroupLabelEventMetadata } from '@/api/tagtree'

/**
 *
 *  元数据 ---------------------------------- 事件分析
 *
 */
let labelBehaviorJs = {
  // 获取事件详情并更新到 behaviorMeta
  async fetchEventDetail(eventId) {
    try {
      const urlParams = new URLSearchParams(window.location.search)
      const isGroupLabel = urlParams.get('isGroupLabel')
      const res =
        isGroupLabel == 'true' ? await getGroupLabelEventMetadata(eventId) : await getLabelEventMetadataDetail(eventId, isGroupLabel == 'true' ? true : false)
      if (res.data) {
        // 更新 store 中的事件详情
        store.commit('setLabelEventDetail', {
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
    if (labelBehaviorJs.hasEventDetail(event)) {
      return event
    }
    // 尝试从 behaviorMeta 中获取最新数据
    const storeEvent = labelBehaviorJs.findEventInBehaviorMeta(event.id, behaviorMeta)
    if (storeEvent && labelBehaviorJs.hasEventDetail(storeEvent)) {
      return storeEvent
    }
    // 获取详情
    await labelBehaviorJs.fetchEventDetail(event.id)
    // 重新从 behaviorMeta 中获取更新后的事件
    const updatedEvent = labelBehaviorJs.findEventInBehaviorMeta(event.id, behaviorMeta)
    return updatedEvent || event
  },
  // 确保多个事件都有完整详情，批量获取缺失的详情
  async ensureEventsHaveDetails(eventIds, behaviorMeta) {
    if (!eventIds || eventIds.length === 0 || !behaviorMeta) return
    const eventIdsNeedingDetails = []
    // 检查哪些事件需要获取详情
    for (const eventId of eventIds) {
      const event = labelBehaviorJs.findEventInBehaviorMeta(eventId, behaviorMeta)
      if (!event) {
        console.warn(`事件 ID ${eventId} 在 behaviorMeta 中未找到`)
        continue
      }
      if (!labelBehaviorJs.hasEventDetail(event)) {
        eventIdsNeedingDetails.push(eventId)
      }
    }
    // 批量获取缺失的事件详情
    if (eventIdsNeedingDetails.length > 0) {
      const promises = eventIdsNeedingDetails.map(eventId => labelBehaviorJs.fetchEventDetail(eventId))
      await Promise.all(promises)
    }
  },

  // 检查事件是否包含完整的详情信息
  hasEventDetail(event) {
    if (!event) return false
    return !!((event.propertyGroups && event.propertyGroups.length > 0) || (event.fixedMeasures && event.fixedMeasures.length))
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

export default labelBehaviorJs
