import instance from '../../../extra/apis/instance'
import {customV3BaseUrl,customV3Options} from '../../../extra/apis/apiConfig'

export const getDeductionMallRule = data => instance(`${customV3BaseUrl}/XingHe/Point/GetDeductionMallRule`, data, false, customV3Options)
export const getShopList = data => instance(`${customV3BaseUrl}/XingHe/Point/GetShopList`, data, false, customV3Options)
