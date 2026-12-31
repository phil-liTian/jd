import request from '@/utils/request'
import type { SaveLabelForm, DelSourcesRequest, LabelModel } from './etypes'

/**
 * 获取商品标签列表
 * GET /api/shopping/Label/GetLabels
 * CMSAPIUrlConfig.Label_GetLabels = "Label/GetLabels"
 */
export function LabelGetLabelsAPI(params: { mallId: number }): Promise<any> {
  return request({
    url: '/api/shopping/Label/GetLabels',
    method: 'get',
    params
  })
}

/**
 * 获取图片素材列表
 * GET /api/shopping/Label/GetSources
 * CMSAPIUrlConfig.Label_GetSources = "Label/GetSources"
 */
export function LabelGetSourcesAPI(params: { mallId: number }): Promise<any> {
  return request({
    url: '/api/shopping/Label/GetSources',
    method: 'get',
    params
  })
}

/**
 * 添加图片素材
 * POST /api/shopping/Label/AddSource
 * CMSAPIUrlConfig.Label_AddSource = "Label/AddSource"
 */
export function LabelAddSourceAPI(data: { mallId: number; imgUrl: string }): Promise<any> {
  return request({
    url: '/api/shopping/Label/AddSource',
    method: 'post',
    data
  })
}

/**
 * 删除图片素材
 * POST /api/shopping/Label/DelSources
 * CMSAPIUrlConfig.Label_DelSources = "Label/DelSources"
 */
export function LabelDelSourcesAPI(data: DelSourcesRequest): Promise<any> {
  return request({
    url: '/api/shopping/Label/DelSources',
    method: 'post',
    data
  })
}

/**
 * 更新标签状态
 * POST /api/shopping/Label/UpdateLabelStatus
 * CMSAPIUrlConfig.Label_UpdateLabelStatus = "Label/UpdateLabelStatus"
 */
export function LabelUpdateLabelStatusAPI(data: { Id: number; status: number }): Promise<any> {
  return request({
    url: '/api/shopping/Label/UpdateLabelStatus',
    method: 'post',
    data
  })
}

/**
 * 新增或修改标签
 * POST /api/shopping/Label/AddOrUpdate
 * CMSAPIUrlConfig.Label_AddOrUpdate = "Label/AddOrUpdate"
 */
export function LabelAddOrUpdateAPI(data: SaveLabelForm): Promise<any> {
  return request({
    url: '/api/shopping/Label/AddOrUpdate',
    method: 'post',
    data
  })
}