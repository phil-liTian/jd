import request_auth from '@/utils/request_auth'

export function GetMenu(data: object) {
  return request_auth({
    url: '/pmsn/frame/get/menu2',
    data,
  })
}

export function GetBasic(data: object) {
  return request_auth({
    url: '/pmsn/frame/get/basic',
    data,
  })
}

export function GetPermission(data: object) {
  return request_auth({
    url: '/pmsn/frame/user/get/permission',
    data,
  })
}

export function GetUserInfo() {
  return request_auth({
    url: '/pmsn/account/get/curr',
  })
}
