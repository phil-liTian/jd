import instance from './instance'

const urls = {
  getMyCouponCount: 'api/user/Coupon/GetMyCouponCount',
  getWinCountByUserID: 'api/medal/medal/getWinCountByUserID',
  getUserExpiredBonus: 'api/user/Bonus/GetUserExpiredBonus',
  getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
  getMemberCardConfig: 'api/custom/Common/GetMemberCardConfig',
}

export const getMyCouponCount = data => instance(urls.getMyCouponCount, data)
export const getWinCountByUserID = data => instance(urls.getWinCountByUserID, data)
export const getUserExpiredBonus = data => instance(urls.getUserExpiredBonus, data)
export const getUserAndMallCard = data => instance(urls.getUserAndMallCard, data)
export const getMemberCardConfig = data => instance(urls.getMemberCardConfig, { MallID: getApp().globalData.mallId })

export const getListByUserID = data => instance('api/medal/medalClassify/getListByUserID', data)
export const getMallCardUpCondition = data => instance('api/user/User/GetMallCardUpConditionV2', data, false, {
  isSavePromise: true,
  apiName: 'GetMallCardUpConditionV2',
})

// 升降级条件（与 views/user/right/raiders_c 保持一致）
export const getUpgradeCondition = data => instance('api/customv2/YiDiGang/GetUpgradeCondition', data, false, {
  isSavePromise: true,
  apiName: 'GetUpgradeCondition',
})