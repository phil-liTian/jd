import { LocationQueryValue } from 'vue-router'
export interface DataInfo {
  mallId: number
}

export interface savePrivacyFieldsInfo {
  id: string
  appId: string | LocationQueryValue[]
  mallId: number
  miniAppId: number
  miniAppType: number
  contractList: { contractAddress: string; contractType: number }[]
  privacyFieldList: { privacyFieldContext: string; privacyFieldType: number }[]
  updater?: string
  updaterId?: number
}

export interface savePrivacyAgreementInfo {
  id: string
  appId: string | LocationQueryValue[]
  mallId: number
  miniAppId: number
  miniAppType: number
  privacyContent: string
  customPrivacyType: number
  privacyType: number
  updater?: string
  updaterId?: number
}

export interface getPrivacySettingInfo {
  appId: string | LocationQueryValue[]
  mallId: number
  miniAppType: number
}

/**
 * @Author: fdb
 * @Date: 2021-11-22 16:39:50
 * @Desc: 平台协议管理列表数据
 * @Params: 平台协议管理列表数据
 */
export interface DataItem {
  cardLevel: number
  code: string
  groupId: number
  id: number
  isDefault: boolean
  memberPoolId: number
  title: string
}
/**
 * @Author: fdb
 * @Date: 2021-11-22 16:39:28
 * @Desc: 平台协议管理列表返回数据
 * @Params: 平台协议管理列表返回数据
 */
export interface ResAgreeInfo {
  m: number
  d: { bizCode: number; msg: string; data: Array<DataItem> }
  e: string
}

export interface RequestInfo {
  url: string
  method?: string
  data: { [prop: string]: any }
}

/**
 * @Author: fdb
 * @Date: 2021-11-24 20:35:39
 * @Desc: Element ui抛出的文件对象数据
 */
export interface EleFileInfo {
  name: string
  percentage: number
  raw: File
  size: number
  status: string
  uid: number
}

export interface memberConfiguresListInfo {
  bizStatus: number
  mallId: number
  privilegeType: number
  showTimeBegin: string
  showTimeEnd: string
  title: string
}

export interface memberCategoryListInfo {
  bizStatus: number
  mallId: number
  title: string
}

export interface memberConfiguresUpdateSortNo {
  id: number
  mallId: number
  sortNo: number
}
export interface memberConfiguresUpdateBizStatus {
  id: number
  mallId: number
  bizStatus: number
}

export interface memberCards {
  mallId: number
}