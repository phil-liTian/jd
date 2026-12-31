import instance from './instance'
const baseConfig = [
  false,
  {
    mallIdKey: 'MallID',
  },
]
/* 获取已经领取任务 */
export const getUserPickupTasks = function (data) {
  return instance('api/customv3/JiBao/getUserPickupTasks', data, ...baseConfig)
}
/* 领取任务 */
export const pickupTask = function (data) {
  return instance('api/customv3/JiBao/pickupTask', data, false, baseConfig[1])
}
export const getWeRunData = function (data) {
  return instance('api/customv3/JiBao/weChatStep', data, ...baseConfig)
}
/* 领取积分 */
export const receivePoints = function (data) {
  return instance('api/customv3/JiBao/receivePoints', data,true, baseConfig[1])
}
/* 总积分 */
export const totalAwardRecord = function (data) {
  return instance('api/customv3/JiBao/totalAwardRecord', data, ...baseConfig)
}
/* 记录 */
export const awardRecord = function (data) {
  return instance('api/customv3/JiBao/awardRecord', data, ...baseConfig)
}
