import instance from './instance'

export const getCouponByType = data => instance('a/coupon/API/mycoupon/GetCouponByType', data, false, {
  noShowLoading: true,
})

