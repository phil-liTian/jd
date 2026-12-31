import instance from '../../../extra/apis/instance'
import {customV3BaseUrl, customV3Options} from '../../../extra/apis/apiConfig'
/**
 * @describe: 绿色活动
 * @user: holmes
 * @date: 2024/3/14
 * @params:
 * @return:
 */
export const getGreenActive = data => instance(`${customV3BaseUrl}/TH/getGreenActive`, data, false, customV3Options)
export const checkPoint = data => instance(`${customV3BaseUrl}/TH/checkPoint`, data, false, customV3Options)
export const clickCarbonated = data => instance(`${customV3BaseUrl}/TH/clickCarbonated`, data, false, customV3Options)
export const greenActiveReward = data => instance(`${customV3BaseUrl}/TH/GreenActiveReward`, data, false, customV3Options)
export const clickAllCarbonated = data => instance(`${customV3BaseUrl}/TH/clickAllCarbonated`, data, false, customV3Options)
