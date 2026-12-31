import instance from '../instance'
const uri = {
  getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
  getUserAndMallcardSetting: 'api/user/user/GetUserAndMallcardSetting',
  getUserPrivilege: 'api/user/User/GetUserPrivilege?_type=3',
  getMallCardUpCondition: 'api/user/User/GetMallCardUpCondition?_type=3',
  getMemberCardConfigsAndPrivilegeStyle: 'api/memberight/user/getMemberCardConfigsAndPrivilegeStyle',
  getGradeChangeRuleListV2: 'api/user/User/GetGradeChangeRuleListV2?_type=3',
  getUserInfo: 'api/custom/ifs/getuserinfo',
  getListMedal: 'api/customv2/IFS/ListMedal',
  getListByMedalIds: 'api/medal/medal/getListByMedalIds',
  getMallCard: 'api/user/MallCard/Get',
  getNoticeFavoriteAndCheckinCount: 'api/user/user/GetNoticeFavoriteAndCheckinCount',
  getMemberRaidersCard: 'api/user/User/GetMemberRaidersCard',
  getForMemberCard: 'api/user/mallcardsetting/GetForMemberCard',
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
export const getMemberRaidersCard = () => instance(uri.getMemberRaidersCard)
/* 升级攻略 */
export const getMallCardUpCondition = data => instance(uri.getMallCardUpCondition, data)
export const getMemberCardConfigsAndPrivilegeStyle = data => instance(uri.getMemberCardConfigsAndPrivilegeStyle, data)
/**
 * @describe: 升级规则
 * @user: holmes
 * @date: 2022/4/11
 * @params:
 * @return:
 */
export const getGradeChangeRuleListV2 = data => instance(uri.getGradeChangeRuleListV2, data)

export const getUserInfo = data => instance(uri.getUserInfo, data)
/**
 * @describe: 获取勋章列表
 * @user: holmes
 * @date: 2022/4/20
 * @params:
 * @return:
 */

export const getListMedal = data => instance(uri.getListMedal, data)
export const getListByMedalIds = data => instance(uri.getListByMedalIds, data)
export const getMallCard = data => instance(uri.getMallCard, data)
/**
 * @describe: 获取未读消息数
 * @user: holmes
 * @date: 2022/4/24
 * @params:
 * @return:
 */

export const getNoticeFavoriteAndCheckinCount = data => instance(uri.getNoticeFavoriteAndCheckinCount, data)
export const getForMemberCard = data => instance(uri.getForMemberCard, data)
