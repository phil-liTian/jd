import instance from '../instance'

const uris = {
  getCouponListUri: 'api/customv2/IFS/IFSOfficeClubCouponList',
  receiveCouponUri: 'api/customv2/IFS/RewardOfficeClubCoupon',
}
/**
 * @describe: 券列表
 * @user: holmes
 * @date: 2021/10/14
 * @params:
 * @return:
 */

export const getCouponList = function(data) {
  return instance(uris.getCouponListUri, data, false, 'MallId')
}
/**
 * @describe: 领券
 * @user: holmes
 * @date: 2021/10/14
 * @params:
 * @return:
 */

export const receiveCoupon = function(data) {
  return instance(uris.receiveCouponUri, data, false, 'MallId')
}
