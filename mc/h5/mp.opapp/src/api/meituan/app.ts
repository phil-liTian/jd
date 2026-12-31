import request, { requestGet } from '@/utils/request'

export function get(mallId: any): Promise<unknown> {
  return requestGet('/meituan/app/get?mallId=' + mallId)
}

export function authUrl(mallId: any, redirectUrl: any): Promise<unknown> {
  return requestGet('/meituan/app/authUrl?mallId=' + mallId + '&redirectUrl=' + redirectUrl)
}

export function auth(mallId: any, auth_code: any, meituan_callback: any): Promise<unknown> {
  return request({
    url: '/meituan/app/auth?mallId=' + mallId + '&auth_code=' + auth_code + '&meituan_callback=' + meituan_callback,
  })
}

export function del(mallId: any, id: any): Promise<unknown> {
  return requestGet('/meituan/app/del?mallId=' + mallId + '&id=' + id)
}
