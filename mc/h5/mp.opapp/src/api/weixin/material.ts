import request, { requestGet } from '@/utils/request'

export function get(mallId: any, id: any): Promise<unknown> {
  return requestGet('/weixin/material/get?mallId=' + mallId + '&id=' + id)
}

export function getList(mallId: any, pageIndex: any, pageSize: any): Promise<unknown> {
  return requestGet('/weixin/material/getList?mallId=' + mallId + '&pageIndex=' + pageIndex + '&pageSize=' + pageSize)
}

export function create(data: any): Promise<unknown> {
  return request({
    url: '/weixin/material/create',
    data,
  })
}

export function del(mallId: any, id: any): Promise<unknown> {
  return request({
    url: '/weixin/material/del?mallId=' + mallId + '&id=' + id,
  })
}
