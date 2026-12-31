import request, { requestGet } from '@/utils/request'

export function getList(mallId: any): Promise<unknown> {
  return requestGet('/weixin/miniApp/getList?mallId=' + mallId)
}

export function auth(mallId: any, auth_code: any): Promise<unknown> {
  return request({
    url: '/weixin/miniApp/auth?mallId=' + mallId + '&auth_code=' + auth_code,
  })
}

export function doAddServerDomain(data: any): Promise<unknown> {
  return request({
    url: '/weixin/miniApp/doAddServerDomain',
    data,
  })
}

export function doAddWebViewDomain(data: any): Promise<unknown> {
  return request({
    url: '/weixin/miniApp/doAddWebViewDomain',
    data,
  })
}
