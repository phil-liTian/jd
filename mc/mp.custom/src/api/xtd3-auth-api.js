import { request } from '@/utils/request'

const baseUrl = process.env.VUE_APP_CustomV3

/**
 * 社区身份认证审核列表
 * 适配 customTableV2 组件所需的 response.d.data.data / totalCount 结构
 */
export function queryAuthPage(data) {
  return request({
    url: baseUrl + '/Xtd3IdentityAuth/QueryPage',
    method: 'post',
    data
  }).then(res => {
    if (res.m == 1 && res.d && res.d.data) {
      // 后端返回 list/total，组件期望 data/totalCount，做一次字段映射
      res.d.data.data = res.d.data.list || []
      res.d.data.totalCount = res.d.data.total || 0
    }
    return res
  })
}

/**
 * 审核操作（通过/拒绝）
 */
export function auditAuth(data) {
  return request({
    url: baseUrl + '/Xtd3IdentityAuth/Audit',
    method: 'post',
    data
  })
}

/**
 * 认证详情
 */
export function getAuthDetail(data) {
  return request({
    url: baseUrl + '/Xtd3IdentityAuth/GetDetail',
    method: 'post',
    data
  })
}

/**
 * 解除认证
 */
export function revokeAuth(data) {
  return request({
    url: baseUrl + '/Xtd3IdentityAuth/Revoke',
    method: 'post',
    data
  })
}

/**
 * 操作日志查询
 */
export function queryAuthLog(data) {
  return request({
    url: baseUrl + '/Xtd3IdentityAuth/QueryLog',
    method: 'post',
    data
  })
}
