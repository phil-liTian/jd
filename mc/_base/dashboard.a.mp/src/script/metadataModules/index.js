import store from '@/store'
import behaviorJs from './behaviorJs'
import attributeJs from './attributeJs'

/**
 * 元数据相关工具函数
 * 用于处理事件元数据的获取和缓存
 */

let metadataJs = {
  ensureHasDetail(event, param) {
    const state = store.state
    // 不同事件源 数据结构不一样
    if (param.source == 'behavior') {
      return behaviorJs.ensureEventHasDetail(event, state.behaviorMeta)
    } else if (param.source == 'attribute') {
      const code = (event && event.code) || param.eventIds[0]
      const findItem = state.attributeMeta.find(c => c.code == code)
      return attributeJs.ensureAttributeHasDetail(findItem, state.attributeMeta)
    }
  },
}
export default metadataJs
