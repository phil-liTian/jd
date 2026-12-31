import request_auth from '@/utils/request_auth'
const apiurl = "/api/pmsn"

export function GetMenu(data: object) {
  return request_auth({
    url: apiurl + '/frame/get/menu2',
    data,
  })
}

export function GetBasic(data: object) {
  return request_auth({
    url: apiurl + '/frame/get/basic',
    data,
  })
}

export function GetPermission(data: object) {
  return request_auth({
    url: apiurl + '/frame/user/get/permission',
    data,
  })
}

export function GetUserInfo() {
  return request_auth({
    url: apiurl + '/account/get/curr',
  })
}
