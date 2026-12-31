import request from '@/utils/request'

/**
 * 获取商品标签列表视图
 * GET /api/shopping/Label/ProductView
 */
export function LabelProductViewAPI(params: { mallID: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Label/ProductView',
    method: 'get',
    params
  })
}

/**
 * 获取图片素材列表
 * GET /api/shopping/Label/GetSources
 */
export function LabelGetSourcesAPI(params: { mallID: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Label/GetSources',
    method: 'get',
    params
  })
}

/**
 * 添加图片素材
 * POST /api/shopping/Label/AddSource
 */
export function LabelAddSourceAPI(data: { mallId: number; imgUrl: string }): Promise<unknown> {
  return request({
    url: '/api/shopping/Label/AddSource',
    method: 'post',
    data
  })
}

/**
 * 删除图片素材
 * POST /api/shopping/Label/DelSources
 */
export function LabelDelSourcesAPI(data: { mallId: number; PhotoIds: number[] }): Promise<unknown> {
  return request({
    url: '/api/shopping/Label/DelSources',
    method: 'post',
    data
  })
}

/**
 * 更新标签状态
 * POST /api/shopping/Label/UpdateLabelStatus
 */
export function LabelUpdateLabelStatusAPI(data: { Id: number; status: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Label/UpdateLabelStatus',
    method: 'post',
    data
  })
}

/**
 * 保存商品标签
 * POST /api/shopping/Label/SaveLabel
 */
export function LabelSaveLabelAPI(data: { Id: number; Name: string; Photos: number[]; MallId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Label/SaveLabel',
    method: 'post',
    data
  })
}