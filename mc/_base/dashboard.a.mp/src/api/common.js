import request from '@/utils/request2'

// 节假日描述
export function getFestival(data) {
  return request({
    url: '/festival/description/summary',
    method: 'get',
    params: data,
  })
}

//筛选条件
export function getFilterOption(data) {
  return request({
    url: '/metadata/filter/condition/option',
    method: 'post',
    data,
  })
}

export function getAvailableLabels(params) {
  return request({
    url: `/label/available`,
    method: 'get',
    params,
  })
}
export function getLabelOptionsForGroup(params) {
  return request({
    url: `//label/group/cascading`,
    method: 'get',
    params,
  })
}
export function getLabelMirrorOptionsForGroup(params) {
  return request({
    url: `/label/options/mirror/group`,
    method: 'get',
    params,
  })
}
export function getLabelOptionsForFilter(params) {
  return request({
    url: `/label/value/cascading`,
    method: 'get',
    params,
  })
}

export function getTagHistoryMirrorDays(labelID) {
  return request({
    url: `/label/mirror/days/success?labelID=${labelID}`,
    method: 'get',
  })
}
//获取勋章
export function getMedals() {
  return request({
    url: '/label/medals',
    method: 'get',
  })
}

//获取分群
export function getSegmentDropdown(actor) {
  return request({
    url: '/cdp/segment/dropdown/' + actor,
    method: 'get',
  })
}
//新建分群 cdp
export function postCdpSegment(data) {
  return request({
    url: '/cdp/segment',
    data: data,
    method: 'post',
  })
}
// 标签值获取
export function postLabelValueList(data) {
  return request({
    url: '/label/value/list',
    method: 'post',
    data,
  })
}

//保存为标签 cdp
export function postCdpLabelmodel(data) {
  return request({
    url: '/labelmodel',
    data: data,
    method: 'post',
  })
}

//标签分类级联选择器
export function getCategoryCascading(params) {
  return request({
    url: '/label/category/cascading',
    method: 'get',
    params,
  })
}
