import request from '@/utils/request'

// 获取事件固定指标列表
export function getEventFixedMeasure(eventID: any) {
  return request({
    url: '/measure/event/fixed?eventID=' + eventID,
    method: 'get',
  })
}
// 更新事件固定指标
export function updateEventFixedMeasure(data: any) {
  return request({
    url: '/measure/event/fixed',
    method: 'put',
    data,
  })
}

// 获取自定义事件指标列表
export function getEventCustomMeasure(eventID: any) {
  return request({
    url: '/measure/custom/event?eventID=' + eventID,
    method: 'get',
  })
}
// 新增自定义事件指标
export function postEventCustomMeasure(data: any) {
  return request({
    url: '/measure/custom/event',
    method: 'post',
    data,
  })
}

// 获取通用事件指标列表
export function getEventCommonMeasure() {
  return request({
    url: '/measure/common/event',
    method: 'get',
  })
}
// 新增通用事件指标
export function postEventCommonMeasure(data: any) {
  return request({
    url: '/measure/common/event',
    method: 'post',
    data,
  })
}

// 获取实体列表
export function getEntityActors() {
  return request({
    url: '/measure/actors',
    method: 'get',
  })
}
// 获取通用实体指标列表
export function getEntityCommonMeasure() {
  return request({
    url: '/measure/common/entity',
    method: 'get',
  })
}
// 新增通用实体指标
export function postEntityCommonMeasure(data: any) {
  return request({
    url: '/measure/common/entity',
    method: 'post',
    data,
  })
}

// 编辑指标:通用实体指标、通用事件指标、事件自定义指标
export function putMeasure(data: any) {
  return request({
    url: '/measure',
    method: 'put',
    data,
  })
}

// 删除指标:通用实体指标、通用事件指标、事件自定义指标
export function deleteMeasure(params: any) {
  return request({
    url: '/measure',
    method: 'delete',
    params,
  })
}
