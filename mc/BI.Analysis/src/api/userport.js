import request from '@/utils/request'

//属性分析数据
export function getAttrDashboards(data) {
  return request({
    url: '/Dashboard/attributebookmarks',
    method: 'get',
    data,
  })
}

// 自定义属性元数据
export function getFeatureMetadata() {
  return request({
    url: '/feature/metadata',
    method: 'get',
  })
}
// 自定义属性列表
export function getFeatureList() {
  return request({
    url: '/feature',
    method: 'get',
  })
}
// 新建自定义属性
export function postFeature(data) {
  return request({
    url: '/feature',
    method: 'post',
    data,
  })
}
// 更新自定义属性
export function putFeature(data) {
  return request({
    url: '/feature',
    method: 'put',
    data,
  })
}
// 删除自定义属性
export function deleteFeature(data) {
  return request({
    url: '/feature',
    method: 'delete',
    data,
  })
}

// 获取自定义属性
export function getFeature(id) {
  return request({
    url: '/feature/' + id,
    method: 'get',
  })
}

// 个人详情自定义属性
export function getUserFeature(params) {
  return request({
    url: '/user/feature',
    method: 'get',
    params,
  })
}
