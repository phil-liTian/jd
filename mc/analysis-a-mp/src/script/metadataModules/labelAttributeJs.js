import store from '@/store'
import { getLabelEntityMetadataDetail } from '@/api/bi'
import { getGroupLabelEntityMetadata } from '@/api/tagtree'

/**
 * 元数据相关工具函数
 * 用于处理事件元数据的获取和缓存
 */

/**
 *
 *  元数据 ---------------------------------- 属性分析
 *
 */
let labelAttributeJs = {
  // 获取事件详情并更新到 attributeMeta
  async fetchAttributeDetail(code) {
    try {
      const urlParams = new URLSearchParams(window.location.search)
      const isGroupLabel = urlParams.get('isGroupLabel')
      const res =
        isGroupLabel == 'true' ? await getGroupLabelEntityMetadata(code) : await getLabelEntityMetadataDetail(code, isGroupLabel == 'true' ? true : false)
      if (res.data) {
        store.commit('setLabelAttributeDetail', {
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
    if (event && !!((event.entities && event.entities.length) || (event.fixedMeasures && event.fixedMeasures.length))) {
      return event
    }
    // 尝试从 attributeMeta 中获取最新数据
    const storeEvent = labelAttributeJs.findAttributeInAttributeMeta(event.code, attributeMeta)
    if (event && !!((event.entities && event.entities.length) || (event.fixedMeasures && event.fixedMeasures.length))) {
      return storeEvent
    }
    // 获取详情
    await labelAttributeJs.fetchAttributeDetail(event.code)
    // 重新从 attributeMeta 中获取更新后的事件
    const updatedEvent = labelAttributeJs.findAttributeInAttributeMeta(event.code, attributeMeta)
    return updatedEvent || event
  },
  // 确保多个事件都有完整详情，批量获取缺失的详情
  async ensureAttributesHaveDetails(eventIds, attributeMeta) {
    if (!eventIds || eventIds.length === 0 || !attributeMeta) return
    const eventIdsNeedingDetails = []
    // 检查哪些事件需要获取详情
    for (const eventId of eventIds) {
      const event = labelAttributeJs.findAttributeInAttributeMeta(eventId, attributeMeta)
      if (!event) {
        console.warn(`事件 ID ${eventId} 在 attributeMeta 中未找到`)
        continue
      }
      if (!(event && !!((event.entities && event.entities.length) || (event.fixedMeasures && event.fixedMeasures.length)))) {
        eventIdsNeedingDetails.push(eventId)
      }
    }
    // 批量获取缺失的事件详情
    if (eventIdsNeedingDetails.length > 0) {
      const promises = eventIdsNeedingDetails.map(eventId => labelAttributeJs.fetchAttributeDetail(eventId))
      await Promise.all(promises)
    }
  },
  // 从 attributeMeta 中查找事件
  findAttributeInAttributeMeta(code, attributeMeta) {
    if (!attributeMeta || !code) return null
    return attributeMeta.find(ev => ev.code === code)
  },
}

export default labelAttributeJs
