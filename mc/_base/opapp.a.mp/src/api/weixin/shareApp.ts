import request, { requestGet } from '@/utils/request'

export function get(id: any): Promise<unknown> {
  return requestGet('/weixin/shareApp/get?id=' + id)
}

export function getList(mallId: any, appMallId: any, pageIndex: any, pageSize: any): Promise<unknown> {
  return requestGet('/weixin/shareApp/getList?mallId=' + mallId + '&appMallId=' + appMallId + '&pageIndex=' + pageIndex + '&pageSize=' + pageSize)
}

export function getMalls(projectConfigId: any): Promise<unknown> {
  return requestGet('/weixin/shareApp/getMalls?projectConfigId=' + projectConfigId)
}

export function getProjectConfigs(): Promise<unknown> {
  return requestGet('/weixin/shareApp/getProjectConfigs')
}

export function save(data: any): Promise<unknown> {
  return request({
    url: '/weixin/shareApp/save',
    data,
  })
}

export function del(id: any): Promise<unknown> {
  return request({
    url: '/weixin/shareApp/del?id=' + id,
  })
}
