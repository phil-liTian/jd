// 优惠券分类枚举
export enum CouponCategory {
  Mall = 1, // 商场券
  Group = 2 // 集团券
}

// 优惠券类型枚举
export enum CouponType {
  Vouchers = 1, // 代金券
  DiscountCoupon = 2 // 折扣券
}

// 优惠券状态枚举
export enum DiscountCouponStatus {
  Online = 1, // 已上线
  Offline = 2, // 已下线
  Deleted = 99 // 已删除
}

// 使用限制类型枚举
export enum JoinLimitType {
  PerUsedLimit = 1, // 单人使用上限
  OrderUsedLimit = 2 // 单笔订单使用上限
}

// 优惠券信息
export interface CouponInfo {
  ID: number
  Name: string
  RuleNo: string
  Type: number
  TypeName: string
  YXQ: string
  StoreOverCount: number
  Verification: number
  ShopNameList: string
  ShopIDList: number[]
}

// 优惠券配置信息
export interface PromotionCouponDto {
  ID: number
  MallID: number
  CouponCategory: number
  CouponID: number
  CouponName: string
  CouponCode: string
  CouponType: number
  IsFold: boolean
  CouponAndMoneyOff: boolean
  SupportProduct: boolean
  SkuList: SkuItem[]
  JoinLimitList: JoinLimitItem[]
  BussinessStr: string
  DiscountCouponStatus: number
  ShopIdList: number[]
}

// SKU 商品项
export interface SkuItem {
  PhotoFullUrl: string
  ProductCode: string
  ProductID: number
  ProductName: string
  PropertyValueIds: string
  PropertyValueNames: string
  ShopId: number
  ShopName: string
  StoreCount: number
  SumPrice: number
  IsInvalid?: boolean
}

// 使用限制项
export interface JoinLimitItem {
  JoinLimitType: number
  Quantity: number
}

// 保存优惠券参数
export interface SaveCouponParams {
  ID: number
  MallID: number
  CouponCategory: number
  CouponID: number
  CouponName: string
  CouponCode: string
  CouponType: number
  IsFold: boolean
  CouponAndMoneyOff: boolean
  SupportProduct: boolean
  SkuList: SkuItem[]
  JoinLimitList: JoinLimitItem[]
}

// 商场配置
export interface MallConfig {
  MallID: number
  CouponAndMoneyOff: boolean
}

// 选中的优惠券对象
export interface SelectedCoupon {
  couponId: number
  couponName: string
  couponCode: string
  couponType: number
}