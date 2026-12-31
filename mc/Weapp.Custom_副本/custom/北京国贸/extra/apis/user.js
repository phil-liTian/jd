import instance from './instance'
import { customV3Options, customV3BaseUrl } from './apiConfig'
import { gMGetVipTicketNum } from './coupon'
export const getMyCouponCount = async () => {
  const [res1, res2] = await Promise.all([instance('api/user/Coupon/GetMyCouponCount', { SearchType: 1 }), gMGetVipTicketNum({
    pageIndex: 1,
    ticketState: 1,
    ticketType: '',
    pageSize: 1,
  })])
  return (res1?.d || 0) + (res2.d?.data?.reduce((res, item) => res + item.TicketNum, 0) || 0)
}
export const getMallCardUpCondition = () => instance('api/user/User/GetMallCardUpCondition')
export const getUserAndMallCard = (data) => {
  return new Promise(resolve => {
    instance('api/user/user/GetUserAndMallCard', data, true).then(resolve).catch(resolve)
  })
}
export const getMallCard = (data) => {
  return new Promise((resolve) => {
    instance('api/user/User/getMallCard', data, true).then(resolve).catch(resolve)
  })
}

export const getUpCondition = data => instance(`${customV3BaseUrl}/BJGM/GetUpCondition`, data, false, customV3Options)
export const getUserInfo = data => instance('api/user/user/GetUserInfo', data, false, customV3Options)
export const getMemberByCardNo2 = data => instance('api/customv3/BJGM/GetMemberByCardNo2', data, false, customV3Options)
