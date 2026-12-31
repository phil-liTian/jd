import instance from './instance'
import { customV3Options, customV3BaseUrl } from './apiConfig'

export const getTicketList = data => instance(`${customV3BaseUrl}/BJGM/GM_GetTicketList`, data, false, {
  ...customV3Options,
  apiName: `getTicketList_${data.ticketState}_${data.ticketType}_${data.pageIndex}_${data.serialId}`,
})
export const getTicketDetails = data => instance(`${customV3BaseUrl}/BJGM/GM_GetTicketDetails`, data, false, customV3Options)
export const getTicketPayGave = data => instance(`${customV3BaseUrl}/BJGM/GetTicketPayGave`, data, true, {
  ...customV3Options,
  noShowLoading: true,
})
export const vipTicketPayGave = data => instance(`${customV3BaseUrl}/BJGM/VipTicketPayGave`, data, false, customV3Options)

export const gMGetVipTicketNum = data => instance(`${customV3BaseUrl}/BJGM/GM_GetVipTicketNum`, data, false, customV3Options)
