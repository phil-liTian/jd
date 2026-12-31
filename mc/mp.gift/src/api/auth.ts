import request_auth from '@/utils/request_auth'
import type { MenuInfo, BasicInfo } from '@/typedec/auth'
const api = '/api/pmsn'

export function GetMenu(data: MenuInfo): Promise<unknown> {
  return request_auth({
    url: api + '/frame/get/menu2',
    data,
  })
}

export function GetBasic(data: BasicInfo): Promise<unknown> {
  return request_auth({
    url: api + '/frame/get/basic',
    data,
  })
}

export function GetPermission(): Promise<unknown> {
  return request_auth({
    url: api + '/frame/user/get/permission',
  })
}

export function GetUserInfo(): Promise<unknown> {
  return request_auth({
    url: api + '/account/get/curr',
  })
}
