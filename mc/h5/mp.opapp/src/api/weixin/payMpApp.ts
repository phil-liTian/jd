import request, { requestGet } from '@/utils/request'

export function getList(appId: any, pageIndex: any, pageSize: any): Promise<unknown> {
  return requestGet('/weixin/payMpApp/getList?appId=' + appId + '&pageIndex=' + pageIndex + '&pageSize=' + pageSize)
}

export function auth(auth_code: any): Promise<unknown> {
  return request({
    url: '/weixin/payMpApp/auth?auth_code=' + auth_code,
  })
}
