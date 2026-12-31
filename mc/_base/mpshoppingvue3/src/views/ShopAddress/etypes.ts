// 商户地址类型定义

export interface SearchForm {
  mallID?: number
  shopID?: number
  groupID?: number
  pageIndex?: number
  pageSize?: number
}

export interface ShopAddress {
  id: number
  mallID: number
  shopID?: number
  groupID?: number
  contact: string
  mobile?: string
  phone?: string
  provinceID?: number
  province?: string
  cityID?: number
  city?: string
  districtID?: number
  district?: string
  townID?: number
  town?: string
  address: string
}

export interface Region {
  id: number
  name: string
  code?: string
}

export interface FormData {
  id: number
  mallID: number
  shopID?: number
  groupID?: number
  contact: string
  mobile?: string
  phone_1?: string
  phone_2?: string
  phone_3?: string
  provinceID?: number
  cityID?: number
  districtID?: number
  townID?: number
  address: string
}