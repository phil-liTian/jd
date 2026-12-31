import instance from './instance'
import { customV3BaseUrl } from './apiConfig'

const options = {
  mallIdKey: 'mallId',
  noShowLoading: true,
  noShowError: true,
  isSavePromise: false,
}

export function getApplianceBrands () {
  return instance(`${customV3BaseUrl}/zhongHuan/apartmentBrand/getList`, {}, true, options)
}

export function getApplianceBrandDetail (id) {
  return instance(`${customV3BaseUrl}/zhongHuan/apartmentBrand/getDetail`, { id }, true, options)
}

export function getApplianceDetail (id) {
  return instance(`${customV3BaseUrl}/zhongHuan/appliance/getDetail`, { id }, true, options)
}
