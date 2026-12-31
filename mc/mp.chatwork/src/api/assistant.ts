import request from '@/utils/request'
const api = '/api/assistant/'
const apiDify = '/api/mkassist/'
import type { ResData } from './types/assistant'
// 获取所有商场
export function getOrderConfigApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'workOrderConfig/getByMallId',
    data,
  })
}
export function getCustomerComplaintApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'workOrderConfig/getCustomerComplain',
    data,
  })
}
export function saveCustomerComplainApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'workOrderConfig/saveCustomerComplain',
    data,
    returnOrigin: true,
  })
}
export function saveWorkOrderConfigApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'workOrderConfig/save',
    data,
    returnOrigin: true,
  })
}
export function updateCustomerComplainApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'workOrderConfig/update/customerComplain',
    data,
  })
}
export function getUserListByMidApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'user/getAllUserListByMid',
    data,
  })
}
export function getAllUserListByMidForwardApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'user/getAllUserListByMidForward',
    data,
  })
}
export function getPageListApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'workOrder/getPageList',
    data: { ...data, noNeedMallId: true },
  })
}
//查询工单详情
export function getByIdApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'workOrder/getById',
    data,
  })
}

//下载附件
export function downLoadAttachmentApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'workOrder/downLoadAttachment',
    data,
    responseType: 'arraybuffer',
    returnOrigin: true,
  })
}
//下载附件
export function commonDownLoadAttachmentApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: apiDify + 'api/chat/downLoadAttachment',
    data,
    responseType: 'arraybuffer',
    returnOrigin: true,
  })
}

//处理工单
export function workOrderhandleApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'workOrder/handle',
    data,
    returnOrigin: true,
  })
}

//导出工单
export function workOrderExportApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'workOrder/export',
    data,
  })
}

//认领工单
export function workOrderClaimApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'workOrder/claim',
    data,
  })
}

//获取会员等级
export function getCardLevelApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'user/cardLevel',
    data,
  })
}

//导出消息列表
export function difyMessageExportApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: apiDify + 'difyMessage/export',
    data,
    returnOrigin: true,
  })
}

//获取消息列表
export function difyMessageListApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: apiDify + 'difyMessage/getMessageList',
    data,
  })
}

export function getDifySettingsApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: apiDify + 'difyMessage/getDifySettings',
    data,
  })
}

export function addOrEditDifyApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: apiDify + 'difyMessage/addOrEditDify',
    data,
    returnOrigin: true,
  })
}

export function orderCreateApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'workOrder/create',
    data,
    returnOrigin: true,
  })
}

export function userQueryApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'user/query',
    data,
  })
}

export function getUserInfoApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: '/api/user/MemberServiceDesk/MemberSearch',
    data,
  })
}

export function getMessageListApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'message/getPageList',
    data,
  })
}

// 获取客服下拉列表
export function getKfDownListApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: apiDify + '/difyManualInfo/getManualInfoForOperateList',
    data,
  })
}

// 客服转接
export function kfTransferApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: apiDify + 'difyManualInfo/changeManualInfo',
    data,
    returnOrigin: true,
  })
}
// 获取关联账号列表
export function getUserAccountListByMidApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: apiDify + 'difyManualInfo/getUserListByMid',
    data,
    returnOrigin: true,
  })
}
// 获取人工信息列表
export function getManualInfoListApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: apiDify + 'difyManualInfo/getManualInfoList',
    data,
    returnOrigin: true,
  })
}
// 根据id删除坐席
export function seatDeleteApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: apiDify + 'difyManualInfo/delete',
    data,
    returnOrigin: true,
  })
}
// 获取单个人工信息
export function getManualInfoApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: apiDify + 'difyManualInfo/getManualInfo',
    data,
    returnOrigin: true,
  })
}
// 更新个人信息
export function updateManualInfoApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: apiDify + 'difyManualInfo/updateManualInfo',
    data,
    returnOrigin: true,
  })
}
// 新增人工信息
export function addManualInfoApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: apiDify + 'difyManualInfo/addManualInfo',
    data,
    returnOrigin: true,
  })
}
// 获取基础配置
export function getBasicConfigurationApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: apiDify + 'basicConfiguration/getConfiguration',
    data,
    returnOrigin: true,
  })
}
// 新增/编辑基础配置
export function saveOrUpdateConfigurationApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: apiDify + 'basicConfiguration/saveOrUpdateConfiguration',
    data,
    returnOrigin: true,
  })
}
