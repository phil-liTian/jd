import { LocationQueryValue } from 'vue-router'
export interface DataInfo {
  mallId: number
}

export interface DataItem {
  cardLevel: number
  code: string
  groupId: number
  id: number
  isDefault: boolean
  memberPoolId: number
  title: string
}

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

export interface EleFileInfo {
  name: string
  percentage: number
  raw: File
  size: number
  status: string
  uid: number
}
