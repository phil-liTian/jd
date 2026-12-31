import storGlobal from '@/stores/global'
import behaviorJs from './behaviorJs'
import attributeJs from './attributeJs'
import segmentBehaviorJs from './segmentBehaviorJs'
import segmentAttributeJs from './segmentAttributeJs'
import templateBehaviorJsJs from './templateBehaviorJsJs'
import templateScatterBehaviorJsJs from './templateScatterBehaviorJsJs'

/**
 * 元数据相关工具函数
 * 用于处理事件元数据的获取和缓存
 */

let metadataJs = {
  ensureHasDetail(event, param) {
    const state = storGlobal()
    // 不同事件源 数据结构不一样
    if (param.source == 'behavior') {
      return behaviorJs.ensureEventHasDetail(event, state.behaviorMeta)
    } else if (param.source == 'attribute') {
      const code = (event && event.code) || param.eventIds[0]
      const findItem = state.attributeMeta.find((c) => c.code == code)
      return attributeJs.ensureAttributeHasDetail(findItem, state.attributeMeta)
    } else if (param.source == 'segmentbehavior') {
      return segmentBehaviorJs.ensureEventHasDetail(event, state.segmentMeta.eventGroups)
    } else if (param.source == 'segmententity') {
      return segmentAttributeJs.ensureAttributeHasDetail(event, state.segmentMeta.categories)
    } else if (param.source == 'template') {
      return templateBehaviorJsJs.ensureEventHasDetail(event, state.tempBehaviorMeta)
    } else if (param.source == 'scatter') {
      return templateScatterBehaviorJsJs.ensureEventHasDetail(event, state.scatterMeta)
    }
  },
}
export default metadataJs
