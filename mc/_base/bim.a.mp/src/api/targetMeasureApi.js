import request from '@/utils/request'

export function getTargetMeasure(params) {
  return request({
    url: '/targetMeasure',
    method: 'get',
    params: params,
  })
}

export function getTargetMeasures(data) {
  return request({
    url: '/targetMeasure/list',
    method: 'post',
    data: data,
  })
}

export function addTargetMeasure(data) {
  return request({
    url: '/targetMeasure',
    method: 'post',
    data: data,
  })
}

export function updateTargetMeasure(data) {
  return request({
    url: '/targetMeasure',
    method: 'put',
    data: data,
  })
}

export function deleteTargetMeasure(params) {
  return request({
    url: '/targetMeasure',
    method: 'delete',
    params: params,
  })
}

export function validateNameCN(params) {
  return request({
    url: '/targetMeasure/validate/NameCN',
    method: 'get',
    params: params,
  })
}

export function validateNameEN(params) {
  return request({
    url: '/targetMeasure/validate/NameEN',
    method: 'get',
    params: params,
  })
}

export function getTargetMeasureDetails(data) {
  return request({
    url: '/targetMeasure/detail/list',
    method: 'post',
    data: data,
  })
}

export function deleteTargetMeasureDetail(data) {
  return request({
    url: '/targetMeasure/detail',
    method: 'delete',
    data: data,
  })
}

export function addTargetMeasureDetail(data) {
  return request({
    url: '/targetMeasure/detail',
    method: 'post',
    data: data,
  })
}

export function updateTargetMeasureDetail(data) {
  return request({
    url: '/targetMeasure/detail',
    method: 'put',
    data: data,
  })
}

export function targetMeasureDetailValidate(data) {
  return request({
    url: '/targetMeasure/validate/detail',
    method: 'post',
    data: data,
  })
}

export function getProjectGroups() {
  return request({
    url: '/projectGroup/options?ignoreAuth=false',
    method: 'get',
  })
}

export function getMalls(params) {
  return request({
    url: '/targetMeasure/malls',
    method: 'get',
    params,
  })
}

export function checkfile(data) {
  return request({
    url: '/targetMeasure/file/check',
    method: 'post',
    data: data,
  })
}

export function saveFile(data) {
  return request({
    url: '/targetMeasure/file/save',
    method: 'post',
    data: data,
  })
}
