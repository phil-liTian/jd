import { request_auth } from '@/utils/request'

export function GetMenu(data) {
  return request_auth({
    url: '/auth/Frame/Menu/GetMenu',
    data,
  })
}

export function GetBasic(data) {
  return request_auth({
    url: '/auth/Frame/Basic/GetBasic',
    data,
  })
}

export function GetPermission(data) {
  return request_auth({
    url: '/auth/User/Basic/GetPermission',
    data,
  })
}
