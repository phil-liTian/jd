// 商场配置类型
export interface MallConfig {
  MallID: number
  IsOpenRebate: boolean
  CouponAndMoneyOff: boolean
}

// 优惠叠加配置请求
export interface SavePromotionFoldRequest {
  mallId: number
  couponAndMoneyOff: boolean
}