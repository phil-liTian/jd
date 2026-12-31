import instance from './instance'

export const getMyCouponCount = data => instance('api/user/Coupon/GetMyCouponCount', data, false, {
  noShowLoading: true,
})

