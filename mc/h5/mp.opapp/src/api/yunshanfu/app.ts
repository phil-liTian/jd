import request, { requestGet } from '@/utils/request'

export function getList(mallId: any): Promise<unknown> {
  return requestGet('/yunshanfu/app/getList?mallId=' + mallId)
}

export function save(data: any): Promise<unknown> {
  return request({
    url: '/yunshanfu/app/save',
    data,
  })
}

export function del(mallId: any, id: any, appId: any): Promise<unknown> {
  return request({
    url: '/yunshanfu/app/del?mallId=' + mallId + '&id=' + id + '&appId=' + appId,
  })
}
