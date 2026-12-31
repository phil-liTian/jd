import request_auth from '@/utils/request_auth'

export function GetMenu(data: any): Promise<unknown> {
  return request_auth({
    url: '/pmsn/frame/get/menu2',
    data: {
      appId: data.appId,
    },
  })
}

export function GetBasic(data: any): Promise<unknown> {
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
