import instance from '../instance'
import {customV3BaseUrl, customV3Options} from '../apiConfig'
const uri = {
  getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
  getUserAndMallcardSetting: 'api/user/user/GetUserAndMallcardSetting',
  getUserPrivilege: 'api/user/User/GetUserPrivilege?_type=3',
  getMallCardUpCondition: 'api/user/User/GetMallCardUpCondition?_type=3',
  getGradeChangeRuleListV2: 'api/user/User/GetGradeChangeRuleListV2?_type=3',
  getListByMedalIds: 'api/medal/medal/getListByMedalIds',
  getMallCard: 'api/user/MallCard/Get',
  getNoticeFavoriteAndCheckinCount: 'api/user/user/GetNoticeFavoriteAndCheckinCount',
  getMyCouponCount: 'api/custom/Common/GetMyCouponCount',
  bindWeChatData: 'api/customv3/XTD/GreenIntegral/BindWeChatData',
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

export const getMyCouponCount = data => instance(uri.getMyCouponCount, data, false)
/**
 * @describe: 绑定微信运动微信位置
 * @user: holmes
 * @date: 2023/4/26
 * @params:
 * @return:
 */
export const bindWeChatData = data => instance(uri.bindWeChatData, data, false, 'MallID')





export const getUserTagList = data => {
  return instance(`${customV3BaseUrl}/Common/GetUserTags`, data, false, customV3Options)
}
