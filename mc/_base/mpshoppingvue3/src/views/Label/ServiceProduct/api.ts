import request from '@/utils/request'

/**
 * 获取商品服务标签列表
 * GET /api/shopping/Label/GetServiceLabels
 */
export function getServiceLabelsAPI(params: { mallId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Label/GetServiceLabels',
    method: 'get',
    params
  })
}

/**
 * 保存商品服务标签
 * POST /api/shopping/Label/AddOrUpdate
 */
export function saveServiceLabelAPI(data: {
  Id: number
  Name: string
  Desc: string
  LabelScope: number
  Sort: string
  MallID: number
  Type: number
}): Promise<unknown> {
  return request({
    url: '/api/shopping/Label/AddOrUpdate',
    method: 'post',
    params: { mallId: data.MallID },
    data
  })
}

/**
 * 更新标签适用范围
 * POST /api/shopping/Label/UpdateLabelScope
 */
export function updateLabelScopeAPI(data: {
  Id: number
  MallID: number
  LabelScope: number
}): Promise<unknown> {
  return request({
    url: '/api/shopping/Label/UpdateLabelScope',
    method: 'post',
    params: { mallId: data.MallID },
    data
  })
}

/**
 * 更新标签状态
 * POST /api/shopping/Label/UpdateLabelStatus
 */
export function updateLabelStatusAPI(data: {
  Id: number
  status: number
  MallID?: number
}): Promise<unknown> {
  return request({
    url: '/api/shopping/Label/UpdateLabelStatus',
    method: 'post',
    params: { mallId: data.MallID },
    data
  })
}