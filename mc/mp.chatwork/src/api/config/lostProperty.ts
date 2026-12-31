import type { IApiConfig } from '../types'

export const GetLostPropertyListConfig: IApiConfig = {
  author: 'ext.dongshiyou1',
  url: '/lostProperty/getClassifyPageList',
  method: 'post',
}

export const SaveCateManagementConfig: IApiConfig = {
  author: 'ext.dongshiyou1',
  url: '/lostProperty/createClassify',
  method: 'post',
}

export const UpdateCateManagementStatusConfig: IApiConfig = {
  author: 'ext.dongshiyou1',
  url: '/lostProperty/changeClassifyStatus',
  method: 'post',
}

export const CheckCateHasOrderConfig: IApiConfig = {
  author: 'ext.dongshiyou1',
  url: '/lostProperty/checkClassifiedOrders',
  method: 'post',
}
