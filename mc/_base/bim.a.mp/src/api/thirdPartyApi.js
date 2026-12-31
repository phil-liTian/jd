import request from '@/utils/request'

// 1. 分页查询第三方应用列表
export function getThirdPartyApps(params) {
  return request({
    url: '/v2/third-party-apps/list',
    method: 'post',
    data: params,
  })
}

// 2. 根据ID查询第三方应用详情
export function getThirdPartyAppDetail(id) {
  return request({
    url: `/v2/third-party-apps/${id}`,
    method: 'get',
  })
}

// 3. 查询所有启用的应用（下拉选择用）
export function getEnabledThirdPartyApps() {
  return request({
    url: '/v2/third-party-apps/enabled',
    method: 'get',
  })
}

// 4. 获取用户标识类型选项
export function getUserIdentityTypes() {
  return request({
    url: '/v2/third-party-apps/user-identity-types',
    method: 'get',
  })
}

// 5. 新增第三方应用
export function addThirdPartyApp(data) {
  return request({
    url: '/v2/third-party-apps',
    method: 'post',
    data,
  })
}

// 6. 编辑第三方应用
export function updateThirdPartyApp(data) {
  return request({
    url: '/v2/third-party-apps',
    method: 'put',
    data,
  })
}

// 7. 启用/禁用第三方应用
export function updateThirdPartyAppStatus(data) {
  return request({
    url: '/v2/third-party-apps/status',
    method: 'put',
    data,
  })
}

// 8. 检查应用名称是否已存在
export function checkThirdPartyAppName(data) {
  return request({
    url: '/v2/third-party-apps/check-name',
    method: 'post',
    data,
  })
}
