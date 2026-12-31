import instance from './instance'

/* 定制勋章抵扣 */
export const getMedalDiscounts = function (data) {
  return instance('api/customv3/IFS/GetMedalDiscounts', data, true, {
    mallIdKey: 'MallID',
  })
}
/* 获取勋章抵扣订单 */
export const getMedalDiscountOrder = function (data) {
  return instance('api/customv3/IFS/GetMedalDiscountOrder', data, true, {
    mallIdKey: 'MallID',
  })
}
