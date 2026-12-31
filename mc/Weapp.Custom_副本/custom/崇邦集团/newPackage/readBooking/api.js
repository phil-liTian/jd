import instance from '../../extra/apis/instance'

import { customV3Options, customV3BaseUrl } from '../../extra/apis/apiConfig'

/**
* @describe: https://yapi.mallcoo.cn/project/411/interface/api/58042
* @user: holmes
* @date: 2025/01/10 16:06:51
* @params:
* @return:
*/
export const donateBook = data => instance(`${customV3BaseUrl}/JiaTingHui/API/DonateBook`, data, false, customV3Options)
export const read = data => instance(`${customV3BaseUrl}/JiaTingHui/API/Read`, data, false, customV3Options)