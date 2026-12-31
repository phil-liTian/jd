import instance from '../instance'

/* 返回剩余可转赠额度 */
export const getHomeInfo = function (data) {
  return instance('api/customv2/SZSeaWorld/GetExchangeConfigV2', data, true, {
    noShowLoading: true,
  })
}
export const doExchangeBonus = function (data) {
  return instance('api/customv2/SZSeaWorld/DoExchangeBonusV2', data, true, {
    noShowLoading: true,
  })
}
export const getOrderList = function (data) {
  return instance('api/customv2/SZSeaWorld/GetOrderList', data)
}
