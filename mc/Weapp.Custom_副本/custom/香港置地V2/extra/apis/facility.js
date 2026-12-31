import instance from './instance'
import { customV3BaseUrl } from './apiConfig'

const uris = {
  apartment: `${customV3BaseUrl}/zhongHuan/facility/getApartmentList`,
  office: `${customV3BaseUrl}/zhongHuan/facility/getOfficeList`,
}

export function getFacilities (type) {
  return instance(uris[type], {}, true, {
    mallIdKey: 'mallId',
    noShowLoading: true,
    noShowError: true,
    isSavePromise: false,
  })
}
