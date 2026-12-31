import instance from '../../../extra/apis/instance'
import {customV3BaseUrl, customV3Options} from '../../../extra/apis/apiConfig'

/**
 * @describe: https://yapi.mallcoo.cn/project/411/interface/api/51922
 * @user: holmes
 * @date: 2024/4/3
 * @params:
 * @return:
 */
export const getParkInvoiceOrderList = data => instance(`${customV3BaseUrl}/HJ/getParkInvoiceOrderList`, data, false,customV3Options)
export const preOpenInvoiceOrder = data => instance(`${customV3BaseUrl}/HJ/preOpenInvoiceOrder`, data, false,customV3Options)
