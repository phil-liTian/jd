import instance from './instance'

const uris = {
  getGroupCardRights: 'api/customv2/WuYue/GroupCardRights',
  getGroupRightCard: 'api/customv2/WuYue/GroupRightCard',
  getUserAndMallCard: 'api/custom/common/GetUserAndMallCard',
  getCurrentUpgradeDifference: 'api/custom/XCWY/UpgradeDifferenceV2',
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserInfoUpCondition: 'api/customv2/JYWY/GetUserInfoUpCondition',
  getInternalEmployee: '/api/customv2/Member/InternalEmployee',
}

/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */

// 获取卡级列表
export const getGroupCardRights = function(data) {
  return instance(uris.getGroupCardRights, data, true)
}
// 获取卡级对应特权
export const getGroupRightCard = function(data) {
  return instance(uris.getGroupRightCard, data, true)
}
// 获取用户信息
export const getUserAndMallCard = function(data) {
  return instance(uris.getUserAndMallCard, data, true)
}
export const getCurrentUpgradeDifference = function(data) {
  return instance(uris.getCurrentUpgradeDifference, data, true)
}
// 获取卡升级研发配置
export const getMallExtentionConfig = function(data) {
  return instance(uris.getMallExtentionConfig, data, true)
}
// 获取会员卡级升级弹窗相关
export const getUserInfoUpCondition = function(data) {
  return instance(uris.getUserInfoUpCondition, data, true)
}
/**
 * @describe: 获取用户标签
 * @user: holmes
 * @date: 2022/7/19
 * @params:
 * @return:
 */
export const getInternalEmployee = function(data) {
  return instance(uris.getInternalEmployee, data, true)
}
