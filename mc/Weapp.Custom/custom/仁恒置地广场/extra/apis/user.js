import instance from './instance'

const urls = {
  getMyCouponCount: 'api/user/Coupon/GetMyCouponCount',
  getWinCountByUserID: 'api/medal/medal/getWinCountByUserID',
  getMemberCardConfigsAndPrivilegeStyle: 'api/memberight/user/getMemberCardConfigsAndPrivilegeStyle',
  getCardList: 'api/custom/common/GetMemberCardConfig',
}

/**
 * @describe: 券包数量
 * @user: holmes
 * @date: 2022/7/7
 * @params:
 * @return:
 */

export const getMyCouponCount = data => instance(urls.getMyCouponCount, data)
/**
 * @describe: 获取勋章数
 * @user: holmes
 * @date: 2022/7/14
 * @params:
 * @return:
 */
export const getWinCountByUserID = data => instance(urls.getWinCountByUserID, data)
/**
 * @describe: 升降级
 * @user: holmes
 * @date: 2022/7/15
 * @params:
 * @return:
 */
export const getMemberCardConfigsAndPrivilegeStyle = data => instance(urls.getMemberCardConfigsAndPrivilegeStyle, data)
export const getCardList = data => instance(urls.getCardList, data)
