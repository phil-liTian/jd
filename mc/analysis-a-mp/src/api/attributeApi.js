import request from '@/utils/request'

//实体元数据
export function getAttrMetadata() {
  return request({
    url: '/attribute/metadata',
    method: 'get',
  })
}
//属性分析（元数据定义 - 实体明细）
export function getAttrMetadataDetail(entityCode) {
  return request({
    url: `/attribute/metadata/entity/${entityCode}`,
    method: 'get',
  })
}
//模板事件元数据
export function getTempBehaviorMetadata() {
  return request({
    url: '/template/behavior/metadata',
    method: 'get',
  })
}
// 模板分析（元数据定义 - 事件明细）
export function getTempBehaviorMetadataDetail(eventID) {
  return request({
    url: `/template/behavior/metadata/event/${eventID}`,
    method: 'get',
  })
}

//模板分布元数据
export function getScatterMetadata() {
  return request({
    url: '/template/scatter/metadata',
    method: 'get',
  })
}
//模板分布元数据 （元数据定义 - 事件明细）
export function getScatterMetadataDetail(eventID) {
  return request({
    url: `/template/scatter/metadata/event/${eventID}`,
    method: 'get',
  })
}

//查询
export function getAttributeSearch(params, data) {
  return request({
    url: '/attribute/search',
    data: data,
    params: params,
  })
}
