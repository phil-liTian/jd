import request, { requestGet } from '@/utils/request'
const base = '/meituan/v2/app/'

export function get(mallId: any): Promise<unknown> {
  return requestGet(base + 'get?mallId=' + mallId)
}

export function authUrl(mallId: any): Promise<unknown> {
  return requestGet(base + 'authUrl?mallId=' + mallId)
}

export function auth(mallId: any, auth_code: any, meituan_callback: any): Promise<unknown> {
  return request({
    url: base + 'auth?mallId=' + mallId + '&auth_code=' + auth_code + '&meituan_callback=' + meituan_callback,
  })
}

export function del(mallId: any, id: any): Promise<unknown> {
  return requestGet(base + 'del?mallId=' + mallId + '&id=' + id)
}
