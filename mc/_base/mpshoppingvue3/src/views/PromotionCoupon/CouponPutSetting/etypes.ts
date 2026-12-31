// 查询参数
export interface PutSettingQueryParams {
  mallId: number
  couponName?: string
  couponCode?: string
  pageIndex?: number
  pageSize?: number
}

// 列表项
export interface PutSettingItem {
  id: number
  couponName: string
  couponCode: string
  couponCount: string // 券可用库存
  couponCounted: string // 已投放
  perUserLimit?: number // 单人领取上限
  perDayLimit?: number // 每日发放上限
}

// 列表响应
export interface PutSettingListResponse {
  Code: number
  Message: string
  Data?: {
    List?: PutSettingItem[]
    TotalCount?: number
  }
}

// 投放量更新参数
export interface UpdatePutSettingParams {
  mallId: number
  id: number
  quantity: number
  updateType: number // 1: 新增, -1: 减少
}

// 投放限制更新参数
export interface LimitPutSettingParams {
  mallId: number
  id: number
  quantity: number
  limitType: number // 1: 单人领取上限, 2: 每日发放上限
}