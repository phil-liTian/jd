import instance from '../instance'

const uri = {
  getMallCardUpCondition: 'api/custom/common/GetMallCardUpCondition',
  getMallCardUpConditionStandard: 'api/user/User/GetMallCardUpCondition',
  getCustomMemberRights: 'api/custom/CustomMemberRights/GetCustomMemberRights',
  getMemberCardConfig: 'api/custom/Common/GetMemberCardConfig',
  getUserAndMallCard: 'api/custom/common/GetUserAndMallCard',
  getStandardUserAndMallCard: 'api/user/user/GetUserAndMallCard',
  getCustomMemberRightsBySubID: 'api/custom/CustomMemberRights/GetCustomMemberRightsBySubID',
  getGradeChangeRuleListV2: 'api/user/User/GetGradeChangeRuleListV2',
  getMemberRaidersCard: 'api/user/User/GetMemberRaidersCard',
  getUserMallCardUpCondition: 'api/user/User/GetMallCardUpCondition',
  getSelfIntegralGuide: 'api/user/User/GetSelfIntegralGuide',
  getUserTagList: 'api/custom/tgl/GetUserTagList',
  getUserAllTag: 'api/custom/tgl/GetUserAllTag',
  getPolyImageURL: 'api/custom/TaiKooli/GetPolyImageURL',
  getUserExpiredBonus: 'api/user/Bonus/GetUserExpiredBonus',
  getMallCardInfo: 'api/user/user/GetMallCardInfo',
  getMallCardPreDeConditionV3: 'api/custom/common/GetMallCardPreDeConditionV3',
  getNewMallCardPreDeCondition: 'api/customv3/Shared/GetNewMallCardPreDeCondition',
}

/**
 * @describe: 升级条件
 * @user: holmes
 * @date: 2021/12/24
 * @params:
 * @return:
 */

export const getMallCardUpCondition = data => {
  return instance(uri.getMallCardUpCondition, data)
}
export const getMallCardUpConditionStandard = data => {
  return instance(uri.getMallCardUpConditionStandard, data)
}
/**
 * @describe: 会员有效期
 * @user: holmes
 * @date: 2023/3/29
 * @return:
 * @param { object } data 字符串
 */
export const getMallCardPreDeConditionV3 = data => instance(uri.getMallCardPreDeConditionV3, data, true)
/**
 * @describe: 权益列表
 * @user: holmes
 * @date: 2021/12/24
 * @params:
 * @return:
 */

export const getCustomMemberRights = data => {
  return instance(uri.getCustomMemberRights, data)
}
/**
 * @describe: 获取会员
 * @user: holmes
 * @date: 2021/12/24
 * @params:
 * @return:
 */

export const getMemberCardConfig = data => {
  return instance(uri.getMemberCardConfig, data)
}

export const getUserAndMallCard = data => {
  return instance(uri.getUserAndMallCard, data, true)
}
/**
 * @describe: 标准 getUserAndMallCard
 * @user: holmes
 * @date: 2021/12/28
 * @params:
 * @return:
 */

export const getStandardUserAndMallCard = data => {
  return instance(uri.getStandardUserAndMallCard, data)
}

/**
 * @describe: 通过分类去获取详细的rights
 * @user: holmes
 * @date: 2021/12/28
 * @params:
 * @return:
 */
export const getCustomMemberRightsBySubID = data => {
  return instance(uri.getCustomMemberRightsBySubID, data)
}
/* 升级攻略 */
export const getGradeChangeRuleListV2 = data => {
  return instance(uri.getGradeChangeRuleListV2, data)
}
export const getMemberRaidersCard = data => {
  return instance(uri.getMemberRaidersCard, data)
}
export const getUserMallCardUpCondition = data => {
  return instance(uri.getUserMallCardUpCondition, data)
}

/**
 * @describe: 获取优活值指南
 * @user: holmes
 * @date: 2021/12/29
 * @params:
 * @return:
 */

export const getSelfIntegralGuide = data => {
  return instance(uri.getSelfIntegralGuide, data)
}
/**
 * @describe: 获取用户标签列表
 * @user: holmes
 * @date: 2022/1/5
 * @params:
 * @return:
 */

export const getUserTagList = data => {
  return instance(uri.getUserTagList, data, true)
}
export const getUserAllTag = data => {
  return instance(uri.getUserAllTag, data, true)
}
/**
 * @describe: 获取保利虚拟形象图片
 * @user: holmes
 * @date: 2022/7/21
 * @params:
 * @return:
 */
export const getPolyImageURL = data => {
  return instance(uri.getPolyImageURL, data, true)
}
export const getUserExpiredBonus = data => instance(uri.getUserExpiredBonus, data, true)

export const getNewMallCardPreDeCondition = data => instance(uri.getNewMallCardPreDeCondition, data, true, {
  mallIdKey: 'MallID',
})
export const getMallCardInfo = data => instance(uri.getMallCardInfo, data)
