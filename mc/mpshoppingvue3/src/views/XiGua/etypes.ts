export interface XiGuaCouponSearch {
  PageIndex: number
  PageSize: number
  CouponName?: string
}

export interface XiGuaCouponModel {
  ID: number
  CouponName: string
  CouponCode: string
  StartTime?: string
  EndTime?: string
  Status: number
  ShopPickUp?: boolean
  [key: string]: any
}

export interface ShopPickUpModel {
  ShopID: number
  ShopName: string
  [key: string]: any
}

export interface ShopPickUpResponse {
  Shops?: ShopPickUpModel[]
  [key: string]: any
}
