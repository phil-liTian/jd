// 优惠券查询参数
export interface CouponSearchParams {
  mallId: number
  isFold: boolean
  pageIndex: number
  pageSize: number
  couponName?: string
  couponCode?: string
  couponType?: number
  couponStatus?: number
}

// 优惠券列表项
export interface CouponListItem {
  ID: number
  CouponName: string
  CouponCode: string
  CouponType: number // 1: 代金券, 2: 折扣券
  ExpDateStr: string
  JoinLimitList: JoinLimitItem[]
  DiscountCouponStatus: number // 1: 已上线, 2: 已下线, 99: 已删除
}

// 使用限制项
export interface JoinLimitItem {
  JoinLimitType: number // 1: 单人使用上限, 2: 单笔订单使用上限
  Quantity: number
}

// 更新状态参数
export interface UpdateStatusParams {
  mallId: number
  id: number
  status: number
  userId: number
  userName: string
}

// 批量操作参数
export interface BatchOperationParams {
  mallId: number
  actIDList: number[]
}

// 分页响应
export interface PageResponse<T> {
  Count: number
  List: T[]
}

// 优惠券列表响应
export interface CouponListResponse {
  Count: number
  List: CouponListItem[]
}

// 优惠券状态枚举
export enum CouponStatus {
  Online = 1, // 已上线
  Offline = 2, // 已下线
  Deleted = 99 // 已删除
}

// 优惠券类型枚举
export enum CouponType {
  Vouchers = 1, // 代金券
  DiscountCoupon = 2 // 折扣券
}