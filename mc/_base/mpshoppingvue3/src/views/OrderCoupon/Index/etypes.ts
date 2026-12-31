// 搜索表单类型
export interface SearchForm {
  mallId: number | string
  shopId: number | string
  OrderNo: string
  VCode: string
  Status: string
  StartTime: string
  EndTime: string
  VerifyShopID: string
  VerifyStartTime: string
  VerifyEndTime: string
  pageIndex: number
  pageSize: number
}

// 券明细项
export interface CouponItem {
  OrderNo: string
  ProductName: string
  VCode: string
  VerifyStatus: string
  VerifyShopName: string
  VerifyShopID: number
  VerifyTime: string
  VerifyUser: string
  CreateTime: string
}

// 券列表响应
export interface CouponListResponse {
  Data: CouponItem[]
  Count: number
}