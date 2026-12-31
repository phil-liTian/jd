import request from '@/utils/request'

// 节假日描述
export function getFestival(data: any) {
  return request({
    url: '/festival/description/summary',
    method: 'get',
    params: data,
  })
}

export function getTagHistoryMirrorDays(labelID: any) {
  return request({
    url: `/label/mirror/days/success?labelID=${labelID}`,
    method: 'get',
  })
}
export function getLabelOptionsForGroup(params: any) {
  return request({
    // url: `/label/options/group`,
    url: `/label/group/cascading`,
    method: 'get',
    params,
  })
}
export function getLabelMirrorOptionsForGroup(params: any) {
  return request({
    url: `/label/options/mirror/group`,
    method: 'get',
    params,
  })
}

//筛选条件
export function getFilterOption(data: any) {
  return request({
    url: '/metadata/filter/condition/option',
    method: 'post',
    data,
  })
}

export function getLabelOptionsForFilter(params: any) {
  return request({
    url: `/label/value/cascading`,
    method: 'get',
    params,
  })
}

//获取勋章
export function getMedals() {
  return request({
    url: '/label/medals',
    method: 'get',
  })
}

// 标签值获取
export function postLabelValueList(data: any) {
  return request({
    url: '/label/value/list',
    data,
  })
}
