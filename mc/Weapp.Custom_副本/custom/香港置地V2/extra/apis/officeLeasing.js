import instance from './instance'
import { customV3BaseUrl } from './apiConfig'

const uris = {
  getOfficeLeasingList: `${customV3BaseUrl}/zhongHuan/officeLeasing/getList`,
}

export function getOfficeLeasingList () {
  return instance(uris.getOfficeLeasingList, {}, true, {
    mallIdKey: 'mallId',
    noShowLoading: true,
    noShowError: true,
    isSavePromise: false,
  })
}
