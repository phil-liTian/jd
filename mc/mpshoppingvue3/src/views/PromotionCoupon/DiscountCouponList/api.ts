import  request  from '@/utils/request'

/**
 * 获取优惠券列表
 */
export const getCouponList = (data: {
  mallId: number
  isFold: boolean
  pageIndex: number
  pageSize: number
  couponName?: string
  couponCode?: string
  couponType?: number
  couponStatus?: number
}) => {
  return request({
    url: '/api/shopping/PromotionCoupon/GetCouponList',
    method: 'post',
    data
  })
}

/**
 * 更新优惠券状态
 */
export const updateStatus = (data: {
  mallId: number
  id: number
  status: number
  userId: number
  userName: string
}) => {
  return request({
    url: '/api/shopping/PromotionCoupon/UpdateStatus',
    method: 'post',
    data
  })
}

/**
 * 批量上架
 */
export const batchOnline = (data: {
  mallId: number
  actIDList: number[]
}) => {
  return request({
    url: '/api/shopping/PromotionCoupon/BatchOnline',
    method: 'post',
    data
  })
}

/**
 * 批量下架
 */
export const batchOffline = (data: {
  mallId: number
  actIDList: number[]
}) => {
  return request({
    url: '/api/shopping/PromotionCoupon/BatchOffline',
    method: 'post',
    data
  })
}

/**
 * 导出优惠券
 */
export const exportCoupon = (data: {
  mallId: number
  isFold: boolean
  pageIndex: number
  pageSize: number
  couponName?: string
  couponCode?: string
  couponType?: number
  couponStatus?: number
}) => {
  return request({
    url: '/api/shopping/PromotionCoupon/Export',
    method: 'post',
    data,
    responseType: 'blob'
  })
}