import request from '@/utils/request'

const api = '/api/coupon'

/**
 * 获取优惠券列表
 */
export function getCouponList(data: {
  couponType?: number
  status?: number
  name?: string
  pageIndex?: number
  pageSize?: number
  mallId?: number
}): Promise<unknown> {
  return request({
    url: api + '/coupon/getList',
    data,
  })
}

/**
 * 获取优惠券详情
 */
export function getCouponDetail(data: { id: number }): Promise<unknown> {
  return request({
    url: api + '/coupon/getDetail',
    data,
  })
}