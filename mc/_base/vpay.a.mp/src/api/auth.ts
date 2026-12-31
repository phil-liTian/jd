import request_auth from '@/utils/request_auth'
import { MenuInfo, BasicInfo } from '@/typedec/auth'

export function GetMenu(data: MenuInfo): Promise<unknown> {
  return request_auth({
    url: '/pmsn/frame/get/menu2',
    data: {
      appId: data.AppID,
    },
  })
}

export function GetBasic(data: BasicInfo): Promise<unknown> {
  return request_auth({
    url: '/pmsn/frame/get/basic',
    data,
  })
}

export function GetPermission(): Promise<unknown> {
  return request_auth({
    url: '/pmsn/frame/user/get/permission',
  })
}

export function GetUserInfo(): Promise<unknown> {
  return request_auth({
    url: '/pmsn/account/get/curr',
  })
}
