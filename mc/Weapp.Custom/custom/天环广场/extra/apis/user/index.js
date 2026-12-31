import instance from '../instance'
const uri = {
  getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
  getUserAndMallcardSetting: 'api/user/user/GetUserAndMallcardSetting',
  getUserPrivilege: 'api/user/User/GetUserPrivilege?_type=3',
  getMallCardUpCondition: 'api/user/User/GetMallCardUpConditionV2',
  getMemberCardConfigsAndPrivilegeStyle: 'api/memberight/user/getMemberCardConfigsAndPrivilegeStyle',
  getGradeChangeRuleListV2: 'api/user/User/GetGradeChangeRuleListV2',
  getUserInfo: 'api/custom/ifs/getuserinfo',
  getListMedal: 'api/customv2/IFS/ListMedal',
  getListByMedalIds: 'api/medal/medal/getListByMedalIds',
  getMallCard: 'api/user/MallCard/Get',
  getNoticeFavoriteAndCheckinCount: 'api/user/user/GetNoticeFavoriteAndCheckinCount',
  getMemberRaidersCard: 'api/user/User/GetMemberRaidersCard',
  getNewMallCardPreDeCondition: 'api/customv3/Shared/GetNewMallCardPreDeCondition',
  getConsumeAmonutSum: 'api/user/MallCard/GetConsumeAmonutSum',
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

/**
 * 获取会员卡等级列表
 * @returns {{
 *   m: number,
 *   d: {
 *     MenberCardConfigID: number,
 *     MemberCardConfigList: Array<{
 *       ID: number,
 *       Title: string,
 *       CardLevel: number
 *     }>
 *   }
 * }}
 */
export const getMemberRaidersCard = () =>
  instance(uri.getMemberRaidersCard, {}, false, {
    isSavePromise: true,
    apiName: 'GetMemberRaidersCard',
  })

/**
 * 获取升级/保级条件
 * @returns {{
 *   m: number,
 *   d: {
 *     IsCardAutoUpgrade: boolean,
 *     IsCardAutoDegrade: boolean,
 *     GradeChangeTime: string,
 *     NextMemberCardName: string,
 *     GradeConditionList: Array<{
 *       CurrentValue: string,
 *       ConditionValue: string,
 *       ConditionNumberValue: string,
 *       ProgressRate: number,
 *       ConditionTitle: string,
 *       ConditionType: number
 *     }>,
 *     GradeConditionListAnd: Array,
 *     NextGradingMemberCardName: string,
 *     GradingGradeConditionList: Array<{
 *       CurrentValue: string,
 *       ConditionValue: string,
 *       ConditionNumberValue: string,
 *       ProgressRate: number,
 *       ConditionTitle: string,
 *       ConditionType: number
 *     }>,
 *     GradingGradeConditionListAnd: Array,
 *     IsGraded: boolean,
 *     RunTime: string
 *   }
 * }}
 */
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

/**
 * 获取保级条件
 * @returns {{
 *   m: number,
 *   d: {
 *     bizCode: number,
 *     msg: string,
 *     data: {
 *       UserID: number,
 *       CardNo: string,
 *       Mobile: string,
 *       StartTime: string,
 *       EndTime: string,
 *       RunTime: string,
 *       CardTypeBeforeID: number,
 *       TitleBefore: string,
 *       CardTypeAfterID: number,
 *       TitleAfter: string,
 *       IsDe: boolean,
 *       MallCardPreDeDetailList: Array<{
 *         GradeChangeRuleID: number,
 *         ConditionValue: number,
 *         MallCardConditionValue: number,
 *         DeGradeTimeCondition: number,
 *         DeGradeCondition: number,
 *         StartTime: string,
 *         EndTime: string,
 *         RunTime: string,
 *         IsDe: boolean,
 *         CardTypeBeforeID: number,
 *         TitleBefore: string,
 *         CardTypeAfterID: number,
 *         TitleAfter: string,
 *         Remark: string,
 *         GradingPlannedSpeed: string,
 *         CustomNumber: number
 *       }>,
 *       Remark: string,
 *       GradeChangeRuleID: number,
 *       ConditionValue: number,
 *       MallCardConditionValue: number,
 *       DeGradeCondition: number,
 *       GradingPlannedSpeed: string
 *     }
 *   }
 * }}
 */
export const getNewMallCardPreDeCondition = data => instance(uri.getNewMallCardPreDeCondition, data, true)

/**
 * 获取用户消费总金额
 * @param {Object} data 请求参数
 * @param {string} data.MallID - 商场ID
 * @param {string} data.UserID - 用户ID
 * @param {string} data.Year - 年份
 * @returns {Promise<Object>} 返回消费总金额数据
 * @property {number} ConsumeAmountSum - 消费总金额
 */
export const getConsumeAmonutSum = data => instance(uri.getConsumeAmonutSum, data)
