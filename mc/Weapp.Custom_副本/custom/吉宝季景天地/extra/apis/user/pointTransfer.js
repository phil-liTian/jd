import instance from '../instance'

/* 返回剩余可转赠额度 */
export const getHomeInfo = function(data) {
  return instance('api/customv2/BonusTransfer/GetHomeInfo', data)
}
/* 获取验证码 */
export const checkUserAndSendVCode = function(data) {
  return instance('api/customv2/BonusTransfer/CheckUserAndSendVCode', data, true)
}
/* 转赠 */
export const doTransfer = function(data) {
  return instance('api/customv2/BonusTransfer/DoTransfer', data, true)
}
/* 记录 */
export const getOrderList = function(data) {
  return instance('api/customv2/BonusTransfer/GetOrderList', data, true)
}
