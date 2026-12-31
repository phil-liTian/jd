import request from '@/utils/request'

/**
 * 获取分销配置
 */
export function getDisConfigAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Distribution/GetDistributionConfig',
    method: 'post',
    data,
  })
}

/**
 * 获取分销活动列表
 */
export function getDisListAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Distribution/GetList',
    method: 'post',
    data,
  })
}

/**
 * 删除分销活动
 */
export function deleteDisActivityAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Distribution/Delete',
    method: 'post',
    data,
  })
}

/**
 * 上线
 */
export function onlineDisActivityAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Distribution/Online',
    method: 'post',
    data,
  })
}

/**
 * 下线
 */
export function offlineDisActivityAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Distribution/Offline',
    method: 'post',
    data,
  })
}

/**
 * 导出
 */
export function exportDisActivityAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Distribution/Export',
    method: 'post',
    data,
  })
}

/**
 * 编辑分销配置
 */
export function editDisConfigAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Distribution/EditDistributionConfig',
    method: 'post',
    data,
  })
}