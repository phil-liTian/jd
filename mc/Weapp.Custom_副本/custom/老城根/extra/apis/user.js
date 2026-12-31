import instance from './instance'
import {customV3BaseUrl,customV3Options} from './apiConfig'

/**
 * @describe:
 * @user: holmes
 * @date: 2022/5/11
 * @params: 获优惠券数量
 * @return:
 */
export const getUserExpiredBonus = (data) => instance('api/user/Bonus/GetUserExpiredBonus', data)
export const getUpConditionInfo = (data) => instance(`${customV3BaseUrl}/LCG/GetUpConditionInfo`, data, false,customV3Options)
