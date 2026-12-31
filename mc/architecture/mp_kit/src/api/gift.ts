import request from './request'

export interface GiftPageListParams {
  PageIndex: number
  PageSize: number
  StartTime?: string
  EndTime?: string
  Status?: number | string
  Keyword?: string
  PayType?: number | string
  GiftType?: number | string
  SortBy?: string
  SortDirection?: string
}

export interface GiftItem {
  ID: number
  Name: string
  Status: number
  StatusName: string
  StatusExt: number
  PayType: number
  PayTypeName: string
  GiftType: number
  GiftTypeName: string
  Bonus: number
  PayMoney: number
  CouponCount: number
  ExchangedCount: number
  GiftCategoryName: string
  IsMPGift: boolean
  IsNotShowInGiftList: boolean
  OrderRank: number
  ExpressTypeName: string
  OnlineTime: string
  OfflineTime: string
  CurrentTime: string
}

export interface GiftPageListResponse {
  m: number
  d: GiftItem[]
  c: number
  e?: string
}

export function getGiftPageListApi(params: GiftPageListParams): Promise<GiftPageListResponse> {
  return request.post('/api/gift/Gift/GetGiftPageList', params)
}

// ---------- GiftCategory ----------

export interface GiftCategoryForm {
  ID: number
  Name: string
  NoShowInList: boolean
  Photo: string
  Sort: number | undefined
  Desc: string
  Shops: any[]
}

export interface ApiResponse<T = null> {
  m: number
  d: T
  e?: string
}

export function getCategoryApi(params: { ID: number | string }): Promise<ApiResponse<GiftCategoryForm>> {
  return request.post('/api/gift/GiftCategory/GetCategory', params)
}

export function updateCategoryApi(params: GiftCategoryForm): Promise<ApiResponse> {
  return request.post('/api/gift/GiftCategory/UpdateCategory', params)
}
