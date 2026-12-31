import instance from '../../../extra/apis/instance'
import { customV3BaseUrl, customV3Options } from '../../../extra/apis/apiConfig'
export const getExchangeConfig = data => instance(`${customV3BaseUrl}/XHJ/GetExchangeConfig`, data, true, customV3Options)
export const getTicket = data => instance(`${customV3BaseUrl}/XHJ/GetTicket`, data, false, customV3Options)
export const bindMember = data => instance(`${customV3BaseUrl}/XHJ/BindMember`, data, false, customV3Options)
export const unBindMember = data => instance(`${customV3BaseUrl}/XHJ/UnBindMember`, data, false, customV3Options)
export const exchangeThePoint = data => instance(`${customV3BaseUrl}/XHJ/ExchangeThePoint`, data, true, customV3Options)
export const getExchangeRecord = data => instance(`${customV3BaseUrl}/XHJ/GetExchangeRecord  `, data, false, customV3Options)
