import request, { requestGet } from '@/utils/request'

export function get(mallId: any): Promise<unknown> {
  return requestGet('/taobao/app/get?mallId=' + mallId)
}

export function authUrl(mallId: any, redirectUrl: any): Promise<unknown> {
  return requestGet('/taobao/app/authUrl?mallId=' + mallId + '&redirectUrl=' + redirectUrl)
}

export function auth(mallId: any, auth_code: any): Promise<unknown> {
  return request({
    url: '/taobao/app/auth?mallId=' + mallId + '&auth_code=' + auth_code,
  })
}

export function cancelAuth(mallId: any, id: any): Promise<unknown> {
  return requestGet('/taobao/app/cancelAuth?mallId=' + mallId + '&id=' + id)
}
