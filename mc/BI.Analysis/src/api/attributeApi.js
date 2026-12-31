import request from '@/utils/request'

//实体元数据
export function getAttrMetadata() {
  return request({
    url: '/attribute/metadata',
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
//模板分布元数据
export function getScatterMetadata() {
  return request({
    url: '/template/scatter/metadata',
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
