import request from '@/utils/request'

/**
 * 保存优惠叠加配置
 */
export const savePromotionFold = (data: {
  mallId: number
  couponAndMoneyOff: boolean
}) => {
  return request({
    url: '/api/shopping/MallConfig/SavePromotionFold',
    method: 'post',
    data
  })
}