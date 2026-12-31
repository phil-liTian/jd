import request from '@/utils/request'
const api = '/api/assistant/'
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
    returnOrigin:true,
  })
}
export function saveWorkOrderConfigApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'workOrderConfig/save',
    data,
    returnOrigin:true,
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
export function getPageListApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'workOrder/getPageList',
    data,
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
    returnOrigin:true,
  })
}



//处理工单
export function workOrderhandleApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'workOrder/handle',
    data,
    returnOrigin:true,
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
    url: api + 'difyMessage/export',
    data,
    returnOrigin: true,
  })
}

//获取消息列表
export function difyMessageListApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'difyMessage/getMessageList',
    data,
  })
}

export function getDifySettingsApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'difyMessage/getDifySettings',
    data,
  })
}

export function addOrEditDifyApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'difyMessage/addOrEditDify',
    data,
    returnOrigin:true,
  })
}

export function orderCreateApi<T = ResData>(data: any): Promise<T> {
  return request({
    url: api + 'workOrder/create',
    data,
    returnOrigin:true,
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
