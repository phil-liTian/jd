import request from '@/utils/request'

export function getPutSettingList(params: any) {
  return request<any>({
    url: '/api/shopping/PromotionCoupon/GetReceiveList',
    method: 'post',
    data: params
  })
}

export function couponReceive(params: any) {
  return request<any>({
    url: '/api/shopping/PromotionCoupon/CouponReceive',
    method: 'post',
    data: params
  })
}
