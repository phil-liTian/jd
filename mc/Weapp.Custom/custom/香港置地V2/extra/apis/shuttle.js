import instance from './instance'
import { customV3BaseUrl } from './apiConfig'

export function getShuttleDetail () {
  return instance(`${customV3BaseUrl}/zhongHuan/shuttle/getDetail`, {}, true, {
    mallIdKey: 'mallId',
    noShowLoading: true,
    noShowError: true,
    isSavePromise: false,
  })
}
