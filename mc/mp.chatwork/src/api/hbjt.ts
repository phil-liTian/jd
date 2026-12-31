/*
 * @Author: phil
 * @Date: 2025-05-23 17:18:25
 */
import request from '@/utils/request'
import type { IAreaListParams } from './types/area'
import type { BaseResp, LostArticleRegistrationResp, SearchTypeParams } from './types/hbjt'
import { hbciapi as api } from './config'
// 获取地点列表
function requestGetAreaList (data: IAreaListParams): Promise<unknown> {
  return request({
    url: api + '/area/getAreaList',
    data,
  })
}

function requestPostExportAreaList (data: IAreaListParams): Promise<unknown> {
  return request({
    url: api + '/area/exportAreaList',
    data,
  })
}

// 新建/保存服务区
function requestPostSaveArea (data): Promise<unknown> {
  return request({
    url: api + '/area/createArea',
    method: 'post',
    data,
  })
}
// 失物招领-获取失物招分页列表
function requestPostGetLostArticle (data: SearchTypeParams): Promise<BaseResp<LostArticleRegistrationResp[]>> {
  return request({
    url: api + '/lostProperty/getLostArticleRegistrationRecordPageList',
    method: 'post',
    data,
  })
}

function requestGetLbsMapSuggestion (data) {
  return request({
    url: api + '/lbs/map/suggestion',
    data,
  })
}

export default {
  name: 'hbjtRequest',
  requestGetAreaList,
  requestPostExportAreaList,
  requestPostSaveArea,
  requestPostGetLostArticle,
  requestGetLbsMapSuggestion,
}
