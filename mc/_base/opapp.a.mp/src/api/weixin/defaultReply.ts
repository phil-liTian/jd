import request, { requestGet } from '@/utils/request'

export function get(mallId: any): Promise<unknown> {
  return requestGet('/weixin/defaultReply/get?mallId=' + mallId)
}

export function save(data: any): Promise<unknown> {
  return request({
    url: '/weixin/defaultReply/save',
    data,
  })
}

export function del(mallId: any, id: any): Promise<unknown> {
  return request({
    url: '/weixin/defaultReply/del?mallId=' + mallId + '&id=' + id,
  })
}
