import { request } from '@/utils/request'

const baseUrl = process.env.VUE_APP_CustomV3

/**
 * 查询身份展示配置列表（含可用身份类型）
 */
export function getIdentityDisplayConfigList(data) {
  return request({
    url: baseUrl + '/ZHGJT/GetIdentityConfigList',
    method: 'post',
    data
  })
}

/**
 * 保存身份展示配置
 */
export function saveIdentityDisplayConfig(data) {
  return request({
    url: baseUrl + '/ZHGJT/SaveIdentityConfig',
    method: 'post',
    data
  })
}

/**
 * 删除身份展示配置
 */
export function deleteIdentityDisplayConfig(data) {
  return request({
    url: baseUrl + '/ZHGJT/DeleteIdentityConfig',
    method: 'post',
    data
  })
}

/**
 * 查询可用身份类型（供新增选择）
 */
export function getAvailableIdentityTypes(data) {
  return request({
    url: baseUrl + '/ZHGJT/GetAvailableIdentityTypes',
    method: 'post',
    data
  })
}
