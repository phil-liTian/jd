import request, { requestGet } from '@/utils/request'

export function getList(mallId: any): Promise<unknown> {
  return requestGet('/douyin/miniApp/getList?mallId=' + mallId)
}

export function auth(mallId: any, auth_code: any): Promise<unknown> {
  return request({
    url: '/douyin/miniApp/auth?mallId=' + mallId + '&auth_code=' + auth_code,
  })
}

export function getAuthUrl(mallId: any, redirectUrl: any): Promise<unknown> {
  return requestGet('/douyin/miniApp/getAuthUrl?mallId=' + mallId + '&redirectUrl=' + redirectUrl)
}

export function doAddServerDomain(data: any): Promise<unknown> {
  return request({
    url: '/douyin/miniApp/doAddServerDomain',
    data,
  })
}

export function doAddWebViewDomain(data: any): Promise<unknown> {
  return request({
    url: '/douyin/miniApp/doAddWebViewDomain',
    data,
  })
}
