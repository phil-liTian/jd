import { request_auth } from '@/utils/request'

export function GetMenu(data) {
  return request_auth({
    url: '/api/pmsn/frame/get/menu',
    data,
  })
}

export function getCurrentUser(data) {
  return request_auth({
    url: '/api/pmsn/account/get/curr',
    data,
  })
}

export function GetPermission(data) {
  return request_auth({
    url: '/api/pmsn/frame/user/get/permission',
    data,
  })
}

//创建集团接口
export function insertGroup(data) {
  return request_auth({
    url: '/api/org-cdp/v1/group/insert',
    data,
  })
}
