import request, { requestGet } from '@/utils/request'

export function authUrl(redirectUrl: any): Promise<unknown> {
  return requestGet('/alipay/appAuth/authUrl?redirectUrl=' + redirectUrl)
}

export function get(id: any): Promise<unknown> {
  return requestGet('/alipay/appAuth/get?id=' + id)
}

export function getList(data: any): Promise<unknown> {
  return request({
    url: '/alipay/appAuth/getList',
    data,
  })
}

export function getMalls(): Promise<unknown> {
  return requestGet('/alipay/appAuth/getMalls')
}

export function getAllAppTypeModels(): Promise<unknown> {
  return requestGet('/alipay/appAuth/getAllAppTypeModels')
}

export function save(data: any): Promise<unknown> {
  return request({
    url: '/alipay/appAuth/save',
    data,
  })
}

export function changeStatus(id: any, authAppId: any, status: any): Promise<unknown> {
  return request({
    url: '/alipay/appAuth/changeStatus?id=' + id + '&authAppId=' + authAppId + '&status=' + status,
  })
}
