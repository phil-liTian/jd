import request, { requestGet } from '@/utils/request'

export function get(mallId: any, id: any): Promise<unknown> {
  return requestGet('/weixin/keyword/get?mallId=' + mallId + '&id=' + id)
}

export function getList(data: any): Promise<unknown> {
  return request({
    url: '/weixin/keyword/getList',
    data,
  })
}

export function save(data: any): Promise<unknown> {
  return request({
    url: '/weixin/keyword/save',
    data,
  })
}

export function changeStatus(mallId: any, id: any, status: any): Promise<unknown> {
  return request({
    url: '/weixin/keyword/changeStatus?mallId=' + mallId + '&id=' + id + '&status=' + status,
  })
}
