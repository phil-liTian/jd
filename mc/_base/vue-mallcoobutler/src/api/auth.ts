import request_auth from '@/utils/request_auth'
const api = '/api/pmsn'

export function GetPermission(): Promise<unknown> {
  return request_auth({
    baseURL: config.local,
    url: api + '/frame/user/get/permission',
  })
}

export function GetUserInfo(): Promise<unknown> {
  return request_auth({
    baseURL: config.local,
    url: api + '/account/get/curr',
  })
}

// 获取unionId和openId
export function GetWxMiniOpenID(): Promise<unknown> {
  return request_auth({
    baseURL: config.mDomain,
    url: '/a/liteapp/api/identitys/GetWxMiniOpenID',
  })
}

// 修改unionId和openId
export function ModifyOpenID(): Promise<unknown> {
  return request_auth({
    baseURL: config.local,
    url: '/api/passport/app/auth/ModifyOpenID',
  })
}

// 通过unionId和openId自动登录
export function LoginByOpenID(): Promise<unknown> {
  return request_auth({
    baseURL: config.local,
    url: '/api/passport/app/auth/LoginByOpenID',
  })
}
