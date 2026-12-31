import instance from '../instance'

const uris = {
  getUserAndMallCard: 'api/custom/common/GetUserAndMallCard',
  getMyCouponCount: 'api/user/Coupon/GetMyCouponCount',
  getMallCardUpCondition: 'api/customv2/yuyuan/GetMallCardUpCondition',
}

// 获取用户信息
export const getUserAndMallCard = function(data) {
  return instance(uris.getUserAndMallCard, data, true)
}
// 获取用户信息
export const getMyCouponCount = function(data) {
  return instance(uris.getMyCouponCount, data, true)
}
// 获取用户信息
export const getMallCardUpCondition = function(data) {
  return instance(uris.getMallCardUpCondition, data, true)
}
