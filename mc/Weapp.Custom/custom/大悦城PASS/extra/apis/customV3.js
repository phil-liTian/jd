import instance from './instance'
import { customV3BaseUrl, customV3Options } from './apiConfig'


export const getMemberDiscount = data => {
  return instance(`${customV3BaseUrl}/XADYC/getMemberDiscount`, data, false, customV3Options)
}
export const netEaseBill = data => {
  return instance(`${customV3BaseUrl}/UserAuth/NetEaseBill`, data, false, customV3Options)
}
export const getUserExpiredBounsAsync = data => {
  return instance(`${customV3BaseUrl}/Common/GetUserExpiredBonus`, data, false, customV3Options)
}
