import instance from '../instance'

const uris = {
  getMyCouponList: 'api/customv2/jywy/MyCouponList',
  getMyCouponTotal: 'api/customv2/jywy/MyCouponTotal',
}

export const getMyCouponList = function(data) {
  return instance(uris.getMyCouponList, data, true)
}
// 获取会员优惠券数量
export const getMyCouponTotal = function(data) {
  return instance(uris.getMyCouponTotal, data, true)
}
