import request, { requestGet } from '@/utils/request'

export function get(mallId: any): Promise<unknown> {
  return requestGet('/weixin/salutatory/get?mallId=' + mallId)
}

export function save(data: any): Promise<unknown> {
  return request({
    url: '/weixin/salutatory/save',
    data,
  })
}

export function del(mallId: any, id: any): Promise<unknown> {
  return request({
    url: '/weixin/salutatory/del?mallId=' + mallId + '&id=' + id,
  })
}
