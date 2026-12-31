import instance from './instance'

/* 获取可用券 */
export const getNotAboutToExpireCoupon = data => instance('a/coupon/API/mycoupon/GetNotAboutToExpireCoupon', data)
