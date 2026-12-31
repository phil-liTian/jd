import request from '@/utils/request_shopping'

/**
 *根据券码获取指定券明细（可以用作核销\撤销核销 的检查）
 * @param data
 * @returns
 */
export function mtGetDetailByCodeAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/mtshop/operate/getDetailByCode',
    data,
  })
}
/**
 *撤销核销
 * @param data
 * @returns
 */
export function mtCancelUseAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/mtshop/operate/cancelUse',
    data,
  })
}
/**
 *核销
 * @param data
 * @returns
 */
export function mtOperateUseAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/mtshop/operate/use',
    data,
  })
}
/**
 *核销记录
 * @param data
 * @returns
 */
export function mtGetCouponLifePageAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/mtshop/operate/getCouponLifePage',
    data,
  })
}
