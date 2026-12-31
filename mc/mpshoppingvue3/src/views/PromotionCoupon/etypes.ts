// 保存叠加优惠配置表单
export interface SavePromotionFoldForm {
  mallId: number
  CouponAndMoneyOff: boolean
}

// 商场配置
export interface MallConfig {
  IsOpenRebate: boolean
  CouponAndMoneyOff: boolean
}

// API 响应
export interface PromotionCouponResponse {
  Code: number
  Data: any
  Message: string
}