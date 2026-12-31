import request, { requestGet } from '@/utils/request'

export function get(mallId: any): Promise<unknown> {
  return requestGet('/weixin/mpApp/get?mallId=' + mallId)
}

export function authUrl(mallId: any, authType: any, redirectUrl: any): Promise<unknown> {
  return requestGet('/weixin/mpApp/authUrl?mallId=' + mallId + '&authType=' + authType + '&redirectUrl=' + redirectUrl)
}

export function auth(mallId: any, auth_code: any): Promise<unknown> {
  return request({
    url: '/weixin/mpApp/auth?mallId=' + mallId + '&auth_code=' + auth_code,
  })
}
