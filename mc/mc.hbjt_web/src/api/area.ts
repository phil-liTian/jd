/*
 * @Author: phil
 * @Date: 2025-05-29 16:16:10
 */
import request from '@/utils/request'
import type { IAreaListParams, IAreaListResponse } from './types/area'
import { GetAreaConfig, PostSaveAreaConfig, PostUpdateAreaStatusConfig, PostGetAreaDetailConfig, PostExportAreaConfig, PostSynchronizeArea } from './config/area'
import { hbciapi as api } from './config'
// 地点管理相关接口
// const api = '/hbciapi/hbci'
// 获取地点列表
export function requestGetAreaList(data: IAreaListParams, extraData = { showLoading: true }): Promise<IAreaListResponse> {
  return request({
    url: api + GetAreaConfig.url,
    method: GetAreaConfig.method,
    data,
    extraData,
  })
}

function requestPostExportAreaList(data: IAreaListParams): Promise<unknown> {
  return request({
    url: api + PostExportAreaConfig.url,
    data,
  })
}

// 新建/保存服务区
function requestPostSaveArea(data): Promise<unknown> {
  return request({
    url: api + PostSaveAreaConfig.url,
    method: PostSaveAreaConfig.method,
    data,
  })
}

// 修改地点状态
function requestPostUpdateAreaStatus(data): Promise<unknown> {
  return request({
    url: api + PostUpdateAreaStatusConfig.url,
    method: PostUpdateAreaStatusConfig.method,
    data,
  })
}

// 获取地点详情
function requestGetAreaDetail(data): Promise<unknown> {
  return request({
    url: api + PostGetAreaDetailConfig.url,
    method: PostGetAreaDetailConfig.method,
    data,
  })
}

// 同步服务区列表
function requestPoseSyncAreaList(data) {
  return request({
    url: api + PostSynchronizeArea.url,
    method: PostSynchronizeArea.method,
    data
  })
}

export default {
  name: 'areaRequest',
  requestGetAreaList,
  requestPostExportAreaList,
  requestPostSaveArea,
  requestPostUpdateAreaStatus,
  requestGetAreaDetail,
  requestPoseSyncAreaList
}
