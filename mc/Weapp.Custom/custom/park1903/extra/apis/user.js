import instance from './instance'
const uris = {
  getMyCouponCount: 'api/user/Coupon/GetMyCouponCount',
  getUserGiftPackage: 'api/user/user/GetUserGiftPackage',
  getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
  getDepositAomunt: 'api/custom/deposit/GetDepositAomunt',
  getGainByBonusAction: 'api/user/Bonus/GetGainByBonusActionAsync',
}

/**
 * @describe: 获取券个数
 * @user: holmes
 * @date: 2021/10/22
 * @params:
 * @return:
 */
export const getMyCouponCount = function(postData) {
  return instance(uris.getMyCouponCount, postData)
}
/**
 * @describe: 获取用户礼包
 * @user: holmes
 * @date: 2021/10/22
 * @params:
 * @return:
 */
export const getUserGiftPackage = function(postData) {
  return instance(uris.getUserGiftPackage, postData)
}

export const getUserAndMallCard = function(postData) {
  return instance(uris.getUserAndMallCard, postData)
}
/**
 * @describe: 获取储值金额
 * @user: holmes
 * @date: 2021/10/22
 * @params:
 * @return:
 */
export const getDepositAomunt = function(postData) {
  return instance(uris.getDepositAomunt, postData, true)
}
/**
 * @describe: 完善资料送积分
 * @user: holmes
 * @date: 2021/10/22
 * @params:
 * @return:
 */
export const getGainByBonusAction = function(postData) {
  return instance(uris.getGainByBonusAction, postData)
}
