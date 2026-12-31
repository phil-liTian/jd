import instance from './instance'
import { customV3BaseUrl } from './apiConfig'

// C-21：账单查询前实时读取本人公寓身份，不复用首页身份缓存。
export function getBillingIdentity () {
  return instance(`${customV3BaseUrl}/zhongHuan/apartmentResident/getIdentity`, {}, true, {
    mallIdKey: 'mallId',
    noShowLoading: true,
    noShowError: true,
    isSavePromise: false,
  })
}

// C-22：只传查询月份，会员身份由平台登录态提供。
export function getApartmentBilling (month) {
  return instance(`${customV3BaseUrl}/zhongHuan/apartmentBilling/getDetail`, { month }, true, {
    mallIdKey: 'mallId',
    noShowLoading: true,
    noShowError: true,
    isSavePromise: false,
  })
}
