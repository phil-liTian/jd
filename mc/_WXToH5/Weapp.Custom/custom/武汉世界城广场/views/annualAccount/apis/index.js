import instance from '../../../extra/apis/instance'
import {customV3Options,customV3BaseUrl} from '../../../extra/apis/apiConfig'

/**
 * @describe: https://yapi.mallcoo.cn/project/411/interface/api/53830
 * @user: holmes
 * @date: 2024/9/27
 * @params:
 * @return:
 */

export const getConsumeStat = data => instance(`${customV3BaseUrl}/SJC/GetConsumeStat`, data, false, {
  ...customV3Options,
  noShowLoading: true,
})
export const sendReward = data => instance(`${customV3BaseUrl}/SJC/SendReward`, data, false, customV3Options)
