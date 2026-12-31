import instance from '../instance'
const common = require('../../../utils/common.js')
const uri = {
  getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
  getUserAndMallcardSetting: 'api/user/user/GetUserAndMallcardSetting',
  getUserPrivilege: 'api/user/User/GetUserPrivilege?_type=3',
  getMallCardUpCondition: 'api/user/User/GetMallCardUpCondition?_type=3',
  getMallCardUpConditionV2: 'api/user/User/GetMallCardUpConditionV2',
  getGradeChangeRuleListV2: 'api/user/User/GetGradeChangeRuleListV2?_type=3',
  getListByMedalIds: 'api/medal/medal/getListByMedalIds',
  getMallCard: 'api/user/MallCard/Get',
  getNoticeFavoriteAndCheckinCount: 'api/user/user/GetNoticeFavoriteAndCheckinCount',
  getMyCouponCount: 'api/user/Coupon/GetMyCouponCount',
  getMemberTagByUserID: 'api/customv3/Shared/GetMemberTagByUserID',
  bindWeChatData: 'api/customv3/XTD/GreenIntegral/BindWeChatData',
  getUserExpiredBonus: 'api/user/Bonus/GetUserExpiredBonus',
  updateUser: 'api/user/user/UpdateUser',
}
/**
 * @describe:
 * @user: holmes
 * @date: 2022/4/8
 * @params: 获取用户信息
 * @return:
 */
export const getUserAndMallCard = data => instance(uri.getUserAndMallCard, data)
export const getUserAndMallcardSetting = data => instance(uri.getUserAndMallcardSetting, data)
/* 卡列表 */
export const getUserPrivilege = data => instance(uri.getUserPrivilege, data)
/* 升级攻略 */
export const getMallCardUpCondition = data => instance(uri.getMallCardUpCondition, data)
/**
 * @describe: 升级规则
 * @user: holmes
 * @date: 2022/4/11
 * @params:
 * @return:
 */
export const getGradeChangeRuleListV2 = data => instance(uri.getGradeChangeRuleListV2, data)

/**
 * @describe: 获取勋章列表
 * @user: holmes
 * @date: 2022/4/20
 * @params:
 * @return:
 */

export const getListByMedalIds = (data, config) => instance(uri.getListByMedalIds, data, false, {}, config)
export const getMallCard = (data, config) => instance(uri.getMallCard, data, false, {}, config)
/**
 * @describe: 获取未读消息数
 * @user: holmes
 * @date: 2022/4/24
 * @params:
 * @return:
 */

export const getNoticeFavoriteAndCheckinCount = (data, config) => instance(uri.getNoticeFavoriteAndCheckinCount, data, false, {}, config)

export const getMyCouponCount = data => instance(uri.getMyCouponCount, { SearchType: 1, ...data }, false)
/**
 * @describe: 获取会员标签，未登录时返回空标签列表兜底
 * @params: { UserID }
 * @return: res.d.data.MemberTagList
 */
export const getMemberTagByUserID = (data, config) => {
  if (common.isLogin && common.isLogin()) {
    return instance(uri.getMemberTagByUserID, data, false, {}, config)
  }
  return Promise.resolve({ d: { bizCode: 1, data: { MemberTagList: [] } } })
}
/**
 * @describe: 绑定微信运动微信位置
 * @user: holmes
 * @date: 2023/4/26
 * @params:
 * @return:
 */
export const bindWeChatData = data => instance(uri.bindWeChatData, data, false, 'MallID')

/* 升降级进度（V2） */
export const getMallCardUpConditionV2 = data => instance(uri.getMallCardUpConditionV2, data)

/* 过期积分提醒 */
export const getUserExpiredBonus = data => instance(uri.getUserExpiredBonus, data)

/**
 * @describe: 更新用户信息（头像等）
 * @params: data: { Avatar: 头像 }
 * @return: Promise
 */
export const updateUser = (data, options = {}) => instance(uri.updateUser, data, false, { ...options })
