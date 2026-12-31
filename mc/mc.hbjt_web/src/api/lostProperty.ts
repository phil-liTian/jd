import request from '@/utils/request'
import type {
  BaseResp,
  LostArticleRegistrationResp,
  SearchTypeParams,
  AddRegistrationParams,
  UpdateLostParams,
  CancelLostParams,
  LostParameterParams,
  UpdateRegistrationStatusParams,
} from './types/hbjt'
import { GetLostPropertyListConfig, SaveCateManagementConfig, CheckCateHasOrderConfig, UpdateCateManagementStatusConfig } from './config/lostProperty'
import type { SaveCateParams } from './types/lostProperty'
import { hbciapi as api } from './config'

// const api = '/hbciapi/hbci'

// 查询物品分类列表
function requestGetLostPropertyList(data: any): Promise<unknown> {
  return request({
    url: api + GetLostPropertyListConfig.url,
    method: GetLostPropertyListConfig.method,
    data,
  })
}

function requestPostSaveCateManagement(data: SaveCateParams): Promise<unknown> {
  return request({
    url: api + SaveCateManagementConfig.url,
    method: SaveCateManagementConfig.method,
    data,
  })
}

// 检查分类下是否有订单
function requestPostCheckCateHasOrder(data): Promise<unknown> {
  return request({
    url: api + CheckCateHasOrderConfig.url,
    method: 'post',
    data,
  })
}

// 更新物品分类状态
function requestUpdateCateManagemenStatus(data): Promise<unknown> {
  return request({
    url: api + UpdateCateManagementStatusConfig.url,
    method: 'post',
    data,
  })
}
// 失物招领-获取失物招分页列表
function requestPostGetLostArticle(data: SearchTypeParams): Promise<BaseResp<LostArticleRegistrationResp[]>> {
  return request({
    url: api + '/lostProperty/getLostArticleRegistrationRecordPageList',
    method: 'post',
    data,
  })
}
// 新增认领登记
function requestPostAddRegistration(data: AddRegistrationParams): Promise<BaseResp<unknown>> {
  return request({
    url: api + '/lostProperty/lostAndFoundRegistration',
    method: 'post',
    data,
  })
}
// 服务区下拉选项
function requestPostGetAreaList(data: any): Promise<BaseResp<unknown>> {
  return request({
    url: api + '/area/getAreaList',
    method: 'post',
    data: { ...data, areaType: 1 },
  })
}
// 物品分类下拉选项
function requestPostGetClassList(data): Promise<BaseResp<unknown>> {
  return request({
    url: api + '/lostProperty/getClassifyPageList',
    method: 'post',
    data,
  })
}

// 变更失物状态
function requestPostUpdateLost(data: UpdateLostParams): Promise<BaseResp<unknown>> {
  return request({
    url: api + '/lostProperty/updateLostArticleStatus',
    method: 'post',
    data,
  })
}

// 取消登记
function requestPostCancelLost(data: CancelLostParams): Promise<BaseResp<unknown>> {
  return request({
    url: api + '/lostProperty/cancelLostArticle',
    method: 'post',
    data,
  })
}

// 查询失物订单
function requestPostLostParameter(data: LostParameterParams): Promise<BaseResp<unknown>> {
  return request({
    url: api + '/lostProperty/getLostArticleRegistrationRecordByParameter',
    method: 'post',
    data,
  })
}
// 变更领取状态
function requestPostUpdateRegistrationStatus(data: UpdateRegistrationStatusParams): Promise<BaseResp<unknown>> {
  return request({
    url: api + '/lostProperty/updateRegistrationStatus',
    method: 'post',
    data,
  })
}
// 导出
function requestPostExportRecord(data?): Promise<BaseResp<unknown>> {
  return request({
    url: api + '/lostProperty/exportLostArticleRegistrationRecord',
    method: 'post',
    data,
  })
}
export default {
  name: 'lostRequest',
  requestGetLostPropertyList,
  requestPostSaveCateManagement,
  requestPostGetLostArticle,
  requestPostAddRegistration,
  requestPostGetAreaList,
  requestPostGetClassList,
  requestUpdateCateManagemenStatus,
  requestPostCheckCateHasOrder,
  requestPostUpdateLost,
  requestPostCancelLost,
  requestPostLostParameter,
  requestPostUpdateRegistrationStatus,
  requestPostExportRecord,
}
