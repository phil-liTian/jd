import request from '@/utils/request'

export const getCouponDetail = (params: { mallId: number; id: number }) => {
  return request({
    url: '/api/shopping/PromotionCoupon/Get',
    method: 'get',
    params
  })
}

export const getCouponInfo = (params: {
  mallID: number
  couponCode: string
  couponCategory: number
}) => {
  return request({
    url: '/api/shopping/PromotionCoupon/GetCouponInfo',
    method: 'get',
    params
  })
}

export const checkCouponExist = (params: {
  mallId: number
  couponId: number
}) => {
  return request({
    url: '/api/shopping/PromotionCoupon/CheckCouponExist',
    method: 'get',
    params
  })
}

export const saveCoupon = (data: any) => {
  return request({
    url: '/api/shopping/PromotionCoupon/AddOrUpdate',
    method: 'post',
    data
  })
}

export const getSkuForSelect = (data: {
  MallId: number
  ShopId?: number
  Keyword?: string
  ShopIdList?: number[]
  IsSupportCoupon?: boolean
  IncludePCL?: boolean
  IncludeGroupPCL?: boolean
  PageIndex: number
  PageSize: number
}) => {
  return request({
    url: '/api/shopping/product/GetSkuForSelect',
    method: 'post',
    data
  })
}

export const getShopsForSelect = (mallId: number, includeGroup = false) => {
  return request({
    url: `/api/shopping/MallProduct/GetShops/${mallId}`,
    method: 'get',
    params: { excludeDel: true, includeGroup }
  })
}

export interface SkuItem {
  ProductID: number
  PropertyValueIds: string
}

export interface JoinLimitItem {
  JoinLimitType: number
  Quantity: number
}
