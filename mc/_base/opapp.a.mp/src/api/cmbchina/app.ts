import request, { requestGet } from '@/utils/request'

export function get(mallId: any): Promise<unknown> {
  return requestGet('/cmbchina/app/get?mallId=' + mallId)
}

export function save(data: any): Promise<unknown> {
  return request({
    url: '/cmbchina/app/save',
    data,
  })
}

export function del(mallId: any, id: any): Promise<unknown> {
  return request({
    url: '/cmbchina/app/del?mallId=' + mallId + '&id=' + id,
  })
}
