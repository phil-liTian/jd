import request from '@/utils/request'

export function getTemplateListAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/template/add',
    method: 'get',
    data,
  })
}
export function postTemplateListAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/template/add',
    method: 'post',
    parames:data,
  })
}
