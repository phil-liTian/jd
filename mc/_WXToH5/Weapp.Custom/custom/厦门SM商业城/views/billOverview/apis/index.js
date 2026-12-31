import instance from '../../../extra/apis/instance'
import {customV3Options,customV3BaseUrl} from '../../../extra/apis/apiConfig'

/**
 * @describe: https://yapi.mallcoo.cn/project/411/interface/api/53830
 * @user: holmes
 * @date: 2024/9/27
 * @params:
 * @return:
 */
export const getConsumeStat = data => instance(`${customV3BaseUrl}/SM/GetConsumeStat`, data, false, customV3Options)
export const sendReward = data => instance(`${customV3BaseUrl}/SM/SendReward`, data, false, customV3Options)
