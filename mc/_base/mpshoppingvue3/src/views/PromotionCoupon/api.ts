import request from '@/utils/request'

/**
 * POST /api/shopping/PromotionCoupon/SavePromotionFold
 * 保存叠加优惠配置
 * @param data 请求参数，包含 mallId 和 CouponAndMoneyOff
 */
export function PromotionCouponSavePromotionFoldAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/PromotionCoupon/SavePromotionFold',
    method: 'post',
    data
  })
}