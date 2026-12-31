import instance from '../../../extra/apis/instance'
const baseUrl = 'api/hetang/HeYue'
const baseOptions = [
  false,
  {
    mallIdKey: 'MallID',
  },
]
/**
 * @describe: 获取升降级规则
 * @user: holmes
 * @date: 2023/4/28
 * @params:
 * @return:
 */
export const getGradeChangeRule = data => instance(`${baseUrl}/GetGradeChangeRule`, data, ...baseOptions)
/**
 * @describe: 获取升降级条件
 * @user: holmes
 * @date: 2023/4/28
 * @params:
 * @return:
 */
export const getGradeCondition = data => instance(`${baseUrl}/GetGradeCondition`, data, ...baseOptions)
export const GetGradeConditionV2 = data => instance(`${baseUrl}/GetGradeConditionV2`, data, ...baseOptions)
/**
 * @describe: 获取财气、和气值
 * @user: holmes
 * @date: 2023/5/4
 * @params:
 * @return:
 */
export const getIntegral = data => instance(`${baseUrl}/GetIntegral`, data, ...baseOptions)
/**
 * @describe: 获取和气值商户明细
 * @user: holmes
 * @date: 2023/5/4
 * @params:
 * @return:
 */
export const getUserShopIntegralStatistics = data => instance(`${baseUrl}/GetUserShopIntegralStatistics`, data, ...baseOptions)

/**
 * @describe: 获取年度和气值明细
 * @user: holmes
 * @date: 2023/5/4
 * @params:
 * @return:
 */
export const getUserYearIntegralStatistics = data => instance(`${baseUrl}/GetUserYearIntegralStatistics`, data, ...baseOptions)
/**
 * @describe: 获取月度和气值明细
 * @user: holmes
 * @date: 2023/5/4
 * @params:
 * @return:
 */
export const getUserMonthIntegralStatistics = data => instance(`${baseUrl}/GetUserMonthIntegralStatistics`, data, ...baseOptions)
/**
 * @describe: 获取和气值没明细
 * @user: holmes
 * @date: 2023/5/6
 * @params:
 * @return:
 */
export const getIntegralRecord = data => instance(`${baseUrl}/GetIntegralRecord`, data, ...baseOptions)

/**
 * @describe: 获取月维度财气值
 * @user: holmes
 * @date: 2023/5/6
 * @params:
 * @return:
 */
export const getUserMonthMallIntegralStatistics = data => instance(`${baseUrl}/GetUserMonthMallIntegralStatistics`, data, ...baseOptions)
/**
 * @describe: 获取商户维度财气值
 * @user: holmes
 * @date: 2023/5/6
 * @params:
 * @return:
 */
export const getUserShopMallIntegralStatistics = data => instance(`${baseUrl}/GetUserShopMallIntegralStatistics`, data, ...baseOptions)

/**
 * @describe: 获取年维度财气值
 * @user: holmes
 * @date: 2023/5/6
 * @params:
 * @return:
 */
export const getUserYearMallIntegralStatistics = data => instance(`${baseUrl}/GetUserYearMallIntegralStatistics`, data, ...baseOptions)

/**
 * @describe: 获取积分明细
 * @user: holmes
 * @date: 2023/5/6
 * @params:
 * @return:
 */
export const getBonusHistoryList = data => instance('api/user/Bonus/GetBonusHistoryList', data)
/**
 * @describe: 获取勋章分组任务列表
 * @user: holmes
 * @date: 2023/5/8
 * @return:
 * @param { string } src 字符串
 */
export const getMedalListByUserID = data => instance('api/medal/missionGroup/getListByUserId#/api/shopping', data)
/**
 * @describe: 领取勋章奖励
 * @user: holmes
 * @date: 2023/5/8
 * @return:
 * @param { string } src 字符串
 */
export const receiveMedalPrize = data => instance('api/medal/custom/medal/receivePrize', data)
/**
 * @describe: 商场排行榜
 * @user: holmes
 * @date: 2023/10/20
 * @params:
 * @return:
 */
export const getIntegralMallRanking = data => instance(`${baseUrl}/GetIntegralMallRanking`,data, true, baseOptions[1])
/**
 * @describe: 店铺排行榜
 * @user: holmes
 * @date: 2023/10/20
 * @params:
 * @return:
 */
export const getIntegralShopRanking = data => instance(`${baseUrl}/GetIntegralShopRanking`, data, true, baseOptions[1])
